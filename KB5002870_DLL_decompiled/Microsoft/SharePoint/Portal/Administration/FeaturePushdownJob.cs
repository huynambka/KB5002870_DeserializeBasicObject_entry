using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Administration;

[Guid("528EC8BC-6974-4923-B330-530846BA0B1B")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FeaturePushdownJob : SPJobDefinition
{
	public const string JobName = "FeaturePushdownJob";

	internal const int RefreshIntervalInSeconds = 15;

	internal const string LastSuccessfulAttemptProperty = "Microsoft.SharePoint.Portal.LastSuccessfulFeaturePushdownJobAttempt";

	[Persisted]
	private SPRunningJobStatus m_Status = (SPRunningJobStatus)1;

	[Persisted]
	private bool m_IsRunning;

	[Persisted]
	private int m_CurrentWebApplicationCount = -1;

	[Persisted]
	private int m_TotalWebApplicationCount = -1;

	[Persisted]
	private int m_CurrentSiteCount = -1;

	[Persisted]
	private int m_TotalSiteCount = -1;

	[Persisted]
	private int m_CurrentWebCount = -1;

	[Persisted]
	private int m_TotalWebCount = -1;

	private DateTime m_LastUpdateTime;

	internal SPRunningJobStatus JobStatus => m_Status;

	internal bool IsRunning => m_IsRunning;

	internal string WebApplicationStatus
	{
		get
		{
			if (IsRunning)
			{
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7028), new object[2] { m_CurrentWebApplicationCount, m_TotalWebApplicationCount });
			}
			return StringResourceManager.GetString((LocStringId)7022);
		}
	}

	internal string SiteStatus
	{
		get
		{
			if (IsRunning)
			{
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7028), new object[2] { m_CurrentSiteCount, m_TotalSiteCount });
			}
			return StringResourceManager.GetString((LocStringId)7022);
		}
	}

	internal string WebStatus
	{
		get
		{
			if (IsRunning)
			{
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7028), new object[2] { m_CurrentWebCount, m_TotalWebCount });
			}
			return StringResourceManager.GetString((LocStringId)7022);
		}
	}

	internal static DateTime LastSuccessfulRun
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local && ((SPPersistedObject)local).Properties.Contains("Microsoft.SharePoint.Portal.LastSuccessfulFeaturePushdownJobAttempt"))
			{
				return (DateTime)((SPPersistedObject)local).Properties["Microsoft.SharePoint.Portal.LastSuccessfulFeaturePushdownJobAttempt"];
			}
			return DateTime.MinValue;
		}
		set
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
			{
				((SPPersistedObject)local).Properties["Microsoft.SharePoint.Portal.LastSuccessfulFeaturePushdownJobAttempt"] = value;
				((SPPersistedObject)local).Update();
			}
		}
	}

	public override string DisplayName => StringResourceManager.GetString((LocStringId)7020);

	public override string Description => StringResourceManager.GetString((LocStringId)7021);

	public FeaturePushdownJob()
	{
	}//IL_0002: Unknown result type (might be due to invalid IL or missing references)


	internal FeaturePushdownJob(SPService service)
		: base("FeaturePushdownJob", service, (SPServer)null, (SPJobLockType)2)
	{
	}//IL_0002: Unknown result type (might be due to invalid IL or missing references)


	public override void Execute(Guid targetInstanceId)
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		m_IsRunning = true;
		bool flag = false;
		try
		{
			ULS.SendTraceTag(946432626u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Executing FeaturePushdownJob");
			UpdateProgressInfo(0, 0, 0, 0, 0, 0, force: true);
			bool flag2 = false;
			if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandardTrial, SetupLicensingConstants.Acid.OfficeServerStandard))
			{
				ULS.SendTraceTag(946432627u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Enabling Office Server Standard features in the farm");
				flag2 = PushDownFeatures(OfficeServerFeatureIds.StandardWebApplicationFeatureIds, OfficeServerFeatureIds.StandardSiteFeatureIds, OfficeServerFeatureIds.StandardWebFeatureIds);
				ULS.SendTraceTag(946432628u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Successfully enabled Office Server Standard features in the farm");
			}
			else if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium))
			{
				ULS.SendTraceTag(946432629u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Enabling Office Server Premium features in the farm");
				GetOfficeServerEnterpriseFeatures(out var enterpriseWebApp, out var enterpriseSite, out var enterpriseWeb);
				flag2 = PushDownFeatures(enterpriseWebApp, enterpriseSite, enterpriseWeb);
				ULS.SendTraceTag(946432630u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Successfully enabled Office Server Premium features in the farm");
			}
			if (flag2)
			{
				ULSEvent.eventSpsFeaturePushdown_Success.Send();
			}
			else
			{
				ULSEvent.eventSpsFeaturePushdown_PartialSuccess.Send();
			}
			ULS.SendTraceTag(946432634u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Successfully executed FeaturePushdownJob", targetInstanceId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946432816u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "The task to enable features on existing sites failed with exception {0}", ex);
			ULSEvent.eventSpsFeaturePushdown_Failure.Send(ex.ToString());
			flag = true;
			throw;
		}
		finally
		{
			m_IsRunning = false;
			if (flag)
			{
				m_Status = (SPRunningJobStatus)3;
			}
			else
			{
				m_Status = (SPRunningJobStatus)2;
			}
			try
			{
				UpdateProgressInfo(force: true);
				if (!flag)
				{
					DateTime utcNow = DateTime.UtcNow;
					ULS.SendTraceTag(946432818u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Setting LastSuccessfulRun for FeaturePushDownJob as {0}", utcNow);
					LastSuccessfulRun = utcNow;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946432819u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Unable to set progress info or last successful run on FeaturePushdownJob. Exception thrown: {0}", ex2.ToString());
			}
		}
	}

	private static void GetOfficeServerEnterpriseFeatures(out Guid[] enterpriseWebApp, out Guid[] enterpriseSite, out Guid[] enterpriseWeb)
	{
		checked
		{
			enterpriseWebApp = (Guid[])Array.CreateInstance(typeof(Guid), OfficeServerFeatureIds.StandardWebApplicationFeatureIds.Length + OfficeServerFeatureIds.EnterpriseWebApplicationFeatureIds.Length);
			Array.Copy(OfficeServerFeatureIds.StandardWebApplicationFeatureIds, enterpriseWebApp, OfficeServerFeatureIds.StandardWebApplicationFeatureIds.Length);
			Array.Copy(OfficeServerFeatureIds.EnterpriseWebApplicationFeatureIds, 0, enterpriseWebApp, OfficeServerFeatureIds.StandardWebApplicationFeatureIds.Length, OfficeServerFeatureIds.EnterpriseWebApplicationFeatureIds.Length);
			enterpriseSite = (Guid[])Array.CreateInstance(typeof(Guid), OfficeServerFeatureIds.StandardSiteFeatureIds.Length + OfficeServerFeatureIds.EnterpriseSiteFeatureIds.Length);
			Array.Copy(OfficeServerFeatureIds.StandardSiteFeatureIds, enterpriseSite, OfficeServerFeatureIds.StandardSiteFeatureIds.Length);
			Array.Copy(OfficeServerFeatureIds.EnterpriseSiteFeatureIds, 0, enterpriseSite, OfficeServerFeatureIds.StandardSiteFeatureIds.Length, OfficeServerFeatureIds.EnterpriseSiteFeatureIds.Length);
			enterpriseWeb = (Guid[])Array.CreateInstance(typeof(Guid), OfficeServerFeatureIds.StandardWebFeatureIds.Length + OfficeServerFeatureIds.EnterpriseWebFeatureIds.Length);
			Array.Copy(OfficeServerFeatureIds.StandardWebFeatureIds, enterpriseWeb, OfficeServerFeatureIds.StandardWebFeatureIds.Length);
			Array.Copy(OfficeServerFeatureIds.EnterpriseWebFeatureIds, 0, enterpriseWeb, OfficeServerFeatureIds.StandardWebFeatureIds.Length, OfficeServerFeatureIds.EnterpriseWebFeatureIds.Length);
		}
	}

	private bool PushDownFeatures(Guid[] webApplicationScopedFeatureIds, Guid[] siteScopedFeatureIds, Guid[] webScopedFeatureIds)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		bool flag = true;
		bool flag2 = false;
		SPFarm local = SPFarm.Local;
		checked
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
			{
				SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>();
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
				{
					SPWebApplicationCollection val = new SPWebApplicationCollection(value);
					m_CurrentWebApplicationCount = 0;
					m_TotalWebApplicationCount = ((SPPersistedObjectCollection<SPWebApplication>)(object)val).Count;
					foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)val)
					{
						SPSiteCollection sites = item.Sites;
						UpdateProgressInfo(m_CurrentWebApplicationCount + 1, m_TotalWebApplicationCount, 0, ((SPBaseCollection)sites).Count, 0, 0, force: true);
						if (!FeaturePushdownManager.ActivateWebApplicationScopedFeature(item, webApplicationScopedFeatureIds, eatException: true))
						{
							flag = false;
						}
						foreach (SPSite item2 in (SPBaseCollection)item.Sites)
						{
							SPSite val2 = item2;
							try
							{
								UpdateProgressInfo(m_CurrentWebApplicationCount, m_TotalWebApplicationCount, m_CurrentSiteCount + 1, m_TotalSiteCount, 0, 0, force: false);
								SPWeb rootWeb = val2.RootWeb;
								try
								{
									if (FeaturePushdownManager.FeatureStaplingAllowed(val2, rootWeb) && !FeaturePushdownManager.ActivateSiteScopedFeature(val2, siteScopedFeatureIds, eatException: true))
									{
										flag = false;
									}
									flag &= PushDownWebFeatures(val2, rootWeb, webScopedFeatureIds);
								}
								finally
								{
									((IDisposable)rootWeb)?.Dispose();
								}
							}
							finally
							{
								val2.Close();
							}
						}
					}
				}
			}
			return flag;
		}
	}

	private bool PushDownWebFeatures(SPSite site, SPWeb web, Guid[] webScopedFeatureIds)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		bool flag = true;
		bool flag2 = false;
		SPWebCollection webs = web.Webs;
		checked
		{
			UpdateProgressInfo(m_CurrentWebApplicationCount, m_TotalWebApplicationCount, m_CurrentSiteCount, m_TotalSiteCount, m_CurrentWebCount + 1, m_TotalWebCount + ((SPBaseCollection)webs).Count + 1, force: false);
			if (FeaturePushdownManager.FeatureStaplingAllowed(site, web) && !FeaturePushdownManager.ActivateWebScopedFeature(web, webScopedFeatureIds, eatException: true))
			{
				flag = false;
			}
			foreach (SPWeb item in (SPBaseCollection)webs)
			{
				SPWeb val = item;
				try
				{
					flag &= PushDownWebFeatures(site, val, webScopedFeatureIds);
				}
				finally
				{
					val.Close();
				}
			}
			return flag;
		}
	}

	private void UpdateProgressInfo(int currentWebApplicationCount, int totalWebApplicationCount, int currentSiteCount, int totalSiteCount, int currentWebCount, int totalWebCount, bool force)
	{
		m_CurrentWebApplicationCount = currentWebApplicationCount;
		m_TotalWebApplicationCount = totalWebApplicationCount;
		m_CurrentSiteCount = currentSiteCount;
		m_TotalSiteCount = totalSiteCount;
		m_CurrentWebCount = currentWebCount;
		m_TotalWebCount = totalWebCount;
		UpdateProgressInfo(force);
	}

	private void UpdateProgressInfo(bool force)
	{
		TimeSpan value = new TimeSpan(0, 0, 15);
		if (force || DateTime.UtcNow.Subtract(m_LastUpdateTime).CompareTo(value) >= 0)
		{
			m_LastUpdateTime = DateTime.UtcNow;
			((SPPersistedObject)this).Update();
		}
	}
}
