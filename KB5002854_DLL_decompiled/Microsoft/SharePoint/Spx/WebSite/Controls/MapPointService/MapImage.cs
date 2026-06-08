using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class MapImage
{
	private HotArea[] hotAreasField;

	private MimeData mimeDataField;

	private MapViewRepresentations viewField;

	private string urlField;

	public HotArea[] HotAreas
	{
		get
		{
			return hotAreasField;
		}
		set
		{
			hotAreasField = value;
		}
	}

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
}
