# Login Middleware - ASP.NET Core

This project demonstrates a custom conventional middleware in ASP.NET Core that handles login requests using JSON.

## 🚀 Features

- Custom Middleware (without IMiddleware interface)
- Handles POST request to `/login`
- Accepts JSON body with username and password
- Returns JSON response
- Proper HTTP status codes (200 / 401)

## 📁 Project Structure

LoginMiddlewareApp/
│
├── Program.cs
├── Middleware/
├── Models/
├── Extensions/

## 📥 Request Format

POST `/login`

```json
{
  "username": "admin",
  "password": "1234"
}
