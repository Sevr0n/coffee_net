# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["coffee_net.csproj", "."]
RUN dotnet restore "./coffee_net.csproj"
COPY . .
RUN dotnet publish "./coffee_net.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    -r linux-musl-x64 \
    --self-contained true \
    /p:PublishTrimmed=true \
    /p:PublishSingleFile=true \
    /p:StripSymbols=true \
    /p:UseAppHost=true \
    /p:InvariantGlobalization=true

# Final minimal runtime image
FROM alpine:3.19 AS final
WORKDIR /app
RUN apk add --no-cache libstdc++ libgcc icu-libs
COPY --from=build /app/publish .
RUN chmod +x coffee_net
ENTRYPOINT ["./coffee_net"]
