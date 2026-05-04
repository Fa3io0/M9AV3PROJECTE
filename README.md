# M9AV3PROJECTE - Monitor de Consum Energetic Municipal

## 1) Justificacio i motivacio del projecte

Aquest projecte dona resposta a una necessitat real: visualitzar i entendre el consum energetic de diferents ciutats de Catalunya de manera clara i accessible.

Objectius principals:

- Aplicar arquitectura MVC en un cas practic complet.
- Treballar programacio orientada a objectes en C#.
- Integrar consultes a base de dades relacional (SQLite).
- Consumir un servei web extern i deserialitzar la resposta JSON amb Newtonsoft.Json.
- Dissenyar una interficie amb usabilitat, accessibilitat i bona experiencia d'usuari.

Tematica escollida:

- Energia i sostenibilitat urbana.
- Dades de consum local + context meteorologic en temps real.

---

## 2) Tecnologies i requisits tecnics complerts

- Llenguatges: C# (backend), JavaScript (frontend).
- Marcat i estil: Razor, HTML, CSS.
- Framework: ASP.NET Core .NET 9 (template MVC oficial).
- Arquitectura: Model - Vista - Controlador.
- Paradigma: Programacio orientada a objectes.
- Persistencia: SQLite amb Entity Framework Core.
- Serialitzacio/deserialitzacio: Newtonsoft.Json (Json.NET).
- Multiples rutes, models i vistes:
  - Home/Index
  - Home/Privacy (documentacio resum)
  - Energy/Index
  - Energy/Cities
  - Energy/Detail/{city}
  - Energy/ApiInspector?city=...

---

## 3) Esquema d'arquitectura

```text
Client (Browser)
   |
   v
Views Razor (Home, Energy)
   |
   v
Controllers (HomeController, EnergyController)
   |                  \
   |                   \--> IWeatherService -> OpenMeteoWeatherService -> API Open-Meteo
   v
IEnergyRepository -> EnergyRepository -> ApplicationDbContext (EF Core) -> SQLite
   |
   v
Models de domini i ViewModels
```

Flux principal:

1. L'usuari obre una ruta (per exemple /energia).
2. El controlador demana dades al repositori (BBDD) i al servei d'API (meteo).
3. Les dades es transformen en ViewModel.
4. La vista Razor renderitza taules, targetes i components accessibles.

---

## 4) Explicacio detallada del codi segons MVC

### 4.1 Models

Fitxers destacats:

- Models/EnergyConsumption.cs
- Models/CityConsumptionSummary.cs
- Models/WeatherSnapshot.cs
- Models/EnergyDashboardViewModel.cs
- Models/EnergyCityDetailViewModel.cs

Responsabilitats:

- Representar entitats de domini (consum energetic).
- Definir regles OOP (metodes CalculateKwhPerPerson i EstimateYearlyConsumption).
- Preparar models de presentacio per a vistes complexes.

### 4.2 Capa de dades

Fitxers destacats:

- Data/ApplicationDbContext.cs
- Data/DbInitializer.cs

Responsabilitats:

- Configurar taules i indexos amb EF Core.
- Crear i inicialitzar la BBDD local amb dades de prova.
- Facilitar consultes agregades i de detall.

### 4.3 Serveis

Fitxers destacats:

- Services/IEnergyRepository.cs
- Services/EnergyRepository.cs
- Services/IWeatherService.cs
- Services/OpenMeteoWeatherService.cs

Responsabilitats:

- Aillar la logica de consulta a BBDD (repositori).
- Consumir API externa amb HttpClient.
- Parsejar JSON amb Newtonsoft.Json i JObject.
- Retornar objectes tipats a controlador.

Exemple de deserialitzacio:

- La resposta de Open-Meteo es llegeix com string JSON.
- Es parseja amb JObject.Parse(json).
- Es mapegen camps de current (temperature_2m, humidity, wind) a WeatherSnapshot.

### 4.4 Controladors

Fitxers destacats:

- Controllers/HomeController.cs
- Controllers/EnergyController.cs

Responsabilitats:

- Coordinar peticions HTTP.
- Invocar repositori i servei API.
- Construir ViewModels i passar-los a les vistes.

Rutes clau implementades:

- GET /energia -> panell principal.
- GET /energia/ciutats -> llistat agregat.
- GET /energia/detall/{city} -> detall per ciutat.
- GET /energia/api?city=Barcelona -> inspector de JSON.

### 4.5 Vistes i frontend

Fitxers destacats:

- Views/Energy/Index.cshtml
- Views/Energy/Cities.cshtml
- Views/Energy/Detail.cshtml
- Views/Energy/ApiInspector.cshtml
- Views/Shared/_Layout.cshtml
- wwwroot/css/site.css
- wwwroot/js/site.js

Aspectes UX i accessibilitat:

- Estructura semantica amb section, article, aside, table, caption i labels.
- Focus visible per teclat en controls interactius.
- aria-live al filtre de ciutats.
- Contrast elevat i disseny responsive (mobile + desktop).
- Navegacio clara i CTA visibles.

Validacio recomanada amb WAVE:

1. Obrir la web en local.
2. Executar extensio WAVE a:
   - /energia
   - /energia/ciutats
   - /energia/api
3. Corregir alerts menors segons resultat (si apareixen).

---

## 5) Posada en produccio

Opcions recomanades:

- myASP.Net (suggerida a l'enunciat).
- Azure App Service.
- SmarterASP.NET o hosting IIS compatible.

Passos generals:

1. Publicar en mode Release:
   - dotnet publish -c Release
2. Pujar contingut de publish/ al servidor.
3. Verificar que existeix carpeta App_Data amb permisos d'escriptura per SQLite.
4. Configurar variables d'entorn si cal (ConnectionStrings i WeatherApi).
5. Provar rutes principals i funcionalitat completa.

---

## 6) Propostes de millora i noves funcionalitats

- Afegir CRUD complet de lectures de consum des d'interficie.
- Autenticacio i rols (administrador/consulta).
- Gràfiques amb Chart.js per visualitzar series temporals.
- Cache de respostes API per reduir latencia.
- Tests unitaris (serveis i repositori) i tests d'integracio MVC.
- Internacionalitzacio (catala/castella/angles).

---

## 7) Execucio local

Requisits:

- .NET SDK 9.0

Comandes:

```bash
dotnet restore
dotnet run
```

URL local habitual:

- https://localhost:xxxx/energia

En arrencar:

- Es crea automaticament la BBDD SQLite.
- Es fa seeding inicial de dades de consum.

---

## 8) Autoria

Projecte desenvolupat per a la prova final AV3 del modul MP09.
