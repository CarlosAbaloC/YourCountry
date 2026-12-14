using Godot;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
public partial class Game : Node
{

	private readonly List<string> _commandList = new()
	{
		"next day",
		"list cities",
		"all cities",
		"help"

	};
	public GameState State { get; } = CreateInitialState();
	public GameTime Time {get; } = new();
	public CommandManager Commands {get; } = new();

	public string idGlobal = "0";
	public string information = null!;
	public override void _Ready()
	{

		GD.Print($"Juego iniciado. Día {Time.CurrentDay}");
		//Time.AdvanceDay();
		//GD.Print($"Juego iniciado. Día {Time.CurrentDay}");
		foreach (var city in State.Country.Cities)
		{
			GD.Print($"Ciudad: {city.Name}, Población: {city.Population}");
		}
		//Console.WriteLine("¿Quieres pasar de día? Escribe Y o N y pulsa Enter.");


	}

	public override void _Process(double delta)
	{
	}

	private static GameState CreateInitialState()
	{
		var spain = new Country("ESP","España");
		var france = new Country("FR","Francia");
		//var france = new Country("Francia");
		try
		{
			spain.AddCity(new City("1", spain, "Madrid", 3527924));
			spain.AddCity(new City("2", spain, "Barcelona", 1620343));
			france.AddCity(new City("3", france, "París", 2140526));
		}
		catch (ArgumentException ex)
		{
			GD.PrintErr(ex.Message);
		}
		//AddCity esta en country
		var state = new GameState(spain);
		state.AddCountry(france);
		return state;
	}

	public string HandleCommand(string text)
	{
		if(Commands.MatchesCommand(text, "next day"))
		{
			AdvanceDay();
			return $"Día actual: {Time.CurrentDay}";
		}
		if(Commands.MatchesCommand(text, "list cities"))
		{
			return ListCities();
		}
		if(Commands.MatchesCommand(text, "all cities"))
		{
			return AllCities();
		}
		if(Commands.MatchesCommand(text, "help"))
		{
			var commandText = "";
			foreach (string command in _commandList)
			{
				commandText += command + ",\n";
			}
			return $"Comandos disponibles:\n{commandText}";
		}
		return "Comando no reconocido.";
	}

	public string OnCitySearchSubmitted(string text)
	{
		foreach(var country in State.Countries)
		{
			foreach(var city in country.Cities)
			{
				if(city.Name.Equals(text.Trim(), StringComparison.OrdinalIgnoreCase))
				{
					string response = $"""
					Nombre: {city.Name}
					Ubicación: {city.Location}
					Población: {city.Population}
					País: {city.Country.Name}
					Economía: {city.Economy}
					Salud: {city.Health}
					Tecnología: {city.Technology}
					Educación: {city.Education}
					""";
					return response;
				}
			}

		}
		return "No se encontró la ciudad";
	}

	public void AdvanceDay()
	{
		Time.AdvanceDay();
		GD.Print($"Día {Time.CurrentDay}");
	}

	public string ListCities()
	{
		var cityNumber = 1;
		var output = "Lista de ciudades:\n";

		foreach (var city in State.Country.Cities)
		{
			GD.Print($"Ciudad {cityNumber}: {city.Name}");
			output += $"Ciudad: {city.Name}, Población: {city.Population}\n";
			cityNumber++;
		}
		return output;
	}

	public string AllCities()
	{
		var cityNumber = 1;
		var output = "Lista de ciudades:\n";
		foreach (var country in State.Countries)
		{
			foreach (var city in country.Cities)
			{
				GD.Print($"Ciudad {cityNumber}: {city.Name}");
				output += $"Ciudad: {city.Name}, Población: {city.Population}, País: {city.Country.Name}\n";
				cityNumber++;
			}
		}

		return output;
	}

	public void NewCity(string name, string countryName, string location, int economy)
	{
		foreach (Country country in State.Countries)
		{
			if (string.Equals(
				country.Name,
				countryName.Trim(),
				StringComparison.OrdinalIgnoreCase
			))
			{
				idGlobal = (int.Parse(idGlobal) + 1).ToString();
				var id = country.ID + "-" + idGlobal;
				country.AddCity(new City(id ,country, name, location, economy));
				GD.Print($"El id global es {idGlobal}");
				return;
			}
		}

		GD.PrintErr($"No se encontró el país {countryName}.");
	}

	public void SaveParty(string idCountry)
	{

		State.saveState(idGlobal, idCountry, Time.CurrentDay, State.Country.Cities);
	}
	
	public void LoadParty()
	{
		
		information = State.loadState();
		string countryName = "España";
		GD.Print("La informacion sacada del load es: ");
		GD.Print(information);
		var parser = new Json();
        Error parseResult = parser.Parse(information);
        if(parseResult != Error.Ok)
        {
            //Si da error entra aqui
            GD.PushError($"Error al analizar el JSON {parser.GetErrorMessage()}");
            return;
        }

		Variant jsonData = parser.Data;
		Godot.Collections.Dictionary root = jsonData.AsGodotDictionary();
		Godot.Collections.Array cities = root["cities"].AsGodotArray();

		int day = root["day"].AsUInt16();
		Time.LoadDay(day);
		GD.Print(State.Country.Name);

		foreach (var cityValue in cities)
		{
			GD.Print(cityValue);
			
			Godot.Collections.Dictionary city = cityValue.AsGodotDictionary();
			GD.Print(city["name"].AsString());


			string savedName = city["name"].AsString();

			// Busca una ciudad existente con el mismo nombre.
			var existingCity = State.Country.Cities.FirstOrDefault(
			currentCity => currentCity.Name == savedName
			);

			if (existingCity is not null)
			{
				GD.Print($"ENTRÓ EN ENCONTRADA: {savedName}");
			}
			else
			{
				GD.Print($"ENTRÓ EN NO ENCONTRADA: {savedName}");
				Country selectedCountry = State.Countries.FirstOrDefault(
					country => country.Name == countryName
				);
				selectedCountry.AddCity(new City(idGlobal, selectedCountry, city["name"].AsString(), city["population"].AsInt32()));
			}
		}

	}
}