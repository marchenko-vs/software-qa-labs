Copy-Item -Path ".\cfg\Allureconfig.json" -Destination ".\UnitTests\bin\Debug\net7.0\Allureconfig.json"
Copy-Item -Path ".\cfg\Categories.json" -Destination ".\UnitTests\bin\Debug\net7.0\Categories.json"

dotnet test "UnitTests\bin\debug\net7.0\UnitTests.dll"

allure generate ".\UnitTests\allure-results" -o ".\UnitTests\allure-report"
allure open ".\UnitTests\allure-report"
