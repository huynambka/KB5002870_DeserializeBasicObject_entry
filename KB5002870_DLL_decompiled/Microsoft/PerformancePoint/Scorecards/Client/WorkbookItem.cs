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
public class WorkbookItem
{
	private string nameField;

	private ItemType typeField;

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

	public ItemType Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}
}
