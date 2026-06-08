using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DLPHelpLinkWrapperWebPart")]
public sealed class DLPHelpLinkWrapperWebPart : WebPart
{
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string HelpLinkResource { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string HelpLinkKey { get; set; }

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		((Control)this).OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		string localizedString = SPUtility.GetLocalizedString(HelpLinkResource, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		string text = string.Format(localizedString, "<a href='javascript:HelpWindowKey(\"" + HelpLinkKey + "\")'>", "</a>");
		text = "<p>" + text + "</p>";
		ContentEditorWebPart val = new ContentEditorWebPart();
		((Part)(object)val).ChromeType = PartChromeType.None;
		((Part)(object)val).ChromeState = PartChromeState.Normal;
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Content");
		xmlElement.InnerText = SPHttpUtility.HtmlDecode(text);
		val.Content = xmlElement;
		((Control)(object)this).Controls.Add((Control)(object)val);
	}
}
