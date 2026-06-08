using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(UserInfoFindHeader))]
[XmlInclude(typeof(UserInfoRenderHeader))]
[XmlInclude(typeof(UserInfoRouteHeader))]
[XmlRoot(Namespace = "http://s.mappoint.net/mappoint-30/", IsNullable = false)]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class UserInfoHeader : SoapHeader
{
	private CultureInfo cultureField;

	private DistanceUnit defaultDistanceUnitField;

	private CountryRegionContext contextField;

	public CultureInfo Culture
	{
		get
		{
			return cultureField;
		}
		set
		{
			cultureField = value;
		}
	}

	public DistanceUnit DefaultDistanceUnit
	{
		get
		{
			return defaultDistanceUnitField;
		}
		set
		{
			defaultDistanceUnitField = value;
		}
	}

	public CountryRegionContext Context
	{
		get
		{
			return contextField;
		}
		set
		{
			contextField = value;
		}
	}
}
