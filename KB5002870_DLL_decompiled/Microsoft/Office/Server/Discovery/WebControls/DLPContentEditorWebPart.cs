using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DLPContentEditorWebPart")]
public sealed class DLPContentEditorWebPart : WebPart
{
	private const string MisspellingTagName = "ContentSPOHiden";

	private const string ProtectionCenterUrl = "https://protection.office.com/?UccRedirect=true#/ediscovery";

	private const string EdiscoveryHelpUrl = "https://support.office.com/en-us/article/eDiscovery-in-Office-365-143b3ab8-8cb0-4036-a5fc-6536d837bfce?ui=en-US&rs=en-US&ad=US#ediscoverycases";

	private const string EdiscoveryWarningBeginTag = "<li><div style=\"padding: 10px 10px 10px 25px; border: 1px solid #fdd981; margin-left: -25px; background-color: #ffefb2;\">";

	private const string EdiscoveryWarningEndTag = "</div></li><br/>";

	private const string LinkBeginTag = "<a href=\"{0}\" target=\"_blank\">";

	private const string LinkEndTag = "</a>";

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ContentShowBegin { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ContentShowEnd { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ContentSPOHidden { get; set; }

	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		CssRegistration.Register("dlcicons.css");
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		((Control)this).OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ContentShowBegin);
		string ediscoveryDisableWarning = GetEdiscoveryDisableWarning();
		if (!string.IsNullOrWhiteSpace(ediscoveryDisableWarning))
		{
			stringBuilder.Append(ediscoveryDisableWarning);
		}
		if (!Utility.GetSPGlobalIsSPO() && Utility.IsMossEnterpriseEnabled())
		{
			stringBuilder.Append(ContentSPOHidden);
		}
		stringBuilder.Append(ContentShowEnd);
		ContentEditorWebPart val = new ContentEditorWebPart();
		((Part)(object)val).ChromeType = PartChromeType.None;
		((Part)(object)val).ChromeState = PartChromeState.Normal;
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Content");
		xmlElement.InnerText = SPHttpUtility.HtmlDecode(stringBuilder.ToString());
		val.Content = xmlElement;
		((Control)(object)this).Controls.Add((Control)(object)val);
	}

	private string GetEdiscoveryDisableWarning()
	{
		if (Utility.GetSPGlobalIsSPO() && !string.IsNullOrWhiteSpace(ContentShowBegin) && ContentShowBegin.Contains(Utility.GetResxResourceString("$Resources:dlccore,EDiscoveryConsoleWelcome;")) && SPContext.Current != null && SPContext.Current.Web != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShowEdiscoveryCaseDisableWarning))
		{
			string resourceId = "$Resources:dlccore,EDiscoveryDisableWarning;";
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisableEdiscoveryCaseCreation))
			{
				resourceId = "$Resources:dlccore,EDiscoveryCaseDisabledMessage;";
			}
			return Utility.GetFormatedResxResourceString(SPContext.Current.Web, resourceId, "<li><div style=\"padding: 10px 10px 10px 25px; border: 1px solid #fdd981; margin-left: -25px; background-color: #ffefb2;\">", string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\">", new object[1] { "https://protection.office.com/?UccRedirect=true#/ediscovery" }), "</a>", string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target=\"_blank\">", new object[1] { "https://support.office.com/en-us/article/eDiscovery-in-Office-365-143b3ab8-8cb0-4036-a5fc-6536d837bfce?ui=en-US&rs=en-US&ad=US#ediscoverycases" }), "</a>", "</div></li><br/>");
		}
		return null;
	}

	public override void AfterDeserialize()
	{
		if (((CollectionBase)(object)((WebPart)this).UnknownXmlElements).Count > 0)
		{
			XmlElement xmlElement = null;
			for (int num = ((CollectionBase)(object)((WebPart)this).UnknownXmlElements).Count - 1; num >= 0; num--)
			{
				xmlElement = ((WebPart)this).UnknownXmlElements[num];
				if (string.Equals(xmlElement.Name, "ContentSPOHiden", StringComparison.OrdinalIgnoreCase))
				{
					ContentSPOHidden = xmlElement.InnerText;
					break;
				}
			}
		}
		((WebPart)this).AfterDeserialize();
	}
}
