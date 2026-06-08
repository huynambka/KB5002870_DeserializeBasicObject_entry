using System;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal abstract class LongRunningOperationJob : IDisposable
{
	private static readonly TimeSpan s_tsMaxBetweenStatusUpdates = new TimeSpan(0, 0, 3);

	internal SPBasePermissions RequiredRight = SPBasePermissions.ManageWeb;

	protected SPUserToken m_userToken;

	private bool disposed;

	protected CultureInfo m_currentPageThreadCulture;

	protected CultureInfo m_currentPageThreadUICulture;

	private Thread m_thJob;

	public Guid m_guidSiteId = Guid.Empty;

	private SPContext m_ctxCurrent;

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

	public SPContext SPContext => m_ctxCurrent;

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
			return m_lsidWaitMessage;
		}
		set
		{
			m_lsidWaitMessage = value;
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
			return m_lsidStatusDescription;
		}
		set
		{
			m_lsidStatusDescription = value;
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

	private LongRunningOperationStatusBucket Status => LongRunningOperationStatusBucket.GetJob(Site, SPContext, JobId);

	public string StatusPageUrl
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder("/_admin");
			stringBuilder.Append("/LROperationStatus.aspx");
			stringBuilder.Append("?");
			stringBuilder.Append("JobId");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(JobId.ToString()));
			return stringBuilder.ToString();
		}
	}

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
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void Start(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_userToken = site.UserToken;
		m_currentPageThreadCulture = Thread.CurrentThread.CurrentCulture;
		m_currentPageThreadUICulture = Thread.CurrentThread.CurrentUICulture;
		lock (this)
		{
			if (JobId != Guid.Empty)
			{
				throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation"));
			}
			m_guidJobId = Guid.NewGuid();
		}
		try
		{
			m_guidSiteId = site.ID;
			m_ctxCurrent = SPContext.Current;
			UpdateStatus(LongRunningOperationStatus.NotStarted, site, m_ctxCurrent);
			if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
			{
				SPThreadPool.QueueUserWorkItemWithImpersonation(ThreadEntryPoint, null);
			}
			else
			{
				SPThreadPool.QueueUserWorkItemWithUserToken(ThreadEntryPoint, null, m_userToken);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(962999915u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperationJob-ForegroundThread: An unhandled exception was caught in the Start method: " + ex.ToString());
			ULS.SendExceptionTag(962999916u, ULSCat.msoulscat_WSS_General, ex);
		}
	}

	public void ThreadEntryPoint(object state)
	{
		CultureInfo currentUICulture = null;
		CultureInfo currentCulture = null;
		try
		{
			ULS.SendTraceTag(962999917u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LongRunningOperationJob-BackgroundThread: Background thread has been started.");
			DateTime utcNow = DateTime.UtcNow;
			LongRunningOperationStatus stStatus = LongRunningOperationStatus.Successful;
			currentUICulture = Thread.CurrentThread.CurrentUICulture;
			currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				m_site = new SPSite(SiteId);
				Utility.SetThreadCulture(m_currentPageThreadCulture, m_currentPageThreadUICulture, force: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(962999918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperationJob-BackgroundThread: Unable to open SPSite object: " + ex.ToString());
				UpdateStatus(LongRunningOperationStatus.Failed);
				return;
			}
			UpdateStatus();
			try
			{
				DoWork();
			}
			catch (Exception ex2)
			{
				WaitMessage = SPResource.GetString("BDC_ImportErrorWaitMessage");
				ULS.SendTraceTag(962999919u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperationJob-BackgroundThread: An exception was thrown by the DoWork method of a LongRunningOperation: " + ex2.ToString());
				stStatus = LongRunningOperationStatus.Failed;
			}
			UpdateStatus(stStatus);
			DateTime utcNow2 = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow2.Subtract(utcNow);
			ULS.SendTraceTag(962999920u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LongRunningOperationJob-BackgroundThread: Total elapsed time of background thread was " + timeSpan.ToString() + ", from " + utcNow.ToString() + " to " + utcNow2.ToString());
		}
		catch (Exception ex3)
		{
			string text = "LongRunningOperationJob-BackgroundThread: An unhandled exception was caught. Exception information: " + ex3.ToString();
			if (ex3.InnerException != null)
			{
				text = text + ", InnerException information: " + ex3.InnerException.ToString();
			}
			ULS.SendTraceTag(962999921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			UpdateStatus(LongRunningOperationStatus.Failed);
		}
		finally
		{
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
			Thread.CurrentThread.CurrentCulture = currentCulture;
			Dispose();
		}
	}

	protected void UpdateStatus()
	{
		UpdateStatus(LongRunningOperationStatus.Running);
	}

	public abstract void DoWork();

	private void UpdateStatus(LongRunningOperationStatus stStatus)
	{
		UpdateStatus(stStatus, Site, SPContext);
	}

	private void UpdateStatus(LongRunningOperationStatus stStatus, SPSite site, SPContext ctx)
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

	public static LongRunningOperationStatusBucket GetJobStatus(SPSite site, SPContext ctx, Guid guidJobId)
	{
		return LongRunningOperationStatusBucket.GetJob(site, ctx, guidJobId);
	}
}
