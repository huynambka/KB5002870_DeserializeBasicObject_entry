using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
[XmlRoot("psci")]
public sealed class PSContextInfoV14
{
	[XmlAttribute("un")]
	public string UserName { get; set; }

	[XmlAttribute("ug")]
	public Guid UserGuid { get; set; }

	[XmlAttribute("tg")]
	public Guid TrackingGuid { get; set; }

	[XmlAttribute("sg")]
	public Guid SiteGuid { get; set; }

	[XmlAttribute("ln")]
	public string LanguageCultureName { get; set; }

	[XmlAttribute("cn")]
	public string LocaleCultureName { get; set; }

	[XmlAttribute("wu")]
	public bool IsWindowsUser { get; set; }

	[XmlAttribute("uz")]
	public int UrlZone { get; set; }

	[XmlAttribute("dn")]
	public string DelegateName { get; set; }

	[XmlAttribute("dg")]
	public Guid DelegateGuid { get; set; }
}
