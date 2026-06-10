# Используем SDK для сборки приложения
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Копируем файлы проекта и восстанавливаем зависимости
COPY *.csproj ./
RUN dotnet restore

# Копируем исходный код и собираем приложение в папку out
COPY . ./
RUN dotnet publish -c Release -o out

# Используем среду выполнения для конечного образа
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app

# Копируем собранное приложение из предыдущего этапа
COPY --from=build /app/out ./

# Запускаем приложение
ENTRYPOINT ["dotnet", "EquilateralTriangleCalculator.dll"]