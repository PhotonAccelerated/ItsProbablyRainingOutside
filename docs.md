# Documentation.

#### Weather fields
- Current
	- Weather code
	- Current temperature
	- Apparent temperature
	- Relative humidity
	- Wind speed
	- Wind direction

- Hourly
	- Weather code
	- Temperature

- Variables:
	- Latitude
	- Longitude
	- Temperature unit
	- Wind speed unit

#### Preferences
- TemperatureUnit: enum (celsius, fahrenheit)
- WindSpeedUnit: enum (kmh, ms, mph, kn)
- Theme: enum (light, dark, trian)
- DefaultCity: string
- LastCachedResponse: APIResponse
- LastCachedCity: string

#### Flow
- init:
- CacheHandler initializes as singleton
- APIHandler initializes as singleton
- update:
- APIHandler receives update request (either taking city name or lat/lon parameters)
- APIHandler.BuildRequest() runs
- Check if params passed is different from cached params AND check if timer has run out
- APIHandler.Update() runs and makes the request
- CacheHandler.Update is called

- MainPage constructs:
- Initializes an APIHandler
- Attempts to initialize weather displayed based on cached data
- if null, call CacheHandler.Update()
- CacheHandler calls APIHandler.Update(), updates Cache, then updates UI