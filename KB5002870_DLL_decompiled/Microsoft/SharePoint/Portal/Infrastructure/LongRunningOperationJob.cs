using System;
using System.Threading;
using System.Web.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.Security;
using Microsoft.SharePoint.Portal.SiteAdmin.General;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Infrastructure;

[Obsolete("This class is obsolete.")]
internal abstract class LongRunningOperationJob : IDisposable
{
	private static readonly TimeSpan s_tsMaxBetweenStatusUpdates = new TimeSpan(0, 0, 3);

	internal PortalRight RequiredRight = PortalRight.ManageSite;

	protected SPUserToken m_userToken;

	private bool disposed;

	private Thread m_thJob;

	public Guid m_guidSiteId = Guid.Empty;

	private PortalContext m_ctxCurrent;

	protected SPSite m_site;

	private Guid m_guidJobId = Guid.Empty;

	private string m_strNavigateWhenDoneUrl = string.Empty;

	private string m_strRetryNavigateUrl = string.Empty;

	private string m_strWaitMessage = string.Empty;

	private LocStringId m_lsidWaitMessage;

	private string m_strStatusDescription = string.Empty;

	private string m_jobTitle = string.Empty;

	private LocStringId m_lsidStatusDescription;

	private int m_cTotalOperationsToBePerformed = -1;

	private int m_cOperationsPerformed = -1;

	private DateTime m_dtLastStatusUpdate = DateTime.MinValue;

	private Thread JobThread => m_thJob;

	public bool ThreadIsRunning
	{
		get
		{
			if (JobThread == null)
			{
				return false;
			}
			return JobThread.IsAlive;
		}
	}

	public Guid SiteId => m_guidSiteId;

	public PortalContext PortalContext => m_ctxCurrent;

	protected SPSite Site => m_site;

	public Guid JobId => m_guidJobId;

	public string NavigateWhenDoneUrl
	{
		get
		{
			return m_strNavigateWhenDoneUrl;
		}
		set
		{
			m_strNavigateWhenDoneUrl = value;
		}
	}

	public string RetryNavigateUrl
	{
		get
		{
			return m_strRetryNavigateUrl;
		}
		set
		{
			m_strRetryNavigateUrl = value;
		}
	}

	public string WaitMessage
	{
		get
		{
			return m_strWaitMessage;
		}
		set
		{
			m_strWaitMessage = value;
		}
	}

