using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class ElementColor
{
	private byte fieldA;

	private byte fieldR;

	private byte fieldG;

	private byte fieldB;

	public byte A
	{
		get
		{
			return fieldA;
		}
		set
		{
			fieldA = value;
		}
	}

	public byte R
	{
		get
		{
			return fieldR;
		}
		set
		{
			fieldR = value;
		}
	}

	public byte G
	{
		get
		{
			return fieldG;
		}
		set
		{
			fieldG = value;
		}
	}

	public byte B
	{
		get
		{
			return fieldB;
		}
		set
		{
			fieldB = value;
		}
	}
}
