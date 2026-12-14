using Godot;
using System;
using System.Collections.Generic;
public partial class Country
{
	//Para que nadie pueda modificar esta lista
	private readonly List<City> _cities = new();

	public string Name {get;}

	private string id = "";
	public IReadOnlyList<City> Cities => _cities;

	public Country(string id, string name)
	{
		this.id = id;
		Name = name;
	}

	public string ID
	{
		get { return id; }
		private set { id = value; }
	}	

	//Añade la clase
	public void AddCity(City city)
	{
		ArgumentNullException.ThrowIfNull(city);

		//this hace referencia a todo el objeto, igual que city.country
		if(!ReferenceEquals(city.Country, this))
		{
			throw new ArgumentException(
				"La ciudad pertenece a un país distinto del país donde se intenta guardar.",
				nameof(city)
			);
		}
		GD.Print("País de la ciudad: " + city.Country.Name);
		GD.Print("País donde se guarda: " + Name);
		
		_cities.Add(city);
	}

	public void LoadCity(Variant city)
	{
		ArgumentNullException.ThrowIfNull(city);

		GD.Print("VAMOS A POR ELLOS");
		

		GD.Print(city);
		GD.Print("SALIMOS DEL A POR ELLOS");

		
	}
	

}
