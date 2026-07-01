# net-df-expose — Bölüm 4

Dockerfile: aspnet:8.0, **EXPOSE 8080 + ENV ASPNETCORE_URLS=http://+:8080** (hizalı). App 8080'de dinler (doğrulandı).
Beklenen ✅: port=EXPOSE/URLS (HIGH confidence) -> en güvenli senaryo, doğru route.
