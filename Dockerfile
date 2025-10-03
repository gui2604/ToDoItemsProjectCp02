# ===== base (runtime ASP.NET Core) =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
# opcional: porta única e binding em 0.0.0.0
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# ===== build =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ToDoItemsProjectCp02.csproj", "./"]
RUN dotnet restore "./ToDoItemsProjectCp02.csproj"
COPY . .
RUN dotnet publish "./ToDoItemsProjectCp02.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ===== final =====
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ToDoItemsProjectCp02.dll"]
