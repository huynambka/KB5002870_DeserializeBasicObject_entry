using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Library.FilterSchema;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/ProjectServer/FilterSchema.xsd")]
public class Options
{
	private string skipField;

	private string topField;

	[XmlAttribute(DataType = "integer")]
	public string Skip
	{
		get
		{
			return skipField;
		}
		set
		{
			skipField = value;
		}
	}

	[XmlAttribute(DataType = "integer")]
	public string Top
	{
		get
		{
			return topField;
		}
		set
		{
			topField = value;
		}
	}
}
