using System;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldGeolocationValue", ValueObject = true, ServerTypeId = "{97650AFF-7E7B-44BE-AC6E-D559F7F897A2}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldGeolocationValue
{
	private const double OutOfBoundGeoCoordinate = -99999.0;

	private const string PointZMWKTValueFormat = "Point ({0} {1} {2} {3})";

	private const string PointWKTValueFormat = "Point ({0} {1})";

	private double? m_latitude = null;

	private double? m_longitude = null;

	private double? m_measure = null;

	private double? m_altitude = null;

	[ClientCallable]
	[DefaultValue(-99999.0)]
	public double Latitude
	{
		get
		{
			if (!m_latitude.HasValue)
			{
				return -99999.0;
			}
			return m_latitude.Value;
		}
		set
		{
			m_latitude = value;
		}
	}

	[ClientCallable]
	[DefaultValue(-99999.0)]
	public double Longitude
	{
		get
		{
			if (!m_longitude.HasValue)
			{
				return -99999.0;
			}
			return m_longitude.Value;
		}
		set
		{
			m_longitude = value;
		}
	}

	[ClientCallable]
	public double Altitude
	{
		get
		{
			if (!m_altitude.HasValue)
			{
				return 0.0;
			}
			return m_altitude.Value;
		}
		set
		{
			m_altitude = value;
		}
	}

	[ClientCallable]
	public double Measure
	{
		get
		{
			if (!m_measure.HasValue)
			{
				return 0.0;
			}
			return m_measure.Value;
		}
		set
		{
			m_measure = value;
		}
	}

	public SPFieldGeolocationValue()
	{
	}

	public SPFieldGeolocationValue(string fieldValue)
	{
		SetPointFromWellKnownText(fieldValue);
	}

	public SPFieldGeolocationValue(double latitude, double longitude)
	{
		m_latitude = latitude;
		m_longitude = longitude;
	}

	public SPFieldGeolocationValue(double latitude, double longitude, double altitude, double measure)
	{
		m_latitude = latitude;
		m_longitude = longitude;
		m_altitude = altitude;
		m_measure = measure;
	}

	private void SetPointFromWellKnownText(string wellKnownTextValue)
	{
		object geography = null;
		if (SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
		{
			try
			{
				if (!SPFieldGeolocation.TryCreateSqlGeographyFromWellKnownText(wellKnownTextValue, SPFieldGeolocation.GeographyType, out geography))
				{
					return;
				}
			}
			catch (FormatException)
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt"));
			}
			Type sqlGeographyType = SPFieldGeolocation.GetSqlGeographyType();
			SqlDouble sqlDouble = (SqlDouble)sqlGeographyType.InvokeMember("Lat", BindingFlags.GetProperty, null, geography, null, CultureInfo.InvariantCulture);
			SqlDouble sqlDouble2 = (SqlDouble)sqlGeographyType.InvokeMember("Long", BindingFlags.GetProperty, null, geography, null, CultureInfo.InvariantCulture);
			SqlDouble sqlDouble3 = (SqlDouble)sqlGeographyType.InvokeMember("Z", BindingFlags.GetProperty, null, geography, null, CultureInfo.InvariantCulture);
			SqlDouble sqlDouble4 = (SqlDouble)sqlGeographyType.InvokeMember("M", BindingFlags.GetProperty, null, geography, null, CultureInfo.InvariantCulture);
			m_latitude = sqlDouble.Value;
			m_longitude = sqlDouble2.Value;
			if (sqlDouble3.IsNull == SqlBoolean.False)
			{
				m_altitude = sqlDouble3.Value;
			}
			else
			{
				m_altitude = null;
			}
			if (sqlDouble4.IsNull == SqlBoolean.False)
			{
				m_measure = sqlDouble4.Value;
			}
			else
			{
				m_measure = null;
			}
			return;
		}
		throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent"));
	}

	private string GetPointAsWellKnownText()
	{
		if (m_altitude.HasValue || m_measure.HasValue)
		{
			return string.Format(CultureInfo.InvariantCulture, "Point ({0} {1} {2} {3})", Longitude, Latitude, Altitude, Measure);
		}
		return string.Format(CultureInfo.InvariantCulture, "Point ({0} {1})", new object[2] { Longitude, Latitude });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return GetPointAsWellKnownText();
	}
}
