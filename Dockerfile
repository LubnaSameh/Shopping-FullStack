FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Shoping.DAL/Shoping.DAL.csproj", "Shoping.DAL/"]
COPY ["Shoping.BLL/Shoping.BLL.csproj", "Shoping.BLL/"]
COPY ["Shoping.Presentation/Shoping.Presentation.csproj", "Shoping.Presentation/"]
RUN dotnet restore "Shoping.Presentation/Shoping.Presentation.csproj"

COPY . .
WORKDIR /src/Shoping.Presentation
RUN dotnet publish "Shoping.Presentation.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ConnectionStrings__DefaultConnection="Data Source=shopping.db"
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Shoping.Presentation.dll"]

