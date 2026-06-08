using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class LongRunningOperationJob
{
	public enum OperationStatus
	{
		NotStarted = 1,
		Running,
		Successful,
		Failed
	}

	public enum OperationType
	{
		Copy,
		Move,
		Delete,
		VariationSitePropagation,
		VariationPagePropagation,
		VariationCreateHierarchies,
		VariationCreateSite,
		VariationCreatePage,
		VariationImport,
		Generic,
		VariationTranslationExport,
		VariationTranslationImport
	}

	internal const string SuccessXmlTag = "success";

	internal const string ErrorXmlTag = "error";

	internal const string CustomDataXmlTag = "customData";

	internal const string VariationOperationType = "Variation";

	private static readonly TimeSpan maxTimeBetweenStatusUpdates = new TimeSpan(0, 0, 3);

	private string privateLockObject = "";

	private Guid siteId = Guid.Empty;

	private string siteUrl;

	private string userId;

	private SPUserToken siteUserToken;

	private SPSite site;

	private SPSite editSite;

	private Guid jobId = Guid.Empty;

	private string navigateWhenDoneUrl = string.Empty;

	private string title = "";

	private string errorString;

	private StringBuilder successString = new StringBuilder();

	private string retryNavigateUrl = string.Empty;

	private string waitMessage = string.Empty;

	private string statusDescription = string.Empty;

	private bool redirectWhenFinished;

	private OperationType typeOfOperation = OperationType.Generic;

	private string gearsImageUrl = "/_Layouts/Images/gears_an.gif";

	private int totalOperationsToBePerformed;

	private int operationsPerformed;

	private DateTime timeLastStatusUpdate = DateTime.MinValue;

	private bool userCanCancel;

	private bool userRequestedCancel;

	private Guid previousJobId;

	private Guid originalJobId;

	private LongRunningOperationStatus previousStatus;

	private int timeToWait = 3000;

	private EventWaitHandle waitHandle;

	private string retryInformation;

	public bool ThreadIsRunning { get; private set; }

	public Guid SiteId => siteId;

	public string SiteUrl => siteUrl;

	protected SPSite Site
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			if (site == null)
			{
				site = new SPSite(siteUrl, siteUserToken);
			}
			return site;
		}
	}

	private SPSite EditSite
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			if (editSite == null)
			{
				ULS.SendTraceTag(947549299u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LongRunningOperationJob.EditSite - Someone is using the edit site after the thread has finished.");
				editSite = new SPSite(SiteId);
			}
			return editSite;
		}
	}

	public Guid JobId => jobId;

	public string NavigateWhenDoneUrl
	{
		get
		{
			return navigateWhenDoneUrl;
		}
		set
		{
			navigateWhenDoneUrl = value;
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string ErrorString => "<errors>" + errorString + "</errors>";

	public string SuccessString => "<successes>" + successString.ToString() + "</successes>";

	public string RetryNavigateUrl
	{
		get
		{
			return retryNavigateUrl;
		}
		set
		{
			retryNavigateUrl = value;
		}
	}

	public string WaitMessage
	{
		get
		{
			return waitMessage;
		}
		set
		{
			waitMessage = value;
		}
	}

	public string StatusDescription
	{
		get
		{
			return statusDescription;
		}
		set
		{
			statusDescription = value;
		}
	}

	public bool RedirectWhenFinished
	{
		get
		{
			return redirectWhenFinished;
		}
		set
		{
			redirectWhenFinished = value;
		}
	}

	public OperationType TypeOfOperation
	{
		get
		{
			return typeOfOperation;
		}
		set
		{
			typeOfOperation = value;
		}
	}

	public string GearsImageUrl
	{
		get
		{
			return gearsImageUrl;
		}
		set
		{
			gearsImageUrl = value;
		}
	}

	public int TotalOperationsToBePerformed
	{
		get
		{
			return totalOperationsToBePerformed;
		}
		set
		{
			totalOperationsToBePerformed = value;
		}
	}

	public int OperationsPerformed
	{
		get
		{
			return operationsPerformed;
		}
		set
		{
			operationsPerformed = value;
		}
	}

	public DateTime LastStatusUpdate => timeLastStatusUpdate;

	public bool IsStatusUpdateNeeded
	{
		get
		{
			if (DateTime.UtcNow.Subtract(LastStatusUpdate) > maxTimeBetweenStatusUpdates)
			{
				return true;
			}
			return false;
		}
	}

	public string StatusPageUrl
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(SiteId);
			try
			{
				return GetStatusPageUrl(val.RootWeb);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public bool UserCanCancel
	{
		get
		{
			return userCanCancel;
		}
		set
		{
			userCanCancel = value;
		}
	}

	public bool UserRequestedCancel => userRequestedCancel;

	public LongRunningOperationStatus PreviousStatus => previousStatus;

	public int MillisecondsToWaitForFinish
	{
		get
		{
			return timeToWait;
		}
		set
		{
			if (value > -2)
			{
				timeToWait = value;
			}
		}
	}

	public string RetryInformation
	{
		get
		{
			return retryInformation;
		}
		set
		{
			retryInformation = value;
		}
	}

	protected LongRunningOperationJob()
	{
		ThreadIsRunning = false;
	}

	public void SetError(Exception ex)
	{
		SetError(ex, "");
	}

	public void SetError(string customData)
	{
		SetError(null, customData);
	}

	public void SetError(Exception ex, string customData)
	{
		errorString += "<error>";
		if (ex != null)
		{
			string text = errorString;
			errorString = text + "<message>" + SPEncode.HtmlEncode(ex.Message) + "</message><full>" + SPEncode.HtmlEncode(ex.ToString()) + "</full>";
		}
		if (customData != null)
		{
			errorString = errorString + "<customData>" + SPEncode.HtmlEncode(customData) + "</customData>";
		}
		errorString += "</error>";
	}

	internal void SetErrorString(LongRunningOperationJob sourceJob)
	{
		errorString = sourceJob.errorString;
	}

	public void AddSuccess(string successMessage)
	{
		successString.Append("<success> " + SPEncode.HtmlEncode(successMessage) + "</success>");
	}

	public string Start(SPWeb currentUserWeb, Guid previousJobId)
	{
		CommonUtilities.ConfirmNotNull(currentUserWeb, "currentUserWeb");
		if (previousJobId != Guid.Empty)
		{
			this.previousJobId = previousJobId;
			previousStatus = LongRunningOperationStatus.GetJob(currentUserWeb.Site, previousJobId);
			if (previousStatus != null)
			{
				originalJobId = previousStatus.OriginalJobId;
			}
		}
		return Start(currentUserWeb);
	}

	public string Start(SPWeb currentUserWeb)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CommonUtilities.ConfirmNotNull(currentUserWeb, "currentUserWeb");
		if (!SPUtility.ValidateFormDigest())
		{
			throw new InvalidOperationException();
		}
		SPSite site = currentUserWeb.Site;
		if (site.Features[FeatureIds.PublishingResources] == null)
		{
			throw new InvalidOperationException(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("LroFailureMessage", Resources.GetBrandString("PublishingUberSiteFeatureTitle"))));
		}
		SPUser currentUser = currentUserWeb.CurrentUser;
		string retVal = retryNavigateUrl;
		lock (privateLockObject)
		{
			if (JobId != Guid.Empty)
			{
				throw new InvalidOperationException(Resources.GetString("LongRunningOperObjectUsedText"));
			}
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					ULS.SendWatsonOnExceptionTag(943289908u, ULSCat.msoulscat_CMS_Publishing, "LRO - Could not create job", fRethrowException: false, delegate
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						SPSite val2 = new SPSite(site.ID);
						try
						{
							SPWeb rootWeb = val2.RootWeb;
							try
							{
								rootWeb.AllowUnsafeUpdates = true;
								SPList listByUrl = Store.GetListByUrl(rootWeb, "Long Running Operation Status");
								SPListItem val3 = listByUrl.AddItem();
								((SPItem)val3)["Status"] = Enum.GetName(typeof(OperationStatus), OperationStatus.NotStarted);
								((SPItem)val3)["User Name"] = ((SPMember)currentUser).ID.ToString(CultureInfo.InvariantCulture);
								((SPItem)val3)["Gears Image"] = GearsImageUrl;
								((SPItem)val3).Update();
								jobId = val3.UniqueId;
							}
							finally
							{
								((IDisposable)rootWeb)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}, delegate
					{
					}, delegate
					{
					});
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		ULS.SendWatsonOnExceptionTag(943289909u, ULSCat.msoulscat_CMS_Publishing, "LRO - An error occurred in the start method", fRethrowException: false, delegate
		{
			siteId = site.ID;
			siteUrl = site.Url;
			siteUserToken = site.UserToken;
			userId = ((SPMember)currentUser).ID.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(947549300u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LRO - Starting background thread, job={0}, this={1}", Title, GetHashCode().ToString(CultureInfo.InvariantCulture));
			waitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);
			Thread currentThread = Thread.CurrentThread;
			WaitCallback waitCallback = delegate
			{
				try
				{
					ThreadIsRunning = true;
					using (new ThreadCultureScope(currentThread.CurrentCulture, currentThread.CurrentUICulture))
					{
						ThreadEntryPoint();
					}
				}
				finally
				{
					ThreadIsRunning = false;
				}
			};
			if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
			{
				SPThreadPool.QueueUserWorkItemWithImpersonation(waitCallback, (object)null);
			}
			else
			{
				SPThreadPool.QueueUserWorkItemWithUserToken(waitCallback, (object)null, siteUserToken);
			}
			if (waitHandle.WaitOne(timeToWait, exitContext: true) && RedirectWhenFinished && NavigateWhenDoneUrl != null)
			{
				retVal = NavigateWhenDoneUrl;
			}
			else
			{
				retVal = GetStatusPageUrl(currentUserWeb);
			}
		}, delegate
		{
		}, delegate
		{
		});
		return retVal;
	}

	public void ThreadEntryPoint()
	{
		string lroSiteUrl = "";
		ULS.SendWatsonOnExceptionTag(943289910u, ULSCat.msoulscat_CMS_Publishing, "LRO - An unhandled exception was caught in ThreadEntryPoint", fRethrowException: false, delegate
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected O, but got Unknown
			CodeToRunElevated val = null;
			ULS.SendTraceTag(947549301u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "LongRunningOperationJob.ThreadEntryPoint() about to call AppDomainUnloadListener.AcquireReaderLock().");
			AppDomainUnloadListener.GetRunningLROCount().AcquireReaderLock(-1);
			ULS.SendTraceTag(913799543u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LRO - Background thread has been started, job={0}.", Title);
			DateTime utcNow = DateTime.UtcNow;
			OperationStatus finalStatus = OperationStatus.Successful;
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0036: Unknown result type (might be due to invalid IL or missing references)
						//IL_0040: Expected O, but got Unknown
						lroSiteUrl = SiteUrl;
						editSite = new SPSite(SiteUrl);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(913799544u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LRO - Unable to open SPSite object: {0} ", ex.ToString());
				return;
			}
			UpdateStatus();
			ULS.SendWatsonOnExceptionTag(943289911u, ULSCat.msoulscat_CMS_Publishing, "LRO - An exception was thrown by the DoWork method of a LongRunningOperation", fRethrowException: false, delegate
			{
				DoWork();
			}, delegate(Exception ex2)
			{
				WaitMessage = Resources.GetString("LroDoWorkExceptionMessage");
				StatusDescription = "<p><b>" + ex2.Message.Replace(Environment.NewLine, "<br>") + "</b></p><br>" + Resources.GetString("LroDoWorkExceptionStatusDescription");
				Guid guid = ULS.CorrelationGetVisibleID();
				if (!guid.Equals(Guid.Empty))
				{
					LongRunningOperationJob longRunningOperationJob = this;
					longRunningOperationJob.StatusDescription = longRunningOperationJob.StatusDescription + "<p>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + " " + guid.ToString()) + "</p>";
				}
				LongRunningOperationJob longRunningOperationJob2 = this;
				longRunningOperationJob2.StatusDescription = longRunningOperationJob2.StatusDescription + "<p>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageDateTime", new object[0]) + " " + DateTime.Now.ToString()) + "</p>";
				SetError(ex2);
				redirectWhenFinished = false;
				finalStatus = OperationStatus.Failed;
			}, delegate
			{
			});
			UpdateStatus(finalStatus);
			DateTime utcNow2 = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow2.Subtract(utcNow);
			ULS.SendTraceTag(913799546u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LRO - Total elapsed time of background thread was {0} {1} {2} {3} {4}, job={5}", timeSpan.ToString(), ", from ", utcNow.ToString(), " to ", utcNow2.ToString(), Title);
		}, delegate(Exception ex)
		{
			SetError(ex);
			UpdateStatus(OperationStatus.Failed);
		}, delegate
		{
			if (editSite != null)
			{
				editSite.Close();
			}
			editSite = null;
			if (site != null)
			{
				site.Close();
				site = null;
			}
			waitHandle.Set();
			ULS.SendTraceTag(947549302u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "LongRunningOperationJob.ThreadEntryPoint() about to call AppDomainUnloadListener.ReleaseReaderLock().");
			AppDomainUnloadListener.GetRunningLROCount().ReleaseReaderLock();
			if (lroSiteUrl != "")
			{
				LongRunningOperationStatus.PurgeOldEntries(lroSiteUrl, "Long Running Operation Status");
			}
		});
	}

	protected void UpdateStatus()
	{
		UpdateStatus(OperationStatus.Running);
	}

	internal void UpdateStatusRunning()
	{
		UpdateStatus(OperationStatus.Running);
	}

	internal void CloseSiteAndWeb()
	{
		if (editSite != null)
		{
			if (editSite.RootWeb != null)
			{
				editSite.RootWeb.Close();
			}
			editSite.Close();
			editSite = null;
		}
		if (site != null)
		{
			site.Close();
			site = null;
		}
	}

	public abstract void DoWork();

	private string GetStatusPageUrl(SPWeb redirectWeb)
	{
		CommonUtilities.ConfirmNotNull(redirectWeb, "redirectWeb");
		return CommonUtilities.ConcatUrls(redirectWeb.ServerRelativeUrl, SPUtility.GetLayoutsFolder(redirectWeb) + "/LongRunningOperationProgress.aspx?JobId=" + SPHttpUtility.UrlKeyValueEncode(JobId.ToString()));
	}

	private void UpdateStatus(OperationStatus status)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateStatus(status, EditSite);
		});
	}

	private void UpdateStatus(OperationStatus status, SPSite site)
	{
		ULS.SendTraceTag(947549303u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LongRunningOperationJob.UpdateStatus(): {0}, this={1}", status.ToString(), GetHashCode().ToString(CultureInfo.InvariantCulture));
		int maxUpdateAttempts = 2;
		int updatesAttempted = 0;
		ULS.SendWatsonOnExceptionTag(943289912u, ULSCat.msoulscat_CMS_Publishing, "LRO - Could not update job status", fRethrowException: false, checked(delegate
		{
			ULS.SendTraceTag(947549304u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LRO - Starting status update: {0}", status.ToString());
			LongRunningOperationStatus job = LongRunningOperationStatus.GetJob(site, JobId);
			job.Status = status;
			job.WaitMessage = WaitMessage;
			job.StatusDescription = StatusDescription;
			job.NavigateWhenDoneUrl = NavigateWhenDoneUrl;
			job.RetryNavigateUrl = RetryNavigateUrl;
			job.TotalOperationsToBePerformed = TotalOperationsToBePerformed;
			job.OperationsPerformed = OperationsPerformed;
			job.ErrorsEncountered = errorString;
			job.UserCanCancel = userCanCancel;
			job.RedirectWhenFinished = redirectWhenFinished;
			job.GearsImageUrl = gearsImageUrl;
			job.SuccessesEncountered = successString.ToString();
			job.RetryInformation = retryInformation;
			job.PreviousJobId = previousJobId;
			job.OriginalJobId = originalJobId;
			job.UserId = userId;
			job.TypeOfOperation = TypeOfOperation;
			job.Title = title;
			while (updatesAttempted < maxUpdateAttempts)
			{
				try
				{
					job.Update(site);
				}
				catch (SPException)
				{
					updatesAttempted++;
					continue;
				}
				break;
			}
			timeLastStatusUpdate = DateTime.UtcNow;
			if (job.UserRequestedCancel)
			{
				userRequestedCancel = true;
			}
			if (updatesAttempted < maxUpdateAttempts)
			{
				ULS.SendTraceTag(913799729u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LRO - Completed status update");
			}
			else
			{
				ULS.SendTraceTag(830039921u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LRO - failed to update status after {0} attempts - giving up", updatesAttempted);
			}
		}), delegate
		{
		}, delegate
		{
		});
	}
}
