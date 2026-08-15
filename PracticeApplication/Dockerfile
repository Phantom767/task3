FROM ://microsoft.com AS base
USER $APP_UID
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0
EXPOSE 10000

FROM ://microsoft.com AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["PracticeApplication/PracticeApplication.csproj", "PracticeApplication/"]
RUN dotnet restore "PracticeApplication/PracticeApplication.csproj"
COPY . .
WORKDIR "/src/PracticeApplication"
RUN dotnet build "PracticeApplication.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PracticeApplication.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PracticeApplication.dll"]
