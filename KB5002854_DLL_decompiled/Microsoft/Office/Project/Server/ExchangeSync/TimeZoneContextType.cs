using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlRoot("TimeZoneContext", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class TimeZoneContextType : SoapHeader
{
	private TimeZoneDefinitionType timeZoneDefinitionField;

	private XmlAttribute[] anyAttrField;

	public TimeZoneDefinitionType TimeZoneDefinition
	{
		get
		{
			return timeZoneDefinitionField;
		}
		set
		{
			timeZoneDefinitionField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
