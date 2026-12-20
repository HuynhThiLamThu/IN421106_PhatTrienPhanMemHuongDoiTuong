# CarDealership

Hệ thống quản lý xe, khách hàng và đơn hàng bằng C# và .NET 10. Dự án kế thừa các mẫu Factory, Strategy, Decorator và Observer của kho ban đầu.

## Bài tập

- [Chương 1 – Domain Modeling](docs/ch01.md)
- [Chương 2 – SOLID, Design Patterns và Git](docs/ch02.md)
- [Chương 3 – Clean Architecture và API](docs/ch03.md)
- [Chương 4 – EF Core, PostgreSQL và báo cáo](docs/ch04.md)
- Chương 5 chưa được triển khai.
- [Chương 6 – Kiểm thử và DevOps](docs/ch06.md)

## Chạy tại máy

Cài .NET 10 SDK, mở terminal tại thư mục chứa `CarDealership.slnx` và chạy

```powershell
dotnet build CarDealership.slnx
dotnet run --project CarDealership.Demo
dotnet run --project CarDealership.API
```

API mặc định dùng bộ nhớ và tạo dữ liệu mẫu. Mở `/swagger` tại địa chỉ được in trong terminal. Các endpoint chính nằm trong tài liệu chương 3.

## PostgreSQL và Docker Compose

Cài Docker và Compose. Sao chép `.env.example` thành `.env`, đặt giá trị POSTGRES_PASSWORD phù hợp cho môi trường cục bộ, sau đó chạy

```powershell
docker compose up -d --build
docker compose ps
curl http://localhost:8080/healthz
```

Swagger ở http://localhost:8080/swagger. API áp dụng migration khi kết nối PostgreSQL. Dữ liệu nằm trong volume `dealership-data`. Dừng dịch vụ bằng `docker compose down`.

## Kiểm thử

```powershell
dotnet test CarDealership.slnx --collect:"XPlat Code Coverage"
```

Unit test dùng xUnit và Moq. Integration test sử dụng WebApplicationFactory với bộ nhớ. Workflow CI chạy build, test và build Docker image. Kết quả CI xem trong tab Actions.
