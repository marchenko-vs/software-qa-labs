FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["./src/BlitzFlug.csproj", "."]
RUN dotnet restore "./BlitzFlug.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "BlitzFlug.csproj" -c Debug -o /app/build

FROM build AS publish
RUN dotnet publish "BlitzFlug.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BlitzFlug.dll"]
