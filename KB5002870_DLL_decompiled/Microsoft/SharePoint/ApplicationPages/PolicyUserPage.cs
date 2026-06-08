using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyUserPage : DialogAdminPageBase
{
	protected const int MAX_EMAIL_LIST_SIZE = 104857;

	protected CheckBoxList cblRoles;

	protected HtmlGenericControl spnRoleList;

	protected HtmlGenericControl spnRoleNotSelected;

	protected HtmlGenericControl spnRolesAbsent;

	protected HyperLink linkMngPermPolicy;

	protected HyperLink diidMngPolicyRoles;

	internal EmailList m_el;

	protected Label lblSelectedZone;

	protected PeopleEditor PickerUsers;

	protected InputFormSection idWebApplicationSelectorSection;

	protected InputFormSection ifsZone;

	protected InputFormSection ifsSelectedZone;

	protected InputFormSection ifsUsers;

	protected InputFormSection ifsRoles;

	protected InputFormSection ifsSystem;

	protected ButtonSection btnsPageOne;

	protected ButtonSection btnsPageTwo;

	protected Button btnNext;

	protected Button btnFinish;

	protected WebApplicationSelector Selector;

	protected SPWebApplication m_Application;

	protected DropDownList ddlZoneSelector;

	protected InputFormCheckBox cbSystemUser;

	protected bool m_WindowsAuthenticationMode = true;

	protected static char[] ITEM_DELIMITER = new char[1] { ',' };

	internal string CleanRedir => "/_admin/policy.aspx";

	internal string CleanPolyUser => "/_admin/policyuser.aspx";

	internal string CleanPolicyRoles => "/_admin/policyroles.aspx";

	public override string PageToRedirectOnCancel => Selector.AppendWebApplicationIdToUrl(CleanRedir);

	protected new SPWebApplication Application
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_Application)
			{
				m_Application = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
			}
			return m_Application;
		}
	}

	protected EmailList EmailList => m_el;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "WebApplicationId", (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value))
			{
				((ContextSelector<SPWebApplication>)(object)Selector).CurrentId = value;
			}
		}
		linkMngPermPolicy.NavigateUrl = CleanRedir;
	}

	protected void BtnNext_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl(CleanPolyUser) + "&zone=" + SPHttpUtility.UrlKeyValueEncode(ddlZoneSelector.SelectedItem.Value), (SPRedirectFlags)1, Context);
	}

	protected void BtnBack_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl(CleanPolyUser), (SPRedirectFlags)1, Context);
	}

	protected void BtnFinish_Click(object sender, EventArgs e)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		string zoneName = (string)ViewState["zone"];
		SPPolicyCollection val = null;
		val = AdminUtil.GetZonePolicyCollection(zoneName, Application);
		List<Guid> selectedRoles = GetSelectedRoles();
		foreach (PickerEntity resolvedEntity in ((EntityEditor)PickerUsers).ResolvedEntities)
		{
			PickerEntity val2 = resolvedEntity;
			SPPolicy val3 = val.Add(val2.Key, val2.DisplayText);
			foreach (Guid item in selectedRoles)
			{
				val3.PolicyRoleBindings.AddById(item);
			}
			if (((Control)(object)ifsSystem).Visible)
			{
				val3.IsSystemUser = ((CheckBox)(object)cbSystemUser).Checked;
			}
		}
		((SPPersistedObject)Application).Update();
		SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl(CleanRedir), (SPRedirectFlags)1, Context);
	}

	protected void ShowHideControls(bool firstPage, bool isAllZone)
	{
		((Control)(object)ifsZone).Visible = firstPage;
		((Control)(object)btnsPageOne).Visible = firstPage;
		((Control)(object)ifsRoles).Visible = !firstPage;
		((Control)(object)ifsUsers).Visible = !firstPage;
		((Control)(object)ifsSystem).Visible = !firstPage && isAllZone;
		((Control)(object)ifsSelectedZone).Visible = !firstPage;
		((Control)(object)btnsPageTwo).Visible = !firstPage;
		((ContextSelector<SPWebApplication>)(object)Selector).AllowChange = firstPage;
		if (!firstPage)
		{
			idWebApplicationSelectorSection.Description = string.Empty;
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!((SPPersistedObject)(object)Application != (SPPersistedObject)null))
		{
			return;
		}
		linkMngPermPolicy.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(CleanRedir));
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "zone");
		SPPolicyCollection val = null;
		if (!string.IsNullOrEmpty(value))
		{
			val = AdminUtil.GetZonePolicyCollection(value, Application);
		}
		if (val == null)
		{
			ShowHideControls(firstPage: true, isAllZone: false);
			ddlZoneSelector.Items.Clear();
			ddlZoneSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(GetResource("policy_AllZonesTitle")), SPHttpUtility.NoEncode("All")));
			foreach (SPUrlZone key in Application.IisSettings.Keys)
			{
				ddlZoneSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPAlternateUrl.GetZoneName(key)), SPHttpUtility.NoEncode(((object)key).ToString())));
			}
			ddlZoneSelector.Items[0].Selected = true;
			return;
		}
		PickerUsers.WebApplicationId = ((SPPersistedObject)Application).Id;
		ShowHideControls(firstPage: false, value.Equals("All"));
		ViewState["zone"] = value;
		if (!value.Equals("All"))
		{
			PickerUsers.UrlZone = (SPUrlZone)Enum.Parse(typeof(SPUrlZone), value);
		}
		else
		{
			PickerUsers.AllUrlZones = true;
		}
		if (val.AuthenticationMode != AuthenticationMode.Windows)
		{
			m_WindowsAuthenticationMode = false;
		}
		lblSelectedZone.Text = SPHttpUtility.HtmlEncode(GetZoneName(value));
		DisplayRoleList();
	}

	protected void DisplayRoleList()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		SPPolicyRoleCollection policyRoles = Application.PolicyRoles;
		if (policyRoles.Count > 0)
		{
			ListItem listItem = null;
			SPPolicy val = null;
			cblRoles.Items.Clear();
			if (m_el != null && ((ArrayList)(object)m_el).Count == 1)
			{
				SPPolicyCollection zonePolicyCollection = AdminUtil.GetZonePolicyCollection(((EmailListItem)((ArrayList)(object)m_el)[0]).ZoneName, Application);
				val = zonePolicyCollection[((EmailListItem)((ArrayList)(object)m_el)[0]).Input];
				if (((Control)(object)ifsSystem).Visible)
				{
					((CheckBox)(object)cbSystemUser).Checked = val.IsSystemUser;
				}
			}
			foreach (SPPolicyRole item in policyRoles)
			{
				SPPolicyRole val2 = item;
				listItem = new ListItem(SPHttpUtility.NoEncode(val2.Name + " - " + val2.Description), SPHttpUtility.NoEncode((object)val2.Id));
				if (val != null && val.PolicyRoleBindings[val2] != null)
				{
					listItem.Selected = true;
				}
				cblRoles.Items.Add(listItem);
			}
			spnRoleList.Visible = true;
		}
		else
		{
			diidMngPolicyRoles.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(CleanPolicyRoles));
			spnRolesAbsent.Visible = true;
		}
	}

	protected List<Guid> GetSelectedRoles()
	{
		List<Guid> list = null;
		list = new List<Guid>();
		foreach (ListItem item in cblRoles.Items)
		{
			try
			{
				if (item.Selected)
				{
					list.Add(new Guid(item.Value));
				}
			}
			catch
			{
				throw new InvalidOperationException();
			}
		}
		if (list.Count == 0)
		{
			throw new InvalidOperationException();
		}
		return list;
	}

	protected string GetZoneName(string zoneName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (zoneName.Equals("All"))
		{
			return GetResource("policy_AllZonesTitle");
		}
		return SPAlternateUrl.GetZoneName((SPUrlZone)Enum.Parse(typeof(SPUrlZone), zoneName));
	}
}
