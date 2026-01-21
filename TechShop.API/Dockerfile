# 1. Aşama: Build (İnşaat) Aşaması
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Proje dosyasını kopyala ve paketleri yükle (Restore)
COPY *.csproj ./
RUN dotnet restore

# Geri kalan her şeyi kopyala ve derle (Publish)
COPY . ./
RUN dotnet publish -c Release -o out

# 2. Aşama: Runtime (Çalıştırma) Aşaması
# Burası sadece çalışması için gerekli hafif sürümü içerir
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# İlk aşamada derlenen dosyaları buraya al
COPY --from=build /app/out .

# Log4Net config dosyasını manuel kopyalamaya gerek yok, 
# çünkü csproj içinde "Copy Always" demiştik, publish ile geldi.

# Uygulama portunu aç
EXPOSE 8080

# Uygulamayı başlat
ENTRYPOINT ["dotnet", "TechShop.API.dll"]