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
public class WatchdogEntry : ConsoleAgentEntry
{
	private string shouldRunSettingNameField;

	[XmlAttribute]
	public string ShouldRunSettingName
	{
		get
		{
			return shouldRunSettingNameField;
		}
		set
		{
			shouldRunSettingNameField = value;
		}
	}
}
