using System;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001FF2 RID: 8178
	internal abstract class LongRunningOperationJob : IDisposable
	{
		// Token: 0x060142A9 RID: 82601 RVA: 0x007CF270 File Offset: 0x007CD470
		public LongRunningOperationJob()
		{
		}

		// Token: 0x060142AA RID: 82602 RVA: 0x007CF2F8 File Offset: 0x007CD4F8
		~LongRunningOperationJob()
		{
			this.Dispose(false);
		}

		// Token: 0x170060F6 RID: 24822
		// (get) Token: 0x060142AB RID: 82603 RVA: 0x007CF328 File Offset: 0x007CD528
		private Thread JobThread
		{
			get
			{
				return this.m_thJob;
			}
		}

		// Token: 0x170060F7 RID: 24823
		// (get) Token: 0x060142AC RID: 82604 RVA: 0x007CF330 File Offset: 0x007CD530
		public bool ThreadIsRunning
		{
			get
			{
				return this.JobThread != null && this.JobThread.IsAlive;
			}
		}

		// Token: 0x170060F8 RID: 24824
		// (get) Token: 0x060142AD RID: 82605 RVA: 0x007CF347 File Offset: 0x007CD547
		public Guid SiteId
		{
			get
			{
				return this.m_guidSiteId;
			}
		}

		// Token: 0x170060F9 RID: 24825
		// (get) Token: 0x060142AE RID: 82606 RVA: 0x007CF34F File Offset: 0x007CD54F
		public SPContext SPContext
		{
			get
			{
				return this.m_ctxCurrent;
			}
		}

		// Token: 0x170060FA RID: 24826
		// (get) Token: 0x060142AF RID: 82607 RVA: 0x007CF357 File Offset: 0x007CD557
		protected SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x170060FB RID: 24827
		// (get) Token: 0x060142B0 RID: 82608 RVA: 0x007CF35F File Offset: 0x007CD55F
		public Guid JobId
		{
			get
			{
				return this.m_guidJobId;
			}
		}

		// Token: 0x170060FC RID: 24828
		// (get) Token: 0x060142B1 RID: 82609 RVA: 0x007CF367 File Offset: 0x007CD567
		// (set) Token: 0x060142B2 RID: 82610 RVA: 0x007CF36F File Offset: 0x007CD56F
		public string NavigateWhenDoneUrl
		{
			get
			{
				return this.m_strNavigateWhenDoneUrl;
			}
			set
			{
				this.m_strNavigateWhenDoneUrl = value;
			}
		}

		// Token: 0x170060FD RID: 24829
		// (get) Token: 0x060142B3 RID: 82611 RVA: 0x007CF378 File Offset: 0x007CD578
		// (set) Token: 0x060142B4 RID: 82612 RVA: 0x007CF380 File Offset: 0x007CD580
		public string RetryNavigateUrl
		{
			get
			{
				return this.m_strRetryNavigateUrl;
			}
			set
			{
				this.m_strRetryNavigateUrl = value;
			}
		}

		// Token: 0x170060FE RID: 24830
		// (get) Token: 0x060142B5 RID: 82613 RVA: 0x007CF389 File Offset: 0x007CD589
		// (set) Token: 0x060142B6 RID: 82614 RVA: 0x007CF391 File Offset: 0x007CD591
		public string WaitMessage
		{
			get
			{
				return this.m_strWaitMessage;
			}
			set
			{
				this.m_strWaitMessage = value;
			}
		}

		// Token: 0x170060FF RID: 24831
		// (get) Token: 0x060142B7 RID: 82615 RVA: 0x007CF39A File Offset: 0x007CD59A
		// (set) Token: 0x060142B8 RID: 82616 RVA: 0x007CF3A2 File Offset: 0x007CD5A2
		public LocStringId WaitMessageLocId
		{
			get
			{
				return this.m_lsidWaitMessage;
			}
			set
			{
				this.m_lsidWaitMessage = value;
			}
		}

		// Token: 0x17006100 RID: 24832
		// (get) Token: 0x060142B9 RID: 82617 RVA: 0x007CF3AB File Offset: 0x007CD5AB
		// (set) Token: 0x060142BA RID: 82618 RVA: 0x007CF3B3 File Offset: 0x007CD5B3
		public string StatusDescription
		{
			get
			{
				return this.m_strStatusDescription;
			}
			set
			{
				this.m_strStatusDescription = value;
			}
		}

		// Token: 0x17006101 RID: 24833
		// (get) Token: 0x060142BB RID: 82619 RVA: 0x007CF3BC File Offset: 0x007CD5BC
		// (set) Token: 0x060142BC RID: 82620 RVA: 0x007CF3C4 File Offset: 0x007CD5C4
		public string JobTitle
		{
			get
			{
				return this.m_jobTitle;
			}
			set
			{
				this.m_jobTitle = value;
			}
		}

		// Token: 0x17006102 RID: 24834
		// (get) Token: 0x060142BD RID: 82621 RVA: 0x007CF3CD File Offset: 0x007CD5CD
		// (set) Token: 0x060142BE RID: 82622 RVA: 0x007CF3D5 File Offset: 0x007CD5D5
		public LocStringId StatusDescriptionLocId
		{
			get
			{
				return this.m_lsidStatusDescription;
			}
			set
			{
				this.m_lsidStatusDescription = value;
			}
		}

		// Token: 0x17006103 RID: 24835
		// (get) Token: 0x060142BF RID: 82623 RVA: 0x007CF3DE File Offset: 0x007CD5DE
		// (set) Token: 0x060142C0 RID: 82624 RVA: 0x007CF3E6 File Offset: 0x007CD5E6
		public int TotalOperationsToBePerformed
		{
			get
			{
				return this.m_cTotalOperationsToBePerformed;
			}
			set
			{
				this.m_cTotalOperationsToBePerformed = value;
			}
		}

		// Token: 0x17006104 RID: 24836
		// (get) Token: 0x060142C1 RID: 82625 RVA: 0x007CF3EF File Offset: 0x007CD5EF
		// (set) Token: 0x060142C2 RID: 82626 RVA: 0x007CF3F7 File Offset: 0x007CD5F7
		public int OperationsPerformed
		{
			get
			{
				return this.m_cOperationsPerformed;
			}
			set
			{
				this.m_cOperationsPerformed = value;
			}
		}

		// Token: 0x17006105 RID: 24837
		// (get) Token: 0x060142C3 RID: 82627 RVA: 0x007CF400 File Offset: 0x007CD600
		public DateTime LastStatusUpdate
		{
			get
			{
				return this.m_dtLastStatusUpdate;
			}
		}

		// Token: 0x17006106 RID: 24838
		// (get) Token: 0x060142C4 RID: 82628 RVA: 0x007CF408 File Offset: 0x007CD608
		public bool IsStatusUpdateNeeded
		{
			get
			{
				return DateTime.UtcNow.Subtract(this.LastStatusUpdate) > LongRunningOperationJob.s_tsMaxBetweenStatusUpdates;
			}
		}

		// Token: 0x17006107 RID: 24839
		// (get) Token: 0x060142C5 RID: 82629 RVA: 0x007CF437 File Offset: 0x007CD637
		private LongRunningOperationStatusBucket Status
		{
			get
			{
				return LongRunningOperationStatusBucket.GetJob(this.Site, this.SPContext, this.JobId);
			}
		}

		// Token: 0x17006108 RID: 24840
		// (get) Token: 0x060142C6 RID: 82630 RVA: 0x007CF450 File Offset: 0x007CD650
		public string StatusPageUrl
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder("/_admin");
				stringBuilder.Append("/LROperationStatus.aspx");
				stringBuilder.Append("?");
				stringBuilder.Append("JobId");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(this.JobId.ToString()));
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060142C7 RID: 82631 RVA: 0x007CF4BE File Offset: 0x007CD6BE
		public virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (this.m_site != null)
				{
					this.m_site.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x060142C8 RID: 82632 RVA: 0x007CF4E2 File Offset: 0x007CD6E2
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060142C9 RID: 82633 RVA: 0x007CF4F4 File Offset: 0x007CD6F4
		public void Start(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_userToken = site.UserToken;
			this.m_currentPageThreadCulture = Thread.CurrentThread.CurrentCulture;
			this.m_currentPageThreadUICulture = Thread.CurrentThread.CurrentUICulture;
			lock (this)
			{
				if (this.JobId != Guid.Empty)
				{
					throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation", new object[0]));
				}
				this.m_guidJobId = Guid.NewGuid();
			}
			try
			{
				this.m_guidSiteId = site.ID;
				this.m_ctxCurrent = SPContext.Current;
				this.UpdateStatus(LongRunningOperationStatus.NotStarted, site, this.m_ctxCurrent);
				if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
				{
					SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(this.ThreadEntryPoint), null);
				}
				else
				{
					SPThreadPool.QueueUserWorkItemWithUserToken(new WaitCallback(this.ThreadEntryPoint), null, this.m_userToken);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(962999915U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperationJob-ForegroundThread: An unhandled exception was caught in the Start method: " + ex.ToString());
				ULS.SendExceptionTag(962999916U, ULSCat.msoulscat_WSS_General, ex);
			}
		}

		// Token: 0x060142CA RID: 82634 RVA: 0x007CF634 File Offset: 0x007CD834
		public void ThreadEntryPoint(object state)
		{
			CultureInfo cultureInfo = null;
			CultureInfo cultureInfo2 = null;
			try
			{
				ULS.SendTraceTag(962999917U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LongRunningOperationJob-BackgroundThread: Background thread has been started.");
				DateTime utcNow = DateTime.UtcNow;
				LongRunningOperationStatus longRunningOperationStatus = LongRunningOperationStatus.Successful;
				cultureInfo = Thread.CurrentThread.CurrentUICulture;
				cultureInfo2 = Thread.CurrentThread.CurrentCulture;
				try
				{
					this.m_site = new SPSite(this.SiteId);
					Utility.SetThreadCulture(this.m_currentPageThreadCulture, this.m_currentPageThreadUICulture, true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(962999918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperationJob-BackgroundThread: Unable to open SPSite object: " + ex.ToString());
					this.UpdateStatus(LongRunningOperationStatus.Failed);
					return;
				}
				this.UpdateStatus();
				try
				{
					this.DoWork();
				}
				catch (Exception ex2)
				{
					this.WaitMessage = SPResource.GetString("BDC_ImportErrorWaitMessage", new object[0]);
					ULS.SendTraceTag(962999919U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperationJob-BackgroundThread: An exception was thrown by the DoWork method of a LongRunningOperation: " + ex2.ToString());
					longRunningOperationStatus = LongRunningOperationStatus.Failed;
				}
				this.UpdateStatus(longRunningOperationStatus);
				DateTime utcNow2 = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow2.Subtract(utcNow);
				ULS.SendTraceTag(962999920U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Concat(new string[]
				{
					"LongRunningOperationJob-BackgroundThread: Total elapsed time of background thread was ",
					timeSpan.ToString(),
					", from ",
					utcNow.ToString(),
					" to ",
					utcNow2.ToString()
				}));
			}
			catch (Exception ex3)
			{
				string text = "LongRunningOperationJob-BackgroundThread: An unhandled exception was caught. Exception information: " + ex3.ToString();
				if (ex3.InnerException != null)
				{
					text = text + ", InnerException information: " + ex3.InnerException.ToString();
				}
				ULS.SendTraceTag(962999921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				this.UpdateStatus(LongRunningOperationStatus.Failed);
			}
			finally
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
				Thread.CurrentThread.CurrentCulture = cultureInfo2;
				this.Dispose();
			}
		}

		// Token: 0x060142CB RID: 82635 RVA: 0x007CF87C File Offset: 0x007CDA7C
		protected void UpdateStatus()
		{
			this.UpdateStatus(LongRunningOperationStatus.Running);
		}

		// Token: 0x060142CC RID: 82636
		public abstract void DoWork();

		// Token: 0x060142CD RID: 82637 RVA: 0x007CF885 File Offset: 0x007CDA85
		private void UpdateStatus(LongRunningOperationStatus stStatus)
		{
			this.UpdateStatus(stStatus, this.Site, this.SPContext);
		}

		// Token: 0x060142CE RID: 82638 RVA: 0x007CF89C File Offset: 0x007CDA9C
		private void UpdateStatus(LongRunningOperationStatus stStatus, SPSite site, SPContext ctx)
		{
			LongRunningOperationStatusBucket longRunningOperationStatusBucket = LongRunningOperationJob.GetJobStatus(site, ctx, this.JobId);
			if (longRunningOperationStatusBucket == null)
			{
				longRunningOperationStatusBucket = LongRunningOperationStatusBucket.NewJob(this.JobId);
			}
			longRunningOperationStatusBucket.Status = stStatus;
			longRunningOperationStatusBucket.WaitMessage = this.WaitMessage;
			longRunningOperationStatusBucket.StatusDescription = this.StatusDescription;
			longRunningOperationStatusBucket.NavigateWhenDoneUrl = this.NavigateWhenDoneUrl;
			longRunningOperationStatusBucket.RetryNavigateUrl = this.RetryNavigateUrl;
			longRunningOperationStatusBucket.TotalOperationsToBePerformed = this.TotalOperationsToBePerformed;
			longRunningOperationStatusBucket.OperationsPerformed = this.OperationsPerformed;
			longRunningOperationStatusBucket.RequiredRight = this.RequiredRight;
			longRunningOperationStatusBucket.JobTitle = this.JobTitle;
			longRunningOperationStatusBucket.Update(site, ctx);
			this.m_dtLastStatusUpdate = DateTime.UtcNow;
		}

		// Token: 0x060142CF RID: 82639 RVA: 0x007CF940 File Offset: 0x007CDB40
		public static LongRunningOperationStatusBucket GetJobStatus(SPSite site, SPContext ctx, Guid guidJobId)
		{
			return LongRunningOperationStatusBucket.GetJob(site, ctx, guidJobId);
		}

		// Token: 0x0400D36E RID: 54126
		private static readonly TimeSpan s_tsMaxBetweenStatusUpdates = new TimeSpan(0, 0, 3);

		// Token: 0x0400D36F RID: 54127
		internal SPBasePermissions RequiredRight = SPBasePermissions.ManageWeb;

		// Token: 0x0400D370 RID: 54128
		protected SPUserToken m_userToken;

		// Token: 0x0400D371 RID: 54129
		private bool disposed;

		// Token: 0x0400D372 RID: 54130
		protected CultureInfo m_currentPageThreadCulture;

		// Token: 0x0400D373 RID: 54131
		protected CultureInfo m_currentPageThreadUICulture;

		// Token: 0x0400D374 RID: 54132
		private Thread m_thJob;

		// Token: 0x0400D375 RID: 54133
		public Guid m_guidSiteId = Guid.Empty;

		// Token: 0x0400D376 RID: 54134
		private SPContext m_ctxCurrent;

		// Token: 0x0400D377 RID: 54135
		protected SPSite m_site;

		// Token: 0x0400D378 RID: 54136
		private Guid m_guidJobId = Guid.Empty;

		// Token: 0x0400D379 RID: 54137
		private string m_strNavigateWhenDoneUrl = string.Empty;

		// Token: 0x0400D37A RID: 54138
		private string m_strRetryNavigateUrl = string.Empty;

		// Token: 0x0400D37B RID: 54139
		private string m_strWaitMessage = string.Empty;

		// Token: 0x0400D37C RID: 54140
		private LocStringId m_lsidWaitMessage;

		// Token: 0x0400D37D RID: 54141
		private string m_strStatusDescription = string.Empty;

		// Token: 0x0400D37E RID: 54142
		private string m_jobTitle = string.Empty;

		// Token: 0x0400D37F RID: 54143
		private LocStringId m_lsidStatusDescription;

		// Token: 0x0400D380 RID: 54144
		private int m_cTotalOperationsToBePerformed = -1;

		// Token: 0x0400D381 RID: 54145
		private int m_cOperationsPerformed = -1;

		// Token: 0x0400D382 RID: 54146
		private DateTime m_dtLastStatusUpdate = DateTime.MinValue;
	}
}
