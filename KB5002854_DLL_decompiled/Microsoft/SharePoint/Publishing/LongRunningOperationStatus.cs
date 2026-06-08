using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LongRunningOperationStatus
{
	internal const string JobIdParameterName = "JobId";

	private const int MinElapsedForTimeOut = 30;

	private const int ElapsedForPurging = 2;

	internal const string MaxHistoryAgeName = "MaxLROAge";

	internal const int GetAllJobsLimit = 500;

	private const string CreatedName = "Created";

	private const string ModifiedName = "Modified";

	private string title;

	private int internalId;

	private Guid previousJobId;

	private Guid originalJobId;

	private string retryInformation;

	private bool userCanCancel;

	private bool requestCancel;

	private Guid jobId = Guid.Empty;

	private string userId;

	private LongRunningOperationJob.OperationStatus status = LongRunningOperationJob.OperationStatus.NotStarted;

	private string waitMessage;

	private string errorsEncountered;

	private string successesEncountered;

	private string statusDescription;

	private string navigateWhenDoneUrl;

	private string retryNavigateUrl;

	private int totalOperationsToBePerformed;

	private int operationsPerformed;

	private LongRunningOperationJob.OperationType typeOfOperation = LongRunningOperationJob.OperationType.Generic;

	private bool redirectWhenFinished;

	private string gearsImageUrl;

	private DateTime timeStarted = DateTime.MinValue;

	private DateTime timeLastUpdated = DateTime.MinValue;

	public string Title
	{
		get
		{
			return title;
		}
		internal set
		{
			title = value;
		}
	}

	internal int InternalId => internalId;

	public Guid PreviousJobId
	{
		get
		{
			return previousJobId;
		}
		internal set
		{
			previousJobId = value;
		}
	}

	public Guid OriginalJobId
	{
		get
		{
			return originalJobId;
		}
		internal set
		{
			originalJobId = value;
		}
	}

	public string RetryInformation
	{
		get
		{
			return retryInformation;
		}
		internal set
		{
			retryInformation = value;
		}
	}

	public bool UserCanCancel
	{
		get
		{
			return userCanCancel;
		}
		internal set
		{
			userCanCancel = value;
		}
	}

	public bool UserRequestedCancel => requestCancel;

	public bool IsActive
	{
		get
		{
			if (JobId != Guid.Empty && Status == LongRunningOperationJob.OperationStatus.Running)
			{
				return true;
			}
			return false;
		}
	}

	public Guid JobId => jobId;

	public string UserId
	{
		get
		{
			return userId;
		}
		internal set
		{
			userId = value;
		}
	}

	public LongRunningOperationJob.OperationStatus Status
	{
		get
		{
			return status;
		}
		internal set
		{
			status = value;
		}
	}

	public string StatusAsString
	{
		get
		{
			switch (status)
			{
			case LongRunningOperationJob.OperationStatus.Failed:
				return Resources.GetString("LongRunningOperStatusFailedText");
			case LongRunningOperationJob.OperationStatus.NotStarted:
				return Resources.GetString("LongRunningOperStatusNotStartedText");
			case LongRunningOperationJob.OperationStatus.Running:
				if (HasTimedOut)
				{
					return Resources.GetString("LongRunningOperStatusTimedOutText");
				}
				return Resources.GetString("LongRunningOperStatusRunningText");
			case LongRunningOperationJob.OperationStatus.Successful:
				return Resources.GetString("LongRunningOperStatusSuccessfulText");
			default:
				return null;
			}
		}
	}

	public string WaitMessage
	{
		get
		{
			return waitMessage;
		}
		internal set
		{
			waitMessage = value;
		}
	}

	public string ErrorsEncountered
	{
		get
		{
			return "<errors>" + errorsEncountered + "</errors>";
		}
		internal set
		{
			errorsEncountered = value;
		}
	}

	public string SuccessesEncountered
	{
		get
		{
			return "<successes>" + successesEncountered + "</successes>";
		}
		internal set
		{
			successesEncountered = value;
		}
	}

	public string StatusDescription
	{
		get
		{
			return statusDescription;
		}
		internal set
		{
			statusDescription = value;
		}
	}

	public string NavigateWhenDoneUrl
	{
		get
		{
			return navigateWhenDoneUrl;
		}
		internal set
		{
			navigateWhenDoneUrl = value;
		}
	}

	public string RetryNavigateUrl
	{
		get
		{
			return retryNavigateUrl;
		}
		internal set
		{
			retryNavigateUrl = value;
		}
	}

	public int TotalOperationsToBePerformed
	{
		get
		{
			return totalOperationsToBePerformed;
		}
		internal set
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
		internal set
		{
			operationsPerformed = value;
		}
	}

	public LongRunningOperationJob.OperationType TypeOfOperation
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

	public bool RedirectWhenFinished
	{
		get
		{
			return redirectWhenFinished;
		}
		internal set
		{
			redirectWhenFinished = value;
		}
	}

	public string GearsImageUrl
	{
		get
		{
			return gearsImageUrl;
		}
		internal set
		{
			gearsImageUrl = value;
		}
	}

	public DateTime Started => timeStarted;

	public DateTime LastUpdated => timeLastUpdated;

	public bool HasTimedOut
	{
		get
		{
			TimeSpan timeSpan = DateTime.UtcNow.Subtract(LastUpdated);
			if (timeSpan.TotalMinutes > 30.0)
			{
				ULS.SendTraceTag(830039920u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "longrunningoperation: item {0} timed out with {1} minutes (full timespan {2}) since last update, started {3}, last updated {4}", jobId.ToString(), timeSpan.TotalMinutes, timeSpan.ToString(), timeStarted.ToString(), timeLastUpdated.ToString());
				return true;
			}
			return false;
		}
	}

	public bool ShouldBePurged
	{
		get
		{
			if (DateTime.UtcNow.Subtract(LastUpdated).Days >= 2)
			{
				return true;
			}
			return false;
		}
	}

	private LongRunningOperationStatus()
	{
	}

	private static int TryGetInt(object o, int defaultVal)
	{
		if (o == null)
		{
			return defaultVal;
		}
		return (int)o;
	}

	private static string GetTrimmedUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		string text = url;
		if ((long)url.Length > 2047L)
		{
			int length = text.Length;
			while ((long)length > 2047L)
			{
				int num = ((text.LastIndexOf("&", StringComparison.OrdinalIgnoreCase) < 0) ? text.IndexOf("?", StringComparison.OrdinalIgnoreCase) : text.LastIndexOf("&", StringComparison.OrdinalIgnoreCase));
				if (num < 0)
				{
					ULS.SendTraceTag(913799538u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Url Too Long {0}", url);
					throw new UriFormatException();
				}
				text = text.Remove(num, checked(length - num));
				length = text.Length;
			}
		}
		return text;
	}

	private static bool TryGetBool(object o, bool defaultVal)
	{
		if (o == null)
		{
			return defaultVal;
		}
		return (bool)o;
	}

	private static Guid TryGetGuid(object o)
	{
		if (o == null)
		{
			return Guid.Empty;
		}
		return new Guid(o.ToString());
	}

	private void InitializeFromListItem(SPListItem item)
	{
		jobId = item.UniqueId;
		userId = ((SPItem)item)["User Name"] as string;
		status = (LongRunningOperationJob.OperationStatus)Enum.Parse(typeof(LongRunningOperationJob.OperationStatus), ((SPItem)item)["Status"] as string, ignoreCase: true);
		if (!string.IsNullOrEmpty(((SPItem)item)["Type Of Job"] as string))
		{
			typeOfOperation = (LongRunningOperationJob.OperationType)Enum.Parse(typeof(LongRunningOperationJob.OperationType), ((SPItem)item)["Type Of Job"] as string, ignoreCase: true);
		}
		waitMessage = ((SPItem)item)["Wait Message"] as string;
		statusDescription = ((SPItem)item)["Status Description"] as string;
		navigateWhenDoneUrl = ((SPItem)item)["Url to Navigate To"] as string;
		retryNavigateUrl = ((SPItem)item)["Url to Retry"] as string;
		totalOperationsToBePerformed = TryGetInt(((SPItem)item)["Total number of Operations"], 0);
		operationsPerformed = TryGetInt(((SPItem)item)["Operations Performed"], 0);
		timeStarted = (DateTime)((SPItem)item)["Created"];
		timeLastUpdated = item.Web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)((SPItem)item)["Modified"]);
		errorsEncountered = ((SPItem)item)["Errors Encountered"] as string;
		successesEncountered = ((SPItem)item)["Sucesses Encountered"] as string;
		userCanCancel = TryGetBool(((SPItem)item)["User Can Cancel"], defaultVal: false);
		redirectWhenFinished = TryGetBool(((SPItem)item)["Redirect When Finished"], defaultVal: false);
		gearsImageUrl = ((SPItem)item)["Gears Image"] as string;
		previousJobId = TryGetGuid(((SPItem)item)["Previous JobId"]);
		originalJobId = TryGetGuid(((SPItem)item)["Original JobId"]);
		retryInformation = ((SPItem)item)["Retry Information"] as string;
		internalId = ((SPItem)item).ID;
		title = item.Title;
	}

	private LongRunningOperationStatus(SPListItem item)
	{
		InitializeFromListItem(item);
	}

	private LongRunningOperationStatus(Guid jobId, SPSite site)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		LongRunningOperationStatus longRunningOperationStatus = this;
		bool currentUserHasRights = false;
		string siteUrl = site.Url;
		string currentUserID = ((SPMember)site.RootWeb.CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteUrl);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					SPList listByUrl2 = Store.GetListByUrl(rootWeb, "Long Running Operation Status");
					SPListItem itemByUniqueId2 = listByUrl2.GetItemByUniqueId(jobId);
					if (itemByUniqueId2 == null)
					{
						throw new ArgumentException(Resources.GetString("LongRunningOperInvalidId"));
					}
					longRunningOperationStatus.InitializeFromListItem(itemByUniqueId2);
					if (longRunningOperationStatus.userId.Equals(currentUserID, StringComparison.OrdinalIgnoreCase))
					{
						currentUserHasRights = true;
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (currentUserHasRights)
		{
			return;
		}
		SPList listByUrl = Store.GetListByUrl(site.RootWeb, "Long Running Operation Status");
		if (listByUrl != null)
		{
			SPListItem itemByUniqueId = listByUrl.GetItemByUniqueId(jobId);
			if (itemByUniqueId == null)
			{
				throw new ArgumentException(Resources.GetString("LongRunningOperInvalidId"));
			}
			InitializeFromListItem(itemByUniqueId);
		}
	}

	public void RequestCancel()
	{
		if (userCanCancel)
		{
			requestCancel = true;
		}
	}

	internal void Update(SPSite site)
	{
		CommonUtilities.RunWithElevatedSiteAndWebEx(site, site.RootWeb, allowUnsafeUpdates: true, isImpersonationStateCheckBypassed: false, delegate(SPSite editSite, SPWeb editWeb, bool newSite)
		{
			try
			{
				timeLastUpdated = DateTime.UtcNow;
				SPList listByUrl = Store.GetListByUrl(editWeb, "Long Running Operation Status");
				SPListItem itemByUniqueId = listByUrl.GetItemByUniqueId(jobId);
				((SPItem)itemByUniqueId)["User Name"] = userId;
				((SPItem)itemByUniqueId)["Status"] = Enum.GetName(typeof(LongRunningOperationJob.OperationStatus), status);
				((SPItem)itemByUniqueId)["Wait Message"] = waitMessage;
				((SPItem)itemByUniqueId)["Status Description"] = statusDescription;
				((SPItem)itemByUniqueId)["Url to Navigate To"] = GetTrimmedUrl(navigateWhenDoneUrl);
				((SPItem)itemByUniqueId)["Url to Retry"] = retryNavigateUrl;
				((SPItem)itemByUniqueId)["Total number of Operations"] = totalOperationsToBePerformed;
				((SPItem)itemByUniqueId)["Operations Performed"] = operationsPerformed;
				((SPItem)itemByUniqueId)["Errors Encountered"] = errorsEncountered;
				((SPItem)itemByUniqueId)["User Can Cancel"] = userCanCancel;
				((SPItem)itemByUniqueId)["Redirect When Finished"] = redirectWhenFinished;
				((SPItem)itemByUniqueId)["Gears Image"] = gearsImageUrl;
				((SPItem)itemByUniqueId)["Sucesses Encountered"] = successesEncountered;
				((SPItem)itemByUniqueId)["Retry Information"] = retryInformation;
				((SPItem)itemByUniqueId)["Type Of Job"] = Enum.GetName(typeof(LongRunningOperationJob.OperationType), typeOfOperation);
				((SPItem)itemByUniqueId)["Title"] = title;
				if (previousJobId != Guid.Empty)
				{
					((SPItem)itemByUniqueId)["Previous JobId"] = previousJobId;
					((SPItem)itemByUniqueId)["Original JobId"] = originalJobId;
				}
				if (requestCancel)
				{
					((SPItem)itemByUniqueId)["User Requested Cancel"] = true;
				}
				((SPItem)itemByUniqueId).Update();
				SPList val = editWeb.Lists[listByUrl.ID];
				requestCancel = TryGetBool(((SPItem)val.GetItemByUniqueId(jobId))["User Requested Cancel"], defaultVal: false);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		});
	}

	public void Remove(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		SPWeb val = null;
		val = site.RootWeb;
		SPList listByUrl = Store.GetListByUrl(val, "Long Running Operation Status");
		if (listByUrl != null)
		{
			SPListItem itemByUniqueId = listByUrl.GetItemByUniqueId(jobId);
			if (itemByUniqueId != null)
			{
				((SPItem)itemByUniqueId).Delete();
				((SPItem)itemByUniqueId).Update();
			}
		}
	}

	public static LongRunningOperationStatus GetJob(SPSite site, Guid jobId)
	{
		return new LongRunningOperationStatus(jobId, site);
	}

	public static LongRunningOperationStatus[] GetAllJobs(SPSite site)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(site.RootWeb, "site.RootWeb");
		CommonUtilities.ConfirmNotNull(site.RootWeb.Lists, "site.RootWeb.Lists");
		ArrayList arrayList = new ArrayList();
		SPList listByUrl = Store.GetListByUrl(site.RootWeb, "Long Running Operation Status");
		SPQuery val = new SPQuery();
		val.RowLimit = 500u;
		val.Query = ContentIterator.ItemEnumerationOrderByIDDesc;
		if (listByUrl != null)
		{
			foreach (SPListItem item2 in (SPBaseCollection)listByUrl.GetItems(val))
			{
				SPListItem item = item2;
				arrayList.Add(new LongRunningOperationStatus(item));
			}
			return (LongRunningOperationStatus[])arrayList.ToArray(typeof(LongRunningOperationStatus));
		}
		throw new InvalidPublishingWebException();
	}

	public static LongRunningOperationStatus[] GetAllJobsForCurrentUser(SPSite site, string jobType, string jobStatus, string userId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(site, "site");
		SPList list = null;
		if (!CommonUtilities.TryGetListByUrl(site.RootWeb, "Long Running Operation Status", out list))
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		if (list != null)
		{
			SPQuery val = new SPQuery();
			SPField val2 = list.Fields["User Name"];
			SPField val3 = list.Fields["Type Of Job"];
			val.RowLimit = 500u;
			if (!string.IsNullOrEmpty(jobStatus) && !string.IsNullOrEmpty(jobType))
			{
				val.Query = "<Where><And><And><Eq><FieldRef Name=\"" + val2.InternalName + "\"></FieldRef><Value Type=\"" + val2.TypeAsString + "\">" + userId + "</Value></Eq><Eq><FieldRef Name=\"Status\" /><Value Type=\"Text\">" + jobStatus + "</Value></Eq></And><Eq><FieldRef Name=\"" + val3.InternalName + "\" /><Value Type=\"" + val3.TypeAsString + "\">" + jobType + "</Value></Eq></And></Where>";
			}
			else
			{
				val.Query = "<Where><Eq><FieldRef Name=\"" + val2.InternalName + "\"></FieldRef><Value Type=\"" + val2.TypeAsString + "\">" + userId + "</Value></Eq></Where>";
			}
			val.Query += ContentIterator.ItemEnumerationOrderByIDDesc;
			SPListItemCollection items = list.GetItems(val);
			foreach (SPListItem item2 in (SPBaseCollection)items)
			{
				SPListItem item = item2;
				arrayList.Add(new LongRunningOperationStatus(item));
			}
		}
		return (LongRunningOperationStatus[])arrayList.ToArray(typeof(LongRunningOperationStatus));
	}

	public static void PurgeOldEntries(SPSite site)
	{
		if (site != null)
		{
			PurgeOldEntries(site.Url, "Long Running Operation Status");
		}
	}

	internal static void PurgeOldEntries(string siteUrl, string listUrlName)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		CodeToRunElevated val = null;
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("LongRunningOperationStatus.PurgeOldEntries");
		SPMonitoredScope val2 = monitoredScopeWrapper.CreateScope();
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					ULS.SendWatsonOnExceptionTag(926509625u, ULSCat.msoulscat_CMS_Publishing, "LongRunningOperationJob - Problems deleting old entries", fRethrowException: false, checked(delegate
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Expected O, but got Unknown
						//IL_005d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0064: Expected O, but got Unknown
						SPSite val3 = new SPSite(siteUrl);
						try
						{
							SPWeb rootWeb = val3.RootWeb;
							try
							{
								rootWeb.AllowUnsafeUpdates = true;
								uint num = 7u;
								if (rootWeb.AllProperties.ContainsKey("MaxLROAge"))
								{
									num = (uint)rootWeb.AllProperties["MaxLROAge"];
								}
								if (num < 2)
								{
									num = 2u;
								}
								SPList listByUrl = Store.GetListByUrl(rootWeb, listUrlName);
								bool flag = true;
								int num2 = 0;
								do
								{
									SPQuery val4 = new SPQuery();
									ULS.SendTraceTag(926509665u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LongRunningOperationJob - Deleting items from LRO list");
									val4.Query = ContentIterator.ItemEnumerationOrderByID;
									val4.ViewFields = "<FieldRef Name=\"Created\"/>";
									val4.RowLimit = 100u;
									ULS.SendTraceTag(926509666u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LongRunningOperationJob - Deleting top {0} items from LRO list", val4.RowLimit);
									SPListItemCollection items = listByUrl.GetItems(val4);
									int count = ((SPBaseCollection)items).Count;
									DateTime dateTime = DateTime.Now;
									if (count > 0)
									{
										dateTime = CachedListItemUtils.GetDateTime(items[0], SPBuiltInFieldId.Created);
									}
									if (dateTime.AddDays(num) > DateTime.Now || count < 10)
									{
										ULS.SendTraceTag(1630763575u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LongRunningOperationJob - Skipping Delete.  oldestCreatedDate - {0}, maxAge - {1}, now - {2}, itemCount - {3}", dateTime.ToString(), num.ToString(CultureInfo.InvariantCulture), DateTime.Now.ToString(), count.ToString(CultureInfo.InvariantCulture));
										break;
									}
									for (int num3 = ((SPBaseCollection)items).Count - 1; num3 > -1; num3--)
									{
										try
										{
											if (CachedListItemUtils.GetDateTime(items[num3], SPBuiltInFieldId.Created).AddDays(num) < DateTime.Now)
											{
												((SPItem)items[num3]).Delete();
												num2++;
												if (num2 > 200)
												{
													flag = false;
												}
											}
											else
											{
												flag = false;
											}
										}
										catch (Exception ex)
										{
											ULS.SendTraceTag(926509667u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LongRunningOperationJob - Error deleting LRO list item.  {0}", ex.Message);
											if (CommonUtilities.IsFatalException(ex))
											{
												throw;
											}
										}
									}
									ULS.SendTraceTag(926509668u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LongRunningOperationJob - Finished deleting items from LRO list");
									listByUrl = Store.GetListByUrl(rootWeb, listUrlName);
								}
								while (flag);
							}
							finally
							{
								((IDisposable)rootWeb)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}), delegate
					{
					}, delegate
					{
					});
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
