using System;
using System.Collections;
using System.Globalization;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.Security;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.Infrastructure;

[Obsolete("This class is obsolete.")]
internal class LongRunningOperationStatusBucket
{
	private enum GetOrSet
	{
		Get,
		Set
	}

	private const int s_cminElapsedForTimeOut = 2;

	private const int s_cdayElapsedForPurging = 2;

	private const string s_strPropertyBagKeyNamePrefix = "portallongrunningoperationstatusbucket-";

	private Guid m_guidJobId = Guid.Empty;

	private string m_strUserName;

	private LongRunningOperationStatus m_stStatus;

	private string m_strWaitMessage;

	private string m_strStatusDescription;

	private string m_jobTitle;

	private string m_strNavigateWhenDoneUrl;

	private string m_strRetryNavigateUrl;

	private int m_cTotalOperationsToBePerformed;

	private int m_cOperationsPerformed;

	private DateTime m_dtStarted = DateTime.MinValue;

	private DateTime m_dtLastUpdated = DateTime.MinValue;

	internal PortalRight RequiredRight = PortalRight.ManageSite;

	public static TimeSpan RunTimeOut => new TimeSpan(0, 2, 0);

	public static TimeSpan PurgeTimeOut => new TimeSpan(2, 0, 0, 0);

	public string Key
	{
		get
		{
			if (JobId != Guid.Empty)
			{
				return GetKey(JobId);
			}
			return null;
		}
	}

	public bool IsActive
	{
		get
		{
			if (JobId != Guid.Empty && Status == LongRunningOperationStatus.Running)
			{
				return true;
			}
			return false;
		}
	}

	public Guid JobId => m_guidJobId;

	public string UserName => m_strUserName;

	public LongRunningOperationStatus Status
	{
		get
		{
			return m_stStatus;
		}
		set
		{
			m_stStatus = value;
		}
	}

