# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Kojamouz.Web/Kojamouz.Web.csproj", "Kojamouz.Web/"]
COPY ["Kojamouz.Infra/Kojamouz.Infra.csproj", "Kojamouz.Infra/"]
COPY ["Kojamouz.Domain/Kojamouz.Domain.csproj", "Kojamouz.Domain/"]
COPY ["Kojamouz.UseCase/Kojamouz.UseCase.csproj", "Kojamouz.UseCase/"]
RUN dotnet restore "./Kojamouz.Web/Kojamouz.Web.csproj"
COPY . .
WORKDIR "/src/Kojamouz.Web"
RUN dotnet build "./Kojamouz.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Kojamouz.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Kojamouz.Web.dll"]