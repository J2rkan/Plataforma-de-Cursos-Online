FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["backend/CoursePlatform.sln", "./"]
COPY ["backend/src/CoursePlatform.Domain/CoursePlatform.Domain.csproj", "src/CoursePlatform.Domain/"]
COPY ["backend/src/CoursePlatform.Application/CoursePlatform.Application.csproj", "src/CoursePlatform.Application/"]
COPY ["backend/src/CoursePlatform.Infrastructure/CoursePlatform.Infrastructure.csproj", "src/CoursePlatform.Infrastructure/"]
COPY ["backend/src/CoursePlatform.API/CoursePlatform.API.csproj", "src/CoursePlatform.API/"]
COPY ["backend/tests/CoursePlatform.Tests/CoursePlatform.Tests.csproj", "tests/CoursePlatform.Tests/"]

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source code
COPY backend/ .

# Build and publish
RUN dotnet publish "src/CoursePlatform.API/CoursePlatform.API.csproj" -c Release -o /app/publish

# Final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CoursePlatform.API.dll"]
