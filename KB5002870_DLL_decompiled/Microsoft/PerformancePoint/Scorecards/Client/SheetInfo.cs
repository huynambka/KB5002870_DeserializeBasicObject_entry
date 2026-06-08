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
public class SheetInfo
{
	private string nameField;

	private SheetType typeField;

	private SheetVisibility visibilityField;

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

	public SheetType Type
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

	public SheetVisibility Visibility
	{
		get
		{
			return visibilityField;
		}
		set
		{
			visibilityField = value;
		}
	}
}
