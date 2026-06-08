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
public class RangeCoordinates
{
	private int rowField;

	private int columnField;

	private int heightField;

	private int widthField;

	public int Row
	{
		get
		{
			return rowField;
		}
		set
		{
			rowField = value;
		}
	}

	public int Column
	{
		get
		{
			return columnField;
		}
		set
		{
			columnField = value;
		}
	}

	public int Height
	{
		get
		{
			return heightField;
		}
		set
		{
			heightField = value;
		}
	}

	public int Width
	{
		get
		{
			return widthField;
		}
		set
		{
			widthField = value;
		}
	}
}
