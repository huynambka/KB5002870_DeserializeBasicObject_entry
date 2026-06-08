using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration;

[Guid("A9FCEA70-1EE2-4391-8E2C-170BA78CC408")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPPasswordManagementJobDefinition : SPAdministrationServiceJobDefinition
{
	internal const string DefaultName = "job-password-management";

	public override string DisplayName => SPResource.GetString("TimerJobTitlePasswordManagement");

	public override string Description => SPResource.GetString("TimerJobDescriptionPasswordManagement");

	public SPPasswordManagementJobDefinition()
	{
	}

	public SPPasswordManagementJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.Job)
	{
	}

	private void UpdatePasswordChangeJob(SPManagedAccount acct)
	{
		SPJobDefinition passwordChangeJob = acct.PasswordChangeJob;
		if (null == passwordChangeJob)
		{
			passwordChangeJob = new SPGeneratePasswordJobDefinition(acct);
			passwordChangeJob.Schedule = new SPOneTimeSchedule(acct.NextChangeTime);
			passwordChangeJob.Update();
			return;
		}
		SPOneTimeSchedule sPOneTimeSchedule = passwordChangeJob.Schedule as SPOneTimeSchedule;
		DateTime time = sPOneTimeSchedule.Time;
		DateTime nextChangeTime = acct.NextChangeTime;
		if (!(time <= nextChangeTime))
		{
			passwordChangeJob.Schedule = new SPOneTimeSchedule(nextChangeTime);
			passwordChangeJob.Update();
		}
	}

	private void FindAccounts(List<SPManagedAccount> listAccountsToNotifyAboutChange, List<SPManagedAccount> listAccountsToNotifyAboutExpiry, List<SPManagedAccount> listAccountsToNotifyAboutLoomingExpiry, SPChunkedStringBuffer csbBody)
	{
		SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(base.Farm);
		foreach (SPManagedAccount item in sPFarmManagedAccountCollection)
		{
			if (item.TimeToNotifyAboutExpiry && item.ComponentsUsingThisAccount.Count != 0)
			{
				if (item.PasswordExpiration < DateTime.Now)
				{
					listAccountsToNotifyAboutExpiry.Add(item);
				}
				else
				{
					listAccountsToNotifyAboutLoomingExpiry.Add(item);
				}
			}
			if (item.AutomaticChange)
			{
				try
				{
					item.ThrowIfTimerRestartWillFail();
				}
				catch (InvalidOperationException ex)
				{
					csbBody.Append(ex.Message);
					csbBody.Append("<br/><br/>");
					ULSEvent.eventWSS_PasswordManagement_AdminServiceDown.Send(item.Username);
				}
				UpdatePasswordChangeJob(item);
				if (item.TimeToNotifyAboutChange)
				{
					listAccountsToNotifyAboutChange.Add(item);
				}
			}
		}
	}

	private void ProcessExpiryList(List<SPManagedAccount> listAccountsToNotifyAboutExpiry, SPChunkedStringBuffer csbBody, string manageAccountUrl)
	{
		if (listAccountsToNotifyAboutExpiry.Count == 0)
		{
			return;
		}
		AppendListHeader(csbBody, SPResource.GetString("PasswordHasExpiredEmailBody"));
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		foreach (SPManagedAccount item in listAccountsToNotifyAboutExpiry)
		{
			string username = item.Username;
			string text = item.PasswordExpiration.ToString();
			sPChunkedStringBuffer.Append(SPResource.GetString("PasswordHasExpiredEmailEntry", SPHttpUtility.HtmlEncode(username), SPHttpUtility.HtmlEncode(text)));
			sPChunkedStringBuffer.Append("<br/>");
			ULSEvent.eventWSS_PasswordManagement_HasExpired.Send(username, text, EventLogListOfComponentsUsingAccount(item), manageAccountUrl);
		}
		AppendIndentedListBody(csbBody, sPChunkedStringBuffer);
		AppendListFooter(csbBody);
	}

	private void ProcessLoomingExpiryList(List<SPManagedAccount> listAccountsToNotifyAboutLoomingExpiry, SPChunkedStringBuffer csbBody, string manageAccountUrl)
	{
		if (listAccountsToNotifyAboutLoomingExpiry.Count == 0)
		{
			return;
		}
		AppendListHeader(csbBody, SPResource.GetString("PasswordWillExpireSoonEmailBody"));
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		foreach (SPManagedAccount item in listAccountsToNotifyAboutLoomingExpiry)
		{
			string username = item.Username;
			string text = item.PasswordExpiration.ToString();
			sPChunkedStringBuffer.Append(SPResource.GetString("PasswordWillExpireSoonEmailEntry", SPHttpUtility.HtmlEncode(username), SPHttpUtility.HtmlEncode(text)));
			sPChunkedStringBuffer.Append("<br/>");
			ULSEvent.eventWSS_PasswordManagement_WillSoonExpire.Send(username, text, EventLogListOfComponentsUsingAccount(item), manageAccountUrl);
		}
		AppendIndentedListBody(csbBody, sPChunkedStringBuffer);
		AppendListFooter(csbBody);
	}

	private void ProcessChangingAccountList(List<SPManagedAccount> listAccountsToNotifyAboutChange, SPChunkedStringBuffer csbBody)
	{
		if (listAccountsToNotifyAboutChange.Count == 0)
		{
			return;
		}
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		foreach (SPManagedAccount item in listAccountsToNotifyAboutChange)
		{
			SPOneTimeSchedule sPOneTimeSchedule = item.PasswordChangeJob.Schedule as SPOneTimeSchedule;
			string username = item.Username;
			string text = sPOneTimeSchedule.Time.ToString();
			if (item.EnableEmailBeforePasswordChange)
			{
				sPChunkedStringBuffer.Append(SPResource.GetString("WillChangePasswordSoonEmailEntry", SPHttpUtility.HtmlEncode(username), SPHttpUtility.HtmlEncode(text)));
				sPChunkedStringBuffer.Append("<br/>");
			}
			ULSEvent.eventWSS_PasswordManagement_WillSoonChange.Send(username, text, EventLogListOfComponentsUsingAccount(item));
		}
		if (0 < sPChunkedStringBuffer.Length)
		{
			AppendListHeader(csbBody, SPResource.GetString("WillChangePasswordSoonEmailBody"));
			AppendIndentedListBody(csbBody, sPChunkedStringBuffer);
			AppendListFooter(csbBody);
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		List<SPManagedAccount> listAccountsToNotifyAboutChange = new List<SPManagedAccount>();
		List<SPManagedAccount> listAccountsToNotifyAboutExpiry = new List<SPManagedAccount>();
		List<SPManagedAccount> listAccountsToNotifyAboutLoomingExpiry = new List<SPManagedAccount>();
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		FindAccounts(listAccountsToNotifyAboutChange, listAccountsToNotifyAboutExpiry, listAccountsToNotifyAboutLoomingExpiry, sPChunkedStringBuffer);
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		SPSiteCollection sites = local.Sites;
		string url = sites[""].Url;
		string manageAccountUrl = url + "/_admin/EditAccount.aspx";
		ProcessExpiryList(listAccountsToNotifyAboutExpiry, sPChunkedStringBuffer, manageAccountUrl);
		ProcessLoomingExpiryList(listAccountsToNotifyAboutLoomingExpiry, sPChunkedStringBuffer, manageAccountUrl);
		ProcessChangingAccountList(listAccountsToNotifyAboutChange, sPChunkedStringBuffer);
		string passwordChangeEmailAddress = base.Farm.PasswordChangeEmailAddress;
		if (0 >= sPChunkedStringBuffer.Length || string.IsNullOrEmpty(passwordChangeEmailAddress))
		{
			return;
		}
		SPOutboundMailServiceInstance outboundMailServiceInstance = local.OutboundMailServiceInstance;
		if (null == outboundMailServiceInstance || string.IsNullOrEmpty(outboundMailServiceInstance.Server.Address))
		{
			ULSEvent.eventWSS_PasswordManagement_MissingSmtpServer.Send(passwordChangeEmailAddress);
			return;
		}
		SPWeb rootWeb = sites[""].RootWeb;
		sPChunkedStringBuffer.Append(SPResource.GetString("PasswordEmailExplanation", SPHttpUtility.HtmlUrlAttributeEncode(url + "/_admin/ManagedAccounts.aspx"), SPHttpUtility.HtmlUrlAttributeEncode(url + "/_admin/PasswordSettings.aspx")));
		if (!SPUtility.SendEmail(rootWeb, fAppendHtmlTag: true, fHtmlEncode: false, passwordChangeEmailAddress, SPResource.GetString("PasswordManagementEmailTitle", url), sPChunkedStringBuffer.ToString(), appendFooter: true))
		{
			ULS.SendTraceTag(1651207990u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Could not send e-mail to {0} using the SMTP server {1}. Check your e-mail settings and the SMTP server status.", passwordChangeEmailAddress, outboundMailServiceInstance.Server.Address);
		}
	}

	private static void AppendListHeader(SPChunkedStringBuffer csbBody, string listDesc)
	{
		csbBody.Append("<b>");
		csbBody.Append(listDesc);
		csbBody.Append("</b><br/><table>");
	}

	private static void AppendIndentedListBody(SPChunkedStringBuffer csbBody, SPChunkedStringBuffer csbAccountList)
	{
		if (Utility.CurrentLocaleIsBidi())
		{
			AppendTableEntry(csbBody, csbAccountList);
			AppendIndent(csbBody);
		}
		else
		{
			AppendIndent(csbBody);
			AppendTableEntry(csbBody, csbAccountList);
		}
	}

	private static void AppendIndent(SPChunkedStringBuffer csbBody)
	{
		csbBody.Append("<td width=20> </td>");
	}

	private static void AppendTableEntry(SPChunkedStringBuffer csbBody, SPChunkedStringBuffer csbAccountList)
	{
		csbBody.Append("<td>");
		csbBody.Append(csbAccountList.ToString());
		csbBody.Append("</td>");
	}

	private static void AppendListFooter(SPChunkedStringBuffer csbBody)
	{
		csbBody.Append("</table><br/><br/>");
	}

	private string EventLogListOfComponentsUsingAccount(SPManagedAccount acct)
	{
		string text = "";
		StringCollection componentsUsingThisAccount = acct.ComponentsUsingThisAccount;
		StringEnumerator enumerator = componentsUsingThisAccount.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (2000 < text.Length)
				{
					text = text + SPResource.GetString("TooManyComponentsToList") + "\n";
					break;
				}
				text = text + current + "\n";
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return text;
	}
}
