using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyRoleEditPage : PolicyRolePage
{
	protected new void OnContextChange(object sender, EventArgs e)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected I8, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected I8, but got Unknown
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)base.Application))
		{
			return;
		}
		Guid value2;
		try
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "selectedItem", (SPRequestParameterSource)1);
			if (!value.HasValue)
			{
				value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "selectedItem");
			}
			value2 = value.Value;
		}
		catch
		{
			throw new InvalidOperationException();
		}
		SPPolicyRole byId = base.Application.PolicyRoles.GetById(value2);
		if (byId != null)
		{
			txtName.Text = SPHttpUtility.NoEncode(byId.Name);
			txtDescription.Text = SPHttpUtility.NoEncode(byId.Description);
			m_cpg.PermsMask64 = (ulong)(long)byId.GrantRightsMask;
			m_cpd.PermsMask64 = (ulong)(long)byId.DenyRightsMask;
			hdnRoleId.Value = SPHttpUtility.NoEncode(value2.ToString());
			((CheckBox)(object)chkSiteAdmin).Checked = byId.IsSiteAdmin;
			((CheckBox)(object)chkSiteAuditor).Checked = byId.IsSiteAuditor;
			return;
		}
		throw new InvalidOperationException();
	}

	protected override void InitPage()
	{
		string text = SPHttpUtility.HtmlEncode(GetResource("policyroleedit_PageTitle"));
		litPageTitle.Text = text;
		litTitleInTitleArea.Text = text;
	}
}
