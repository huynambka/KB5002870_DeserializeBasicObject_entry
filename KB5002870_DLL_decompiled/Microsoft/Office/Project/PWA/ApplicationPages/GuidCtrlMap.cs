using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class GuidCtrlMap
{
	internal delegate void GuidCtrlMapDelegate(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow row, GuidCtrlMap ctrlMap);

	public Guid guidNotification;

	public HtmlInputCheckBox chkReminderStatus;

	public ListBox lstRemFreqPeriod;

	public HtmlInputText txtRemFreqValue;

	public ListBox lstRemFreqValue;

	public HtmlInputRadioButton rbEmailSelf;

	public HtmlInputRadioButton rbEmailResources;

	public HtmlInputRadioButton rbEmailBoth;

	public GuidCtrlMap(Guid guidNotif, HtmlInputCheckBox chkControl, ListBox lstFreqPeriod, HtmlInputText txtFreqValue, ListBox lstFreqValue, HtmlInputRadioButton rbSelf, HtmlInputRadioButton rbResources, HtmlInputRadioButton rbBoth)
	{
		guidNotification = guidNotif;
		chkReminderStatus = chkControl;
		lstRemFreqPeriod = lstFreqPeriod;
		txtRemFreqValue = txtFreqValue;
		lstRemFreqValue = lstFreqValue;
		rbEmailSelf = rbSelf;
		rbEmailResources = rbResources;
		rbEmailBoth = rbBoth;
	}

	internal static void ApplyToRows(List<GuidCtrlMap> ctrlMap, ReminderSubscriptionInfoDataSet dataSet, GuidCtrlMapDelegate code)
	{
		IDictionary<Guid, DataRow> rowMap = dataSet.ReminderSubscriptionInfo.BuildIndex((DataRow row) => ((ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow)row).ReminderUID);
		ctrlMap.Apply(delegate(GuidCtrlMap ctrl)
		{
			if (rowMap.TryGetValue(ctrl.guidNotification, out var value))
			{
				code((ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow)value, ctrl);
			}
		});
	}
}
