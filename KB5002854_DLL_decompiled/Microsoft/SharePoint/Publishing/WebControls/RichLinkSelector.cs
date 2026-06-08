using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RichLinkSelector : BaseRichSelector
{
	private LinkFieldValue mylclLinkValue = new LinkFieldValue();

	private Control mylclDisplayControl = new HtmlGenericControl("SPAN");

	public override HtmlTagValue Value
	{
		get
		{
			if (mylclLinkValue == null)
			{
				mylclLinkValue = new LinkFieldValue();
			}
			return mylclLinkValue;
		}
		set
		{
			mylclLinkValue = value as LinkFieldValue;
		}
	}

	public override Control DisplayControl
	{
		get
		{
			mylclDisplayControl.ID = "LinkFieldDisplay";
			Value[HtmlTextWriterAttribute.Class] = "ms-asset-icon";
			HtmlControl htmlControl = Value.getHtmlControl();
			htmlControl.Attributes["rel"] = "sp_DialogLinkIgnore";
			BaseRichSelector.UpdateHtmlControl(htmlControl, base.ClientIDEmptyPanel, base.ClientIDAssetSelectedPanel);
			mylclDisplayControl.Controls.Clear();
			mylclDisplayControl.Controls.Add(htmlControl);
			return mylclDisplayControl;
		}
	}

	protected override string SelectorTypeString => "Link";

	protected override string AssetInsertButtonImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/rtelnk.gif", localized: true, relativeToCurrentWeb: false);

	protected override string AssetRemoveButtonImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/CMSRemoveLink.GIF", localized: false, relativeToCurrentWeb: false);

	protected override string EmptyPanelPromptString => Resources.GetString("FieldSelectorControlsLinkAddPromptLinkText");

	protected override string InsertButtonText => Resources.GetString("FieldSelectorControlsLinkInsertButtonText");

	protected override string InsertButtonTooltip => Resources.GetString("FieldSelectorControlsLinkInsertButtonTooltip");
}
