# Telegram FAQ Bot — TotoGaming Sport Regulations
**Armenian & Armenian (Latin transliteration)**

Repository:  
https://gitlab.com/tamazyangor7/telegramfaqbot

Bot for testing:  
https://t.me/armenian_faq_bot

---

## Overview

This project is a Telegram FAQ bot that answers **basic user inquiries** based on  
**TotoGaming Sport Regulations**:

https://sport.totogaming.am/sections/rules/regulation/sport

The bot supports:
- ✅ Armenian (Հայերեն)
- ✅ Armenian written in Latin alphabet (common everyday variants)

The solution is **rule-based (no AI/LLM)** and focuses on clean architecture, SOLID principles, and extensibility.

---

## How to run locally

### Prerequisites
- .NET 6 or newer
- Telegram bot token created via **@BotFather**

### Steps

1) Clone the repository
```bash

git clone https://gitlab.com/tamazyangor7/telegramfaqbot
cd TelegramFAQBot

## Create a Telegram Bot (BotFather)

- Open Telegram  
- Search for **@BotFather**  
- Run `/start`  
- Run `/newbot`  
- Choose a bot name and username (must end with `bot`)  
- Copy the generated **BOT TOKEN**

---

## Export Bot Token

### macOS / Linux
```bash
export TELEGRAM_BOT_TOKEN=YOUR_BOT_TOKEN
