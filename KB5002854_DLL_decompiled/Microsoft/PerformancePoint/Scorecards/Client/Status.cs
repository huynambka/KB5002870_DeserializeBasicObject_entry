using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/office/excel/server/webservices")]
public class Status
{
	private string nameField;

	private string severityField;

	private string messageField;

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

	public string Severity
	{
		get
		{
			return severityField;
		}
		set
		{
			severityField = value;
		}
	}

	public string Message
	{
		get
		{
			return messageField;
		}
		set
		{
			messageField = value;
		}
	}
}
