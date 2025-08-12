# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY ["coffee_net.csproj", "."]
COPY trimmer.xml .
RUN dotnet restore

COPY . .
RUN dotnet publish "coffee_net.csproj" \
    -c Release \
    -o /app/publish \
    -r linux-musl-x64 \
    --self-contained true \
    /p:PublishSingleFile=true \
    /p:PublishTrimmed=true \
    /p:TrimmerRootDescriptorFiles=trimmer.xml \
    /p:TrimMode=link \
    /p:InvariantGlobalization=true \
    /p:StripSymbols=true

# Final minimal runtime
FROM alpine:3.19 AS final
WORKDIR /app
RUN apk add --no-cache libstdc++ libgcc icu-libs
COPY --from=build /app/publish .
RUN chmod +x coffee_net
ENTRYPOINT ["./coffee_net"]
