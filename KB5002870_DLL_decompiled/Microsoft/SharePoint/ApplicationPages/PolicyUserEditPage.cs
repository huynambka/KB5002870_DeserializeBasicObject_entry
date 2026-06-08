using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyUserEditPage : PolicyUserPage
{
	protected new void OnContextChange(object sender, EventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)base.Application))
		{
			return;
		}
		linkMngPermPolicy.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(base.CleanRedir));
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "selectedIds", (SPRequestParameterSource)1);
		if (string.IsNullOrEmpty(value))
		{
			value = SPRequestParameterUtility.GetValue<string>(base.Request, "selectedIds");
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		if (value.Length > 10000)
		{
			throw new SPException(GetResource("policyuser_SizeLimitExceeded_ERR"));
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "zones", (SPRequestParameterSource)1);
		if (string.IsNullOrEmpty(value2))
		{
			value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "zones");
		}
		if (string.IsNullOrEmpty(value2))
		{
			return;
		}
		m_el = new EmailList(value, value2, true, 104857, true);
		bool visible = true;
		foreach (EmailListItem item in (ArrayList)(object)m_el)
		{
			EmailListItem val = item;
			SPPolicyCollection zonePolicyCollection = AdminUtil.GetZonePolicyCollection(val.ZoneName, base.Application);
			SPPolicy val2 = zonePolicyCollection[val.Input];
			if (val2 == null)
			{
				throw new InvalidOperationException();
			}
			val.Id = val.Input;
			val.DN = val2.DisplayName;
			val.EditableDN = true;
			if (!val.ZoneName.Equals("All"))
			{
				visible = false;
			}
		}
		((Control)(object)ifsSystem).Visible = visible;
		DisplayRoleList();
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "users", (SPRequestParameterSource)1);
		if (string.IsNullOrEmpty(value) || value.Length > 10000)
		{
			throw new InvalidOperationException();
		}
		m_el = new EmailList(value, false, 104857);
		if (!base.IsValid)
		{
			return;
		}
		List<Guid> selectedRoles = GetSelectedRoles();
		SPPolicyCollection val = null;
		foreach (EmailListItem item in (ArrayList)(object)m_el)
		{
			EmailListItem val2 = item;
			val = AdminUtil.GetZonePolicyCollection(val2.ZoneName, base.Application);
			if (val2.IsInvalidUser)
			{
				continue;
			}
			if (val2.EditableDN)
			{
				string text = SPRequestParameterUtility.GetValue<string>(base.Request, "DN" + val2.Index, (SPRequestParameterSource)1).Trim();
				if (string.IsNullOrEmpty(text) || text.Length > 255)
				{
					throw new InvalidOperationException();
				}
				val2.DN = text;
			}
			SPPolicy val3 = val[val2.Id];
			if (val3 == null)
			{
				throw new InvalidOperationException();
			}
			val3.DisplayName = val2.DN;
			foreach (SPPolicyRole policyRole in base.Application.PolicyRoles)
			{
				SPPolicyRole val4 = policyRole;
				if (selectedRoles.IndexOf(val4.Id) < 0 && val3.PolicyRoleBindings[val4] != null)
				{
					val3.PolicyRoleBindings.RemoveById(val4.Id);
					selectedRoles.Remove(val4.Id);
				}
			}
			if (((Control)(object)ifsSystem).Visible && !((CheckBox)(object)cbSystemUser).Checked)
			{
				val3.IsSystemUser = false;
			}
			foreach (Guid item2 in selectedRoles)
			{
				val3.PolicyRoleBindings.AddById(item2);
			}
			if (((Control)(object)ifsSystem).Visible && ((CheckBox)(object)cbSystemUser).Checked)
			{
				val3.IsSystemUser = true;
			}
		}
		((SPPersistedObject)base.Application).Update();
		SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl(base.CleanRedir), (SPRedirectFlags)1, Context);
	}
}