	public LocStringId WaitMessageLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidWaitMessage;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			m_lsidWaitMessage = value;
			WaitMessage = StringResourceManager.GetString(value);
		}
	}

	public string StatusDescription
	{
		get
		{
			return m_strStatusDescription;
		}
		set
		{
			m_strStatusDescription = value;
		}
	}

	public string JobTitle
	{
		get
		{
			return m_jobTitle;
		}
		set
		{
			m_jobTitle = value;
		}
	}

	public LocStringId StatusDescriptionLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidStatusDescription;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			m_lsidStatusDescription = value;
			StatusDescription = StringResourceManager.GetString(value);
		}
	}

	public int TotalOperationsToBePerformed
	{
		get
		{
			return m_cTotalOperationsToBePerformed;
		}
		set
		{
			m_cTotalOperationsToBePerformed = value;
		}
	}

	public int OperationsPerformed
	{
		get
		{
			return m_cOperationsPerformed;
		}
		set
		{
			m_cOperationsPerformed = value;
		}
	}

	public DateTime LastStatusUpdate => m_dtLastStatusUpdate;

	public bool IsStatusUpdateNeeded
	{
		get
		{
			if (DateTime.UtcNow.Subtract(LastStatusUpdate) > s_tsMaxBetweenStatusUpdates)
			{
				return true;
			}
			return false;
		}
	}

	private LongRunningOperationStatusBucket Status => LongRunningOperationStatusBucket.GetJob(Site, PortalContext, JobId);

	public string StatusPageUrl => ResourceFilePath.LayoutsPageUrlWithSubWeb("LROperationStatus.aspx") + "?" + LongRunningOperationPage.JobIdParameterName + "=" + SPHttpUtility.UrlKeyValueEncode(JobId.ToString());

	public LongRunningOperationJob()
	{
	}

	~LongRunningOperationJob()
	{
		Dispose(disposing: false);
	}

	public virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (m_site != null)
			{
				m_site.Dispose();
			}
			disposed = true;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public void Start(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_userToken = site.UserToken;
		lock (this)
		{
			if (JobId != Guid.Empty)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7057));
			}
			m_guidJobId = Guid.NewGuid();
		}
		try
		{
			m_guidSiteId = site.ID;
			m_ctxCurrent = PortalContext.Current;
			UpdateStatus(LongRunningOperationStatus.NotStarted, site, m_ctxCurrent);
			if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
			{
				SPThreadPool.QueueUserWorkItemWithImpersonation((WaitCallback)ThreadEntryPoint, (object)null);
			}
			else
			{
				SPThreadPool.QueueUserWorkItemWithUserToken((WaitCallback)ThreadEntryPoint, (object)null, m_userToken);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930114923u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperationJob-ForegroundThread: An unhandled exception was caught in the Start method: " + ex.ToString());
			ULS.SendExceptionTag(930114924u, ULSCat.msoulscat_longrunningoperation, ex);
		}
	}

	public void ThreadEntryPoint(object state)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(930114925u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.Verbose, "LongRunningOperationJob-BackgroundThread: Background thread has been started.");
			DateTime utcNow = DateTime.UtcNow;
			LongRunningOperationStatus stStatus = LongRunningOperationStatus.Successful;
			try
			{
				m_site = new SPSite(SiteId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930114926u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperationJob-BackgroundThread: Unable to open SPSite object: " + ex.ToString());
				return;
			}
			UpdateStatus();
			try
			{
				DoWork();
			}
			catch (Exception ex2)
			{
				WaitMessage = "An error was encountered performing this operation. Please see your system administrator.";
				ULS.SendTraceTag(930114930u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperationJob-BackgroundThread: An exception was thrown by the DoWork method of a LongRunningOperation: " + ex2.ToString());
				stStatus = LongRunningOperationStatus.Failed;
			}
			UpdateStatus(stStatus);
			DateTime utcNow2 = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow2.Subtract(utcNow);
			ULS.SendTraceTag(930114931u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.Verbose, "LongRunningOperationJob-BackgroundThread: Total elapsed time of background thread was " + timeSpan.ToString() + ", from " + utcNow.ToString() + " to " + utcNow2.ToString());
		}
		catch (Exception ex3)
		{
			string text = "LongRunningOperationJob-BackgroundThread: An unhandled exception was caught. Exception information: " + ex3.ToString();
			if (ex3.InnerException != null)
			{
				text = text + ", InnerException information: " + ex3.InnerException.ToString();
			}
			ULS.SendTraceTag(930114933u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, text);
			UpdateStatus(LongRunningOperationStatus.Failed);
		}
	}

	protected void UpdateStatus()
	{
		UpdateStatus(LongRunningOperationStatus.Running);
	}

	public abstract void DoWork();

	private void UpdateStatus(LongRunningOperationStatus stStatus)
	{
		UpdateStatus(stStatus, Site, PortalContext);
	}

	private void UpdateStatus(LongRunningOperationStatus stStatus, SPSite site, PortalContext ctx)
	{
		LongRunningOperationStatusBucket longRunningOperationStatusBucket = GetJobStatus(site, ctx, JobId);
		if (longRunningOperationStatusBucket == null)
		{
			longRunningOperationStatusBucket = LongRunningOperationStatusBucket.NewJob(JobId);
		}
		longRunningOperationStatusBucket.Status = stStatus;
		longRunningOperationStatusBucket.WaitMessage = WaitMessage;
		longRunningOperationStatusBucket.StatusDescription = StatusDescription;
		longRunningOperationStatusBucket.NavigateWhenDoneUrl = NavigateWhenDoneUrl;
		longRunningOperationStatusBucket.RetryNavigateUrl = RetryNavigateUrl;
		longRunningOperationStatusBucket.TotalOperationsToBePerformed = TotalOperationsToBePerformed;
		longRunningOperationStatusBucket.OperationsPerformed = OperationsPerformed;
		longRunningOperationStatusBucket.RequiredRight = RequiredRight;
		longRunningOperationStatusBucket.JobTitle = JobTitle;
		longRunningOperationStatusBucket.Update(site, ctx);
		m_dtLastStatusUpdate = DateTime.UtcNow;
	}

	public static LongRunningOperationStatusBucket GetJobStatus(SPSite site, PortalContext ctx, Guid guidJobId)
	{
		return LongRunningOperationStatusBucket.GetJob(site, ctx, guidJobId);
	}
}
