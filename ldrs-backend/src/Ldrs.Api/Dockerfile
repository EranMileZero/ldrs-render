# Use .NET 10 Preview images (ensure you have access or change to 8.0/9.0 if needed)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
# Render uses port 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/Ldrs.Api/Ldrs.Api.csproj", "src/Ldrs.Api/"]
COPY ["src/Ldrs.Infrastructure/Ldrs.Infrastructure.csproj", "src/Ldrs.Infrastructure/"]
COPY ["src/Ldrs.Core/Ldrs.Core.csproj", "src/Ldrs.Core/"]
COPY ["src/Shared.Application/Shared.Application.csproj", "src/Shared.Application/"]
COPY ["src/Shared.Core/Shared.Core.csproj", "src/Shared.Core/"]
RUN dotnet restore "src/Ldrs.Api/Ldrs.Api.csproj"
COPY . .
WORKDIR "/src/src/Ldrs.Api"
RUN dotnet build "Ldrs.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Ldrs.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ldrs.Api.dll"]
