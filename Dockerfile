FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY src/SaludMed.Domain/SaludMed.Domain.csproj src/SaludMed.Domain/
COPY src/SaludMed.Infrastructure/SaludMed.Infrastructure.csproj src/SaludMed.Infrastructure/
COPY src/SaludMed.Web/SaludMed.Web.csproj src/SaludMed.Web/
RUN dotnet restore src/SaludMed.Web/SaludMed.Web.csproj

COPY src/ src/
RUN dotnet publish src/SaludMed.Web/SaludMed.Web.csproj -c Release -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && apt-get install -y libkrb5-3 --no-install-recommends && rm -rf /var/lib/apt/lists/*
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "SaludMed.Web.dll"]
