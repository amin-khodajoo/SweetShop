FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["SweetShop.sln", "./"]
COPY ["SweetShop.Domain/SweetShop.Domain.csproj", "SweetShop.Domain/"]
COPY ["SweetShop.Application/SweetShop.Application.csproj", "SweetShop.Application/"]
COPY ["SweetShop.Infrastructure/SweetShop.Infrastructure.csproj", "SweetShop.Infrastructure/"]
COPY ["SweetShop.API/SweetShop.API.csproj", "SweetShop.API/"]

RUN dotnet restore "SweetShop.sln"

COPY . .
WORKDIR "/src/SweetShop.API"
RUN dotnet publish "SweetShop.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SweetShop.API.dll"]
