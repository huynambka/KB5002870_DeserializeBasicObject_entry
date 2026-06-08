using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserEditPage : UserDisplayEditPageBase
{
	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x10000000000L);

	private Control FindControlRecursive(Control ctlRoot, string controlID)
	{
		if (ctlRoot == null || string.IsNullOrEmpty(controlID))
		{
			return null;
		}
		if (ctlRoot.ID == controlID)
		{
			return ctlRoot;
		}
		foreach (Control control2 in ctlRoot.Controls)
		{
			Control control = FindControlRecursive(control2, controlID);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).Minimized = false;
			((Ribbon)(object)current).SetInitialTabId("Ribbon.Read", "WSSRTE");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read", "WSSRTE");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.EditingTools.CPInsert", "WSSRTE");
			((Ribbon)(object)current).MakeContextualGroupInitiallyVisible("Ribbon.EditingTools", "WSSRTE");
		}
		Control ctlRoot = FindControlRecursive((Control)(object)this, "toolBarTbltop");
		Control control = FindControlRecursive(ctlRoot, "diidIOGoBack");
		if (control != null)
		{
			control.Focus();
			((Page)(object)this).Form.DefaultFocus = control.UniqueID;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPListItem listItem = UserListForm.ListItem;
		SPContentTypeId val = (SPContentTypeId)((SPItem)listItem)["ContentTypeId"];
		SPContentTypeId sharePointGroup = SPBuiltInContentTypeId.SharePointGroup;
		if (((SPContentTypeId)(ref sharePointGroup)).IsParentOf(val))
		{
			string text = "editgrp.aspx?Group=" + SPHttpUtility.UrlKeyValueEncode((string)((SPItem)listItem)["Name"]);
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion > 3 && current != null)
		{
			((Control)(object)current).Visible = true;
		}
	}
}
