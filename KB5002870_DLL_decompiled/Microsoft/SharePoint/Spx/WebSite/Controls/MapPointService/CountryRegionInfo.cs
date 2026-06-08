using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class CountryRegionInfo
{
	private int entityIDField;

	private LatLong latLongField;

	private string iso2Field;

	private string iso3Field;

	private string friendlyNameField;

	private string officialNameField;

	public int EntityID
	{
		get
		{
			return entityIDField;
		}
		set
		{
			entityIDField = value;
		}
	}

	public LatLong LatLong
	{
		get
		{
			return latLongField;
		}
		set
		{
			latLongField = value;
		}
	}

	public string Iso2
	{
		get
		{
			return iso2Field;
		}
		set
		{
			iso2Field = value;
		}
	}

	public string Iso3
	{
		get
		{
			return iso3Field;
		}
		set
		{
			iso3Field = value;
		}
	}

	public string FriendlyName
	{
		get
		{
			return friendlyNameField;
		}
		set
		{
			friendlyNameField = value;
		}
	}

	public string OfficialName
	{
		get
		{
			return officialNameField;
		}
		set
		{
			officialNameField = value;
		}
	}
}
