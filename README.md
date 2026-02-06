# TrailBlaze-Companies.Api
![Company](https://media3.giphy.com/media/v1.Y2lkPTc5MGI3NjExcnloajBoNjJ5ajFidzB2b2R0MzJwcnlld2hsZzhzeXYwdG5kZzZxaSZlcD12MV9pbnRlcm5hbF9naWZfYnlfaWQmY3Q9Zw/l41YfsMeWbVPC5XPy/giphy.gif)

Sørg for at køre docker Compose up --build før tests køres.
før Docker compose køres er det nødvendigt at køre Docker desktop. 
Hvis du vil køre tests lokalt kør denne kommando i terminalen: $env:ASPNETCORE_ENVIRONMENT = 'Production'
>> dotnet test company.Tests\company.Tests.csproj