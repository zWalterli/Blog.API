FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Estapar.Contratante.sln ./
COPY Estapar.Contratante.API/ ./Estapar.Contratante.API/
COPY Estapar.Contratante.Application/ ./Estapar.Contratante.Application/
COPY Estapar.Contratante.Data/ ./Estapar.Contratante.Data/
COPY Estapar.Contratante.Domain/ ./Estapar.Contratante.Domain/
COPY Estapar.Contratante.Test/ ./Estapar.Contratante.Test/
RUN dotnet restore

WORKDIR /src/Estapar.Contratante.API
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80

ENTRYPOINT ["dotnet", "Estapar.Contratante.API.dll"]