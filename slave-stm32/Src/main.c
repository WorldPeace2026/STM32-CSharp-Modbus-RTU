/* USER CODE BEGIN Header */
/**
  ******************************************************************************
  * @file           : main.c
  * @brief          : Main program body
  ******************************************************************************
  * @attention
  *
  * Copyright (c) 2026 STMicroelectronics.
  * All rights reserved.
  *
  * This software is licensed under terms that can be found in the LICENSE file
  * in the root directory of this software component.
  * If no LICENSE file comes with this software, it is provided AS-IS.
  *
  ******************************************************************************
  */
/* USER CODE END Header */
/* Includes ------------------------------------------------------------------*/
#include "main.h"
#include "adc.h"
#include "usart.h"
#include "gpio.h"

/* Private includes ----------------------------------------------------------*/
/* USER CODE BEGIN Includes */

/* USER CODE END Includes */

/* Private typedef -----------------------------------------------------------*/
/* USER CODE BEGIN PTD */

/* USER CODE END PTD */

/* Private define ------------------------------------------------------------*/
/* USER CODE BEGIN PD */

/* USER CODE END PD */

/* Private macro -------------------------------------------------------------*/
/* USER CODE BEGIN PM */

/* USER CODE END PM */

/* Private variables ---------------------------------------------------------*/

/* USER CODE BEGIN PV */

uint16_t Modbus_register[10] = {0};//10个保持寄存器
typedef union
{
    float f;
    uint16_t u16[2];
}F2U16;                     //float拆分为两个16位，大端模式
F2U16 temp;                  

uint8_t usart_rx_buf[64];  //串口中断接收缓冲区
uint8_t rx_cnt = 0;         //计数变量

uint8_t KEY0_State = 0;     //按键初始状态
uint8_t KEY1_State = 0;
uint8_t KEY2_State = 0;

/* USER CODE END PV */

/* Private function prototypes -----------------------------------------------*/
void SystemClock_Config(void);
/* USER CODE BEGIN PFP */
void Modbus_Analysis(uint8_t *buf, uint16_t len);
/* USER CODE END PFP */

/* Private user code ---------------------------------------------------------*/
/* USER CODE BEGIN 0 */

/* USER CODE END 0 */

/**
  * @brief  The application entry point.
  * @retval int
  */
int main(void)
{

  /* USER CODE BEGIN 1 */

  /* USER CODE END 1 */

  /* MCU Configuration--------------------------------------------------------*/

  /* Reset of all peripherals, Initializes the Flash interface and the Systick. */
  HAL_Init();

  /* USER CODE BEGIN Init */

  /* USER CODE END Init */

  /* Configure the system clock */
  SystemClock_Config();

  /* USER CODE BEGIN SysInit */

  /* USER CODE END SysInit */

  /* Initialize all configured peripherals */
  MX_GPIO_Init();
  MX_ADC1_Init();
  MX_USART1_UART_Init();
  /* USER CODE BEGIN 2 */
	HAL_ADCEx_Calibration_Start(&hadc1);                    //启动ADC转换,自校准
	HAL_UART_Receive_IT(&huart1, &usart_rx_buf[0], 1);       //连续接收Modbus RTU请求
  /* USER CODE END 2 */

  /* Infinite loop */
  /* USER CODE BEGIN WHILE */
  while (1)
  {
    /* USER CODE END WHILE */

    /* USER CODE BEGIN 3 */
		uint16_t adc_val;
		float volt;

		HAL_ADC_Start(&hadc1);
		HAL_ADC_PollForConversion(&hadc1,50);  //轮询等待 ADC 转换完成
		adc_val=HAL_ADC_GetValue(&hadc1);
		volt = (float)adc_val * 3.3f / 4095.0f;//转换成电压值
		temp.f = volt;                         //
		Modbus_register[1] = temp.u16[1]; //高16位 40002
		Modbus_register[0] = temp.u16[0]; //低16位 40001
		
		//按键扫描 KEY0 PA4 / KEY1 PA5 / KEY2 PA6（Proteus 仿真引脚）
		if(HAL_GPIO_ReadPin(GPIOA,GPIO_PIN_4) == GPIO_PIN_RESET)
		{
				HAL_Delay(20);
				if(HAL_GPIO_ReadPin(GPIOA,GPIO_PIN_4) == GPIO_PIN_RESET)
						KEY0_State = 1;
		}
		else KEY0_State = 0;
		
		//KEY1 PA5
		if(HAL_GPIO_ReadPin(GPIOA,GPIO_PIN_5) == GPIO_PIN_RESET)
		{
				HAL_Delay(20);
				if(HAL_GPIO_ReadPin(GPIOA,GPIO_PIN_5) == GPIO_PIN_RESET)
						KEY1_State = 1;
		}
		else KEY1_State = 0;
		
		//KEY2 PA6
		if(HAL_GPIO_ReadPin(GPIOA,GPIO_PIN_6) == GPIO_PIN_RESET)
		{
				HAL_Delay(20);
				if(HAL_GPIO_ReadPin(GPIOA,GPIO_PIN_6) == GPIO_PIN_RESET)
						KEY2_State = 1;
		}
		else KEY2_State = 0;
		
		Modbus_register[2] = KEY0_State;
		Modbus_register[3] = KEY1_State;
		Modbus_register[4] = KEY2_State;
		
  }
  /* USER CODE END 3 */
}

