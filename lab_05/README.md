# ЛР #5

В ходе выполнения лабораторной работы в проект, использованный в ЛР-3, 
был добавлен трассировщик OpenTelemetry. 
Для построения графиков по результатам трассировки использовался 
Prometheus. Для вывода результатов использовался OpenTelemetry Protocol.

Конфигурация трассировщика:

```C#
builder.Services.AddOpenTelemetry().WithTracing(tcb =>
{
    tcb
    .AddOtlpExporter(opt =>
    {
        opt.Endpoint = new Uri("http://localhost:4317");
    })
    .AddSource(serviceName)
    .SetResourceBuilder(
        ResourceBuilder.CreateDefault()
            .AddService(serviceName: serviceName, serviceVersion: serviceVersion))
    .AddAspNetCoreInstrumentation();
})
    .WithMetrics(opt =>
    {
        opt.AddPrometheusExporter();
        opt.AddMeter("Microsoft.AspNetCore.Server.Kestrel");
});
```

Пример работы трассировщика:

![Tracing](./img/tracer.png "Tracing")

Нагрузка на процессор:

![CPU usage](./img/cpu-usage.png "CPU usage")

Использование памяти:

![RAM usage](./img/ram-usage.png "RAM usage")
