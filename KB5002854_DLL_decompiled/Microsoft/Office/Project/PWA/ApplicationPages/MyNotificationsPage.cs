using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class MyNotificationsPage : NotificationPage
{
	protected Button idSaveBtn;

	protected Button idSaveBtn2;

	protected Button idCancelBtn;

	protected Button idCancelBtn2;

	protected AlertSubscriptionInfoDataSet dsAlertSub;

	protected ReminderSubscriptionInfoDataSet dsReminderSub;

	protected bool fError;

	protected HtmlInputCheckBox idCBAlert1;

	protected HtmlInputCheckBox idCBAlert3;

	protected HtmlInputCheckBox idCBSRAlert1;

	protected HtmlInputCheckBox idCBQJFailedAlert1;

	protected HtmlInputCheckBox idCBReminder1;

	protected HtmlInputCheckBox idCBReminder2;

	protected HtmlInputCheckBox idCBReminder3;

	protected HtmlInputCheckBox idCBReminder4;

	protected HtmlInputCheckBox idCBReminder5;

	protected HtmlInputCheckBox idCBReminder6;

	protected HtmlInputCheckBox idCBSRReminder1;

	protected HtmlInputCheckBox idCBSRReminder2;

	protected HtmlInputCheckBox idCBSRReminder3;

	protected HtmlInputCheckBox idCBSRReminder4;

	protected ListBox idReminderTimeChoice1;

	protected ListBox idReminderTimeChoice2;

	protected ListBox idReminderTimeChoice3;

	protected ListBox idReminderTimeChoice4;

	protected ListBox idReminderTimeChoice5;

	protected ListBox idReminderTimeChoice6;

	protected ListBox idSRReminderTimeChoice1;

	protected ListBox idSRReminderTimeChoice2;

	protected ListBox idSRReminderTimeChoice3;

	protected ListBox idSRReminderTimeChoice4;

	protected HtmlInputText idFreqValueText1;

	protected HtmlInputText idFreqValueText2;

	protected HtmlInputText idFreqValueText4;

	protected HtmlInputText idSRFreqValueText1;

	protected HtmlInputText idSRFreqValueText2;

	protected ListBox idRemFreqValue1;

	protected ListBox idRemFreqValue2;

	protected ListBox idRemFreqValue3;

	protected ListBox idSRRemFreqValue1;

	protected ListBox idSRRemFreqValue2;

	private GuidCls[] GuidControlMap;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		try
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SELFNOTIFICATION");
				InitControls();
				GetSubscriptionData();
				SetControlValues();
				AddClientIdReferences();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1635087979u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, PJUtility.FormatString("PJWebPage_OnLoad on self_notification.aspx.cs failed. Error: {0}.", ex.GetStringForULS()));
			throw;
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("SelfNotification");
	}

	private void AddClientIdReferences()
	{
		AddClientIDReference(idCBAlert1);
		AddClientIDReference(idCBAlert3);
		AddClientIDReference(idCBSRAlert1);
		AddClientIDReference(idCBReminder1);
		AddClientIDReference(idCBReminder2);
		AddClientIDReference(idCBReminder3);
		AddClientIDReference(idCBReminder4);
		AddClientIDReference(idRemFreqValue1);
		AddClientIDReference(idReminderTimeChoice1);
		AddClientIDReference(idReminderTimeChoice2);
		AddClientIDReference(idReminderTimeChoice3);
		AddClientIDReference(idReminderTimeChoice4);
		AddClientIDReference(idReminderTimeChoice5);
		AddClientIDReference(idCBReminder5);
		AddClientIDReference(idCBReminder6);
		AddClientIDReference(idRemFreqValue2);
		AddClientIDReference(idRemFreqValue3);
		AddClientIDReference(idReminderTimeChoice6);
		AddClientIDReference(idCBSRReminder1);
		AddClientIDReference(idCBSRReminder2);
		AddClientIDReference(idCBSRReminder3);
		AddClientIDReference(idCBSRReminder4);
		AddClientIDReference(idSRRemFreqValue1);
		AddClientIDReference(idSRRemFreqValue2);
		AddClientIDReference(idSRReminderTimeChoice1);
		AddClientIDReference(idSRReminderTimeChoice2);
		AddClientIDReference(idSRReminderTimeChoice3);
		AddClientIDReference(idSRReminderTimeChoice4);
		AddClientIDReference(idFreqValueText1);
		AddClientIDReference(idFreqValueText2);
		AddClientIDReference(idFreqValueText4);
		AddClientIDReference(idSRFreqValueText1);
		AddClientIDReference(idSRFreqValueText2);
		AddClientIDReference(idCBQJFailedAlert1);
	}

	private static void LoadOneSelfReminderData(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow drReminder, GuidCls guidCls)
	{
		if (drReminder == null)
		{
			throw new ArgumentNullException("drReminder");
		}
		if (guidCls == null)
		{
			throw new ArgumentNullException("guidCls");
		}
		if (drReminder.IsSubscribed)
		{
			guidCls.chkReminderStatus.Checked = drReminder.IsSubscribed;
			guidCls.lstRemFreqPeriod.SelectedValue = drReminder.FrequencyPeriod.ToString(CultureInfo.InvariantCulture);
			if (guidCls.txtRemFreqValue != null)
			{
				guidCls.txtRemFreqValue.Value = drReminder.FrequencyValue.ToString(CultureInfo.InvariantCulture);
			}
			else if (guidCls.lstRemFreqValue != null)
			{
				guidCls.lstRemFreqValue.SelectedValue = drReminder.FrequencyValue.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	protected void SetControlValues()
	{
		if (fError)
		{
			return;
		}
		GuidCls.ApplyToRows(GuidControlMap, dsReminderSub, LoadOneSelfReminderData);
		foreach (AlertSubscriptionInfoDataSet.AlertSubscriptionInfoRow row in dsAlertSub.AlertSubscriptionInfo.Rows)
		{
			if (row.AlertUID == Notification.AlertUidNewTaskAssignment)
			{
				NotificationPage.LoadOneAlertData(row, idCBAlert1);
			}
			else if (row.AlertUID == Notification.AlertUidAssignmentModified)
			{
				NotificationPage.LoadOneAlertData(row, idCBAlert3);
			}
			else if (row.AlertUID == Notification.AlertUidStatusReportRequestChanged)
			{
				NotificationPage.LoadOneAlertData(row, idCBSRAlert1);
			}
			else if (row.AlertUID == Notification.AlertUidQueueJobFailed)
			{
				NotificationPage.LoadOneAlertData(row, idCBQJFailedAlert1);
			}
		}
		GetResourceEmailLanguage();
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

	protected void InitControls()
	{
		idSaveBtn.AccessKey = "S";
		idSaveBtn2.AccessKey = "S";
		idCancelBtn.AccessKey = "C";
		idCancelBtn2.AccessKey = "C";
		InitEmailAddressLabel();
		InitComboLists();
		NotificationPage.InitCombo(listTimeChoices, idReminderTimeChoice1);
		NotificationPage.InitCombo(listTimeChoices, idReminderTimeChoice2);
		NotificationPage.InitCombo(listTimeChoices, idReminderTimeChoice5);
		NotificationPage.InitCombo(listTimeChoices, idSRReminderTimeChoice1);
		NotificationPage.InitCombo(listTimeChoices, idSRReminderTimeChoice2);
		NotificationPage.InitCombo(listTimeChoicesSingular, idReminderTimeChoice3);
		NotificationPage.InitCombo(listTimeChoicesSingular, idReminderTimeChoice4);
		NotificationPage.InitCombo(listTimeChoicesSingular, idReminderTimeChoice6);
		NotificationPage.InitCombo(listTimeChoicesSingular, idSRReminderTimeChoice3);
		NotificationPage.InitCombo(listTimeChoicesSingular, idSRReminderTimeChoice4);
		NotificationPage.InitCombo(listFreqValues, idRemFreqValue1);
		NotificationPage.InitCombo(listFreqValues, idRemFreqValue2);
		NotificationPage.InitCombo(listFreqValues, idRemFreqValue3);
		NotificationPage.InitCombo(listFreqValues, idSRRemFreqValue1);
		NotificationPage.InitCombo(listFreqValues, idSRRemFreqValue2);
		InitControlArray();
		InitLanguageList();
	}

	protected void InitControlArray()
	{
		GuidControlMap = new GuidCls[10]
		{
			new GuidCls(Notification.ReminderUidBeforeMyTasksStart, idCBReminder1, idReminderTimeChoice1, idFreqValueText1, null),
			new GuidCls(Notification.ReminderUidBeforeMyTasksAreDue, idCBReminder2, idReminderTimeChoice2, idFreqValueText2, null),
			new GuidCls(Notification.ReminderUidBeforeMyTasksAreDueUntilComplete, idCBReminder3, idReminderTimeChoice3, null, idRemFreqValue1),
			new GuidCls(Notification.ReminderUidMyStartedIncompleteTasks, idCBReminder4, idReminderTimeChoice4, null, idRemFreqValue3),
			new GuidCls(Notification.ReminderUidAfterMyTasksAreOverdue, idCBReminder5, idReminderTimeChoice5, idFreqValueText4, null),
			new GuidCls(Notification.ReminderUidAfterMyTasksAreOverdueUntilComplete, idCBReminder6, idReminderTimeChoice6, null, idRemFreqValue2),
			new GuidCls(Notification.ReminderUidBeforeMyStatusReportsAreDue, idCBSRReminder1, idSRReminderTimeChoice1, idSRFreqValueText1, null),
			new GuidCls(Notification.ReminderUidAfterMyStatusReportsAreOverdue, idCBSRReminder2, idSRReminderTimeChoice2, idSRFreqValueText2, null),
			new GuidCls(Notification.ReminderUidAfterMyStatusReportsAreOverdueUntilSubmitted, idCBSRReminder3, idSRReminderTimeChoice3, null, idSRRemFreqValue1),
			new GuidCls(Notification.ReminderUidUntilMyStatusReportsAreSubmitted, idCBSRReminder4, idSRReminderTimeChoice4, null, idSRRemFreqValue2)
		};
	}

	private void SetOneSelfReminderData(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow drReminder, GuidCls guidCtrlMap)
	{
		drReminder.IsSubscribed = guidCtrlMap.chkReminderStatus.Checked;
		drReminder.RecipientType = 0;
		drReminder.NextRun = PJUtility.GetCurrentLocalDateTime();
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
		}
		else
		{
			drReminder.FrequencyPeriod = 1;
			drReminder.FrequencyValue = 1;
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
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidNewTaskAssignment, idCBAlert1);
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidAssignmentModified, idCBAlert3);
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidStatusReportRequestChanged, idCBSRAlert1);
		StoreOneAlertSetting(alertSubscriptionInfoDataSet, Notification.AlertUidQueueJobFailed, idCBQJFailedAlert1);
		base.PjContext.PSI.NotificationsWebService.UpdateAlertSubscriptions(alertSubscriptionInfoDataSet);
	}

	private void SaveReminderSettings()
	{
		ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = base.PjContext.PSI.NotificationsWebService.ReadReminderSubscriptions();
		if (GuidControlMap == null)
		{
			InitControlArray();
		}
		foreach (ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow row in reminderSubscriptionInfoDataSet.ReminderSubscriptionInfo.Rows)
		{
			GuidCls[] guidControlMap = GuidControlMap;
			foreach (GuidCls guidCls in guidControlMap)
			{
				if (row.ReminderUID == guidCls.guidNotification)
				{
					SetOneSelfReminderData(row, guidCls);
					break;
				}
			}
		}
		base.PjContext.PSI.NotificationsWebService.UpdateReminderSubscriptions(reminderSubscriptionInfoDataSet);
	}

	public void SaveBtn_OnClick(object sender, EventArgs e)
	{
		try
		{
			SaveAlertSettings();
			SaveReminderSettings();
			SaveEmailLanguage();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1635087980u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, PJUtility.FormatString("SaveBtn_OnClick on self_notification.aspx.cs failed. Error: {0}.", ex.GetStringForULS()));
			throw;
		}
		base.PjContext.RedirectPWAPage("admin/admin.aspx");
	}
}
