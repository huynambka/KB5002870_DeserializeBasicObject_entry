using System;
using System.IO;
using System.Net.Mail;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;

namespace Microsoft.SharePoint.Administration;

internal class SPEvalSiteCreator : IDisposable
{
	private const int c_maxRetries = 10;

	private SPPreviewSiteRequest m_request;

	private SPSite m_sourceSite;

	private SPSite m_evalSite;

	private SPContentDatabase m_sourceDatabase;

	private SPContentDatabase m_destDatabase;

	private string m_evalSiteUrl;

	internal SPEvalSiteCreator(SPPreviewSiteRequest request, SPContentDatabase sourceDatabase)
	{
		m_request = request;
		m_sourceDatabase = sourceDatabase;
	}

	internal void Create(SPDatabaseSnapshot snapShot)
	{
		InitUrl();
		InitDestinationDatabase();
		if (!CheckForFatalConditions())
		{
			MakeCopy(snapShot);
			PostCopy();
		}
	}

	public void Dispose()
	{
		if (m_sourceSite != null)
		{
			m_sourceSite.Dispose();
		}
		if (m_evalSite != null)
		{
			m_evalSite.Dispose();
		}
		m_sourceSite = null;
		m_evalSite = null;
	}

	private void InitUrl()
	{
		m_sourceSite = new SPSite(m_request.SiteId);
		m_sourceSite.AdministratorOperationMode = true;
		if (m_request.Status != PreviewSiteRequestStatus.Requested)
		{
			if (m_request.RetryCount < int.MaxValue)
			{
				m_request.RetryCount++;
			}
			ULS.SendTraceTag(1710145u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Retrying eval site creation for site: {0}, ID: {1}, Retry count: {2}", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_request.RetryCount);
		}
		m_request.LastProcessDate = DateTime.UtcNow;
		if (m_request.Status == PreviewSiteRequestStatus.CreationError)
		{
			m_request.Status = PreviewSiteRequestStatus.Requested;
		}
		if (m_request.Status < PreviewSiteRequestStatus.Created)
		{
			m_evalSiteUrl = SPPreviewSitesManager.GetUrlForEvalSite(m_sourceSite);
			if (string.IsNullOrEmpty(m_evalSiteUrl))
			{
				ULS.SendTraceTag(862172u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Eval site url was not found. Failed to create Eval site for site {0}, ID: {1}. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString());
				SetError();
			}
			return;
		}
		try
		{
			m_evalSite = new SPSite(m_request.EvalSiteId);
			m_evalSiteUrl = m_evalSite.Url;
			m_destDatabase = m_evalSite.ContentDatabase;
		}
		catch (FileNotFoundException)
		{
			SetError();
		}
	}

	private void InitDestinationDatabase()
	{
		if (m_request.Status < PreviewSiteRequestStatus.Created)
		{
			SPSiteCreationParameters siteCreationParameters = SPSiteCreationParameters.Create(m_sourceSite.WebApplication, new Uri(m_evalSiteUrl), m_sourceSite.HostHeaderIsSiteName, m_sourceSite.SiteSubscription, m_sourceSite.ContentDatabase.ServiceInstance);
			m_destDatabase = m_sourceSite.WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(siteCreationParameters);
			if (m_destDatabase == null)
			{
				ULS.SendTraceTag(862173u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site {0}, ID {1}. Content db selection returned null. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString());
				SetError();
			}
			ULS.SendTraceTag(862174u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Creating an eval site for site collection {0} with the following parameters: eval site Url = {1}, Content database = {2}, Upgrade request: {3}", m_sourceSite.Url, m_evalSiteUrl, m_destDatabase.Name, m_request.RequestUpgrade);
		}
	}

	private bool CheckForFatalConditions()
	{
		if (CheckForPreviouslyUpgradedSite() || CheckForExcessiveUrlLength() || CheckForExcessiveRetryCount())
		{
			ULS.SendTraceTag(4333779u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "Create eval sites job: Error while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. This site contains one or more conditions such that eval site creation should not be retried. This eval site request will be deleted and will not be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name);
			SPPreviewSitesManager.DeletePreviewRequest(m_sourceDatabase, m_request.SiteId);
			return true;
		}
		return false;
	}

	private bool CheckForPreviouslyUpgradedSite()
	{
		bool result = false;
		try
		{
			if (m_sourceSite.CompatibilityLevel >= 15)
			{
				result = true;
				ULS.SendTraceTag(4333780u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. This site has already been upgraded to the latest major version. This eval site request will be deleted and will not be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4333781u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while checking for a previous V2V upgrade of this site: {4}. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name, ex.ToString());
		}
		return result;
	}

	private bool CheckForExcessiveUrlLength()
	{
		bool result = false;
		try
		{
			if (SPPreviewSitesManager.CheckForExcessiveUrlLength(m_sourceSite, throwException: false))
			{
				result = true;
				ULS.SendTraceTag(4333782u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. This site contains urls that would be too long in the eval site which would prevent site creation. This eval site request will be deleted and will not be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4333783u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while checking for excessive url length in this site: {4}. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name, ex.ToString());
		}
		return result;
	}

	private bool CheckForExcessiveRetryCount()
	{
		bool result = false;
		try
		{
			if (m_request.RetryCount > 10)
			{
				result = true;
				ULS.SendTraceTag(4333784u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Error while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Eval site creation has retried [{4}] times, exceeding the limit of [{5}]. This eval site request will be deleted and will not be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name, m_request.RetryCount, 10);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4333785u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create eval sites job: Warning while creating eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while checking for excessive retry count in this site: {4}. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name, ex.ToString());
		}
		return result;
	}

	private void MakeCopy(SPDatabaseSnapshot snpShot)
	{
		if (m_request.Status >= PreviewSiteRequestStatus.Created)
		{
			return;
		}
		try
		{
			Guid evalSiteId = m_sourceSite.Copy(m_evalSiteUrl, m_sourceSite.HostHeaderIsSiteName, m_destDatabase, snpShot);
			m_request.Status = PreviewSiteRequestStatus.Created;
			m_request.EvalSiteId = evalSiteId;
			m_request.DestinationDatabaseId = m_destDatabase.Id;
			SaveState();
		}
		catch (Exception ex)
		{
			m_request.Status = PreviewSiteRequestStatus.CreationError;
			if (ex is SPException { ErrorCode: -2147024690 })
			{
				ULS.SendTraceTag(4333786u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while copying site due to exceeding the maximum supported URL length: {4}. Eval site creation will not be retried.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name, ex.ToString());
				SPPreviewSitesManager.DeletePreviewRequest(m_sourceDatabase, m_request.SiteId);
			}
			else
			{
				ULS.SendTraceTag(911497u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site [{0}], ID [{1}], Eval site [{2}], Content db [{3}]. Exception thrown while copying site: {4}. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_destDatabase.Name, ex.ToString());
				SetError();
			}
		}
	}

	private void PostCopy()
	{
		if (m_request.Status != PreviewSiteRequestStatus.Created)
		{
			return;
		}
		try
		{
			if (m_evalSite == null)
			{
				m_evalSite = new SPSite(m_evalSiteUrl);
			}
			SPPreviewSitesManager.MarkAsEvalSite(m_evalSite, m_sourceSite);
			SPPreviewSitesManager.MarkAsSourceSite(m_sourceSite, m_evalSite);
			if (m_request.RequestUpgrade)
			{
				SPSiteUpgradeParameters sPSiteUpgradeParameters = new SPSiteUpgradeParameters();
				sPSiteUpgradeParameters.UpgradeType = SPSiteUpgradeType.VersionUpgrade;
				sPSiteUpgradeParameters.QueueOnly = true;
				sPSiteUpgradeParameters.ConsoleOutput = false;
				sPSiteUpgradeParameters.ThrowIfUpgradeNotNeeded = false;
				sPSiteUpgradeParameters.SendEmail = m_request.SendEmail;
				sPSiteUpgradeParameters.CheckConcurrentSiteUpgradeSession = true;
				sPSiteUpgradeParameters.Priority = 10;
				m_evalSite.StartUpgradeBypassAllowUpgradeCheck(sPSiteUpgradeParameters);
				SPPreviewSitesManager.DeletePreviewRequest(m_sourceDatabase, m_request.SiteId);
				ULS.SendTraceTag(1585474u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Upgrade eval site was created and queued for upgrade. Source site [{0}], Eval site [{1}], Content db [{2}], retry count [{3}]", m_sourceSite.Url, m_evalSite.Url, m_sourceDatabase.Name, m_request.RetryCount);
				return;
			}
			SPPreviewSitesManager.DeletePreviewRequest(m_sourceDatabase, m_request.SiteId);
			ULS.SendTraceTag(1585475u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Upgrade eval site was created and is ready to use - Source site [{0}], Eval site [{1}], Content db [{2}], retry count [{3}]", m_sourceSite.Url, m_evalSite.Url, m_sourceDatabase.Name, m_request.RetryCount);
			if (!m_request.SendEmail)
			{
				return;
			}
			System.Net.Mail.MailMessage evalSiteCreationMailMessage = MailMessages.GetEvalSiteCreationMailMessage(m_sourceSite, m_evalSite);
			if (evalSiteCreationMailMessage.To.Count == 0 && evalSiteCreationMailMessage.CC.Count == 0)
			{
				ULS.SendTraceTag(862175u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Create eval sites job: Email notification cannot be sent for eval site creation for site [{0}] because no email id is set", m_sourceSite.Url);
				return;
			}
			using SPSmtpClient sPSmtpClient = new SPSmtpClient(m_sourceSite.WebApplication);
			sPSmtpClient.TrySend(evalSiteCreationMailMessage);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(911498u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Create eval sites job: Failed to create eval site for site {0}, ID {1}, eval site Url = {2}, Content database = {3}. Eval site creation will be retried during the next timer job run.", m_sourceSite.Url, m_sourceSite.ID.ToString(), m_evalSiteUrl, m_sourceDatabase.Name);
			SetError();
		}
	}

	private void SetError()
	{
		m_request.Status = PreviewSiteRequestStatus.CreationError;
		SPPreviewSitesManager.SetPreviewRequestState(m_sourceSite.ContentDatabase, m_request);
	}

	private void SaveState()
	{
		SPPreviewSitesManager.SetPreviewRequestState(m_sourceDatabase, m_request);
	}
}
