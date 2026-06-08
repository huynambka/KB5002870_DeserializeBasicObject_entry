using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Deployment;
using Microsoft.SharePoint.Search.Extended.Administration.Linguistics;
using Microsoft.SharePoint.Search.Extended.Administration.Store;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("A56F203E-EDC9-456f-A5D8-9DE501F7DE7E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FSDictionaryManagementJobDefinition : FSAbstractJobDefinitionBase
{
	private class TimerJobData : SPPersistedObject
	{
		[Persisted]
		public bool entityExtractionDeploymentFailed;

		[Persisted]
		public bool spellcheckDeploymentFailed;

		public TimerJobData()
		{
		}

		public TimerJobData(SPService parent, Guid parentId)
			: base("FSDictManJobDefData" + parentId, (SPPersistedObject)(object)parent)
		{
		}
	}

	private const string CreationScheduleString = "every 5 minutes";

	[Persisted]
	private TimerJobData timerJobData;

	public override string DisplayName
	{
		get
		{
			SearchServiceApplication application = ((SPPersistedObject)this).Farm.GetObject(base.SearchAppId) as SearchServiceApplication;
			return GetTitle(application);
		}
	}

	public FSDictionaryManagementJobDefinition()
	{
	}

	public FSDictionaryManagementJobDefinition(SearchServiceApplication searchApp)
		: base(GetName(searchApp), ((SPServiceApplication)searchApp).Service, ((SPPersistedObject)searchApp).Id, SPSchedule.FromString("every 5 minutes"))
	{
		timerJobData = new TimerJobData(((SPServiceApplication)searchApp).Service, ((SPPersistedObject)searchApp).Id);
	}

	public override void Update()
	{
		if ((SPPersistedObject)null != (SPPersistedObject)(object)timerJobData)
		{
			((SPPersistedObject)timerJobData).Update();
		}
		((SPJobDefinition)this).Update();
	}

	public override void Delete()
	{
		((SPJobDefinition)this).Delete();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)timerJobData)
		{
			((SPPersistedObject)timerJobData).Delete();
		}
	}

	public override void Execute(SPJobState jobState)
	{
		bool flag = false;
		Exception ex = null;
		try
		{
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Farm.GetObject(base.SearchAppId) as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
			{
				if (FSMasterJobDefinition.ISFastSearchServiceApplication(searchServiceApplication))
				{
					ULS.SendTraceTag(1684811824u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Do Dictionary management jobs for {0}", ((SPPersistedObject)searchServiceApplication).Name);
					BuildDeployDictionaries(searchServiceApplication);
				}
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex2)
		{
			if (ex == null)
			{
				ex = ex2;
			}
			ULS.SendTraceTag(1731293806u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Execute failed. Ex: {1}", new object[2]
			{
				"FSDictionaryManagementJobDefinition::Execute",
				Logs.ExceptionInfo(ex2)
			}));
		}
		finally
		{
			if (flag)
			{
				((SPPersistedObject)this).Delete();
			}
			else
			{
				((SPPersistedObject)timerJobData).Update();
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private static LinguisticType GetLinguisticsType(LinguisticManagerContext linguisticsManagerContext, string fullName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return linguisticsManagerContext.GetType(fullName);
	}

	private void BuildDeployDictionaries(SearchServiceApplication app)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected I4, but got Unknown
		LinguisticManagerContext val = null;
		PersistedDictionaryContext val2 = null;
		Deployer deployer = null;
		DeploymentContext deploymentContext = null;
		Exception ex = null;
		try
		{
			if (app.FASTAdminProxy == null)
			{
				ULS.SendTraceTag(1731293816u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "FSDictionaryManagementJobDefinition::BuildDeployDictionaries-FASTAdminProxy for SSA {0} is null. Quitting.", ((SPPersistedObject)app).Name);
				return;
			}
			val = app.FASTAdminProxy.LinguisticManagerContext;
			val2 = app.FASTAdminProxy.PersistedDictionaryContext;
			PersistedDictionaryCollection persistedDictionaries = val2.PersistedDictionaries;
			bool flag = timerJobData.spellcheckDeploymentFailed;
			bool flag2 = timerJobData.entityExtractionDeploymentFailed;
			foreach (PersistedDictionary item in (IEnumerable<PersistedDictionary>)persistedDictionaries)
			{
				if (!item.IsDirty())
				{
					continue;
				}
				LinguisticType linguisticsType = GetLinguisticsType(val, item.Name);
				switch ((int)linguisticsType)
				{
				case 1:
					flag2 = true;
					break;
				case 0:
					flag = true;
					break;
				default:
					continue;
				}
				CompiledDictionaryContext val3 = null;
				try
				{
					val3 = app.FASTAdminProxy.CompiledDictionaryContext;
					CompiledDictionaryManager compiledDictionaryManager = val3.GetCompiledDictionaryManager();
					compiledDictionaryManager.Create(item.Name, (IEnumerable<KeyValuePair<string, string>>)item.GetEntriesAndSetClean());
				}
				catch (Exception ex2)
				{
					if (ex == null)
					{
						ex = ex2;
					}
					item.SetDirty();
					ULS.SendTraceTag(1731293807u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Error creating CompiledDictionaryManager. Ex: {1}-{2}", new object[3]
					{
						"FSDictionaryManagementJobDefinition::BuildDeployDictionaries",
						ex2.GetType(),
						ex2.StackTrace
					}));
				}
			}
			if (flag)
			{
				try
				{
					DeployDictionaries((LinguisticType)0, ref deploymentContext, ref deployer, app);
					timerJobData.spellcheckDeploymentFailed = false;
				}
				catch (Exception ex3)
				{
					timerJobData.spellcheckDeploymentFailed = true;
					if (ex == null)
					{
						ex = ex3;
					}
					ULS.SendTraceTag(1731293808u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Deploying of Spellcheck Dictionaries failed. Ex: {1}-{2}", new object[3]
					{
						"FSDictionaryManagementJobDefinition::BuildDeployDictionaries",
						ex3.GetType(),
						ex3.StackTrace
					}));
				}
			}
			if (flag2)
			{
				try
				{
					DeployDictionaries((LinguisticType)1, ref deploymentContext, ref deployer, app);
					timerJobData.entityExtractionDeploymentFailed = false;
				}
				catch (Exception ex4)
				{
					timerJobData.entityExtractionDeploymentFailed = true;
					if (ex == null)
					{
						ex = ex4;
					}
					ULS.SendTraceTag(1731293809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Deploying of Entity Extraction Dictionaries failed. Ex: {1}-{2}", new object[3]
					{
						"FSDictionaryManagementJobDefinition::BuildDeployDictionaries",
						ex4.GetType(),
						ex4.StackTrace
					}));
				}
			}
		}
		catch (Exception ex5)
		{
			if (ex == null)
			{
				ex = ex5;
			}
			ULS.SendTraceTag(1731293810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}-Exception Compiling Dictionaries: {1}-{2}", new object[3]
			{
				"FSDictionaryManagementJobDefinition::BuildDeployDictionaries",
				ex5.GetType(),
				ex5.StackTrace
			}));
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	internal static void DeployDictionaries(LinguisticType type, ref DeploymentContext deploymentContext, ref Deployer deployer, SearchServiceApplication ssa)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			return;
		}
		if (deployer == null)
		{
			if (deploymentContext == null)
			{
				if (ssa.FASTAdminProxy == null)
				{
					ULS.SendTraceTag(1731293817u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "FSDictionaryManagementJobDefinition::DeployDictionaries-FASTAdminProxy for SSA {0} is null. Quitting.", ((SPPersistedObject)ssa).Name);
					return;
				}
				deploymentContext = ssa.FASTAdminProxy.DeploymentContext;
			}
			deployer = deploymentContext.Deployer;
		}
		if (deployer == null)
		{
			ULS.SendTraceTag(1684811873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Could not get Deployer Service!");
		}
		else
		{
			deployer.Deploy(type);
		}
	}

	internal static void RegisterJob(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp != (SPPersistedObject)null)
		{
			FSDictionaryManagementJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPServiceApplication)searchApp).Service.JobDefinitions).GetValue<FSDictionaryManagementJobDefinition>(GetName(searchApp));
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				FSDictionaryManagementJobDefinition fSDictionaryManagementJobDefinition = new FSDictionaryManagementJobDefinition(searchApp);
				((SPPersistedObject)fSDictionaryManagementJobDefinition).Update();
				ULS.SendTraceTag(1684811874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Added new JobDefinition ({0}) to application '{1}'", ((SPJobDefinition)fSDictionaryManagementJobDefinition).Title, ((SPPersistedObject)searchApp).Name);
			}
		}
	}

	internal static string GetName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.SearchServiceInstance_FSDictionaryCompileJob_Name), new object[1] { ((SPPersistedObject)(object)application == (SPPersistedObject)null) ? "" : ((SPPersistedObject)application).Id.ToString() });
	}

	internal static string GetTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchServiceInstance_FSDictionaryCompileJob_Title), new object[1] { ((SPPersistedObject)(object)application == (SPPersistedObject)null) ? "" : ((SPPersistedObject)application).DisplayName });
	}
}
