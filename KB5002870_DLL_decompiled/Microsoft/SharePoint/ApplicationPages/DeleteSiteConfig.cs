using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeleteSiteConfig : ApplicationsManagementPage
{
	protected enum ConstraintProblem
	{
		None,
		NotifyAfterOutOfRange,
		NumNotificationsOutOfRange,
		MissingOutboundSMTPAddress
	}

	protected enum JobFrequency
	{
		Daily,
		Weekly,
		Monthly
	}

	protected Label LabelErrorMessage;

	protected Button BtnSubmit;

	protected InputFormCheckBox CheckSendMail;

	protected InputFormCheckBox CheckAutoDelete;

	protected HtmlSelect DropdownCheckInterval;

	protected HtmlSelect DropdownCheckHour;

	protected HtmlSelect DropdownCheckMinute;

	protected HtmlInputText TextNotifyAfter;

	protected HtmlInputText TextNumNotifications;

	protected WebApplicationSelector Selector;

	protected string RecurrenceString
	{
		get
		{
			string text = string.Concat(DropdownCheckInterval.SelectedIndex switch
			{
				0 => "daily at ", 
				2 => "monthly at 1 ", 
				_ => "weekly at Sat ", 
			}, DropdownCheckHour.SelectedIndex);
			return DropdownCheckMinute.SelectedIndex switch
			{
				1 => text + ":15:00", 
				2 => text + ":30:00", 
				3 => text + ":45:00", 
				_ => text + ":00:00", 
			};
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		BtnSubmit.Enabled = (SPPersistedObject)(object)currentItem != (SPPersistedObject)null;
		if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
		{
			((CheckBox)(object)CheckSendMail).Checked = currentItem.SendUnusedSiteCollectionNotifications;
			TextNotifyAfter.Value = SPHttpUtility.NoEncode((object)currentItem.UnusedSiteNotificationPeriod.Days);
			string text = null;
			SPJobDefinition value = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)currentItem.JobDefinitions).GetValue<SPDeadSiteDeleteJobDefinition>("job-dead-site-delete");
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null && !value.IsDisabled)
			{
				text = ((object)value.Schedule).ToString();
				ParseRecurrence(text);
				((CheckBox)(object)CheckAutoDelete).Checked = currentItem.AutomaticallyDeleteUnusedSiteCollections;
				TextNumNotifications.Value = SPHttpUtility.NoEncode((object)currentItem.UnusedSiteNotificationsBeforeDeletion);
			}
			EnforceConstraints();
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		bool flag = false;
		try
		{
			SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
			if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
			{
				switch (EnforceConstraints())
				{
				case ConstraintProblem.MissingOutboundSMTPAddress:
					LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("EmailServerSettingsInvalid", new object[0]));
					break;
				case ConstraintProblem.None:
				{
					currentItem.SendUnusedSiteCollectionNotifications = ((CheckBox)(object)CheckSendMail).Checked;
					currentItem.AutomaticallyDeleteUnusedSiteCollections = ((CheckBox)(object)CheckAutoDelete).Checked;
					SPJobDefinition value = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)currentItem.JobDefinitions).GetValue<SPDeadSiteDeleteJobDefinition>("job-dead-site-delete");
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null && currentItem.SendUnusedSiteCollectionNotifications)
					{
						SPSchedule schedule = SPSchedule.FromString(RecurrenceString);
						value.Schedule = schedule;
						value.IsDisabled = false;
						((SPPersistedObject)value).Update();
					}
					if (currentItem.SendUnusedSiteCollectionNotifications)
					{
						currentItem.UnusedSiteNotificationPeriod = new TimeSpan(Convert.ToInt32(TextNotifyAfter.Value), 0, 0, 0);
					}
					if (currentItem.AutomaticallyDeleteUnusedSiteCollections)
					{
						currentItem.UnusedSiteNotificationsBeforeDeletion = Convert.ToInt32(TextNumNotifications.Value);
					}
					((SPPersistedObject)currentItem).Update();
					flag = true;
					break;
				}
				}
			}
		}
		catch (Exception ex)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(ex.Message);
			flag = false;
		}
		if (flag)
		{
			RedirectToApplicationManagementPage();
		}
	}

	private ConstraintProblem EnforceConstraints()
	{
		ConstraintProblem result = ConstraintProblem.None;
		SPOutboundMailServiceInstance outboundMailServiceInstance = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.OutboundMailServiceInstance;
		if ((SPPersistedObject)(object)outboundMailServiceInstance == (SPPersistedObject)null || string.IsNullOrEmpty(((SPServiceInstance)outboundMailServiceInstance).Server.Address))
		{
			BtnSubmit.Enabled = false;
			((CheckBox)(object)CheckSendMail).Checked = false;
			((WebControl)(object)CheckSendMail).Enabled = false;
			((CheckBox)(object)CheckAutoDelete).Checked = false;
			((WebControl)(object)CheckAutoDelete).Enabled = false;
			DropdownCheckInterval.Disabled = true;
			DropdownCheckHour.Disabled = true;
			DropdownCheckMinute.Disabled = true;
			TextNotifyAfter.Disabled = true;
			TextNumNotifications.Disabled = true;
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("EmailServerSettingsInvalid", new object[0]));
			result = ConstraintProblem.MissingOutboundSMTPAddress;
		}
		return result;
	}

	private void ParseRecurrence(string wzRecurrence)
	{
		DropdownCheckInterval.SelectedIndex = 1;
		DropdownCheckHour.SelectedIndex = 0;
		DropdownCheckMinute.SelectedIndex = 0;
		if (wzRecurrence == null || wzRecurrence.Length <= 0)
		{
			return;
		}
		JobRecurrenceLexer jobRecurrenceLexer = new JobRecurrenceLexer(wzRecurrence);
		int num = 0;
		for (JobRecurrenceLexer.Token token = jobRecurrenceLexer.NextToken(); token != JobRecurrenceLexer.Token.TOKEN_NULL; token = jobRecurrenceLexer.NextToken())
		{
			switch (num)
			{
			default:
				return;
			case 0:
				switch (token)
				{
				default:
					return;
				case JobRecurrenceLexer.Token.TOKEN_DAILY:
					num = 100;
					DropdownCheckInterval.SelectedIndex = 0;
					break;
				case JobRecurrenceLexer.Token.TOKEN_WEEKLY:
					num = 200;
					DropdownCheckInterval.SelectedIndex = 1;
					break;
				case JobRecurrenceLexer.Token.TOKEN_MONTHLY:
					num = 300;
					DropdownCheckInterval.SelectedIndex = 2;
					break;
				}
				break;
			case 100:
			case 200:
			case 300:
				if (token == JobRecurrenceLexer.Token.TOKEN_AT)
				{
					num++;
					break;
				}
				return;
			case 201:
				switch (token)
				{
				default:
					return;
				case JobRecurrenceLexer.Token.TOKEN_SUN:
				case JobRecurrenceLexer.Token.TOKEN_MON:
				case JobRecurrenceLexer.Token.TOKEN_TUE:
				case JobRecurrenceLexer.Token.TOKEN_WED:
				case JobRecurrenceLexer.Token.TOKEN_THU:
				case JobRecurrenceLexer.Token.TOKEN_FRI:
				case JobRecurrenceLexer.Token.TOKEN_SAT:
					num++;
					break;
				}
				break;
			case 101:
			case 202:
			case 302:
				if (token == JobRecurrenceLexer.Token.TOKEN_NUMBER)
				{
					DateTime dateTime = DateTime.Parse(jobRecurrenceLexer.Value);
					DropdownCheckHour.SelectedIndex = dateTime.Hour;
					DropdownCheckMinute.SelectedIndex = dateTime.Minute % 59 / 15;
				}
				return;
			case 301:
				if (token == JobRecurrenceLexer.Token.TOKEN_NUMBER)
				{
					num++;
				}
				break;
			}
		}
	}
}
