# openUTILS

**openUTILS** - Unified API Gateway for Open-Source Utilities

A centralized REST API that provides easy access to multiple open-source APIs through a single, consistent interface.

## 🎯 Purpose

This project aggregates various open-source APIs into one unified gateway, making it easier to access weather data, geocoding, and routing services without managing multiple API integrations. 

**This is a non-commercial project with no revenue generation intent.** It exists solely to provide convenient access to freely available open-source services.

## 🚀 Features

### Weather API (Open-Meteo)
- Get comprehensive weather data for any location
- Wind speed and direction information
- Weather code descriptions and interpretations

### Location API (OpenStreetMap Nominatim)
- Forward geocoding: Search locations by name
- Reverse geocoding: Convert coordinates to addresses
- Detailed address information

### Routing API (OSRM)
- Calculate optimal driving routes between multiple points
- Distance/duration matrices for multiple locations
- GPS trace matching to road networks

## 📋 API Endpoints

### Weather
- `GET /weather` - Get complete weather observation data
- `GET /weather/wind` - Get wind data only
- `GET /weather/weatherCode` - Get weather code descriptions

### Location
- `GET /location/search` - Search for locations by name
- `GET /location/reverse` - Reverse geocode coordinates to addresses

### Routing
- `GET /route` - Calculate route between coordinates
- `GET /route/table` - Get distance/duration matrix
- `GET /route/match` - Match GPS trace to road network

## 🛠️ Technology Stack

- **.NET 9.0** - Modern C# web API
- **ASP.NET Core Minimal APIs** - Lightweight and performant
- **Swagger/OpenAPI** - Interactive API documentation
- **HttpClientFactory** - Efficient HTTP client management

## 🏃 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Running the Application

```bash
# Clone the repository
git clone https://github.com/yourusername/openUTILS.git
cd openUTILS

# Run the application
dotnet run

# Access Swagger UI
# Navigate to https://localhost:5261/swagger
```

### Building for Production

```bash
dotnet build -c Release
dotnet publish -c Release -o ./publish
```

## 📖 API Documentation

Once the application is running, visit the Swagger UI at:
```
https://localhost:5261/swagger
```

Interactive documentation with example requests and responses is available for all endpoints.

## 🌐 Upstream APIs

This project relies on the following open-source APIs:

- **[Open-Meteo](https://open-meteo.com/)** - Weather data
- **[OpenStreetMap Nominatim](https://nominatim.openstreetmap.org/)** - Geocoding services
- **[OSRM](http://project-osrm.org/)** - Routing engine

Please respect the usage policies of these upstream services.

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Developer

**Aykut Mürkit**

This project is maintained as a free, open-source tool for the community.

## ⚠️ Disclaimer

This is a non-commercial project provided "as-is" without any warranties. The developer does not guarantee availability, accuracy, or fitness for any particular purpose. 

All data is sourced from third-party open-source APIs. Please refer to their respective terms of service and usage policies.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome! Feel free to check the issues page.

## 🙏 Acknowledgments

Special thanks to the maintainers and contributors of:
- Open-Meteo
- OpenStreetMap and Nominatim
- OSRM Project

---

**Note**: This project is not affiliated with or endorsed by any of the upstream API providers.

