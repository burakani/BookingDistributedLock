# 🔒 Distributed Lock Implementation with .NET 8 & Redis

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![Redis](https://img.shields.io/badge/Redis-Upstash-DC382D?style=flat&logo=redis)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Supabase-336791?style=flat&logo=postgresql)
![License](https://img.shields.io/badge/License-MIT-green)

This project demonstrates a robust solution to the **Race Condition** problem in distributed systems using the **RedLock algorithm**. It simulates a real-world "Seat Booking" scenario where multiple users attempt to book the same seat simultaneously, ensuring data consistency and preventing overbooking.

## 🎯 The Problem

In a high-concurrency environment (e.g., Ticket Sales, E-Commerce Stock), checking the database state and then performing an action (Check-Then-Act) is not atomic.
1. User A checks Seat 1: "Empty"
2. User B checks Seat 1: "Empty" (Milliseconds later)
3. User A books Seat 1.
4. User B books Seat 1.
   **Result:** Double Booking (Data Inconsistency).

## 💡 The Solution

This API implements a **Distributed Lock** mechanism using Redis.
1. **Acquire Lock:** Before checking the DB, the system asks Redis for a lock key (e.g., `lock:Seat:15`).
2. **Atomic Operation:** Only one process can hold the lock at a time.
3. **Critical Section:** The lock holder checks the DB, inserts the booking, and saves changes.
4. **Release:** The lock is automatically released or expired (TTL) to prevent deadlocks.

## 🏗️ Architecture & Patterns

* **Layered Architecture:** Controllers, Services, Repositories.
* **Repository Pattern:** Abstraction over Entity Framework Core.
* **Dependency Injection:** Managed services with Scoped/Singleton lifecycles.
* **DTOs (Data Transfer Objects):** Using C# `record` types for immutability.
* **RedLock Algorithm:** Using `RedLock.net` for robust Redis locking.

## 🚀 Tech Stack

* **.NET 8 Web API**
* **Entity Framework Core** (ORM)
* **PostgreSQL** (via Supabase)
* **Redis** (via Upstash)
* **RedLock.net** (Distributed Lock Library)
* **Swagger/OpenAPI** (Documentation)

## 🛠️ Getting Started

### Prerequisites

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* A Redis instance (Local or [Upstash](https://upstash.com/))
* A PostgreSQL instance (Local or [Supabase](https://supabase.com/))

### Installation

1.  **Clone the repository:**
    ```bash
    git clone [https://github.com/burakani/BookingDistributedLock.git]
    cd BookingDistributedLock
    ```

2.  **Configure `appsettings.json`:**
    Update the connection strings with your credentials.
    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Host=your-db-host;Database=postgres;Username=postgres;Password=your-password",
        "RedisConnection": "your-redis-url:6379,password=your-password,ssl=True,abortConnect=False"
      }
    }
    ```

3.  **Run Migrations:**
    ```bash
    dotnet ef database update
    ```

4.  **Run the Application:**
    ```bash
    dotnet run
    ```

## 🧪 How to Test Race Conditions

To simulate a race condition and verify the locking mechanism:

1.  Run the application and open **Swagger UI** (`https://localhost:xxxx/swagger`).
2.  Open the Swagger tab in **two different browser windows/tabs**.
3.  In both tabs, prepare a `POST /api/Bookings` request with the **same** `seatId` (e.g., `100`).
4.  Click **Execute** on the first tab, and immediately click **Execute** on the second tab.

**Expected Result:**
* ✅ **Request A:** Returns `200 OK` (Booking Successful).
* ❌ **Request B:** Returns `409 Conflict` ("This seat is currently being processed..." or "Seat already booked").

## 📄 Code Snippet (Service Layer)

```csharp
public async Task<(bool IsSuccess, string Message)> CreateBookingAsync(int seatId, string customerName)
{
    // 1. Acquire Distributed Lock
    using (var lockHandle = await _lockService.LockAsync("Seat", seatId.ToString(), TimeSpan.FromSeconds(10)))
    {
        if (!lockHandle.IsAcquired)
            return (false, "Seat is currently locked by another user.");

        // 2. Critical Section (Double Check)
        var isBooked = await _bookingRepository.IsSeatBookedAsync(seatId);
        if (isBooked)
             return (false, "Seat is already booked.");

        // 3. Perform Action
        await _bookingRepository.AddBookingAsync(new Booking { SeatId = seatId, CustomerName = customerName });
        await _bookingRepository.SaveChangesAsync();

        return (true, "Booking successful.");
    }
}