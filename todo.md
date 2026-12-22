- [ ] Implement the overloaded functions for APIHandler.Update(), one taking (string lat, string lon) and the other taking (string cityName)
- [ ] Implement UI mainpage and settings
- [ ] Implement themes 


Right, I still had to write the code that maps the coordinates to the city name
Note to me: Use Dictionary? 
Steps to do: Move CityList to its own file class definition
Refactor City to only contain a lat / lon pair, names will be stored in the Dictionary as the key
Make CityList<string, City> a Dictionary
Make serialize/deserialize methods for CityList

 Create HashSet\<string\> FavouriteCities
 Make serialize/deserialize methods for FavouriteCities
                
Add star button (Toggle Favourite)
Implement method (if in FavouriteCities, remove, else add)