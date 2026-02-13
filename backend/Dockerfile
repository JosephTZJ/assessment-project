FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for layer caching
COPY PropertyValuation.sln .
COPY src/PropertyValuation.Domain/PropertyValuation.Domain.csproj src/PropertyValuation.Domain/
COPY src/PropertyValuation.Application/PropertyValuation.Application.csproj src/PropertyValuation.Application/
COPY src/PropertyValuation.Infrastructure/PropertyValuation.Infrastructure.csproj src/PropertyValuation.Infrastructure/
COPY src/PropertyValuation.API/PropertyValuation.API.csproj src/PropertyValuation.API/
RUN dotnet restore src/PropertyValuation.API/PropertyValuation.API.csproj

# Copy everything and publish
COPY . .
RUN dotnet publish src/PropertyValuation.API/PropertyValuation.API.csproj -c Release -o /app/publish --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PropertyValuation.API.dll"]
