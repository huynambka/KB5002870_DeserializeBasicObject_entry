using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SubEditPage : SubNewEditBasePage
{
	protected EncodedLiteral LabelPageTitle;

	protected Label LabelErrorMessage;

	protected RadioButton rdo_EmailDC;

	protected EncodedLiteral elEmailAddr;

	protected RadioButton rdo_SmsDC;

	protected InputFormTextBox tbMobileAddr;

	protected CheckBox cbSendUrlInSms;

	protected RadioButtonList RadioBtnEventType;

	protected RadioButtonList RadioBtnAlertFreq;

	protected Button BtnModifyAlerttop;

	protected Button BtnModifyAlert;

	protected TextBox TextTitle;

	protected PlaceHolder PanelTitle;

	protected PlaceHolder PanelFilters;

	protected PlaceHolder PanelFrequency;

	protected PlaceHolder PanelFrequencyTime;

	protected PlaceHolder PanelListViewFilters;

	protected RadioButtonList RadioBtnAlertFilter;

	protected PlaceHolder PanelEventTypes;

	protected DropDownList DdlView;

	protected override string PageName => "SubEdit.aspx";

	protected override bool IsEditEnabled
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Web.UIVersion >= 15 && m_List != null)
			{
				return !m_List.HasExternalDataSource;
			}
			return true;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack || ((Control)(object)this).ViewState["ATName"] == null)
		{
			InitForm(fSubNew: false, LabelPageTitle, null, rdo_EmailDC, elEmailAddr, rdo_SmsDC, (TextBox)(object)tbMobileAddr, cbSendUrlInSms, RadioBtnEventType, RadioBtnAlertFreq, RadioBtnAlertFilter, PanelEventTypes, PanelFilters, PanelFrequency, PanelFrequencyTime, PanelListViewFilters, TextTitle, DdlView);
			return;
		}
		string strAlertTemplateName = string.Empty;
		ProcessQueryString(out var _, out var _, out var _, out var _, out var _, out strAlertTemplateName, out var _);
	}

	protected void BtnModifyAlert_Click(object sender, EventArgs e)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPUser currentUser = contextWeb.CurrentUser;
		string strAlertTemplateName = string.Empty;
		ProcessQueryString(out var strSubId, out var _, out var _, out var _, out var _, out strAlertTemplateName, out var _);
		SPAlertCollection alerts = currentUser.Alerts;
		SPAlert val = alerts[new Guid(strSubId)];
		_ = m_List;
		val.AlwaysNotify = SPUtility.StsCompareStrings(hdnAlwaysNotify.Value, "True");
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		SPAlertDeliveryChannels deliveryChannels = (SPAlertDeliveryChannels)1;
		if (rdo_EmailDC.Checked)
		{
			if (string.IsNullOrEmpty(contextWeb.CurrentUser.Email))
			{
				list.Add(((SPPrincipal)contextWeb.CurrentUser).Name);
			}
			deliveryChannels = (SPAlertDeliveryChannels)1;
		}
		string empty = string.Empty;
		if (rdo_SmsDC.Checked)
		{
			SetMobile(contextWeb, currentUser, ((TextBox)(object)tbMobileAddr).Text.Trim());
			empty = GetMobile(contextWeb, currentUser);
			if (string.IsNullOrEmpty(empty))
			{
				list2.Add(((SPPrincipal)currentUser).Name);
			}
			deliveryChannels = (SPAlertDeliveryChannels)2;
		}
		SetAlertProperties(val, contextWeb, m_List, strAlertTemplateName, deliveryChannels, cbSendUrlInSms, RadioBtnEventType, RadioBtnAlertFreq, RadioBtnAlertFilter, TextTitle, DdlView);
		if (list.Count != 0 || list2.Count != 0)
		{
			ReportMissingAddresses(list, list2, isMe: true);
		}
		else
		{
			SPUtility.Redirect("MySubs.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	protected void BtnDeleteAlert_Click(object sender, EventArgs e)
	{
		string strAlertTemplateName = string.Empty;
		ProcessQueryString(out var strSubId, out var _, out var _, out var _, out var _, out strAlertTemplateName, out var _);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPAlertCollection alerts = contextWeb.CurrentUser.Alerts;
		alerts.Delete(new Guid(strSubId));
		SPUtility.Redirect("MySubs.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected override void DisableControls()
	{
		base.DisableControls();
		BtnModifyAlerttop.Enabled = false;
		BtnModifyAlert.Enabled = false;
		rdo_EmailDC.Enabled = false;
		rdo_SmsDC.Enabled = false;
		cbSendUrlInSms.Enabled = false;
		RadioBtnEventType.Enabled = false;
		RadioBtnAlertFreq.Enabled = false;
		RadioBtnAlertFilter.Enabled = false;
		TextTitle.Enabled = false;
		DdlView.Enabled = false;
		DdlWeekDay.Enabled = false;
		DdlHour.Enabled = false;
	}
}