/**
  * @brief System Clock Configuration
  * @retval None
  */
void SystemClock_Config(void)
{
  RCC_OscInitTypeDef RCC_OscInitStruct = {0};
  RCC_ClkInitTypeDef RCC_ClkInitStruct = {0};
  RCC_PeriphCLKInitTypeDef PeriphClkInit = {0};

  /** Initializes the RCC Oscillators according to the specified parameters
  * in the RCC_OscInitTypeDef structure.
  */
  /* Proteus 仿真:CM3 模型的时钟系统对 PLL 支持不可靠,
     直接使用 HSI 8MHz 作为 SYSCLK,保证 USART 波特率准确 */
  RCC_OscInitStruct.OscillatorType = RCC_OSCILLATORTYPE_HSI;
  RCC_OscInitStruct.HSIState = RCC_HSI_ON;
  RCC_OscInitStruct.HSICalibrationValue = RCC_HSICALIBRATION_DEFAULT;
  RCC_OscInitStruct.PLL.PLLState = RCC_PLL_NONE;
  if (HAL_RCC_OscConfig(&RCC_OscInitStruct) != HAL_OK)
  {
    Error_Handler();
  }

  /** Initializes the CPU, AHB and APB buses clocks
  */
  RCC_ClkInitStruct.ClockType = RCC_CLOCKTYPE_HCLK|RCC_CLOCKTYPE_SYSCLK
                              |RCC_CLOCKTYPE_PCLK1|RCC_CLOCKTYPE_PCLK2;
  RCC_ClkInitStruct.SYSCLKSource = RCC_SYSCLKSOURCE_HSI;
  RCC_ClkInitStruct.AHBCLKDivider = RCC_SYSCLK_DIV1;
  RCC_ClkInitStruct.APB1CLKDivider = RCC_HCLK_DIV1;
  RCC_ClkInitStruct.APB2CLKDivider = RCC_HCLK_DIV1;

  if (HAL_RCC_ClockConfig(&RCC_ClkInitStruct, FLASH_LATENCY_0) != HAL_OK)
  {
    Error_Handler();
  }
  PeriphClkInit.PeriphClockSelection = RCC_PERIPHCLK_ADC;
  PeriphClkInit.AdcClockSelection = RCC_ADCPCLK2_DIV2;
  if (HAL_RCCEx_PeriphCLKConfig(&PeriphClkInit) != HAL_OK)
  {
    Error_Handler();
  }
}

