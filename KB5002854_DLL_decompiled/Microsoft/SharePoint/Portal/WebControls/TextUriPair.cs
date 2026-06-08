using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TextUriPair
{
	[XmlAttribute("Text")]
	public string Text;

	[XmlIgnore]
	internal bool IsPersonalSiteUrl;

	internal Uri uri;

	[XmlAttribute("Url")]
	public string UrlPersist
	{
		get
		{
			if (!(uri == null))
			{
				return SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(uri.AbsoluteUri);
			}
			return null;
		}
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			uri = ((value == null) ? null : new Uri(SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(value, ServerApplication.CurrentUrlZone)));
		}
	}

	internal TextUriPair()
	{
	}

	internal TextUriPair(string TextInit, Uri uriInit)
	{
		Text = TextInit;
		uri = uriInit;
	}
}
