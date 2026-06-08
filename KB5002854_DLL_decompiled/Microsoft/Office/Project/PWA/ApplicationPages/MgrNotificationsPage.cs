using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class MgrNotificationsPage : NotificationPage
{
	protected bool showEngagementParts;

	protected Button idSaveBtn;

	protected Button idSaveBtn2;

	protected Button idCancelBtn;

	protected Button idCancelBtn2;

	protected HtmlInputCheckBox idCBAlert1;

	protected HtmlInputCheckBox idCBAlert2;

	protected HtmlInputCheckBox idCBAlert3;

	protected HtmlInputCheckBox idCBSRAlert1;

	protected ListBox idFreqPeriodList1;

	protected ListBox idFreqPeriodList2;

	protected ListBox idFreqPeriodList3;

	protected ListBox idFreqPeriodList4;

	protected ListBox idEngagementFreqPeriodList1;

	protected ListBox idSRFreqPeriodList1;

	protected ListBox idSRFreqPeriodList2;

	protected ListBox idSRFreqPeriodList3;

	protected ListBox idFreqValueList4;

	protected ListBox idEngagementFreqValueList1;

	protected ListBox idSRFreqValueList3;

	protected HtmlInputCheckBox idCBReminder1;

	protected HtmlInputCheckBox idCBReminder2;

	protected HtmlInputCheckBox idCBReminder3;

	protected HtmlInputCheckBox idCBReminder4;

	protected HtmlInputCheckBox idCBEngagementReminder1;

	protected HtmlInputCheckBox idCBSRReminder1;

	protected HtmlInputCheckBox idCBSRReminder2;

	protected HtmlInputCheckBox idCBSRReminder3;

	protected HtmlInputText idFreqValueText1;

	protected HtmlInputText idFreqValueText2;

	protected HtmlInputText idFreqValueText3;

	protected HtmlInputText idSRFreqValueText1;

	protected HtmlInputText idSRFreqValueText2;

	protected HtmlInputRadioButton rbEmailMe1;

	protected HtmlInputRadioButton rbEmailRes1;

	protected HtmlInputRadioButton rbEmailBoth1;

	protected HtmlInputRadioButton rbEmailMe2;

	protected HtmlInputRadioButton rbEmailRes2;

	protected HtmlInputRadioButton rbEmailBoth2;

	protected HtmlInputRadioButton rbEmailMe3;

	protected HtmlInputRadioButton rbEmailRes3;

	protected HtmlInputRadioButton rbEmailBoth3;

	protected HtmlInputRadioButton rbSREmailMe1;

	protected HtmlInputRadioButton rbSREmailRes1;

	protected HtmlInputRadioButton rbSREmailBoth1;

	protected HtmlInputRadioButton rbSREmailMe2;

	protected HtmlInputRadioButton rbSREmailRes2;

	protected HtmlInputRadioButton rbSREmailBoth2;

	private List<GuidCtrlMap> GuidControlMap;

	private AlertSubscriptionInfoDataSet dsAlertSub;

	private ReminderSubscriptionInfoDataSet dsReminderSub;

	private bool fError;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.MgrNotification;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		try
		{
			PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MGRNOTIFICATION");
			if (!((Control)(object)this).Page.IsPostBack)
			{
				InitControls();
				GetSubscriptionData();
				SetControlValues();
				AddClientIdRefs();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1635087977u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, PJUtility.FormatString("PJWebPage_OnLoad on mgr_notification.aspx.cs failed. Error: {0}.", ex.GetStringForULS()));
			throw;
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("MgrNotifications");
	}

	protected void InitControls()
	{
		idSaveBtn.AccessKey = "S";
		idSaveBtn2.AccessKey = "S";
		idCancelBtn.AccessKey = "C";
		idCancelBtn2.AccessKey = "C";
		InitEmailAddressLabel();
		InitComboLists();
		NotificationPage.InitCombo(listTimeChoices, idFreqPeriodList1);
		NotificationPage.InitCombo(listTimeChoices, idFreqPeriodList2);
		NotificationPage.InitCombo(listTimeChoices, idFreqPeriodList3);
		NotificationPage.InitCombo(listTimeChoices, idSRFreqPeriodList1);
		NotificationPage.InitCombo(listTimeChoices, idSRFreqPeriodList2);
		NotificationPage.InitCombo(listTimeChoicesSingular, idFreqPeriodList4);
		NotificationPage.InitCombo(listTimeChoicesSingular, idEngagementFreqPeriodList1);
		NotificationPage.InitCombo(listTimeChoicesSingular, idSRFreqPeriodList3);
		NotificationPage.InitCombo(listFreqValues, idFreqValueList4);
		NotificationPage.InitCombo(listFreqValues, idEngagementFreqValueList1);
		NotificationPage.InitCombo(listFreqValues, idSRFreqValueList3);
		InitControlArray();
		InitLanguageList();
	}

	protected void InitControlArray()
	{
		GuidControlMap = new List<GuidCtrlMap>();
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidBeforeTheirTasksAreDue, idCBReminder1, idFreqPeriodList1, idFreqValueText1, null, rbEmailMe1, rbEmailRes1, rbEmailBoth1));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidAfterTheirTasksAreOverdue, idCBReminder2, idFreqPeriodList2, idFreqValueText2, null, rbEmailMe2, rbEmailRes2, rbEmailBoth2));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidAfterTheirTasksStartedButHaveNoWork, idCBReminder3, idFreqPeriodList3, idFreqValueText3, null, rbEmailMe3, rbEmailRes3, rbEmailBoth3));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidAfterTheirTasksAreOverdueUntilComplete, idCBReminder4, idFreqPeriodList4, null, idFreqValueList4, rbEmailMe2, rbEmailRes2, rbEmailBoth2));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidResourceEngagementRequest, idCBEngagementReminder1, idEngagementFreqPeriodList1, null, idEngagementFreqValueList1, null, null, null));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidBeforeTheirStatusReportsAreDue, idCBSRReminder1, idSRFreqPeriodList1, idSRFreqValueText1, null, rbSREmailMe1, rbSREmailRes1, rbSREmailBoth1));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidAfterTheirStatusReportsAreOverdue, idCBSRReminder2, idSRFreqPeriodList2, idSRFreqValueText2, null, rbSREmailMe2, rbSREmailRes2, rbSREmailBoth2));
		GuidControlMap.Add(new GuidCtrlMap(Notification.ReminderUidAfterTheirStatusReportsAreOverdueUntilComplete, idCBSRReminder3, idSRFreqPeriodList3, null, idSRFreqValueList3, rbSREmailMe2, rbSREmailRes2, rbSREmailBoth2));
		showEngagementParts = base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
	}

	protected void GetSubscriptionData()
	{
		try
		{
			dsAlertSub = base.PjContext.PSI.NotificationsWebService.ReadAlertSubscriptions();
			dsReminderSub = base.PjContext.PSI.NotificationsWebService.ReadReminderSubscriptions();
			fError = false;
		}
		catch (Exception)
		{
			fError = true;
		}
	}

	protected void AddClientIdRefs()
	{
		AddClientIDReference(idCBSRAlert1);
		AddClientIDReference(idCBReminder1);
		AddClientIDReference(idCBReminder2);
		AddClientIDReference(idCBReminder3);
		AddClientIDReference(idCBReminder4);
		AddClientIDReference(idFreqPeriodList1);
		AddClientIDReference(idFreqPeriodList2);
		AddClientIDReference(idFreqPeriodList3);
		AddClientIDReference(idFreqPeriodList4);
		AddClientIDReference(idFreqValueList4);
		AddClientIDReference(idCBEngagementReminder1);
		AddClientIDReference(idEngagementFreqPeriodList1);
		AddClientIDReference(idEngagementFreqValueList1);
		AddClientIDReference(idCBSRReminder1);
		AddClientIDReference(idCBSRReminder2);
		AddClientIDReference(idCBSRReminder3);
		AddClientIDReference(idSRFreqPeriodList1);
		AddClientIDReference(idSRFreqPeriodList2);
		AddClientIDReference(idSRFreqPeriodList3);
		AddClientIDReference(idSRFreqValueList3);
		AddClientIDReference(idFreqValueText1);
		AddClientIDReference(idFreqValueText2);
		AddClientIDReference(idFreqValueText3);
		AddClientIDReference(idSRFreqValueText1);
		AddClientIDReference(idSRFreqValueText2);
		AddClientIDReference(rbEmailMe1);
		AddClientIDReference(rbEmailRes1);
		AddClientIDReference(rbEmailBoth1);
		AddClientIDReference(rbEmailMe2);
		AddClientIDReference(rbEmailRes2);
		AddClientIDReference(rbEmailBoth2);
		AddClientIDReference(rbEmailMe3);
		AddClientIDReference(rbEmailRes3);
		AddClientIDReference(rbEmailBoth3);
		AddClientIDReference(rbSREmailMe1);
		AddClientIDReference(rbSREmailRes1);
		AddClientIDReference(rbSREmailBoth1);
		AddClientIDReference(rbSREmailMe2);
		AddClientIDReference(rbSREmailRes2);
		AddClientIDReference(rbSREmailBoth2);
	}

	protected void SetControlValues()
	{
		if (fError)
		{
			return;
		}
		GuidCtrlMap.ApplyToRows(GuidControlMap, dsReminderSub, LoadOneMgrReminderData);
		foreach (AlertSubscriptionInfoDataSet.AlertSubscriptionInfoRow row in dsAlertSub.AlertSubscriptionInfo.Rows)
		{
			if (row.AlertUID == Notification.AlertUidResourceSubmitsNewTask)
			{
				NotificationPage.LoadOneAlertData(row, idCBAlert1);
			}
			else if (row.AlertUID == Notification.AlertUidTaskDelegationRequest)
			{
				NotificationPage.LoadOneAlertData(row, idCBAlert2);
			}
			else if (row.AlertUID == Notification.AlertUidResourceUpdatesAssignment)
			{
				NotificationPage.LoadOneAlertData(row, idCBAlert3);
			}
			else if (row.AlertUID == Notification.AlertUidResourceSubmitsStatusReport)
			{
				NotificationPage.LoadOneAlertData(row, idCBSRAlert1);
			}
		}
		GetResourceEmailLanguage();
	}

	private static void LoadOneMgrReminderData(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow drReminder, GuidCtrlMap guidCtrlMap)
	{
		if (drReminder.IsSubscribed)
		{
			guidCtrlMap.chkReminderStatus.Checked = drReminder.IsSubscribed;
			guidCtrlMap.lstRemFreqPeriod.SelectedValue = drReminder.FrequencyPeriod.ToString(CultureInfo.InvariantCulture);
			if (guidCtrlMap.txtRemFreqValue != null)
			{
				guidCtrlMap.txtRemFreqValue.Value = drReminder.FrequencyValue.ToString(CultureInfo.InvariantCulture);
			}
			else if (guidCtrlMap.lstRemFreqValue != null)
			{
				guidCtrlMap.lstRemFreqValue.SelectedValue = drReminder.FrequencyValue.ToString(CultureInfo.InvariantCulture);
			}
			switch (drReminder.RecipientType)
			{
			case 0:
				if (guidCtrlMap.rbEmailSelf != null)
				{
					guidCtrlMap.rbEmailSelf.Checked = true;
				}
				break;
			case 1:
				if (guidCtrlMap.rbEmailResources != null)
				{
					guidCtrlMap.rbEmailResources.Checked = true;
				}
				break;
			case 2:
				if (guidCtrlMap.rbEmailBoth != null)
				{
					guidCtrlMap.rbEmailBoth.Checked = true;
				}
				break;
			}
		}
		else if (guidCtrlMap.rbEmailSelf != null)
		{
			guidCtrlMap.rbEmailSelf.Checked = true;
		}
	}

	protected void SaveBtn_OnClick(object sender, EventArgs e)
	{
		try
		{
			SaveAlertSettings();
			SaveReminderSettings();
			SaveEmailLanguage();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1635087978u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, PJUtility.FormatString("SaveBtn_OnClick on mgr_notification.aspx.cs failed. Error: {0}.", ex.GetStringForULS()));
			throw;
		}
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
	}

	private void SaveReminderSettings()
	{
		if (GuidControlMap == null)
		{
			InitControlArray();
		}
		ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = base.PjContext.PSI.NotificationsWebService.ReadReminderSubscriptions();
		GuidCtrlMap.ApplyToRows(GuidControlMap, reminderSubscriptionInfoDataSet, SetOneMgrReminderData);
		base.PjContext.PSI.NotificationsWebService.UpdateReminderSubscriptions(reminderSubscriptionInfoDataSet);
	}

	private void SetOneMgrReminderData(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow drReminder, GuidCtrlMap guidCtrlMap)
	{
		drReminder.IsSubscribed = guidCtrlMap.chkReminderStatus.Checked;
		if (drReminder.IsSubscribed)
		{
			drReminder.FrequencyPeriod = Convert.ToInt32(guidCtrlMap.lstRemFreqPeriod.SelectedValue);
			if (guidCtrlMap.txtRemFreqValue != null)
			{
				drReminder.FrequencyValue = Convert.ToInt32(guidCtrlMap.txtRemFreqValue.Value);
			}
			else if (guidCtrlMap.lstRemFreqValue != null)
			{
				drReminder.FrequencyValue = Convert.ToInt32(guidCtrlMap.lstRemFreqValue.SelectedValue);
			}
			drReminder.RecipientType = ((guidCtrlMap.rbEmailSelf != null && !guidCtrlMap.rbEmailSelf.Checked) ? ((guidCtrlMap.rbEmailResources != null && guidCtrlMap.rbEmailResources.Checked) ? 1 : 2) : 0);
		}
	}

	private void StoreOneAlertSetting(AlertSubscriptionInfoDataSet dsAlertSubscription, Guid guidAlert, HtmlInputCheckBox chkAlert)
	{
		AlertSubscriptionInfoDataSet.AlertSubscriptionInfoRow alertSubscriptionInfoRow = dsAlertSubscription.AlertSubscriptionInfo.NewAlertSubscriptionInfoRow();
		alertSubscriptionInfoRow.AlertUID = guidAlert;
		alertSubscriptionInfoRow.IsSubscribed = chkAlert.Checked;
		dsAlertSubscription.AlertSubscriptionInfo.AddAlertSubscriptionInfoRow(alertSubscriptionInfoRow);
	}

	private void SaveAlertSettings()
	{
		AlertSubscriptionInfoDataSet alertSubscriptionInfoDataSet = new AlertSubscriptionInfoDataSet();
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidResourceSubmitsNewTask, idCBAlert1);
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidTaskDelegationRequest, idCBAlert2);
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidResourceUpdatesAssignment, idCBAlert3);
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidResourceSubmitsStatusReport, idCBSRAlert1);
		base.PjContext.PSI.NotificationsWebService.UpdateAlertSubscriptions(alertSubscriptionInfoDataSet);
	}
}
