using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPHealthAnalyzer
{
	private static SPVolatileCache<string, SPHealthCheckSchedule> s_LocalizedScheduleCache;

	private static SPVolatileCache<string, SPHealthCheckScope> s_LocalizedScopeCache;

	private static SPVolatileCache<string, SPHealthCategory> s_LocalizedCategoryCache;

	private static string s_StatisticsAreOutOfDateClassName = "Microsoft.SharePoint.Administration.Health.StatisticsAreOutOfDate";

	private static string s_DatabasesAreFragmentedClassName = "Microsoft.SharePoint.Administration.Health.DatabasesAreFragmented";

	internal static IDictionary<Type, Exception> ScanForRules()
	{
		ULS.SendTraceTag(846083120u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Scanning for extended health analyzer rules.");
		Assembly assembly = Assembly.Load(string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Health, Version={0}.0.0.0, Culture=neutral, PublicKeyToken={1}", new object[2] { "16", "71e9bce111e9429c" }));
		return RegisterRules(assembly);
	}

	internal static void RegisterCoreRules()
	{
		using (new SPMonitoredScope("Registering Core Health Rules"))
		{
			IDictionary<Type, Exception> dictionary = ScanForRules();
			foreach (KeyValuePair<Type, Exception> item in dictionary)
			{
				ULS.SendTraceTag(1681422905u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "The Health Analysis Rule of type {0} could not be registered.", item.Key.AssemblyQualifiedName);
			}
		}
	}

	public static IDictionary<Type, Exception> RegisterRules(Assembly assembly)
	{
		using SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local;
		if (sPHealthRulesList != null)
		{
			sPHealthRulesList.ParentWeb.AllowUnsafeUpdates = true;
			return sPHealthRulesList.AddItems(assembly);
		}
		return new Dictionary<Type, Exception>();
	}

	public static IDictionary<Type, Exception> UnregisterRules(Assembly assembly)
	{
		using SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local;
		if (sPHealthRulesList != null)
		{
			sPHealthRulesList.ParentWeb.AllowUnsafeUpdates = true;
			return sPHealthRulesList.DeleteItems(assembly);
		}
		return new Dictionary<Type, Exception>();
	}

	internal static SPHealthCheckStatus ExecuteRuleLocally(SPHealthAnalysisRule rule, bool attemptRepair)
	{
		if (rule == null)
		{
			throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", "rule"));
		}
		ULS.SendTraceTag(1647929399u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Executing the rule of type {0} on the local machine.", rule.GetType());
		ExecuteRuleCore(rule, attemptRepair, out var status, out var _);
		return status;
	}

	internal static void ExecuteRuleRemotely(SPHealthAnalysisRule rule)
	{
		ULS.SendTraceTag(1647929400u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Scheduling immediate execution of a health rule of type {0}", rule.GetType().ToString());
		RuleExecutionParameters ruleExecutionParameters = new RuleExecutionParameters();
		ruleExecutionParameters.ClassName = rule.GetType().AssemblyQualifiedName;
		ULS.SendTraceTag(1647929401u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating new SPHealthAnalyzerSingleRuleJobDefinition to run the rule remotely.");
		ruleExecutionParameters.RepairErrorsAutomatically = (rule as SPRepairableHealthAnalysisRule)?.AutomaticExecutionParameters.RepairAutomatically ?? false;
		using (SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local)
		{
			SPListItem item = sPHealthRulesList.GetItem(rule);
			if (item != null)
			{
				ruleExecutionParameters.RuleListItemUrl = sPHealthRulesList.GenerateDisplayFormUrlForItem(item.ID);
			}
			else
			{
				ruleExecutionParameters.RuleListItemUrl = sPHealthRulesList.Views[1].Url;
			}
		}
		SPHealthAnalyzerSingleRuleJobDefinition.Ensure(ruleExecutionParameters, rule.AutomaticExecutionParameters.Scope, rule.AutomaticExecutionParameters.ServiceType);
	}

	public static string GetLocalizedCategory(SPHealthCategory category)
	{
		return SPUtility.GetLocalizedString("$Resources:core,HealthRules_Cat" + category, null, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
	}

	public static string GetLocalizedScope(SPHealthCheckScope scope)
	{
		return SPUtility.GetLocalizedString("$Resources:core,HealthRules_" + scope.ToString() + "Scope", null, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
	}

	public static string GetLocalizedSchedule(SPHealthCheckSchedule schedule)
	{
		return SPUtility.GetLocalizedString("$Resources:core,HealthRules_" + schedule, null, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
	}

	public static string GetLocalizedSeverity(SPHealthCheckErrorLevel level)
	{
		return string.Format(NumberFormatInfo.InvariantInfo, "{0} - {1}", new object[2]
		{
			(int)level,
			SPUtility.GetLocalizedString("$Resources:core,HealthReports_" + level, "core", (uint)SPRegionalSettings.GlobalServerLanguage.LCID)
		});
	}

	public static SPHealthCheckSchedule ParseSchedule(string schedule)
	{
		if (s_LocalizedScheduleCache == null)
		{
			SPVolatileCache<string, SPHealthCheckSchedule> sPVolatileCache = new SPVolatileCache<string, SPHealthCheckSchedule>();
			foreach (SPHealthCheckSchedule value in Enum.GetValues(typeof(SPHealthCheckSchedule)))
			{
				string localizedSchedule = GetLocalizedSchedule(value);
				sPVolatileCache[localizedSchedule] = value;
			}
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (s_LocalizedScheduleCache == null)
				{
					s_LocalizedScheduleCache = sPVolatileCache;
				}
			}
		}
		return s_LocalizedScheduleCache[schedule];
	}

	public static SPHealthCheckScope ParseScope(string scope)
	{
		if (s_LocalizedScopeCache == null)
		{
			SPVolatileCache<string, SPHealthCheckScope> sPVolatileCache = new SPVolatileCache<string, SPHealthCheckScope>();
			foreach (SPHealthCheckScope value in Enum.GetValues(typeof(SPHealthCheckScope)))
			{
				string localizedScope = GetLocalizedScope(value);
				sPVolatileCache[localizedScope] = value;
			}
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (s_LocalizedScopeCache == null)
				{
					s_LocalizedScopeCache = sPVolatileCache;
				}
			}
		}
		return s_LocalizedScopeCache[scope];
	}

	public static SPHealthCategory ParseCategory(string category)
	{
		if (s_LocalizedCategoryCache == null)
		{
			SPVolatileCache<string, SPHealthCategory> sPVolatileCache = new SPVolatileCache<string, SPHealthCategory>();
			foreach (SPHealthCategory value in Enum.GetValues(typeof(SPHealthCategory)))
			{
				string localizedCategory = GetLocalizedCategory(value);
				sPVolatileCache[localizedCategory] = value;
			}
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (s_LocalizedCategoryCache == null)
				{
					s_LocalizedCategoryCache = sPVolatileCache;
				}
			}
		}
		if (!s_LocalizedCategoryCache.TryGetValue(category, out var retval))
		{
			return SPHealthCategory.Custom;
		}
		return retval;
	}

	public static Type ParseService(string service)
	{
		Type type = SPTypeSerializer.DeserializeType(service, Guid.Empty, bResolveMissingTypes: false);
		if (type == null)
		{
			type = typeof(SPTimerService);
		}
		return type;
	}

	internal static int ExecuteScheduledRulesFromLibrary(SPHealthCheckSchedule schedule, SPHealthCheckScope scope, SPService service)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Executing {0} {1} {2} rules.", new object[3]
		{
			schedule.ToString(),
			scope.ToString(),
			service.TypeName
		})))
		{
			Guid id = new Guid("1d171f12-51be-43b8-a32c-9a2f970c464e");
			List<RuleExecutionParameters> list;
			using (SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local)
			{
				list = sPHealthRulesList.FetchRulesToExecute(schedule, scope, service);
			}
			using (SPHealthReportsList reports = SPHealthReportsList.Local)
			{
				StringBuilder stringBuilder = new StringBuilder("Found following health analyzer rules:");
				foreach (RuleExecutionParameters item in list)
				{
					stringBuilder.AppendLine(item.ClassName);
				}
				ULS.SendTraceTag(36275781u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, stringBuilder.ToString());
				if (!SPKillSwitch.IsActivated(id, "9/6/2016", "findAndExecuteDatabaseMaintenanceRuleKillSwitch"))
				{
					FindAndExecuteDatabaseMaintenanceRule(s_StatisticsAreOutOfDateClassName, list, service, reports);
					FindAndExecuteDatabaseMaintenanceRule(s_DatabasesAreFragmentedClassName, list, service, reports);
				}
				foreach (RuleExecutionParameters item2 in list)
				{
					if (SPKillSwitch.IsActivated(id, "9/6/2016", "findAndExecuteDatabaseMaintenanceRuleKillSwitch") || (!item2.ClassName.Contains(s_StatisticsAreOutOfDateClassName) && !item2.ClassName.Contains(s_DatabasesAreFragmentedClassName)))
					{
						item2.Service = service;
						ExecuteRule(item2, reports);
					}
				}
			}
			return list.Count;
		}
	}

	private static void FindAndExecuteDatabaseMaintenanceRule(string classname, List<RuleExecutionParameters> rulesToExecute, SPService service, SPHealthReportsList reports)
	{
		try
		{
			RuleExecutionParameters ruleExecutionParameters = rulesToExecute.Find((RuleExecutionParameters a) => a.ClassName.Contains(classname));
			if (ruleExecutionParameters != null)
			{
				ruleExecutionParameters.Service = service;
				ExecuteRule(ruleExecutionParameters, reports);
			}
			else
			{
				ULS.SendTraceTag(36275782u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Health rule {0} was not found in RuleExecutionParameters", classname);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20014940u, ULSCat.msoulscat_WSS_Health, ex, string.Format(CultureInfo.InvariantCulture, "FindAndExecuteDatabaseMaintenanceRule: A health rule of type {0} failed to execute. {1}.", new object[2]
			{
				classname,
				ex.ToString()
			}));
		}
	}

	internal static void ExecuteRule(RuleExecutionParameters executionParameters, SPHealthReportsList reports)
	{
		if (reports == null)
		{
			throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", "reports"));
		}
		if (executionParameters == null)
		{
			throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", "exceptionParameters"));
		}
		SPHealthAnalysisRule sPHealthAnalysisRule = CreateRuleInstanceFromTypeName(executionParameters.ClassName);
		if (sPHealthAnalysisRule == null)
		{
			ULS.SendTraceTag(36275783u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "ExecuteRule was called for {0} but could not find corresponding SPHealthAnalysisRule", executionParameters.ClassName);
			return;
		}
		ULS.SendTraceTag(36275784u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "ExecuteRule: executing rule {0} ", executionParameters.ClassName);
		ExecuteRuleCore(sPHealthAnalysisRule, executionParameters.RepairErrorsAutomatically, out var status, out var effectiveSeverity);
		for (int i = 0; i < 10; i++)
		{
			try
			{
				lock (sPHealthAnalysisRule.GetType())
				{
					reports.AddItem(sPHealthAnalysisRule, status, effectiveSeverity, executionParameters.Service, executionParameters.RuleListItemUrl);
					break;
				}
			}
			catch (SPException)
			{
				Thread.Sleep(1000);
			}
		}
	}

	private static void ExecuteRuleCore(SPHealthAnalysisRule rule, bool repairAutomatically, out SPHealthCheckStatus status, out SPHealthCheckErrorLevel effectiveSeverity)
	{
		string assemblyQualifiedName = rule.GetType().AssemblyQualifiedName;
		using (new SPMonitoredScope("Health Rule Execution: " + assemblyQualifiedName, TraceSeverity.High, new SPExecutionTimeCounter(30000u), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			ULS.SendTraceTag(946238256u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Invoking the Check() method");
			try
			{
				status = rule.Check();
				effectiveSeverity = rule.ErrorLevel;
				ULS.SendTraceTag(946238257u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Finished invoking the Check() method.  The rule {0}.", status.ToString());
				if (status != SPHealthCheckStatus.Failed)
				{
					return;
				}
				if (repairAutomatically)
				{
					if (rule is SPRepairableHealthAnalysisRule rule2)
					{
						AttemptRepair(rule2, ref status);
					}
				}
				else
				{
					ULS.SendTraceTag(946238258u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Automatic repair is not possible for this error.");
					EventLogRuleFailure(rule, repairAttempted: false);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(946238259u, ULSCat.msoulscat_WSS_Health, ex, string.Format(CultureInfo.InvariantCulture, "A health rule of type {0} failed to execute. {1}.", new object[2]
				{
					assemblyQualifiedName,
					ex.ToString()
				}));
				status = SPHealthCheckStatus.Failed;
				effectiveSeverity = SPHealthCheckErrorLevel.RuleExecutionFailure;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose))
				{
					rule.ExceptionText = ex.ToString();
				}
				else
				{
					rule.ExceptionText = ex.Message;
				}
			}
		}
	}

	private static void AttemptRepair(SPRepairableHealthAnalysisRule rule, ref SPHealthCheckStatus status)
	{
		ULS.SendTraceTag(946238260u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "{0}. Automatic repair is being attempted.", rule.Explanation);
		SPHealthRepairStatus sPHealthRepairStatus = SPHealthRepairStatus.Failed;
		using (new SPMonitoredScope("Calling " + rule.GetType().Namespace + "." + rule.GetType().Name + ".Repair", TraceSeverity.Medium))
		{
			sPHealthRepairStatus = rule.Repair();
		}
		if (sPHealthRepairStatus == SPHealthRepairStatus.Failed)
		{
			ULS.SendTraceTag(1675475u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The automatic repair {0} failed. {1}", sPHealthRepairStatus.ToString(), rule.Remedy);
		}
		else
		{
			ULS.SendTraceTag(946238261u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The automatic repair {0}.", sPHealthRepairStatus.ToString());
		}
		if (sPHealthRepairStatus == SPHealthRepairStatus.Succeeded)
		{
			status = SPHealthCheckStatus.Passed;
			ULSEvent.eventULS2152.Send(SPResource.GetString("HealthRuleAutomaticRepairSucceeded", rule.Summary));
		}
		else
		{
			EventLogRuleFailure(rule, repairAttempted: true);
		}
	}

	internal static string GenerateRemedyString(SPHealthAnalysisRule rule)
	{
		if (rule.KnowledgeBaseArticleId != 0)
		{
			return rule.Remedy + " " + SPResource.GetString("HealthRule_KBLink", rule.KnowledgeBaseArticleId.ToString(CultureInfo.InvariantCulture));
		}
		return rule.Remedy;
	}

	private static void EventLogRuleFailure(SPHealthAnalysisRule rule, bool repairAttempted)
	{
		StringBuilder stringBuilder = new StringBuilder(rule.Summary);
		stringBuilder.AppendLine();
		stringBuilder.Append(rule.Explanation);
		stringBuilder.AppendLine();
		if (repairAttempted)
		{
			stringBuilder.AppendLine(SPResource.GetString("RepairFailed"));
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine(GenerateRemedyString(rule));
		switch (rule.ErrorLevel)
		{
		case SPHealthCheckErrorLevel.Information:
			ULSEvent.eventWSSHealthAnalyzerInformation_s.Send(stringBuilder.ToString());
			break;
		case SPHealthCheckErrorLevel.Warning:
			ULSEvent.eventWSSHealthAnalyzerWarning_s.Send(stringBuilder.ToString());
			break;
		case SPHealthCheckErrorLevel.Error:
			ULSEvent.eventWSSHealthAnalyzerError_s.Send(stringBuilder.ToString());
			break;
		}
	}

	internal static SPHealthAnalysisRule CreateRuleInstanceFromTypeName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		Type type = LookupType(typeName);
		if (type == null)
		{
			return null;
		}
		return GetInstanceFromType(type);
	}

	internal static Type LookupType(string typeName)
	{
		Type type = Type.GetType(typeName);
		if (type == null)
		{
			ULS.SendTraceTag(946238263u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The Type {0} could not be loaded.  Make sure that dll containing this type is in the global assembly cache.", typeName);
			return null;
		}
		return type;
	}

	internal static SPHealthAnalysisRule GetInstanceFromType(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", "type"));
		}
		ConstructorInfo constructor = type.GetConstructor(new Type[0]);
		if (constructor == null)
		{
			throw new MissingMethodException();
		}
		SPHealthAnalysisRule sPHealthAnalysisRule = (SPHealthAnalysisRule)constructor.Invoke(new object[0]);
		if (sPHealthAnalysisRule == null)
		{
			throw new ArgumentException("type");
		}
		return sPHealthAnalysisRule;
	}
}
