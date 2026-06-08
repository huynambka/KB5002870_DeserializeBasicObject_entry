using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class LineDriveMapImage
{
	private MimeData mimeDataField;

	private string urlField;

	private MapViewRepresentations viewField;

	private int firstDirectionIDField;

	private int lastDirectionIDField;

	public MimeData MimeData
	{
		get
		{
			return mimeDataField;
		}
		set
		{
			mimeDataField = value;
		}
	}

	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	public MapViewRepresentations View
	{
		get
		{
			return viewField;
		}
		set
		{
			viewField = value;
		}
	}

	public int FirstDirectionID
	{
		get
		{
			return firstDirectionIDField;
		}
		set
		{
			firstDirectionIDField = value;
		}
	}

	public int LastDirectionID
	{
		get
		{
			return lastDirectionIDField;
		}
		set
		{
			lastDirectionIDField = value;
		}
	}
}
