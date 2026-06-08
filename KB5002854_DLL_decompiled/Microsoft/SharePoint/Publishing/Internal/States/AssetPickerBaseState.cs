using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class AssetPickerBaseState : SmtState
{
	internal const string HiddenCheckBoxFormat = "<input type=\"checkbox\" Name=\"SMItem\" ID=\"{0}\" Value=\"{0}\" style=\"DISPLAY: NONE\">";

	public override bool EnableMenu => false;

	protected override void InitGridViewStyle(GridView grid)
	{
		if (grid.Parent is SMObjectList sMObjectList)
		{
			grid.Width = new Unit(100.0, UnitType.Percentage);
			grid.Style.Add(HtmlTextWriterStyle.Overflow, "auto");
			grid.AutoGenerateSelectButton = false;
			grid.EnableSortingAndPagingCallbacks = false;
			grid.AllowPaging = true;
			grid.Attributes.Add("border", "0");
			grid.GridLines = GridLines.None;
			grid.BorderWidth = new Unit(0.0, UnitType.Pixel);
			grid.BorderStyle = BorderStyle.None;
			grid.Width = new Unit(100.0, UnitType.Percentage);
			grid.Visible = sMObjectList.Visible;
			PagerSettings pagerSettings = grid.PagerSettings;
			pagerSettings.Mode = PagerButtons.NextPreviousFirstLast;
			pagerSettings.Position = PagerPosition.Top;
			pagerSettings.NextPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plplay1.gif");
			pagerSettings.NextPageText = Resources.GetString("SmtNextPageText");
			pagerSettings.PreviousPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plplayr1.gif");
			pagerSettings.PreviousPageText = Resources.GetString("SmtPrevPageText");
			pagerSettings.FirstPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plprev1.gif");
			pagerSettings.FirstPageText = Resources.GetString("SmtFirstPageText");
			pagerSettings.LastPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plnext1.gif");
			pagerSettings.LastPageText = Resources.GetString("SmtLastPageText");
			grid.ShowHeader = true;
			grid.HeaderStyle.CssClass = sMObjectList.HeaderCssClass;
			grid.RowStyle.CssClass = sMObjectList.DetailCssClass;
			grid.AlternatingRowStyle.CssClass = sMObjectList.DetailCssClass;
			grid.ShowFooter = false;
			pagerSettings.Position = PagerPosition.Bottom;
			grid.Style.Add(HtmlTextWriterStyle.Overflow, "auto");
			grid.EmptyDataText = Resources.GetString("AssetPickerEmptyContainerText");
			grid.EmptyDataRowStyle.CssClass = "ms-assetpicker-emptydatatext";
			grid.CellSpacing = 0;
			grid.CellPadding = 5;
		}
	}

	protected virtual void initToolbar(Toolbar toolbar)
	{
		initToolbar(toolbar, includeItemButtons: true);
	}

	protected virtual void initToolbar(Toolbar toolbar, bool includeItemButtons)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		if (toolbar == null || toolbar.Initialized)
		{
			return;
		}
		SMObjectList sMObjectList = null;
		if (EnsureCachedObjectList(toolbar))
		{
			sMObjectList = base.CachedObjectListControl;
			toolbar.AddSpacerTable = false;
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(sMObjectList.SiteContext, sMObjectList.SmtContext);
			if (!objectSerializer.IsAtRoot)
			{
				int index = addUpButton(toolbar);
				ToolbarButton toolbarButton = toolbar.Items[index] as ToolbarButton;
				toolbarButton.AttachEvent("target", "");
			}
			addRefreshButton(toolbar);
			addActionMenuButton(toolbar, includeItemButtons);
			SPList val = null;
			val = ((!(objectSerializer.Type == "SPFolder")) ? objectSerializer.List : objectSerializer.Web.Lists[objectSerializer.Folder.ContainingDocumentLibrary]);
			if (val != null && ((int)val.BaseTemplate == 101 || (int)val.BaseTemplate == 109))
			{
				addUploadButton(toolbar, SmtUrlGenerator.GetListNewItemLink(objectSerializer));
			}
			SPPageContentManager.RegisterClientScriptBlock(toolbar.Page, typeof(AssetPickerBaseState), "g_APD_CurrentListUrl", "var g_APD_CurrentListUrl = '" + SPEncode.ScriptEncode(SmtUrlGenerator.GetNavLink(objectSerializer)) + "';");
			toolbar.Visible = sMObjectList.Visible;
			toolbar.Initialized = true;
		}
	}

	protected virtual int addActionMenuButton(Toolbar toolbar, bool includeItemButtons)
	{
		SMObjectList sMObjectList = null;
		if (EnsureCachedObjectList(toolbar))
		{
			sMObjectList = base.CachedObjectListControl;
			string smtContext = sMObjectList.SmtContext;
			string menuText = Resources.GetString("AssetPickerToolbarActionsMenuText");
			string text = Resources.GetString("AssetPickerToolbarActionsMenuText");
			ToolbarAssetPickerActions toolbarAssetPickerActions = new ToolbarAssetPickerActions(sMObjectList.ID + "Action", menuText, text, null, null, text, null, null, displayState: true, enabledState: true, smtContext, sMObjectList.UniqueID);
			toolbarAssetPickerActions.IncludeItemActions = includeItemButtons;
			return toolbar.Add(toolbarAssetPickerActions);
		}
		return -1;
	}

	protected virtual int addRefreshButton(Toolbar toolbar)
	{
		SMObjectList sMObjectList = null;
		if (EnsureCachedObjectList(toolbar))
		{
			sMObjectList = base.CachedObjectListControl;
		}
		string text = Resources.GetString("AssetPickerToolbarRefresh");
		ToolbarButton toolbarButton = new ToolbarButton("Refresh", string.Empty, text, null, CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/refresh.gif"), text, null, null, displayState: true, enabledState: true, ToolbarButton.TriState.None);
		if (sMObjectList == null)
		{
			toolbarButton.AttachEvent("onclick", "APD_RefreshCurrentList();");
		}
		else
		{
			toolbarButton.AttachEvent("onclick", sMObjectList.GetGotoCmdPostBackClientEvent(sMObjectList.SmtContext));
		}
		toolbarButton.AttachEvent("target", "");
		return toolbar.Add(toolbarButton);
	}

	protected virtual int addUploadButton(Toolbar toolbar, string uploadUrl)
	{
		string text = Resources.GetString("AssetPickerToolbarUploadButton");
		ToolbarButton toolbarButton = new ToolbarButton("Upload", text, text, null, CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/Upload.gif"), text, null, null, displayState: true, enabledState: true, ToolbarButton.TriState.None);
		toolbarButton.AttachEvent("onclick", "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(uploadUrl) + "','_blank');");
		toolbarButton.AttachEvent("target", "");
		toolbarButton.AttachEvent("href", "#");
		return toolbar.Add(toolbarButton);
	}

	protected virtual int addUpButton(Toolbar toolbar)
	{
		SMObjectList sMObjectList = null;
		if (EnsureCachedObjectList(toolbar))
		{
			sMObjectList = base.CachedObjectListControl;
			string text = "if(\"undefined\" != typeof(APD_RemoveFormQP)) APD_RemoveFormQP('MDWeb'); ";
			text += sMObjectList.Page.ClientScript.GetPostBackEventReference(sMObjectList, "Up" + sMObjectList.CtlIdSeparator + sMObjectList.SmtContext);
			string empty = string.Empty;
			string text2 = Resources.GetString("SMUpCmd");
			string accessKey = Resources.GetString("SmtOLUpButtonAccessKey");
			ToolbarButton toolbarButton = new ToolbarButton(sMObjectList.ID + "UpToParentButton", empty, text2, accessKey, CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/upfolder.gif"), text2, null, null, displayState: true, enabledState: true, ToolbarButton.TriState.None);
			toolbarButton.AttachEvent("onclick", text);
			return toolbar.Add(toolbarButton);
		}
		return -1;
	}
}
