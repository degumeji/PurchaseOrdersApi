# Etapa 1: Construcción (Build)
# Usamos la imagen del SDK para compilar el código
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiamos el archivo de proyecto y restauramos las dependencias
# Ajusta "MiProyecto.csproj" al nombre real de tu archivo
COPY *.csproj ./
RUN dotnet restore

# Copiamos el resto del código y compilamos la versión de lanzamiento (Release)
COPY . ./
RUN dotnet publish -c Release -o /out

# Etapa 2: Ejecución (Runtime)
# Usamos una imagen más ligera solo con el runtime para ejecutar la app
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .

# Exponemos los puertos típicos (80 para HTTP, 443 para HTTPS)
EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "PurchaseOrders.dll"]