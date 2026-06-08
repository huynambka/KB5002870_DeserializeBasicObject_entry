using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyPage : DialogAdminPageBase
{
	private const char ITEM_DELIMITER = ',';

	protected HtmlInputHidden hdnOperation;

	protected HtmlInputHidden hdnPrincipalsToDelete;

	protected HtmlInputHidden hdnZoneNames;

	protected HyperLink linkChgAnonAccess;

	protected HyperLink linkMngPolicyRoles;

	protected Repeater rptrPolicies;

	protected ToolBarButton idAddMembers;

	protected ToolBarButton idDelMembers;

	protected ToolBarButton idEditMembers;

	protected WebApplicationSelector Selector;

	protected GridView GvItems;

	protected string CleanAnon => "/_admin/policyanon.aspx";

	protected string CleanRoles => "/_admin/policyroles.aspx";

	protected string CleanPolicy => "/_admin/policy.aspx";

	protected string CleanUser => "/_admin/policyuser.aspx";

	protected string CleanUserEdit => "policyuseredit.aspx" + (base.IsPopUI ? "?IsDlg=1" : "");

	protected void OnContextChange(object sender, EventArgs e)
	{
		bool flag = (SPPersistedObject)null != (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		SetControlVisibility(flag);
		if (flag)
		{
			linkChgAnonAccess.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(CleanAnon));
			linkMngPolicyRoles.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(CleanRoles));
			((UserControl)(object)idAddMembers).Attributes.Add("rel", "sp_DialogLinkInternal");
			idAddMembers.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(CleanUser));
		}
	}

	private void SetControlVisibility(bool selectionExists)
	{
		((Control)(object)idAddMembers).Visible = selectionExists;
		((Control)(object)idDelMembers).Visible = selectionExists;
		((Control)(object)idEditMembers).Visible = selectionExists;
		GvItems.Visible = selectionExists;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!base.IsPostBack)
		{
			SetControlVisibility(selectionExists: false);
			linkMngPolicyRoles.NavigateUrl = CleanRoles;
			linkChgAnonAccess.NavigateUrl = CleanAnon;
		}
		((Control)(object)Selector).Visible = !base.IsPopUI;
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoadComplete(e);
		if (!base.IsPostBack || !((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null) || !hdnOperation.Value.Equals("delete") || string.IsNullOrEmpty(hdnPrincipalsToDelete.Value) || string.IsNullOrEmpty(hdnZoneNames.Value))
		{
			return;
		}
		if (hdnPrincipalsToDelete.Value.Length > 10000)
		{
			throw new SPException(GetResource("policy_TooManySelected"));
		}
		try
		{
			string[] array = hdnPrincipalsToDelete.Value.Split(',');
			string[] array2 = hdnZoneNames.Value.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				SPPolicyCollection zonePolicyCollection = AdminUtil.GetZonePolicyCollection(array2[i], ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
				zonePolicyCollection.Remove(array[i]);
			}
			((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Update();
			SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl(CleanPolicy), (SPRedirectFlags)1, Context);
		}
		catch
		{
			throw new InvalidOperationException();
		}
	}

	protected void BtnDone_Click(object sender, EventArgs e)
	{
		EndOperation(0);
	}
}
