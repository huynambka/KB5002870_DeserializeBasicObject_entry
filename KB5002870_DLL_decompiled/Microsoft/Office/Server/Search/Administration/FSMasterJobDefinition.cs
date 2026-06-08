using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("6AC4C7CB-9D3B-4066-B940-3634561F134B")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FSMasterJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const string CreationScheduleString = "every 15 minutes between 0 and 59";

	private const string LogPrefix = "MasterJob: ";

	public override string DisplayName => GetTitle();

	public FSMasterJobDefinition()
	{
	}

	public FSMasterJobDefinition(SPSchedule schedule)
		: base(GetName(), (SPService)(object)SearchService.Local)
	{
		if (schedule == null)
		{
			schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
		}
		((SPJobDefinition)this).Schedule = schedule;
	}

	public override void Execute(SPJobState jobState)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		Exception ex = null;
		if (!((SPJobDefinition)this).IsDisabled || (int)((SPPersistedObject)this).Status != 0)
		{
			try
			{
				ProvisionDictionaryManagementJobs();
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			try
			{
				ProvisionClickThroughExtractorJob();
			}
			catch (Exception ex3)
			{
				if (ex == null)
				{
					ex = ex3;
				}
			}
			try
			{
				ProvisionAlternateAccessMapJobs();
			}
			catch (Exception ex4)
			{
				if (ex == null)
				{
					ex = ex4;
				}
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private static void ProvisionClickThroughExtractorJob()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Exception ex = null;
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			try
			{
				if (!((SPPersistedObject)(object)item == (SPPersistedObject)null))
				{
					if ((int)((SPPersistedObject)item).Status != 0)
					{
						ULS.SendTraceTag(1684811882u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "MasterJob: Skipping application '{0}' because it is not online", ((SPPersistedObject)item).Name);
					}
					else if (ISFastSearchServiceApplication(item))
					{
						FSClickThroughExtractorJobDefinition.RegisterJob(item);
					}
				}
			}
			catch (Exception ex2)
			{
				if (ex == null)
				{
					ex = ex2;
				}
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1731293811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Error creating ClickThroughExtractor Job Definition for {1}. Ex: {2}-{3}", "MasterJob: ", ((SPPersistedObject)item).Name, ex2.GetType(), ex2.StackTrace));
				}
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private static void ProvisionDictionaryManagementJobs()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Exception ex = null;
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			try
			{
				if (!((SPPersistedObject)(object)item == (SPPersistedObject)null))
				{
					if ((int)((SPPersistedObject)item).Status != 0)
					{
						ULS.SendTraceTag(1684811885u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "MasterJob: Skipping application '{0}' because it is offline", ((SPPersistedObject)item).Name);
					}
					else if (item.IsFASTAdminEnabled)
					{
						FSDictionaryManagementJobDefinition.RegisterJob(item);
					}
				}
			}
			catch (Exception ex2)
			{
				if (ex == null)
				{
					ex = ex2;
				}
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1731293812u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Error creating FSDictionary Job Definition for {1}. Ex: {2}-{3}", "MasterJob: ", ((SPPersistedObject)item).Name, ex2.GetType(), ex2.StackTrace));
				}
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private static void ProvisionAlternateAccessMapJobs()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Exception ex = null;
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			try
			{
				if (!((SPPersistedObject)(object)item == (SPPersistedObject)null))
				{
					if ((int)((SPPersistedObject)item).Status != 0)
					{
						ULS.SendTraceTag(1701329204u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "MasterJob: Skipping application '{0}' because it is offline", ((SPPersistedObject)item).Name);
					}
					else if (ISFastSearchServiceApplication(item))
					{
						FSAlternateAccessMapJobDefinition.RegisterJob(item);
					}
				}
			}
			catch (Exception ex2)
			{
				if (ex == null)
				{
					ex = ex2;
				}
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1731293813u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Error creating FS Alternate Access Map Job Definition for {1}. Ex: {2}-{3}", "MasterJob: ", ((SPPersistedObject)item).Name, ex2.GetType(), ex2.StackTrace));
				}
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private static string GetName()
	{
		return StringResourceManager.GetInvariantCultureString(LocStringId.SearchServiceInstance_FSMasterJob_Name);
	}

	private static string GetTitle()
	{
		return StringResourceManager.GetString(LocStringId.SearchServiceInstance_FSMasterJob_Name);
	}

	internal static void RegisterJob()
	{
		ULS.SendTraceTag(2412563u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "MasterJob: Do not Register the Job '{0}' for SearchService. FAST Search Master Job is no longer required.", GetName());
	}

	internal static void UnRegisterJob()
	{
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684811888u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "MasterJob: UnRegistering Job '{0}' for SearchService failed! SearchService.Local == null ", GetName());
			return;
		}
		FSMasterJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local).JobDefinitions).GetValue<FSMasterJobDefinition>(GetName());
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			((SPPersistedObject)value).Delete();
		}
	}

	internal static bool ISFastSearchServiceApplication(SearchServiceApplication serviceApp)
	{
		if ((SPPersistedObject)(object)serviceApp == (SPPersistedObject)null)
		{
			return false;
		}
		return serviceApp.IsFASTAdminEnabled;
	}
}
