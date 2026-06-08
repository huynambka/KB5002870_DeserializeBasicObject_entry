using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class MapPointConstants
{
	private double earthRadiusInKilometersField;

	private double pi;

	private double radiansPerDegreeField;

	private double degreesPerRadianField;

	private double milesPerKilometerField;

	private double kilometersPerMileField;

	private double kilometersPerFootField;

	private double feetPerKilometerField;

	private double findScoreThresholdField;

	private int assumedDpiField;

	private double feetPerMeterField;

	private double metersPerFootField;

	[DefaultValue(6378.2)]
	public double EarthRadiusInKilometers
	{
		get
		{
			return earthRadiusInKilometersField;
		}
		set
		{
			earthRadiusInKilometersField = value;
		}
	}

	[DefaultValue(Math.PI)]
	public double Pi
	{
		get
		{
			return pi;
		}
		set
		{
			pi = value;
		}
	}

	[DefaultValue(Math.PI / 180.0)]
	public double RadiansPerDegree
	{
		get
		{
			return radiansPerDegreeField;
		}
		set
		{
			radiansPerDegreeField = value;
		}
	}

	[DefaultValue(180.0 / Math.PI)]
	public double DegreesPerRadian
	{
		get
		{
			return degreesPerRadianField;
		}
		set
		{
			degreesPerRadianField = value;
		}
	}

	[DefaultValue(0.621371192237334)]
	public double MilesPerKilometer
	{
		get
		{
			return milesPerKilometerField;
		}
		set
		{
			milesPerKilometerField = value;
		}
	}

	[DefaultValue(1.609344)]
	public double KilometersPerMile
	{
		get
		{
			return kilometersPerMileField;
		}
		set
		{
			kilometersPerMileField = value;
		}
	}

	[DefaultValue(0.0003048)]
	public double KilometersPerFoot
	{
		get
		{
			return kilometersPerFootField;
		}
		set
		{
			kilometersPerFootField = value;
		}
	}

	[DefaultValue(3280.839895013123)]
	public double FeetPerKilometer
	{
		get
		{
			return feetPerKilometerField;
		}
		set
		{
			feetPerKilometerField = value;
		}
	}

	[DefaultValue(0.85)]
	public double FindScoreThreshold
	{
		get
		{
			return findScoreThresholdField;
		}
		set
		{
			findScoreThresholdField = value;
		}
	}

	[DefaultValue(96)]
	public int AssumedDpi
	{
		get
		{
			return assumedDpiField;
		}
		set
		{
			assumedDpiField = value;
		}
	}

	[DefaultValue(3.280839895013123)]
	public double FeetPerMeter
	{
		get
		{
			return feetPerMeterField;
		}
		set
		{
			feetPerMeterField = value;
		}
	}

	[DefaultValue(0.3048)]
	public double MetersPerFoot
	{
		get
		{
			return metersPerFootField;
		}
		set
		{
			metersPerFootField = value;
		}
	}

	public MapPointConstants()
	{
		earthRadiusInKilometersField = 6378.2;
		pi = Math.PI;
		radiansPerDegreeField = Math.PI / 180.0;
		degreesPerRadianField = 180.0 / Math.PI;
		milesPerKilometerField = 0.621371192237334;
		kilometersPerMileField = 1.609344;
		kilometersPerFootField = 0.0003048;
		feetPerKilometerField = 3280.839895013123;
		findScoreThresholdField = 0.85;
		assumedDpiField = 96;
		feetPerMeterField = 3.280839895013123;
		metersPerFootField = 0.3048;
	}
}
