using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[Flags]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public enum DataSourceCapability
{
	CanDrawMaps = 1,
	CanFindPlaces = 2,
	CanFindNearby = 4,
	CanRoute = 8,
	CanFindAddress = 0x10,
	HasIcons = 0x20,
	DataServiceQuery = 0x40
}
