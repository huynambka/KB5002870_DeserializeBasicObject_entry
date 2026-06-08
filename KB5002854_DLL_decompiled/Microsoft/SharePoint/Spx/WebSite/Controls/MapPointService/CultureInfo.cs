using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class CultureInfo
{
	private string nameField;

	private int lcidField;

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

	public int Lcid
	{
		get
		{
			return lcidField;
		}
		set
		{
			lcidField = value;
		}
	}
}
