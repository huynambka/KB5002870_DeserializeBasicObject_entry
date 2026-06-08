using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(CustomerInfoFindHeader))]
[XmlInclude(typeof(CustomerInfoRenderHeader))]
[XmlInclude(typeof(CustomerInfoRouteHeader))]
[XmlRoot(Namespace = "http://s.mappoint.net/mappoint-30/", IsNullable = false)]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class CustomerInfoHeader : SoapHeader
{
	private short customLogEntryField;

	public short CustomLogEntry
	{
		get
		{
			return customLogEntryField;
		}
		set
		{
			customLogEntryField = value;
		}
	}
}
