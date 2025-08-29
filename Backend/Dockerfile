# Imagen de compilación (SDK)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Backend.sln .
COPY Web/Web.csproj Web/
COPY Data/Data.csproj Data/
COPY Business/Business.csproj Business/
COPY Entity/Entity.csproj Entity/
COPY Utilities/Utilities.csproj Utilities/

RUN dotnet restore Backend.sln

COPY . .
WORKDIR /src/Web
RUN dotnet publish -c Release -o /app

# Imagen de runtime (ASP.NET)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

# El backend escucha en el puerto 7069
ENV ASPNETCORE_URLS=http://+:7069
EXPOSE 7069

ENTRYPOINT ["dotnet", "Web.dll"]
