using System;
using System.IO;
using System.Net.Mail;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000821 RID: 2081
	internal class SPEvalSiteCreator : IDisposable
	{
		// Token: 0x06005586 RID: 21894 RVA: 0x00296624 File Offset: 0x00294824
		internal SPEvalSiteCreator(SPPreviewSiteRequest request, SPContentDatabase sourceDatabase)
		{
			this.m_request = request;
			this.m_sourceDatabase = sourceDatabase;
		}

		// Token: 0x06005587 RID: 21895 RVA: 0x0029663A File Offset: 0x0029483A
		internal void Create(SPDatabaseSnapshot snapShot)
		{
			this.InitUrl();
			this.InitDestinationDatabase();
			if (!this.CheckForFatalConditions())
			{
				this.MakeCopy(snapShot);
				this.PostCopy();
			}
		}

		// Token: 0x06005588 RID: 21896 RVA: 0x0029665D File Offset: 0x0029485D
		public void Dispose()
		{
			if (this.m_sourceSite != null)
			{
				this.m_sourceSite.Dispose();
			}
			if (this.m_evalSite != null)
			{
				this.m_evalSite.Dispose();
			}
			this.m_sourceSite = null;
			this.m_evalSite = null;
		}

		// Token: 0x06005589 RID: 21897 RVA: 0x00296694 File Offset: 0x00294894
		private void InitUrl()
		{
			this.m_sourceSite = new SPSite(this.m_request.SiteId);
			this.m_sourceSite.AdministratorOperationMode = true;
			if (this.m_request.Status != PreviewSiteRequestStatus.Requested)
			{
				if (this.m_request.RetryCount < 2147483647)
				{
					this.m_request.RetryCount++;
				}
				ULS.SendTraceTag(1710145U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Retrying eval site creation for site: {0}, ID: {1}, Retry count: {2}", new object[]
				{
					this.m_sourceSite.Url,
					this.m_sourceSite.ID.ToString(),
					this.m_request.RetryCount
				});
			}
			this.m_request.LastProcessDate = DateTime.UtcNow;
			if (this.m_request.Status == PreviewSiteRequestStatus.CreationError)
			{
				this.m_request.Status = PreviewSiteRequestStatus.Requested;
			}
			if (this.m_request.Status < PreviewSiteRequestStatus.Created)
			{
				this.m_evalSiteUrl = SPPreviewSitesManager.GetUrlForEvalSite(this.m_sourceSite);
				if (string.IsNullOrEmpty(this.m_evalSiteUrl))
				{
					ULS.SendTraceTag(862172U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Eval site url was not found. Failed to create Eval site for site {0}, ID: {1}. Eval site creation will be retried during the next timer job run.", new object[]
					{
						this.m_sourceSite.Url,
						this.m_sourceSite.ID.ToString()
					});
					this.SetError();
					return;
				}
			}
			else
			{
				try
				{
					this.m_evalSite = new SPSite(this.m_request.EvalSiteId);
					this.m_evalSiteUrl = this.m_evalSite.Url;
					this.m_destDatabase = this.m_evalSite.ContentDatabase;
				}
				catch (FileNotFoundException)
				{
					this.SetError();
				}
			}
		}

		// Token: 0x0600558A RID: 21898 RVA: 0x00296850 File Offset: 0x00294A50
		private void InitDestinationDatabase()
		{
			if (this.m_request.Status < PreviewSiteRequestStatus.Created)
			{
				SPSiteCreationParameters spsiteCreationParameters = SPSiteCreationParameters.Create(this.m_sourceSite.WebApplication, new Uri(this.m_evalSiteUrl), this.m_sourceSite.HostHeaderIsSiteName, this.m_sourceSite.SiteSubscription, this.m_sourceSite.ContentDatabase.ServiceInstance);
				this.m_destDatabase = this.m_sourceSite.WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(spsiteCreationParameters);
				if (this.m_destDatabase == null)
				{
					ULS.SendTraceTag(862173U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site {0}, ID {1}. Content db selection returned null. Eval site creation will be retried during the next timer job run.", new object[]
					{
						this.m_sourceSite.Url,
						this.m_sourceSite.ID.ToString()
					});
					this.SetError();
				}
				ULS.SendTraceTag(862174U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Creating an eval site for site collection {0} with the following parameters: eval site Url = {1}, Content database = {2}, Upgrade request: {3}", new object[]
				{
					this.m_sourceSite.Url,
					this.m_evalSiteUrl,
					this.m_destDatabase.Name,
					this.m_request.RequestUpgrade
				});
			}
		}

		// Token: 0x0600558B RID: 21899 RVA: 0x00296980 File Offset: 0x00294B80
		private bool CheckForFatalConditions()
		{
			if (this.CheckForPreviouslyUpgradedSite() || this.CheckForExcessiveUrlLength() || this.CheckForExcessiveRetryCount())
			{
				ULS.SendTraceTag(4333779U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "Create eval sites job: Error while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. This site contains one or more conditions such that eval site creation should not be retried. This eval site request will be deleted and will not be retried during the next timer job run.", new object[]
				{
					this.m_sourceSite.Url,
					this.m_sourceSite.ID.ToString(),
					this.m_evalSiteUrl,
					this.m_destDatabase.Name
				});
				SPPreviewSitesManager.DeletePreviewRequest(this.m_sourceDatabase, this.m_request.SiteId);
				return true;
			}
			return false;
		}

		// Token: 0x0600558C RID: 21900 RVA: 0x00296A20 File Offset: 0x00294C20
		private bool CheckForPreviouslyUpgradedSite()
		{
			bool flag = false;
			try
			{
				if (this.m_sourceSite.CompatibilityLevel >= 15)
				{
					flag = true;
					ULS.SendTraceTag(4333780U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. This site has already been upgraded to the latest major version. This eval site request will be deleted and will not be retried during the next timer job run.", new object[]
					{
						this.m_sourceSite.Url,
						this.m_sourceSite.ID.ToString(),
						this.m_evalSiteUrl,
						this.m_destDatabase.Name
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4333781U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while checking for a previous V2V upgrade of this site: {4}. Eval site creation will be retried during the next timer job run.", new object[]
				{
					this.m_sourceSite.Url,
					this.m_sourceSite.ID.ToString(),
					this.m_evalSiteUrl,
					this.m_destDatabase.Name,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600558D RID: 21901 RVA: 0x00296B28 File Offset: 0x00294D28
		private bool CheckForExcessiveUrlLength()
		{
			bool flag = false;
			try
			{
				if (SPPreviewSitesManager.CheckForExcessiveUrlLength(this.m_sourceSite, false))
				{
					flag = true;
					ULS.SendTraceTag(4333782U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. This site contains urls that would be too long in the eval site which would prevent site creation. This eval site request will be deleted and will not be retried during the next timer job run.", new object[]
					{
						this.m_sourceSite.Url,
						this.m_sourceSite.ID.ToString(),
						this.m_evalSiteUrl,
						this.m_destDatabase.Name
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4333783U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while checking for excessive url length in this site: {4}. Eval site creation will be retried during the next timer job run.", new object[]
				{
					this.m_sourceSite.Url,
					this.m_sourceSite.ID.ToString(),
					this.m_evalSiteUrl,
					this.m_destDatabase.Name,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600558E RID: 21902 RVA: 0x00296C2C File Offset: 0x00294E2C
		private bool CheckForExcessiveRetryCount()
		{
			bool flag = false;
			try
			{
				if (this.m_request.RetryCount > 10)
				{
					flag = true;
					ULS.SendTraceTag(4333784U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Error while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Eval site creation has retried [{4}] times, exceeding the limit of [{5}]. This eval site request will be deleted and will not be retried during the next timer job run.", new object[]
					{
						this.m_sourceSite.Url,
						this.m_sourceSite.ID.ToString(),
						this.m_evalSiteUrl,
						this.m_destDatabase.Name,
						this.m_request.RetryCount,
						10
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4333785U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while checking for excessive retry count in this site: {4}. Eval site creation will be retried during the next timer job run.", new object[]
				{
					this.m_sourceSite.Url,
					this.m_sourceSite.ID.ToString(),
					this.m_evalSiteUrl,
					this.m_destDatabase.Name,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600558F RID: 21903 RVA: 0x00296D50 File Offset: 0x00294F50
		private void MakeCopy(SPDatabaseSnapshot snpShot)
		{
			if (this.m_request.Status < PreviewSiteRequestStatus.Created)
			{
				try
				{
					Guid guid = this.m_sourceSite.Copy(this.m_evalSiteUrl, this.m_sourceSite.HostHeaderIsSiteName, this.m_destDatabase, snpShot);
					this.m_request.Status = PreviewSiteRequestStatus.Created;
					this.m_request.EvalSiteId = guid;
					this.m_request.DestinationDatabaseId = this.m_destDatabase.Id;
					this.SaveState();
				}
				catch (Exception ex)
				{
					this.m_request.Status = PreviewSiteRequestStatus.CreationError;
					SPException ex2 = ex as SPException;
					if (ex2 != null && ex2.ErrorCode == -2147024690)
					{
						ULS.SendTraceTag(4333786U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while copying site due to exceeding the maximum supported URL length: {4}. Eval site creation will not be retried.", new object[]
						{
							this.m_sourceSite.Url,
							this.m_sourceSite.ID.ToString(),
							this.m_evalSiteUrl,
							this.m_destDatabase.Name,
							ex.ToString()
						});
						SPPreviewSitesManager.DeletePreviewRequest(this.m_sourceDatabase, this.m_request.SiteId);
					}
					else
					{
						ULS.SendTraceTag(911497U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while copying site: {4}. Eval site creation will be retried during the next timer job run.", new object[]
						{
							this.m_sourceSite.Url,
							this.m_sourceSite.ID.ToString(),
							this.m_evalSiteUrl,
							this.m_destDatabase.Name,
							ex.ToString()
						});
						this.SetError();
					}
				}
			}
		}

		// Token: 0x06005590 RID: 21904 RVA: 0x00296F0C File Offset: 0x0029510C
		private void PostCopy()
		{
			if (this.m_request.Status == PreviewSiteRequestStatus.Created)
			{
				try
				{
					if (this.m_evalSite == null)
					{
						this.m_evalSite = new SPSite(this.m_evalSiteUrl);
					}
					SPPreviewSitesManager.MarkAsEvalSite(this.m_evalSite, this.m_sourceSite);
					SPPreviewSitesManager.MarkAsSourceSite(this.m_sourceSite, this.m_evalSite);
					if (this.m_request.RequestUpgrade)
					{
						SPSiteUpgradeParameters spsiteUpgradeParameters = new SPSiteUpgradeParameters();
						spsiteUpgradeParameters.UpgradeType = SPSiteUpgradeType.VersionUpgrade;
						spsiteUpgradeParameters.QueueOnly = true;
						spsiteUpgradeParameters.ConsoleOutput = false;
						spsiteUpgradeParameters.ThrowIfUpgradeNotNeeded = false;
						spsiteUpgradeParameters.SendEmail = this.m_request.SendEmail;
						spsiteUpgradeParameters.CheckConcurrentSiteUpgradeSession = true;
						spsiteUpgradeParameters.Priority = 10;
						this.m_evalSite.StartUpgradeBypassAllowUpgradeCheck(spsiteUpgradeParameters);
						SPPreviewSitesManager.DeletePreviewRequest(this.m_sourceDatabase, this.m_request.SiteId);
						ULS.SendTraceTag(1585474U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Upgrade eval site was created and queued for upgrade. Source site [{0}], Eval site [{1}], Content db [{2}], retry count [{3}]", new object[]
						{
							this.m_sourceSite.Url,
							this.m_evalSite.Url,
							this.m_sourceDatabase.Name,
							this.m_request.RetryCount
						});
					}
					else
					{
						SPPreviewSitesManager.DeletePreviewRequest(this.m_sourceDatabase, this.m_request.SiteId);
						ULS.SendTraceTag(1585475U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Upgrade eval site was created and is ready to use - Source site [{0}], Eval site [{1}], Content db [{2}], retry count [{3}]", new object[]
						{
							this.m_sourceSite.Url,
							this.m_evalSite.Url,
							this.m_sourceDatabase.Name,
							this.m_request.RetryCount
						});
						if (this.m_request.SendEmail)
						{
							MailMessage evalSiteCreationMailMessage = MailMessages.GetEvalSiteCreationMailMessage(this.m_sourceSite, this.m_evalSite);
							if (evalSiteCreationMailMessage.To.Count == 0 && evalSiteCreationMailMessage.CC.Count == 0)
							{
								ULS.SendTraceTag(862175U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Email notification cannot be sent for eval site creation for site [{0}] because no email id is set", new object[] { this.m_sourceSite.Url });
							}
							else
							{
								using (SPSmtpClient spsmtpClient = new SPSmtpClient(this.m_sourceSite.WebApplication))
								{
									spsmtpClient.TrySend(evalSiteCreationMailMessage);
								}
							}
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(911498U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site {0}, ID {1}, eval site Url = {2}, Content database = {3}. Eval site creation will be retried during the next timer job run.", new object[]
					{
						this.m_sourceSite.Url,
						this.m_sourceSite.ID.ToString(),
						this.m_evalSiteUrl,
						this.m_sourceDatabase.Name
					});
					this.SetError();
				}
			}
		}

		// Token: 0x06005591 RID: 21905 RVA: 0x002971E8 File Offset: 0x002953E8
		private void SetError()
		{
			this.m_request.Status = PreviewSiteRequestStatus.CreationError;
			SPPreviewSitesManager.SetPreviewRequestState(this.m_sourceSite.ContentDatabase, this.m_request);
		}

		// Token: 0x06005592 RID: 21906 RVA: 0x0029720C File Offset: 0x0029540C
		private void SaveState()
		{
			SPPreviewSitesManager.SetPreviewRequestState(this.m_sourceDatabase, this.m_request);
		}

		// Token: 0x04003475 RID: 13429
		private const int c_maxRetries = 10;

		// Token: 0x04003476 RID: 13430
		private SPPreviewSiteRequest m_request;

		// Token: 0x04003477 RID: 13431
		private SPSite m_sourceSite;

		// Token: 0x04003478 RID: 13432
		private SPSite m_evalSite;

		// Token: 0x04003479 RID: 13433
		private SPContentDatabase m_sourceDatabase;

		// Token: 0x0400347A RID: 13434
		private SPContentDatabase m_destDatabase;

		// Token: 0x0400347B RID: 13435
		private string m_evalSiteUrl;
	}
}
