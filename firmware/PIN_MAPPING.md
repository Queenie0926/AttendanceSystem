# Attendance Device: Schematic Pin Mapping

ESP32 wiring for the attendance device. This is derived from the firmware source, not from a CAD schematic or a measurement of the built hardware. GPIO numbers are chip GPIOs; dev board silkscreen labels are usually `D<n>`, with GPIO16 = `RX2`, GPIO17 = `TX2`, GPIO36 = `VP`.

| Sketch | Purpose |
|---|---|
| `attendance_device/` | Full build, with DFPlayer voice prompts |
| `attendance_device_noaudio/` | Same wiring without the DFPlayer (GPIO4 and GPIO36 free) |
| `rfid_uid_reader/` | Card UID test; uses the RC522 and OLED wiring only |

## Block diagram

```mermaid
flowchart LR
    ESP32((ESP32))
    RC522[RC522 RFID] <-->|SPI: 5, 17, 18, 19, 23| ESP32
    OLED[SSD1306 OLED] <-->|I2C: 21, 22| ESP32
    RTC[DS3231 RTC] <-->|I2C: 21, 22| ESP32
    KEYPAD[4x4 keypad] <-->|13, 12, 14, 27, 15, 33, 25, 32| ESP32
    BTN[Time-In / Time-Out] -->|34, 35| ESP32
    ESP32 -->|2, 16, 26| FB[LEDs and buzzer]
    ESP32 <-->|UART2: 4, 36| DF[DFPlayer Mini]
    DF --> SPK[Speaker]
```

## Pin summary

| GPIO | Direction | Signal | Connects to | Note |
|---:|---|---|---|---|
| 2 | Out | `GREEN_LED_PIN` | Green LED | Strapping pin |
| 4 | Out | `DFPLAYER_TX_PIN` | DFPlayer RX, through 1 kΩ | Audio build only |
| 5 | Out | `RC522_SS_PIN` | RC522 SDA (SS) | Strapping pin |
| 12 | I/O | Keypad row 2 | Keys 4 5 6 B | Strapping pin, see cautions |
| 13 | I/O | Keypad row 1 | Keys 1 2 3 A | |
| 14 | I/O | Keypad row 3 | Keys 7 8 9 C | |
| 15 | I/O | Keypad column 1 | Keys 1 4 7 * | Strapping pin |
| 16 | Out | `RED_LED_PIN` | Red LED | |
| 17 | Out | `RC522_RST_PIN` | RC522 RST | |
| 18 | Out | SPI SCK | RC522 SCK | |
| 19 | In | SPI MISO | RC522 MISO | |
| 21 | I/O | I2C SDA | OLED SDA, DS3231 SDA | Shared bus |
| 22 | Out | I2C SCL | OLED SCL, DS3231 SCL | Shared bus |
| 23 | Out | SPI MOSI | RC522 MOSI | |
| 25 | I/O | Keypad column 3 | Keys 3 6 9 # | |
| 26 | Out | `BUZZER_PIN` | Buzzer | Driven high to sound |
| 27 | I/O | Keypad row 4 | Keys * 0 # D | |
| 32 | I/O | Keypad column 4 | Keys A B C D | |
| 33 | I/O | Keypad column 2 | Keys 2 5 8 0 | |
| 34 | In | `BTN_TIME_IN` | Time-In button | Input only, external pull-down |
| 35 | In | `BTN_TIME_OUT` | Time-Out button | Input only, external pull-down |
| 36 (VP) | In | `DFPLAYER_RX_PIN` | DFPlayer TX | Input only; audio build only |

## Module connections

### RC522 RFID reader (SPI)

| RC522 pin | ESP32 |
|---|---|
| 3.3V | 3V3 (**not 5V**) |
| GND | GND |
| RST | GPIO17 |
| IRQ | Not connected |
| MISO | GPIO19 |
| MOSI | GPIO23 |
| SCK | GPIO18 |
| SDA (SS) | GPIO5 |

### SSD1306 OLED (128x64) and DS3231 RTC (I2C)

| Module pin | ESP32 |
|---|---|
| VCC | 3V3 |
| GND | GND |
| SDA | GPIO21 |
| SCL | GPIO22 |

I2C addresses: OLED `0x3C` (firmware also tries `0x3D`); DS3231 `0x68` (library default). The OLED has no reset line (`OLED_RESET = -1`).

### 4x4 matrix keypad

| Keypad line | GPIO | C1 (15) | C2 (33) | C3 (25) | C4 (32) |
|---|---:|:-:|:-:|:-:|:-:|
| R1 | 13 | 1 | 2 | 3 | A |
| R2 | 12 | 4 | 5 | 6 | B |
| R3 | 14 | 7 | 8 | 9 | C |
| R4 | 27 | * | 0 | # | D |

Connector pin order varies between keypads. Check which pins are rows and columns before wiring.

### Time-In and Time-Out buttons (active high)

```text
3V3 ----[ button ]----+---- GPIO34 (Time-In)  or  GPIO35 (Time-Out)
                      |
                   [ 10 kΩ ]
                      |
GND ------------------+
```

Each button needs its own resistor. GPIO34 and GPIO35 have no internal pull resistors, so without it the input floats and can register false presses.

### LEDs and buzzer

| Part | Wiring |
|---|---|
| Green LED (success) | GPIO2 → resistor → LED anode; cathode → GND |
| Red LED (error) | GPIO16 → resistor → LED anode; cathode → GND |
| Buzzer | GPIO26 → buzzer +; buzzer − → GND |

The firmware does not specify LED resistor values; 220–330 Ω is typical. It switches the buzzer with a plain high/low signal, which suits an active buzzer. If the buzzer draws more than a GPIO can safely supply, drive it through a transistor.

### DFPlayer Mini (UART2, 9600 8N1, audio build only)

| DFPlayer pin | Connects to |
|---|---|
| VCC | 5V |
| GND | GND (common with ESP32) |
| RX | GPIO4, through a 1 kΩ series resistor |
| TX | GPIO36 (VP) |
| SPK_1, SPK_2 | Speaker |
| DAC_R, DAC_L | Alternative: external amplifier |

SD card files: `/mp3/0001.mp3` to `/mp3/0007.mp3`.

| File | Prompt |
|---|---|
| 0001 | Card detected, please enter OTP |
| 0002 | OTP sent to your email |
| 0003 | Time-in recorded successfully |
| 0004 | Time-out recorded successfully |
| 0005 | Incorrect OTP, please try again |
| 0006 | OTP expired, please tap again |
| 0007 | Card not recognized |

## Power rails

| Rail | Loads |
|---|---|
| 3V3 | RC522, OLED, DS3231, button high side |
| 5V | DFPlayer Mini |
| GND | Common to all modules |

The firmware lowers Wi-Fi transmit power to reduce the startup current spike. This only mitigates brownouts, so use a supply that can handle Wi-Fi and audio together.

## Design cautions

- **GPIO12 (keypad row 2)** sets the flash voltage at reset and must not be high then. GPIO15 is pulled high at reset, so holding key `4` during power-up or reset may stop the board from booting.
- **GPIO2 (green LED)** must be low or floating to enter serial download mode. If uploads fail, disconnect the LED and retry.
- **GPIO16 and GPIO17** are not available on ESP32-WROVER modules (used by PSRAM). Use a WROOM-based board with this mapping.
- **GPIO36** logs a harmless `gpio_pullup_en ... GPIO number error` at boot in the audio build.