/* USER CODE BEGIN 4 */
/********CRC16校验算法********/ 
uint16_t Modbus_CRC16(uint8_t *buf, uint8_t len)
{
    uint16_t crc = 0xFFFF;
    uint8_t i,j;
    for(i = 0; i < len; i++)
    {
        crc ^= buf[i];
        for(j = 0; j < 8; j++)
        {
            if(crc & 0x0001)
            {
                crc >>= 1;
                crc ^= 0xA001;
            }
            else
            {
                crc >>= 1;
            }
        }
    }
    return crc;
}
/********Modbus03功能码,读输入寄存器********/
void Modbus_Fun03(uint8_t *rx_buf)
{
    uint8_t tx_buf[64]; //返回报文数组
    uint8_t i;
    uint16_t start_addr;  
    uint16_t reg_num;     
    uint16_t crc;

    start_addr = (rx_buf[2] << 8) | rx_buf[3];//计算起始地址
    reg_num   = (rx_buf[4] << 8) | rx_buf[5];//计算查询多少位（保持寄存器的个数）

    tx_buf[0] = rx_buf[0];    //站地址
    tx_buf[1] = 3;            //功能码
    tx_buf[2] = reg_num * 2;  //返回数据的长度

    //依次读取寄存器数据，高字节在前
    for(i = 0; i < reg_num; i++)
    {
        tx_buf[3 + i * 2]     = (Modbus_register[start_addr + i] >> 8) & 0xFF;//高八位右移到低八位
        tx_buf[3 + i * 2 + 1] = Modbus_register[start_addr + i] & 0xFF;
    }

    //CRC校验
    crc = Modbus_CRC16(tx_buf, 3 + reg_num * 2);
    tx_buf[reg_num * 2 + 3]     = crc & 0xFF;    //CRC低8位在前
    tx_buf[reg_num * 2 + 4] = (crc >> 8) & 0xFF; //CRC高8位

    //RS232串口发送应答数据帧
    HAL_UART_Transmit(&huart1, tx_buf, 5 + reg_num * 2, 100);//3+crc2位
	}

/*******Modbus06功能码,写入单个保持寄存器******/
void Modbus_Fun06(uint8_t *rx_buf)
{
		uint16_t addr;
		uint16_t data_val;
		
		addr = (rx_buf[2] << 8) | rx_buf[3];    //地址
		data_val = (rx_buf[4] << 8) | rx_buf[5];//写入的数据
		Modbus_register[addr] = data_val;       //写入Modbus寄存器数组

		HAL_UART_Transmit(&huart1, rx_buf, 8, 100);//返回主机下发的8字节指令
		}

void Modbus_Analysis(uint8_t *buf, uint16_t len)
{
		uint16_t crc_recv;
		uint16_t crc_calc;
		
		if(buf[0] != 0x01)//处理从站地址为1的指令
				return;
		if(len < 5)       //Modbus RTU 最短有效报文最少5字节
				return;

		crc_recv = (buf[len-1] << 8) | buf[len-2];		//提取接收到的CRC值
		crc_calc = Modbus_CRC16(buf, len - 2);		    //计算数据区域CRC
		
		if(crc_recv != crc_calc)                      //两者不等，CRC校验错误，不应答
				return;

		//根据功能码执行对应处理
		switch(buf[1])
		{
				case 0x03:
						Modbus_Fun03(buf);
						break;
				case 0x06:
						Modbus_Fun06(buf);
						break;
				default:
						break;
		}
}
	
/* USER CODE END 4 */

/**
  * @brief  This function is executed in case of error occurrence.
  * @retval None
  */
void Error_Handler(void)
{
  /* USER CODE BEGIN Error_Handler_Debug */
  /* User can add his own implementation to report the HAL error return state */
  __disable_irq();
  while (1)
  {
  }
  /* USER CODE END Error_Handler_Debug */
}

#ifdef  USE_FULL_ASSERT
/**
  * @brief  Reports the name of the source file and the source line number
  *         where the assert_param error has occurred.
  * @param  file: pointer to the source file name
  * @param  line: assert_param error line source number
  * @retval None
  */
void assert_failed(uint8_t *file, uint32_t line)
{
  /* USER CODE BEGIN 6 */
  /* User can add his own implementation to report the file name and line number,
     ex: printf("Wrong parameters value: file %s on line %d\r\n", file, line) */
  /* USER CODE END 6 */
}
#endif /* USE_FULL_ASSERT */