	public string StatusAsString
	{
		get
		{
			switch (m_stStatus)
			{
			case LongRunningOperationStatus.Failed:
				return StringResourceManager.GetString((LocStringId)1794);
			case LongRunningOperationStatus.NotStarted:
				return StringResourceManager.GetString((LocStringId)1795);
			case LongRunningOperationStatus.Running:
				if (HasTimedOut)
				{
					return StringResourceManager.GetString((LocStringId)1797);
				}
				return StringResourceManager.GetString((LocStringId)1796);
			case LongRunningOperationStatus.Successful:
				return StringResourceManager.GetString((LocStringId)1798);
			default:
				return null;
			}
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

	public DateTime Started => m_dtStarted;

	public DateTime LastUpdated => m_dtLastUpdated;

	public bool HasTimedOut
	{
		get
		{
			if (DateTime.UtcNow.Subtract(LastUpdated).Minutes > 2)
			{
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

	private LongRunningOperationStatusBucket()
	{
	}

	private LongRunningOperationStatusBucket(Guid guidJobId, string strUserName, LongRunningOperationStatus stStatus, string strWaitMessage, string strStatusDescription, string strNavigateWhenDoneUrl, string strRetryNavigateUrl, int cTotalOperationsToBePerformed, int cOperationsPerformed, DateTime dtStarted, DateTime dtLastUpdated, string jobTitle)
	{
		m_guidJobId = guidJobId;
		m_strUserName = strUserName;
		m_stStatus = stStatus;
		m_strWaitMessage = strWaitMessage;
		m_strStatusDescription = strStatusDescription;
		m_strNavigateWhenDoneUrl = strNavigateWhenDoneUrl;
		m_strRetryNavigateUrl = strRetryNavigateUrl;
		m_cTotalOperationsToBePerformed = cTotalOperationsToBePerformed;
		m_cOperationsPerformed = cOperationsPerformed;
		m_dtStarted = dtStarted;
		m_dtLastUpdated = dtLastUpdated;
		m_jobTitle = jobTitle;
	}

	public void Update(SPSite site, PortalContext ctx)
	{
		m_dtLastUpdated = DateTime.UtcNow;
		SmartXmlNode smartXmlNode = new SmartXmlNode("<StatusBucket/>");
		SmartXmlNode smartXmlNode2 = smartXmlNode["StatusBucket"];
		smartXmlNode2["JobId"].Value = JobId.ToString();
		smartXmlNode2["UserName"].Value = UserName;
		smartXmlNode2["Status"].Value = Status.ToString();
		smartXmlNode2["WaitMessage"].Value = WaitMessage;
		smartXmlNode2["StatusDescription"].Value = StatusDescription;
		smartXmlNode2["NavigateWhenDoneUrl"].Value = NavigateWhenDoneUrl;
		smartXmlNode2["RetryNavigateUrl"].Value = RetryNavigateUrl;
		smartXmlNode2["TotalOperationsToBePerformed"].Value = TotalOperationsToBePerformed.ToString(NumberFormatInfo.InvariantInfo);
		smartXmlNode2["OperationsPerformed"].Value = OperationsPerformed.ToString(NumberFormatInfo.InvariantInfo);
		smartXmlNode2["Started"].Value = Started.ToString("s", DateTimeFormatInfo.InvariantInfo);
		smartXmlNode2["LastUpdated"].Value = LastUpdated.ToString("s", DateTimeFormatInfo.InvariantInfo);
		smartXmlNode2["JobTitle"].Value = JobTitle;
		string outerXml = smartXmlNode.XmlNode.OuterXml;
		ULS.SendTraceTag(930114914u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.Verbose, "LongRunningOperation status update: " + outerXml);
		SetStatusBucketString(site, ctx, JobId, outerXml, RequiredRight);
	}

	public void Remove(SPSite site, PortalContext ctx)
	{
		SetStatusBucketString(site, ctx, JobId, string.Empty, RequiredRight);
	}

	private static string GetKey(Guid guidJobId)
	{
		return "portallongrunningoperationstatusbucket-" + guidJobId.ToString();
	}

	private static SPListItem GetUserInfoItem(SPSite site)
	{
		SPList siteUserInfoList = site.RootWeb.SiteUserInfoList;
		SPUser currentUser = site.RootWeb.CurrentUser;
		return siteUserInfoList.GetItemById(((SPMember)currentUser).ID);
	}

	private static string GetStatusBucketString(SPSite site, PortalContext ctx, Guid guidJobId)
	{
		lock ("portallongrunningoperationstatusbucket-")
		{
			try
			{
				Hashtable properties = GetUserInfoItem(site).Properties;
				return (string)properties[GetKey(guidJobId)];
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7060), innerException);
			}
		}
	}

	private static void SetStatusBucketString(SPSite site, PortalContext ctx, Guid guidJobId, string strStatusBucket, PortalRight rightRequired)
	{
		lock ("portallongrunningoperationstatusbucket-")
		{
			string key = GetKey(guidJobId);
			SPListItem userInfoItem = GetUserInfoItem(site);
			Hashtable properties = userInfoItem.Properties;
			if (strStatusBucket == null || strStatusBucket.Length <= 0)
			{
				if (properties.ContainsKey(key))
				{
					properties.Remove(key);
				}
			}
			else
			{
				properties[key] = strStatusBucket;
			}
			try
			{
				LongRunningOperationStatusBucket[] allJobs = GetAllJobs(properties);
				if (allJobs != null && allJobs.Length > 0)
				{
					LongRunningOperationStatusBucket[] array = allJobs;
					foreach (LongRunningOperationStatusBucket longRunningOperationStatusBucket in array)
					{
						if (longRunningOperationStatusBucket.ShouldBePurged && properties.ContainsKey(longRunningOperationStatusBucket.Key))
						{
							properties.Remove(longRunningOperationStatusBucket.Key);
						}
					}
				}
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7062), innerException);
			}
			try
			{
				((SPItem)userInfoItem).Update();
			}
			catch (Exception innerException2)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7063), innerException2);
			}
			site.RootWeb.Close();
		}
	}

	public static LongRunningOperationStatusBucket NewJob(Guid guidJobId)
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (current == null)
		{
			throw new InvalidOperationException("WindowsIdentity.GetCurrent() cannot be null when creating a new LongRunningOperationStatusBucket instance.");
		}
		if (current.Name == null || current.Name.Length <= 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7061));
		}
		return new LongRunningOperationStatusBucket(guidJobId, current.Name, LongRunningOperationStatus.NotStarted, string.Empty, string.Empty, string.Empty, string.Empty, 0, 0, DateTime.UtcNow, DateTime.UtcNow, string.Empty);
	}

	public static LongRunningOperationStatusBucket GetJob(SPSite site, PortalContext ctx, Guid guidJobId)
	{
		string statusBucketString = GetStatusBucketString(site, ctx, guidJobId);
		if (statusBucketString == null || statusBucketString.Length <= 0)
		{
			ULS.SendTraceTag(930114915u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperation was unable to parse status bucket string for Job " + guidJobId.ToString() + " because the string was empty.");
			return null;
		}
		LongRunningOperationStatusBucket longRunningOperationStatusBucket = ParseStatusBucketString(statusBucketString);
		if (longRunningOperationStatusBucket.JobId != guidJobId)
		{
			ULS.SendTraceTag(930114916u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperation was unable to load the status bucket string for Job " + guidJobId.ToString() + ". The JobId in the database does not match.");
			return null;
		}
		return longRunningOperationStatusBucket;
	}

	private static LongRunningOperationStatusBucket ParseStatusBucketString(string strStatusBucket)
	{
		Guid guidJobId = Guid.Empty;
		string text = null;
		LongRunningOperationStatus longRunningOperationStatus = LongRunningOperationStatus.NotStarted;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		int num = -1;
		int num2 = -1;
		DateTime minValue = DateTime.MinValue;
		DateTime minValue2 = DateTime.MinValue;
		SmartXmlNode smartXmlNode = null;
		try
		{
			smartXmlNode = new SmartXmlNode(strStatusBucket);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930114917u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperation::ParseStatusBucketString - Unable to parse status bucket XML string: " + ex.ToString());
			return null;
		}
		try
		{
			SmartXmlNode smartXmlNode2 = smartXmlNode["StatusBucket"];
			guidJobId = new Guid(smartXmlNode2["JobId"].Value);
			text = smartXmlNode2["UserName"].Value;
			longRunningOperationStatus = (LongRunningOperationStatus)Enum.Parse(longRunningOperationStatus.GetType(), smartXmlNode2["Status"].Value, ignoreCase: true);
			text2 = smartXmlNode2["WaitMessage"].Value;
			text3 = smartXmlNode2["StatusDescription"].Value;
			text4 = smartXmlNode2["NavigateWhenDoneUrl"].Value;
			text5 = smartXmlNode2["RetryNavigateUrl"].Value;
			num = int.Parse(smartXmlNode2["TotalOperationsToBePerformed"].Value, NumberFormatInfo.InvariantInfo);
			num2 = int.Parse(smartXmlNode2["OperationsPerformed"].Value, NumberFormatInfo.InvariantInfo);
			minValue = DateTime.ParseExact(smartXmlNode2["Started"].Value, "s", DateTimeFormatInfo.InvariantInfo);
			minValue2 = DateTime.ParseExact(smartXmlNode2["LastUpdated"].Value, "s", DateTimeFormatInfo.InvariantInfo);
			text6 = smartXmlNode2["JobTitle"].Value;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930114918u, ULSCat.msoulscat_longrunningoperation, ULSTraceLevel.High, "LongRunningOperation::ParseStatusBucketString - Unable to extract field values from status bucket XML string for job " + guidJobId.ToString() + ": " + ex2.ToString());
			return null;
		}
		return new LongRunningOperationStatusBucket(guidJobId, text, longRunningOperationStatus, text2, text3, text4, text5, num, num2, minValue, minValue2, text6);
	}

	private static LongRunningOperationStatusBucket[] GetAllJobs(Hashtable bagRootWeb)
	{
		ArrayList arrayList = new ArrayList();
		checked
		{
			try
			{
				foreach (string key in bagRootWeb.Keys)
				{
					if (!key.StartsWith("portallongrunningoperationstatusbucket-"))
					{
						continue;
					}
					string text2 = (string)bagRootWeb[key];
					if (text2 == null || text2.Length <= 0)
					{
						continue;
					}
					LongRunningOperationStatusBucket longRunningOperationStatusBucket = null;
					try
					{
						longRunningOperationStatusBucket = ParseStatusBucketString(text2);
					}
					catch
					{
						longRunningOperationStatusBucket = null;
					}
					if (longRunningOperationStatusBucket == null)
					{
						int num = key.IndexOf('-');
						if (num < key.Length - 1)
						{
							Guid empty = Guid.Empty;
							try
							{
								empty = new Guid(key.Substring(key.IndexOf('-') + 1));
							}
							catch
							{
								empty = Guid.Empty;
							}
							if (empty != Guid.Empty)
							{
								longRunningOperationStatusBucket = new LongRunningOperationStatusBucket(empty, string.Empty, LongRunningOperationStatus.Failed, string.Empty, string.Empty, string.Empty, string.Empty, -1, -1, DateTime.MinValue, DateTime.MinValue, string.Empty);
							}
						}
					}
					if (longRunningOperationStatusBucket != null)
					{
						arrayList.Add(longRunningOperationStatusBucket);
					}
				}
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7059), innerException);
			}
			return (LongRunningOperationStatusBucket[])arrayList.ToArray(typeof(LongRunningOperationStatusBucket));
		}
	}

	public static LongRunningOperationStatusBucket[] GetAllJobs(SPSite site, PortalContext ctx)
	{
		Hashtable hashtable = null;
		try
		{
			hashtable = GetUserInfoItem(site).Properties;
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7058), innerException);
		}
		return GetAllJobs(hashtable);
	}

	public static void PurgeOldEntries(SPSite site, PortalContext ctx)
	{
		LongRunningOperationStatusBucket[] allJobs = GetAllJobs(site, ctx);
		if (allJobs == null || allJobs.Length <= 0)
		{
			return;
		}
		LongRunningOperationStatusBucket[] array = allJobs;
		foreach (LongRunningOperationStatusBucket longRunningOperationStatusBucket in array)
		{
			if (longRunningOperationStatusBucket.ShouldBePurged)
			{
				longRunningOperationStatusBucket.Remove(site, ctx);
			}
		}
	}
}
