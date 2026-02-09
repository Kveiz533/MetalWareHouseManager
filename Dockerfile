FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY MetalWareHouseManager.slnx .
COPY Directory.Build.props .
COPY Directory.Packages.props .


COPY src/ src/
COPY tests/ tests/


RUN dotnet restore MetalWareHouseManager.slnx

COPY . .


WORKDIR /app/src/MetalWareHouseManager
RUN dotnet publish MetalWareHouseManager.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .

EXPOSE 8080

ENTRYPOINT ["dotnet", "MetalWareHouseManager.dll"]