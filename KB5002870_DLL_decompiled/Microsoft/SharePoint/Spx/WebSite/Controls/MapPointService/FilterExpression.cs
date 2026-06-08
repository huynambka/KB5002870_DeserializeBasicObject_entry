using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FilterExpression
{
	private string textField;

	private object[] parametersField;

	public string Text
	{
		get
		{
			return textField;
		}
		set
		{
			textField = value;
		}
	}

	public object[] Parameters
	{
		get
		{
			return parametersField;
		}
		set
		{
			parametersField = value;
		}
	}
}
