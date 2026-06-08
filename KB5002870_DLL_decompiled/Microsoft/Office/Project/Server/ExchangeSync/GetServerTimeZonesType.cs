using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetServerTimeZonesType : BaseRequestType
{
	private string[] idsField;

	private bool returnFullTimeZoneDataField;

	private bool returnFullTimeZoneDataFieldSpecified;

	[XmlArrayItem("Id", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public string[] Ids
	{
		get
		{
			return idsField;
		}
		set
		{
			idsField = value;
		}
	}

	[XmlAttribute]
	public bool ReturnFullTimeZoneData
	{
		get
		{
			return returnFullTimeZoneDataField;
		}
		set
		{
			returnFullTimeZoneDataField = value;
		}
	}

	[XmlIgnore]
	public bool ReturnFullTimeZoneDataSpecified
	{
		get
		{
			return returnFullTimeZoneDataFieldSpecified;
		}
		set
		{
			returnFullTimeZoneDataFieldSpecified = value;
		}
	}
}
