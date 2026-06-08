using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class DriverProfile
{
	private int dayStartTimeField;

	private int dayEndTimeField;

	[DefaultValue(-1)]
	public int DayStartTime
	{
		get
		{
			return dayStartTimeField;
		}
		set
		{
			dayStartTimeField = value;
		}
	}

	[DefaultValue(-1)]
	public int DayEndTime
	{
		get
		{
			return dayEndTimeField;
		}
		set
		{
			dayEndTimeField = value;
		}
	}

	public DriverProfile()
	{
		dayStartTimeField = -1;
		dayEndTimeField = -1;
	}
}
