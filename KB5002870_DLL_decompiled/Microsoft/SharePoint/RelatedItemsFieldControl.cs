using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RelatedItemsFieldControl : BaseFieldControl
{
	private const string MainPanelLabelName = "MainPanel";

	private const string DisplayRenderingTemplateName = "RelatedItemsFieldControlForDisplay";

	private const string EditRenderingTemplateName = "RelatedItemsFieldControl";

	internal static readonly Guid UseListLevelPermissions = new Guid("9A840255-9FAD-4505-9BF5-9582127BF3CA");

	private HtmlGenericControl _RelatedItemsHost;

	protected override string DefaultTemplateName
	{
		get
		{
			if (base.ControlMode != SPControlMode.Display)
			{
				return "RelatedItemsFieldControl";
			}
			return DisplayTemplateName;
		}
	}

	public override string DisplayTemplateName
	{
		get
		{
			return "RelatedItemsFieldControlForDisplay";
		}
		set
		{
			base.DisplayTemplateName = value;
		}
	}

	public RelatedItemsFieldControl()
	{
		_RelatedItemsHost = new HtmlGenericControl("div");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string value = SPContext.Current.List.ID.ToString();
		int iD = SPContext.Current.ListItem.ID;
		bool flag = !(ItemFieldValue is string text) || text.Length == 0;
		Panel panel = (Panel)TemplateContainer.FindControl("MainPanel");
		panel.Controls.Add(_RelatedItemsHost);
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
		if (!Page.IsPostBack && sPWebPartManager != null && !sPWebPartManager.InDesignMode)
		{
			string text2 = "sp.ui.relateditems.js";
			ScriptLink.RegisterOnDemand(Page, text2, localizable: false);
			string text3 = (SPKillSwitch.IsActivated(UseListLevelPermissions, "5/19/2018", "ProjectServer_UseListLevelPermissions") ? (SPContext.Current.ListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems) ? "true" : "false") : (SPContext.Current.List.DoesUserHavePermissions(SPBasePermissions.EditListItems) ? "true" : "false"));
			string script = ScriptLink.BuildInteractiveOnDemandScript(text2, "SP.UI.RelatedItems.RelatedItemsServerSideFieldTemplate.RenderRelatedItemsField", SPHttpUtility.AddQuoteAndEscape(_RelatedItemsHost.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(iD.ToString(CultureInfo.InvariantCulture)), SPHttpUtility.AddQuoteAndEscape(value), text3, flag ? "true" : "false");
			SPPageContentManager.RegisterStartupScript(Page, GetType(), ClientID + "_InitRelatedItems", script);
		}
	}
}
