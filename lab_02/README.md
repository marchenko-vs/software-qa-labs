# ЛР #2

Модульные тесты в директории tests/UnitTests, интеграционные - в директории tests/IntegrationTests, 
end-to-end тесты - в директории tests/E2ETests

Для создания БД и таблиц заготовлены SQL и PowerShell скрипты

Для создания Docker-образа и запуска контейнера есть файлы Dockerfile и docker-compose.yml

В корневой дикректории репозитория есть файл .gitlab-ci.yml (для Gitlab CI/CD)

Все тесты пройдены успешно, отчет генерируется (скриншот ниже)

Тесты ВСЕГДА выполняются в случайном порядке

![CI/CD](./img/ci-cd.png "CI/CD")

![Allure report](./img/allure.png "Allure report")
