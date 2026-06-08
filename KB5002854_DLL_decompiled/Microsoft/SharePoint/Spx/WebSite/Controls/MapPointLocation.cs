namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public class MapPointLocation
{
	private double score;

	private string formattedAddress;

	private string addressLine;

	private string primaryCity;

	private string secondaryCity;

	private string subdivision;

	private string postalCode;

	private string countryRegion;

	private double latitude;

	private double longitude;

	private double northLatitude;

	private double eastLongitude;

	private double southLatitude;

	private double westLongitude;

	public double Score => score;

	public string FormattedAddress
	{
		get
		{
			if (formattedAddress == null)
			{
				return string.Empty;
			}
			return formattedAddress;
		}
	}

	public string AddressLine
	{
		get
		{
			if (addressLine == null)
			{
				return string.Empty;
			}
			return addressLine;
		}
	}

	public string PrimaryCity
	{
		get
		{
			if (primaryCity == null)
			{
				return string.Empty;
			}
			return primaryCity;
		}
	}

	public string SecondaryCity
	{
		get
		{
			if (secondaryCity == null)
			{
				return string.Empty;
			}
			return secondaryCity;
		}
	}

	public string Subdivision
	{
		get
		{
			if (subdivision == null)
			{
				return string.Empty;
			}
			return subdivision;
		}
	}

	public string PostalCode
	{
		get
		{
			if (postalCode == null)
			{
				return string.Empty;
			}
			return postalCode;
		}
	}

	public string CountryRegion
	{
		get
		{
			if (countryRegion == null)
			{
				return string.Empty;
			}
			return countryRegion;
		}
	}

	public double Latitude => latitude;

	public double Longitude => longitude;

	public double NorthLatitude => northLatitude;

	public double EastLongitude => eastLongitude;

	public double SouthLatitude => southLatitude;

	public double WestLongitude => westLongitude;

	public MapPointLocation(double score, string formattedAddress, string addressLine, string primaryCity, string secondaryCity, string subdivision, string postalCode, string countryRegion, double latitude, double longitude, double northLatitude, double eastLongitude, double southLatitude, double westLongitude)
	{
		this.score = score;
		this.formattedAddress = formattedAddress;
		this.addressLine = addressLine;
		this.primaryCity = primaryCity;
		this.secondaryCity = secondaryCity;
		this.subdivision = subdivision;
		this.postalCode = postalCode;
		this.countryRegion = countryRegion;
		this.latitude = latitude;
		this.longitude = longitude;
		this.northLatitude = northLatitude;
		this.eastLongitude = eastLongitude;
		this.southLatitude = southLatitude;
		this.westLongitude = westLongitude;
	}
}
