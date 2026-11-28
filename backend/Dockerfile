# ==========================================
# Stage 1: Build & Publish (.NET 10 SDK)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution và các file .csproj trước để tận dụng Docker layer cache cho dotnet restore
COPY ["OOAD.slnx", "./"]
COPY ["src/OOAD.API/OOAD.API.csproj", "src/OOAD.API/"]
COPY ["src/OOAD.Application/OOAD.Application.csproj", "src/OOAD.Application/"]
COPY ["src/OOAD.Domain/OOAD.Domain.csproj", "src/OOAD.Domain/"]
COPY ["src/OOAD.Infrastructure/OOAD.Infrastructure.csproj", "src/OOAD.Infrastructure/"]

RUN dotnet restore "src/OOAD.API/OOAD.API.csproj"

# Copy toàn bộ source code còn lại và publish bản Release
COPY . .
RUN dotnet publish "src/OOAD.API/OOAD.API.csproj" -c Release -o /app/publish --no-restore

# ==========================================
# Stage 2: Runtime (nhẹ hơn nhiều so với SDK)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

# Render tự cấp biến môi trường PORT; nếu chạy local không có PORT thì mặc định dùng 8080
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet OOAD.API.dll"]
