using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Web.Common.XsdTypes;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class Site
{
	private SiteVirtualApplication[] virtualApplicationField;

	private string nameField;

	[XmlElement("VirtualApplication")]
	public SiteVirtualApplication[] VirtualApplication
	{
		get
		{
			return virtualApplicationField;
		}
		set
		{
			virtualApplicationField = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}
}
