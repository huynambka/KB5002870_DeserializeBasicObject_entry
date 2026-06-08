using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class MimeData
{
	private byte[] bitsField;

	private string contentIDField;

	private string mimeTypeField;

	[XmlElement(DataType = "base64Binary")]
	public byte[] Bits
	{
		get
		{
			return bitsField;
		}
		set
		{
			bitsField = value;
		}
	}

	public string ContentID
	{
		get
		{
			return contentIDField;
		}
		set
		{
			contentIDField = value;
		}
	}

	public string MimeType
	{
		get
		{
			return mimeTypeField;
		}
		set
		{
			mimeTypeField = value;
		}
	}
}
