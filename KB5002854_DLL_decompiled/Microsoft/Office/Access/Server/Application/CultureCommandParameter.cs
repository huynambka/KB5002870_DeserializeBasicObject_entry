using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Application;

[XmlType(Namespace = "http://schemas.microsoft.com/office/Excel/Server/WebServices/ExcelServerInternalService/")]
public class CultureCommandParameter
{
	public string UICultureName;

	public string DataCultureName;

	public string SharePointDataCultureName;

	public string TimeZoneSerialization;

	[Obsolete("You must not use this ctor, it's used only by ASP.NET for serialization of requests", false)]
	public CultureCommandParameter()
	{
	}

	internal CultureCommandParameter(string uiCultureName, string dataCultureName, TimeZoneInformation timeZone)
		: this(uiCultureName, dataCultureName, string.Empty, timeZone)
	{
	}

	internal CultureCommandParameter(string uiCultureName, string dataCultureName, string sharePointDataCultureName, TimeZoneInformation timeZone)
	{
		UICultureName = uiCultureName;
		DataCultureName = dataCultureName;
		SharePointDataCultureName = sharePointDataCultureName;
		TimeZoneSerialization = ExcelServerRegionalSettings.TimeZoneInformationToString(timeZone);
	}
}
