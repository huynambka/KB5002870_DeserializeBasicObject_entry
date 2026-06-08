using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(ViewByBoundingLocations))]
[XmlInclude(typeof(ViewByBoundingRectangle))]
[XmlInclude(typeof(ViewByHeightWidth))]
[XmlInclude(typeof(ViewByScale))]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public abstract class MapView
{
}
