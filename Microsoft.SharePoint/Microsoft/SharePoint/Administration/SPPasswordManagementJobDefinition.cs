using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A98 RID: 2712
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("A9FCEA70-1EE2-4391-8E2C-170BA78CC408")]
	internal class SPPasswordManagementJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06007378 RID: 29560 RVA: 0x00353974 File Offset: 0x00351B74
		public SPPasswordManagementJobDefinition()
		{
		}

		// Token: 0x06007379 RID: 29561 RVA: 0x0035397C File Offset: 0x00351B7C
		public SPPasswordManagementJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.Job)
		{
		}

		// Token: 0x1700216C RID: 8556
		// (get) Token: 0x0600737A RID: 29562 RVA: 0x00353988 File Offset: 0x00351B88
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitlePasswordManagement", new object[0]);
			}
		}

		// Token: 0x1700216D RID: 8557
		// (get) Token: 0x0600737B RID: 29563 RVA: 0x0035399A File Offset: 0x00351B9A
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionPasswordManagement", new object[0]);
			}
		}

		// Token: 0x0600737C RID: 29564 RVA: 0x003539AC File Offset: 0x00351BAC
		private void UpdatePasswordChangeJob(SPManagedAccount acct)
		{
			SPJobDefinition passwordChangeJob = acct.PasswordChangeJob;
			if (null == passwordChangeJob)
			{
				new SPGeneratePasswordJobDefinition(acct)
				{
					Schedule = new SPOneTimeSchedule(acct.NextChangeTime)
				}.Update();
				return;
			}
			SPOneTimeSchedule sponeTimeSchedule = passwordChangeJob.Schedule as SPOneTimeSchedule;
			DateTime time = sponeTimeSchedule.Time;
			DateTime nextChangeTime = acct.NextChangeTime;
			if (time <= nextChangeTime)
			{
				return;
			}
			passwordChangeJob.Schedule = new SPOneTimeSchedule(nextChangeTime);
			passwordChangeJob.Update();
		}

		// Token: 0x0600737D RID: 29565 RVA: 0x00353A20 File Offset: 0x00351C20
		private void FindAccounts(List<SPManagedAccount> listAccountsToNotifyAboutChange, List<SPManagedAccount> listAccountsToNotifyAboutExpiry, List<SPManagedAccount> listAccountsToNotifyAboutLoomingExpiry, SPChunkedStringBuffer csbBody)
		{
			SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(base.Farm);
			foreach (SPManagedAccount spmanagedAccount in spfarmManagedAccountCollection)
			{
				if (spmanagedAccount.TimeToNotifyAboutExpiry && spmanagedAccount.ComponentsUsingThisAccount.Count != 0)
				{
					if (spmanagedAccount.PasswordExpiration < DateTime.Now)
					{
						listAccountsToNotifyAboutExpiry.Add(spmanagedAccount);
					}
					else
					{
						listAccountsToNotifyAboutLoomingExpiry.Add(spmanagedAccount);
					}
				}
				if (spmanagedAccount.AutomaticChange)
				{
					try
					{
						spmanagedAccount.ThrowIfTimerRestartWillFail();
					}
					catch (InvalidOperationException ex)
					{
						csbBody.Append(ex.Message);
						csbBody.Append("<br/><br/>");
						ULSEvent.eventWSS_PasswordManagement_AdminServiceDown.Send(spmanagedAccount.Username);
					}
					this.UpdatePasswordChangeJob(spmanagedAccount);
					if (spmanagedAccount.TimeToNotifyAboutChange)
					{
						listAccountsToNotifyAboutChange.Add(spmanagedAccount);
					}
				}
			}
		}

		// Token: 0x0600737E RID: 29566 RVA: 0x00353B08 File Offset: 0x00351D08
		private void ProcessExpiryList(List<SPManagedAccount> listAccountsToNotifyAboutExpiry, SPChunkedStringBuffer csbBody, string manageAccountUrl)
		{
			if (listAccountsToNotifyAboutExpiry.Count == 0)
			{
				return;
			}
			SPPasswordManagementJobDefinition.AppendListHeader(csbBody, SPResource.GetString("PasswordHasExpiredEmailBody", new object[0]));
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			foreach (SPManagedAccount spmanagedAccount in listAccountsToNotifyAboutExpiry)
			{
				string username = spmanagedAccount.Username;
				string text = spmanagedAccount.PasswordExpiration.ToString();
				spchunkedStringBuffer.Append(SPResource.GetString("PasswordHasExpiredEmailEntry", new object[]
				{
					SPHttpUtility.HtmlEncode(username),
					SPHttpUtility.HtmlEncode(text)
				}));
				spchunkedStringBuffer.Append("<br/>");
				ULSEvent.eventWSS_PasswordManagement_HasExpired.Send(username, text, this.EventLogListOfComponentsUsingAccount(spmanagedAccount), manageAccountUrl);
			}
			SPPasswordManagementJobDefinition.AppendIndentedListBody(csbBody, spchunkedStringBuffer);
			SPPasswordManagementJobDefinition.AppendListFooter(csbBody);
		}

		// Token: 0x0600737F RID: 29567 RVA: 0x00353BEC File Offset: 0x00351DEC
		private void ProcessLoomingExpiryList(List<SPManagedAccount> listAccountsToNotifyAboutLoomingExpiry, SPChunkedStringBuffer csbBody, string manageAccountUrl)
		{
			if (listAccountsToNotifyAboutLoomingExpiry.Count == 0)
			{
				return;
			}
			SPPasswordManagementJobDefinition.AppendListHeader(csbBody, SPResource.GetString("PasswordWillExpireSoonEmailBody", new object[0]));
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			foreach (SPManagedAccount spmanagedAccount in listAccountsToNotifyAboutLoomingExpiry)
			{
				string username = spmanagedAccount.Username;
				string text = spmanagedAccount.PasswordExpiration.ToString();
				spchunkedStringBuffer.Append(SPResource.GetString("PasswordWillExpireSoonEmailEntry", new object[]
				{
					SPHttpUtility.HtmlEncode(username),
					SPHttpUtility.HtmlEncode(text)
				}));
				spchunkedStringBuffer.Append("<br/>");
				ULSEvent.eventWSS_PasswordManagement_WillSoonExpire.Send(username, text, this.EventLogListOfComponentsUsingAccount(spmanagedAccount), manageAccountUrl);
			}
			SPPasswordManagementJobDefinition.AppendIndentedListBody(csbBody, spchunkedStringBuffer);
			SPPasswordManagementJobDefinition.AppendListFooter(csbBody);
		}

		// Token: 0x06007380 RID: 29568 RVA: 0x00353CD0 File Offset: 0x00351ED0
		private void ProcessChangingAccountList(List<SPManagedAccount> listAccountsToNotifyAboutChange, SPChunkedStringBuffer csbBody)
		{
			if (listAccountsToNotifyAboutChange.Count == 0)
			{
				return;
			}
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			foreach (SPManagedAccount spmanagedAccount in listAccountsToNotifyAboutChange)
			{
				SPOneTimeSchedule sponeTimeSchedule = spmanagedAccount.PasswordChangeJob.Schedule as SPOneTimeSchedule;
				string username = spmanagedAccount.Username;
				string text = sponeTimeSchedule.Time.ToString();
				if (spmanagedAccount.EnableEmailBeforePasswordChange)
				{
					spchunkedStringBuffer.Append(SPResource.GetString("WillChangePasswordSoonEmailEntry", new object[]
					{
						SPHttpUtility.HtmlEncode(username),
						SPHttpUtility.HtmlEncode(text)
					}));
					spchunkedStringBuffer.Append("<br/>");
				}
				ULSEvent.eventWSS_PasswordManagement_WillSoonChange.Send(username, text, this.EventLogListOfComponentsUsingAccount(spmanagedAccount));
			}
			if (0 < spchunkedStringBuffer.Length)
			{
				SPPasswordManagementJobDefinition.AppendListHeader(csbBody, SPResource.GetString("WillChangePasswordSoonEmailBody", new object[0]));
				SPPasswordManagementJobDefinition.AppendIndentedListBody(csbBody, spchunkedStringBuffer);
				SPPasswordManagementJobDefinition.AppendListFooter(csbBody);
			}
		}

		// Token: 0x06007381 RID: 29569 RVA: 0x00353DE0 File Offset: 0x00351FE0
		public override void Execute(Guid targetInstanceId)
		{
			List<SPManagedAccount> list = new List<SPManagedAccount>();
			List<SPManagedAccount> list2 = new List<SPManagedAccount>();
			List<SPManagedAccount> list3 = new List<SPManagedAccount>();
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			this.FindAccounts(list, list2, list3, spchunkedStringBuffer);
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPSiteCollection sites = local.Sites;
			string url = sites[""].Url;
			string text = url + "/_admin/EditAccount.aspx";
			this.ProcessExpiryList(list2, spchunkedStringBuffer, text);
			this.ProcessLoomingExpiryList(list3, spchunkedStringBuffer, text);
			this.ProcessChangingAccountList(list, spchunkedStringBuffer);
			string passwordChangeEmailAddress = base.Farm.PasswordChangeEmailAddress;
			if (0 < spchunkedStringBuffer.Length && !string.IsNullOrEmpty(passwordChangeEmailAddress))
			{
				SPOutboundMailServiceInstance outboundMailServiceInstance = local.OutboundMailServiceInstance;
				if (null == outboundMailServiceInstance || string.IsNullOrEmpty(outboundMailServiceInstance.Server.Address))
				{
					ULSEvent.eventWSS_PasswordManagement_MissingSmtpServer.Send(passwordChangeEmailAddress);
					return;
				}
				SPWeb rootWeb = sites[""].RootWeb;
				spchunkedStringBuffer.Append(SPResource.GetString("PasswordEmailExplanation", new object[]
				{
					SPHttpUtility.HtmlUrlAttributeEncode(url + "/_admin/ManagedAccounts.aspx"),
					SPHttpUtility.HtmlUrlAttributeEncode(url + "/_admin/PasswordSettings.aspx")
				}));
				if (!SPUtility.SendEmail(rootWeb, true, false, passwordChangeEmailAddress, SPResource.GetString("PasswordManagementEmailTitle", new object[] { url }), spchunkedStringBuffer.ToString(), true))
				{
					ULS.SendTraceTag(1651207990U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Could not send e-mail to {0} using the SMTP server {1}. Check your e-mail settings and the SMTP server status.", new object[]
					{
						passwordChangeEmailAddress,
						outboundMailServiceInstance.Server.Address
					});
				}
			}
		}

		// Token: 0x06007382 RID: 29570 RVA: 0x00353F6F File Offset: 0x0035216F
		private static void AppendListHeader(SPChunkedStringBuffer csbBody, string listDesc)
		{
			csbBody.Append("<b>");
			csbBody.Append(listDesc);
			csbBody.Append("</b><br/><table>");
		}

		// Token: 0x06007383 RID: 29571 RVA: 0x00353F8E File Offset: 0x0035218E
		private static void AppendIndentedListBody(SPChunkedStringBuffer csbBody, SPChunkedStringBuffer csbAccountList)
		{
			if (Utility.CurrentLocaleIsBidi())
			{
				SPPasswordManagementJobDefinition.AppendTableEntry(csbBody, csbAccountList);
				SPPasswordManagementJobDefinition.AppendIndent(csbBody);
				return;
			}
			SPPasswordManagementJobDefinition.AppendIndent(csbBody);
			SPPasswordManagementJobDefinition.AppendTableEntry(csbBody, csbAccountList);
		}

		// Token: 0x06007384 RID: 29572 RVA: 0x00353FB2 File Offset: 0x003521B2
		private static void AppendIndent(SPChunkedStringBuffer csbBody)
		{
			csbBody.Append("<td width=20> </td>");
		}

		// Token: 0x06007385 RID: 29573 RVA: 0x00353FBF File Offset: 0x003521BF
		private static void AppendTableEntry(SPChunkedStringBuffer csbBody, SPChunkedStringBuffer csbAccountList)
		{
			csbBody.Append("<td>");
			csbBody.Append(csbAccountList.ToString());
			csbBody.Append("</td>");
		}

		// Token: 0x06007386 RID: 29574 RVA: 0x00353FE3 File Offset: 0x003521E3
		private static void AppendListFooter(SPChunkedStringBuffer csbBody)
		{
			csbBody.Append("</table><br/><br/>");
		}

		// Token: 0x06007387 RID: 29575 RVA: 0x00353FF0 File Offset: 0x003521F0
		private string EventLogListOfComponentsUsingAccount(SPManagedAccount acct)
		{
			string text = "";
			StringCollection componentsUsingThisAccount = acct.ComponentsUsingThisAccount;
			foreach (string text2 in componentsUsingThisAccount)
			{
				if (2000 < text.Length)
				{
					text = text + SPResource.GetString("TooManyComponentsToList", new object[0]) + "\n";
					break;
				}
				text = text + text2 + "\n";
			}
			return text;
		}

		// Token: 0x040042DB RID: 17115
		internal const string DefaultName = "job-password-management";
	}
}
