FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["OnlineBookStore.csproj", "./"]
RUN dotnet restore "OnlineBookStore.csproj"

COPY . .
RUN dotnet publish "OnlineBookStore.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "OnlineBookStore.dll"]