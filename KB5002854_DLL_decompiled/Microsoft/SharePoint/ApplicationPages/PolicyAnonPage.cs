using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyAnonPage : DialogAdminPageBase
{
	protected ButtonSection btnsSaveCancel;

	protected Button btnSave;

	protected DropDownList ddlZoneSelector;

	protected HyperLink linkMngPermPolicy;

	protected InputFormSection ifsZone;

	protected InputFormSection ifsAnonPolicy;

	protected RadioButtonList radioAnonRights;

	protected WebApplicationSelector Selector;

	protected SPWebApplication m_Application;

	protected HtmlInputHidden hdnAnonModes;

	protected static char[] ITEM_DELIMITER = new char[1] { ' ' };

	private string CleanRedir => "/_admin/policy.aspx";

	public override string PageToRedirectOnOK => Selector.AppendWebApplicationIdToUrl(CleanRedir);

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

	public override string PageToRedirectOnCancel => Selector.AppendWebApplicationIdToUrl(CleanRedir);

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem)
		{
			linkMngPermPolicy.NavigateUrl = SPHttpUtility.NoEncode(CleanRedir);
			((Control)(object)ifsZone).Visible = false;
			((Control)(object)ifsAnonPolicy).Visible = false;
			((Control)(object)btnsSaveCancel).Visible = false;
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected I4, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected I4, but got Unknown
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)Application))
		{
			return;
		}
		linkMngPermPolicy.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(CleanRedir));
		((Control)(object)ifsZone).Visible = true;
		((Control)(object)ifsAnonPolicy).Visible = true;
		((Control)(object)btnsSaveCancel).Visible = true;
		ddlZoneSelector.Items.Clear();
		ddlZoneSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(GetResource("policy_AllZonesTitle")), "0"));
		int num = 1;
		foreach (SPUrlZone key in Application.IisSettings.Keys)
		{
			ddlZoneSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPAlternateUrl.GetZoneName(key)), num.ToString()));
			num++;
		}
		int length = Enum.GetValues(typeof(SPAnonymousPolicy)).Length;
		radioAnonRights.Items.Clear();
		ListItem listItem = null;
		for (num = 0; num < length; num++)
		{
			string text = ((object)(SPAnonymousPolicy)num).ToString();
			listItem = new ListItem(SPHttpUtility.NoEncode(GetResource("policyanon_Desc" + text)), SPHttpUtility.NoEncode(text));
			listItem.Attributes.Add("onclick", "modeChange(" + num + ");");
			radioAnonRights.Items.Add(listItem);
		}
		hdnAnonModes.Value = SPHttpUtility.NoEncode(string.Empty);
		bool flag = false;
		foreach (SPUrlZone key2 in Application.IisSettings.Keys)
		{
			if (Application.IisSettings[key2].AllowAnonymous)
			{
				flag = true;
				hdnAnonModes.Value += SPHttpUtility.NoEncode(((int)Application.ZonePolicies(key2).AnonymousPolicy).ToString() + ITEM_DELIMITER[0]);
			}
			else
			{
				hdnAnonModes.Value += SPHttpUtility.NoEncode("-" + ITEM_DELIMITER[0]);
			}
		}
		if (flag)
		{
			hdnAnonModes.Value = SPHttpUtility.NoEncode(((int)Application.Policies.AnonymousPolicy).ToString() + ITEM_DELIMITER[0] + hdnAnonModes.Value);
			return;
		}
		hdnAnonModes.Value = SPHttpUtility.NoEncode("-" + ITEM_DELIMITER[0] + hdnAnonModes.Value);
		ddlZoneSelector.Enabled = false;
		btnSave.Enabled = false;
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		string[] array = hdnAnonModes.Value.Split(ITEM_DELIMITER);
		Application.Policies.AnonymousPolicy = (SPAnonymousPolicy)Enum.Parse(typeof(SPAnonymousPolicy), array[0]);
		int num = 1;
		foreach (SPUrlZone key in Application.IisSettings.Keys)
		{
			string text = array[num++];
			if (!text.Equals("-"))
			{
				Application.ZonePolicies(key).AnonymousPolicy = (SPAnonymousPolicy)Enum.Parse(typeof(SPAnonymousPolicy), text);
			}
		}
		((SPPersistedObject)Application).Update();
		EndOperation();
	}
}
