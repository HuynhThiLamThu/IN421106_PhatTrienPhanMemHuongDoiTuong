# EduHub

[![EduHub CI](https://github.com/HuynhThiLamThu/IN421106_PhatTrienPhanMemHuongDoiTuong/actions/workflows/eduhub-ci.yml/badge.svg?branch=feature%2Fch06-0024419358)](https://github.com/HuynhThiLamThu/IN421106_PhatTrienPhanMemHuongDoiTuong/actions/workflows/eduhub-ci.yml)

EduHub quản lý câu lạc bộ, thành viên, sự kiện, đăng ký và tham dự bằng .NET 10.

## Lộ trình

- [Chương 1 – Domain Modeling](docs/ch01.md)
- [Chương 2 – SOLID và Patterns](docs/ch02.md)
- [Chương 3 – Clean Architecture và API](docs/ch03.md)
- [Chương 4 – EF Core và PostgreSQL](docs/ch04.md)
- Chương 5 chưa triển khai.
- [Chương 6 – Kiểm thử và DevOps](docs/ch06.md)

## Chạy bằng .NET

Từ thư mục này chạy

```powershell
dotnet build EduHub.slnx
dotnet test EduHub.slnx --collect:"XPlat Code Coverage"
dotnet run --project EduHub.Demo
dotnet run --project EduHub.API
```

API mặc định dùng bộ nhớ và tạo dữ liệu mẫu. Mở `/swagger` theo địa chỉ được in ở console.

## Chạy với PostgreSQL

Sao chép `.env.example` thành `.env` và đặt POSTGRES_PASSWORD cho máy cục bộ. Sau đó chạy

```powershell
docker compose up -d --build
docker compose ps
curl http://localhost:8080/healthz
```

Swagger ở http://localhost:8080/swagger. API áp dụng migration khi khởi động. Dừng dịch vụ bằng `docker compose down`.

## Ví dụ luồng đăng ký

Tạo CLB qua POST /api/clubs, tạo thành viên qua POST /api/members và tạo sự kiện qua POST /api/events. Dùng mã thành viên và sự kiện để gọi POST /api/registrations. Gọi POST /api/registrations/{id}/check-in để ghi nhận tham dự. Xem GET /api/reports/attendance hoặc GET /api/reports/attendance.csv.

## Giới hạn hiện tại

Các integration test dùng bộ nhớ. Docker và PostgreSQL cần được chạy trên máy có Docker để xác nhận migration và kích thước image. CI hiện build và test, chưa xuất bản image.
