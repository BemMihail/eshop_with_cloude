# 🚀 Руководство по установке и запуску проекта Eshop

## 📋 Требования к системе

Проект работает на **macOS**, **Windows** и **Linux**.

## 1️⃣ Установка .NET SDK

### Для macOS:

**Вариант 1: Через Homebrew (рекомендуется)**
```bash
# Установить Homebrew (если еще не установлен)
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# Установить .NET 9.0 SDK
brew install --cask dotnet-sdk
```

**Вариант 2: Прямая загрузка**
1. Перейдите на https://dotnet.microsoft.com/download/dotnet/9.0
2. Скачайте установщик для macOS
3. Запустите установщик и следуйте инструкциям

### Для Windows:
1. Перейдите на https://dotnet.microsoft.com/download/dotnet/9.0
2. Скачайте установщик для Windows (x64)
3. Запустите установщик

### Для Linux (Ubuntu/Debian):
```bash
# Добавить репозиторий Microsoft
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Установить .NET SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-9.0
```

### Проверка установки:
```bash
dotnet --version
# Должно вывести: 9.0.x
```

## 2️⃣ Установка PostgreSQL

### Для macOS:

**Вариант 1: Через Homebrew (рекомендуется)**
```bash
# Установить PostgreSQL
brew install postgresql@16

# Запустить PostgreSQL как сервис
brew services start postgresql@16

# Создать пользователя postgres (если нужно)
createuser -s postgres
```

**Вариант 2: Postgres.app**
1. Скачайте с https://postgresapp.com/
2. Перетащите в папку Applications
3. Запустите приложение

### Для Windows:
1. Скачайте установщик с https://www.postgresql.org/download/windows/
2. Запустите установщик
3. При установке запомните пароль для пользователя `postgres`
4. Порт по умолчанию: `5432`

### Для Linux (Ubuntu/Debian):
```bash
# Установить PostgreSQL
sudo apt-get update
sudo apt-get install postgresql postgresql-contrib

# Запустить сервис
sudo systemctl start postgresql
sudo systemctl enable postgresql

# Установить пароль для пользователя postgres
sudo -u postgres psql -c "ALTER USER postgres PASSWORD 'postgres';"
```

### Проверка установки:
```bash
psql --version
# Должно вывести: psql (PostgreSQL) 16.x
```

## 3️⃣ Создание базы данных

### Подключитесь к PostgreSQL:

**macOS/Linux:**
```bash
psql -U postgres
```

**Windows (через PowerShell или CMD):**
```bash
psql -U postgres
# Введите пароль, который установили при установке
```

### Создайте базу данных:
```sql
CREATE DATABASE eshop;
\q
```

Или одной командой:
```bash
# macOS/Linux
createdb -U postgres eshop

# Windows
createdb -U postgres eshop
```

## 4️⃣ Настройка проекта

### 1. Откройте терминал в папке проекта:
```bash
cd /Users/mihail/Desktop/SkyAlliance/Тестирование\ нейронок/Eshop_with_claude/Eshop
```

### 2. Проверьте строку подключения в `appsettings.json`:
Откройте файл `Eshop.Api/appsettings.json` и убедитесь, что строка подключения корректна:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=eshop;Username=postgres;Password=postgres"
  }
}
```

**Если вы установили другой пароль для PostgreSQL**, измените `Password=postgres` на ваш пароль.

### 3. Восстановите зависимости:
```bash
dotnet restore
```

### 4. Примените миграции базы данных:
```bash
dotnet ef database update --project Eshop.Repository --startup-project Eshop.Api
```

Если команда `dotnet ef` не найдена, установите инструменты Entity Framework:
```bash
dotnet tool install --global dotnet-ef
```

После установки повторите команду миграции.

## 5️⃣ Запуск проекта

### Запустите API:
```bash
cd Eshop.Api
dotnet run
```

Или из корневой папки проекта:
```bash
dotnet run --project Eshop.Api
```

### Проект запустится на:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: https://localhost:5001/swagger

## 6️⃣ Проверка работы

### Откройте браузер и перейдите:
```
https://localhost:5001/swagger
```

Вы увидите интерактивную документацию API (Swagger UI), где можно тестировать все endpoints.

### Первые шаги:

1. **Зарегистрируйте пользователя:**
   - Endpoint: `POST /api/Auth/register`
   - Body:
   ```json
   {
     "username": "admin",
     "email": "admin@example.com",
     "password": "Admin123!",
     "role": "Admin"
   }
   ```

2. **Войдите в систему:**
   - Endpoint: `POST /api/Auth/login`
   - Body:
   ```json
   {
     "email": "admin@example.com",
     "password": "Admin123!"
   }
   ```
   - Скопируйте полученный `token`

3. **Авторизуйтесь в Swagger:**
   - Нажмите кнопку "Authorize" в правом верхнем углу
   - Введите: `Bearer ВАШ_ТОКЕН`
   - Нажмите "Authorize"

4. **Создайте товар:**
   - Endpoint: `POST /api/Admin/products`
   - Body:
   ```json
   {
     "name": "Тестовый товар",
     "description": "Описание товара",
     "price": 1000,
     "quantity": 10,
     "category": 0
   }
   ```

5. **Получите список товаров с фильтрами:**
   - Endpoint: `GET /api/Products?search=тест&category=0&inStock=true&minPrice=500&maxPrice=2000`

## 🛠️ Полезные команды

### Остановить проект:
Нажмите `Ctrl+C` в терминале

### Пересоздать базу данных:
```bash
# Удалить базу данных
dropdb -U postgres eshop

# Создать заново
createdb -U postgres eshop

# Применить миграции
dotnet ef database update --project Eshop.Repository --startup-project Eshop.Api
```

### Создать новую миграцию:
```bash
dotnet ef migrations add ИмяМиграции --project Eshop.Repository --startup-project Eshop.Api
```

### Откатить последнюю миграцию:
```bash
dotnet ef database update ПредыдущаяМиграция --project Eshop.Repository --startup-project Eshop.Api
```

### Просмотреть логи:
Логи сохраняются в папке `Eshop.Api/Logs/` (создается автоматически при запуске)

## 🐛 Решение проблем

### Ошибка: "dotnet: command not found"
- Перезапустите терминал после установки .NET SDK
- Проверьте PATH: `echo $PATH` (должен содержать путь к dotnet)
- Переустановите .NET SDK

### Ошибка подключения к PostgreSQL
- Убедитесь, что PostgreSQL запущен: `brew services list` (macOS) или `sudo systemctl status postgresql` (Linux)
- Проверьте пароль в `appsettings.json`
- Проверьте, что база данных создана: `psql -U postgres -l`

### Ошибка при миграции
- Убедитесь, что база данных создана
- Проверьте строку подключения
- Удалите папку `Migrations` и создайте миграции заново:
  ```bash
  dotnet ef migrations add InitialCreate --project Eshop.Repository --startup-project Eshop.Api
  dotnet ef database update --project Eshop.Repository --startup-project Eshop.Api
  ```

### Порт уже занят
Измените порт в `Eshop.Api/Properties/launchSettings.json`:
```json
"applicationUrl": "https://localhost:5002;http://localhost:5003"
```

## 📚 Дополнительные ресурсы

- [Документация .NET](https://docs.microsoft.com/dotnet/)
- [Документация PostgreSQL](https://www.postgresql.org/docs/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [ASP.NET Core](https://docs.microsoft.com/aspnet/core/)

## 🎉 Готово!

Теперь ваш проект Eshop полностью настроен и готов к работе!
