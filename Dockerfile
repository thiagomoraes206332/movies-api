# ---------- 1) Compilar ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restaura os pacotes primeiro (aproveita o cache do Docker)
COPY Movies.API/Movies.API.csproj Movies.API/
RUN dotnet restore Movies.API/Movies.API.csproj

# Copia o codigo e publica
COPY Movies.API/ Movies.API/
RUN dotnet publish Movies.API/Movies.API.csproj -c Release -o /app/publish --no-restore

# ---------- 2) Rodar ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

# A hospedagem informa a porta na variavel PORT (se nao vier, usa 10000)
CMD ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000} exec dotnet Movies.API.dll"]