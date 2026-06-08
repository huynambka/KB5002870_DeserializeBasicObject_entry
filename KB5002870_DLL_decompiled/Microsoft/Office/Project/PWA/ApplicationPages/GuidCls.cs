using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class GuidCls
{
	internal delegate void GuidClsDelegate(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow row, GuidCls ctrlMap);

	public Guid guidNotification;

	public HtmlInputCheckBox chkReminderStatus;

	public ListBox lstRemFreqPeriod;

	public HtmlInputText txtRemFreqValue;

	public ListBox lstRemFreqValue;

	public string idChkReminderStatus;

	public string idLstRemFreqPeriod;

	public string idTxtRemFreqValue;

	public string idLstRemFreqValue;

	public GuidCls(Guid guidNotif, HtmlInputCheckBox chkControl, ListBox lstFreqPeriod, HtmlInputText txtFreqValue, ListBox lstFreqValue)
	{
		guidNotification = guidNotif;
		chkReminderStatus = chkControl;
		lstRemFreqPeriod = lstFreqPeriod;
		txtRemFreqValue = txtFreqValue;
		lstRemFreqValue = lstFreqValue;
		if (chkControl != null)
		{
			idChkReminderStatus = chkControl.ID;
		}
		if (lstFreqPeriod != null)
		{
			idLstRemFreqPeriod = lstFreqPeriod.ID;
		}
		if (txtFreqValue != null)
		{
			idTxtRemFreqValue = txtFreqValue.ID;
		}
		if (lstFreqValue != null)
		{
			idLstRemFreqValue = lstFreqValue.ID;
		}
	}

	internal static void ApplyToRows(GuidCls[] cls, ReminderSubscriptionInfoDataSet dataSet, GuidClsDelegate code)
	{
		IDictionary<Guid, DataRow> rowMap = dataSet.ReminderSubscriptionInfo.BuildIndex((DataRow row) => ((ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow)row).ReminderUID);
		cls.Apply(delegate(GuidCls cl)
		{
			code((ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow)rowMap[cl.guidNotification], cl);
		});
	}
}
