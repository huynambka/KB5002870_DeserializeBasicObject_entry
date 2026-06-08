using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract(Namespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServerInternalService/")]
public sealed class CultureCommandParameter
{
	private string m_uiCultureName;

	private string m_dataCultureName;

	private string m_sharePointDataCultureName;

	private string m_timeZoneSerialization;

	[DataMember]
	public string UICultureName
	{
		get
		{
			return m_uiCultureName;
		}
		set
		{
			m_uiCultureName = value;
		}
	}

	[DataMember]
	public string DataCultureName
	{
		get
		{
			return m_dataCultureName;
		}
		set
		{
			m_dataCultureName = value;
		}
	}

	[DataMember]
	public string SharePointDataCultureName
	{
		get
		{
			return m_sharePointDataCultureName;
		}
		set
		{
			m_sharePointDataCultureName = value;
		}
	}

	[DataMember]
	public string TimeZoneSerialization
	{
		get
		{
			return m_timeZoneSerialization;
		}
		set
		{
			m_timeZoneSerialization = value;
		}
	}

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
