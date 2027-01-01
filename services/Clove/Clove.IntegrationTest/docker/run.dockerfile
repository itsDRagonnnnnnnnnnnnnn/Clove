FROM mcr.microsoft.com/dotnet/sdk:6.0

WORKDIR /src
# Copy everything...
COPY ["./Clove/", "/src/"]
# Restore everything
RUN dotnet restore "/src/Clove.IntegrationTest/Clove.IntegrationTest.csproj"&&\
    cp /src/Clove.IntegrationTest/appsettings.json /src/Clove.Website/ &&\
    cd /src/Clove.IntegrationTest && dotnet build;


CMD cd /src/Clove.IntegrationTest/ && dotnet test;