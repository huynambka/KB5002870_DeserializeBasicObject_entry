using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[Flags]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public enum FindResultMask
{
	LatLongFlag = 1,
	EntityFlag = 2,
	AddressFlag = 4,
	BestMapViewFlag = 8,
	MatchDetailsFlag = 0x10
}
