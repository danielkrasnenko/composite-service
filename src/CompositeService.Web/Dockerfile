#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Actual build step
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

# Require external nuget source to be defined
ARG EXTERNAL_NUGET_SOURCE
ARG EXTERNAL_NUGET_NAME
ARG EXTERNAL_NUGET_USER
ARG EXTERNAL_NUGET_PASSWORD
RUN echo $EXTERNAL_NUGET_SOURCE
RUN echo $EXTERNAL_NUGET_NAME
RUN test -n "$EXTERNAL_NUGET_SOURCE"
RUN test -n "$EXTERNAL_NUGET_NAME"
RUN test -n "$EXTERNAL_NUGET_USER"
RUN test -n "$EXTERNAL_NUGET_PASSWORD"

## Auto-generated part
WORKDIR /src
COPY ["nuget.config", "."]
COPY ["src/CompositeService.Web/CompositeService.Web.csproj", "src/CompositeService.Web/"]
RUN dotnet nuget remove source $EXTERNAL_NUGET_NAME || echo Source is not added yet
RUN dotnet nuget add source $EXTERNAL_NUGET_SOURCE -n $EXTERNAL_NUGET_NAME -u $EXTERNAL_NUGET_USER -p $EXTERNAL_NUGET_PASSWORD --store-password-in-clear-text
RUN dotnet restore "src/CompositeService.Web/CompositeService.Web.csproj"
COPY . .
WORKDIR "/src/src/CompositeService.Web"
RUN dotnet build "CompositeService.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CompositeService.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CompositeService.Web.dll"]