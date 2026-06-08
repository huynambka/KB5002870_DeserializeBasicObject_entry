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

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000ADC RID: 2780
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPHealthAnalyzer
	{
		// Token: 0x0600753E RID: 30014 RVA: 0x0035F304 File Offset: 0x0035D504
		internal static IDictionary<Type, Exception> ScanForRules()
		{
			ULS.SendTraceTag(846083120U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Scanning for extended health analyzer rules.");
			Assembly assembly = Assembly.Load(string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Health, Version={0}.0.0.0, Culture=neutral, PublicKeyToken={1}", new object[] { "16", "71e9bce111e9429c" }));
			return SPHealthAnalyzer.RegisterRules(assembly);
		}

		// Token: 0x0600753F RID: 30015 RVA: 0x0035F35C File Offset: 0x0035D55C
		internal static void RegisterCoreRules()
		{
			using (new SPMonitoredScope("Registering Core Health Rules"))
			{
				IDictionary<Type, Exception> dictionary = SPHealthAnalyzer.ScanForRules();
				foreach (KeyValuePair<Type, Exception> keyValuePair in dictionary)
				{
					ULS.SendTraceTag(1681422905U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "The Health Analysis Rule of type {0} could not be registered.", new object[] { keyValuePair.Key.AssemblyQualifiedName });
				}
			}
		}

		// Token: 0x06007540 RID: 30016 RVA: 0x0035F3F8 File Offset: 0x0035D5F8
		public static IDictionary<Type, Exception> RegisterRules(Assembly assembly)
		{
			IDictionary<Type, Exception> dictionary;
			using (SPHealthRulesList local = SPHealthRulesList.Local)
			{
				if (local != null)
				{
					local.ParentWeb.AllowUnsafeUpdates = true;
					dictionary = local.AddItems(assembly);
				}
				else
				{
					dictionary = new Dictionary<Type, Exception>();
				}
			}
			return dictionary;
		}

		// Token: 0x06007541 RID: 30017 RVA: 0x0035F448 File Offset: 0x0035D648
		public static IDictionary<Type, Exception> UnregisterRules(Assembly assembly)
		{
			IDictionary<Type, Exception> dictionary;
			using (SPHealthRulesList local = SPHealthRulesList.Local)
			{
				if (local != null)
				{
					local.ParentWeb.AllowUnsafeUpdates = true;
					dictionary = local.DeleteItems(assembly);
				}
				else
				{
					dictionary = new Dictionary<Type, Exception>();
				}
			}
			return dictionary;
		}

		// Token: 0x06007542 RID: 30018 RVA: 0x0035F498 File Offset: 0x0035D698
		internal static SPHealthCheckStatus ExecuteRuleLocally(SPHealthAnalysisRule rule, bool attemptRepair)
		{
			if (rule == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "rule" }));
			}
			ULS.SendTraceTag(1647929399U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Executing the rule of type {0} on the local machine.", new object[] { rule.GetType() });
			SPHealthCheckStatus sphealthCheckStatus;
			SPHealthCheckErrorLevel sphealthCheckErrorLevel;
			SPHealthAnalyzer.ExecuteRuleCore(rule, attemptRepair, out sphealthCheckStatus, out sphealthCheckErrorLevel);
			return sphealthCheckStatus;
		}

		// Token: 0x06007543 RID: 30019 RVA: 0x0035F4FC File Offset: 0x0035D6FC
		internal static void ExecuteRuleRemotely(SPHealthAnalysisRule rule)
		{
			ULS.SendTraceTag(1647929400U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Scheduling immediate execution of a health rule of type {0}", new object[] { rule.GetType().ToString() });
			RuleExecutionParameters ruleExecutionParameters = new RuleExecutionParameters();
			ruleExecutionParameters.ClassName = rule.GetType().AssemblyQualifiedName;
			ULS.SendTraceTag(1647929401U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating new SPHealthAnalyzerSingleRuleJobDefinition to run the rule remotely.");
			SPRepairableHealthAnalysisRule sprepairableHealthAnalysisRule = rule as SPRepairableHealthAnalysisRule;
			ruleExecutionParameters.RepairErrorsAutomatically = sprepairableHealthAnalysisRule != null && sprepairableHealthAnalysisRule.AutomaticExecutionParameters.RepairAutomatically;
			using (SPHealthRulesList local = SPHealthRulesList.Local)
			{
				SPListItem item = local.GetItem(rule);
				if (item != null)
				{
					ruleExecutionParameters.RuleListItemUrl = local.GenerateDisplayFormUrlForItem(item.ID);
				}
				else
				{
					ruleExecutionParameters.RuleListItemUrl = local.Views[1].Url;
				}
			}
			SPHealthAnalyzerSingleRuleJobDefinition.Ensure(ruleExecutionParameters, rule.AutomaticExecutionParameters.Scope, rule.AutomaticExecutionParameters.ServiceType);
		}

		// Token: 0x06007544 RID: 30020 RVA: 0x0035F5F8 File Offset: 0x0035D7F8
		public static string GetLocalizedCategory(SPHealthCategory category)
		{
			return SPUtility.GetLocalizedString("$Resources:core,HealthRules_Cat" + category.ToString(), null, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
		}

		// Token: 0x06007545 RID: 30021 RVA: 0x0035F61F File Offset: 0x0035D81F
		public static string GetLocalizedScope(SPHealthCheckScope scope)
		{
			return SPUtility.GetLocalizedString("$Resources:core,HealthRules_" + scope.ToString() + "Scope", null, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
		}

		// Token: 0x06007546 RID: 30022 RVA: 0x0035F64B File Offset: 0x0035D84B
		public static string GetLocalizedSchedule(SPHealthCheckSchedule schedule)
		{
			return SPUtility.GetLocalizedString("$Resources:core,HealthRules_" + schedule.ToString(), null, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
		}

		// Token: 0x06007547 RID: 30023 RVA: 0x0035F674 File Offset: 0x0035D874
		public static string GetLocalizedSeverity(SPHealthCheckErrorLevel level)
		{
			return string.Format(NumberFormatInfo.InvariantInfo, "{0} - {1}", new object[]
			{
				(int)level,
				SPUtility.GetLocalizedString("$Resources:core,HealthReports_" + level.ToString(), "core", (uint)SPRegionalSettings.GlobalServerLanguage.LCID)
			});
		}

		// Token: 0x06007548 RID: 30024 RVA: 0x0035F6D0 File Offset: 0x0035D8D0
		public static SPHealthCheckSchedule ParseSchedule(string schedule)
		{
			if (SPHealthAnalyzer.s_LocalizedScheduleCache == null)
			{
				SPVolatileCache<string, SPHealthCheckSchedule> spvolatileCache = new SPVolatileCache<string, SPHealthCheckSchedule>();
				foreach (object obj in Enum.GetValues(typeof(SPHealthCheckSchedule)))
				{
					SPHealthCheckSchedule sphealthCheckSchedule = (SPHealthCheckSchedule)obj;
					string localizedSchedule = SPHealthAnalyzer.GetLocalizedSchedule(sphealthCheckSchedule);
					spvolatileCache[localizedSchedule] = sphealthCheckSchedule;
				}
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (SPHealthAnalyzer.s_LocalizedScheduleCache == null)
					{
						SPHealthAnalyzer.s_LocalizedScheduleCache = spvolatileCache;
					}
				}
			}
			return SPHealthAnalyzer.s_LocalizedScheduleCache[schedule];
		}

		// Token: 0x06007549 RID: 30025 RVA: 0x0035F784 File Offset: 0x0035D984
		public static SPHealthCheckScope ParseScope(string scope)
		{
			if (SPHealthAnalyzer.s_LocalizedScopeCache == null)
			{
				SPVolatileCache<string, SPHealthCheckScope> spvolatileCache = new SPVolatileCache<string, SPHealthCheckScope>();
				foreach (object obj in Enum.GetValues(typeof(SPHealthCheckScope)))
				{
					SPHealthCheckScope sphealthCheckScope = (SPHealthCheckScope)obj;
					string localizedScope = SPHealthAnalyzer.GetLocalizedScope(sphealthCheckScope);
					spvolatileCache[localizedScope] = sphealthCheckScope;
				}
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (SPHealthAnalyzer.s_LocalizedScopeCache == null)
					{
						SPHealthAnalyzer.s_LocalizedScopeCache = spvolatileCache;
					}
				}
			}
			return SPHealthAnalyzer.s_LocalizedScopeCache[scope];
		}

		// Token: 0x0600754A RID: 30026 RVA: 0x0035F838 File Offset: 0x0035DA38
		public static SPHealthCategory ParseCategory(string category)
		{
			if (SPHealthAnalyzer.s_LocalizedCategoryCache == null)
			{
				SPVolatileCache<string, SPHealthCategory> spvolatileCache = new SPVolatileCache<string, SPHealthCategory>();
				foreach (object obj in Enum.GetValues(typeof(SPHealthCategory)))
				{
					SPHealthCategory sphealthCategory = (SPHealthCategory)obj;
					string localizedCategory = SPHealthAnalyzer.GetLocalizedCategory(sphealthCategory);
					spvolatileCache[localizedCategory] = sphealthCategory;
				}
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (SPHealthAnalyzer.s_LocalizedCategoryCache == null)
					{
						SPHealthAnalyzer.s_LocalizedCategoryCache = spvolatileCache;
					}
				}
			}
			SPHealthCategory sphealthCategory2;
			if (!SPHealthAnalyzer.s_LocalizedCategoryCache.TryGetValue(category, out sphealthCategory2))
			{
				sphealthCategory2 = SPHealthCategory.Custom;
			}
			return sphealthCategory2;
		}

		// Token: 0x0600754B RID: 30027 RVA: 0x0035F8F8 File Offset: 0x0035DAF8
		public static Type ParseService(string service)
		{
			Type type = SPTypeSerializer.DeserializeType(service, Guid.Empty, false);
			if (type == null)
			{
				type = typeof(SPTimerService);
			}
			return type;
		}

		// Token: 0x0600754C RID: 30028 RVA: 0x0035F928 File Offset: 0x0035DB28
		internal static int ExecuteScheduledRulesFromLibrary(SPHealthCheckSchedule schedule, SPHealthCheckScope scope, SPService service)
		{
			int count;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Executing {0} {1} {2} rules.", new object[]
			{
				schedule.ToString(),
				scope.ToString(),
				service.TypeName
			})))
			{
				Guid guid = new Guid("1d171f12-51be-43b8-a32c-9a2f970c464e");
				List<RuleExecutionParameters> list;
				using (SPHealthRulesList local = SPHealthRulesList.Local)
				{
					list = local.FetchRulesToExecute(schedule, scope, service);
				}
				using (SPHealthReportsList local2 = SPHealthReportsList.Local)
				{
					StringBuilder stringBuilder = new StringBuilder("Found following health analyzer rules:");
					foreach (RuleExecutionParameters ruleExecutionParameters in list)
					{
						stringBuilder.AppendLine(ruleExecutionParameters.ClassName);
					}
					ULS.SendTraceTag(36275781U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, stringBuilder.ToString());
					if (!SPKillSwitch.IsActivated(guid, "9/6/2016", "findAndExecuteDatabaseMaintenanceRuleKillSwitch"))
					{
						SPHealthAnalyzer.FindAndExecuteDatabaseMaintenanceRule(SPHealthAnalyzer.s_StatisticsAreOutOfDateClassName, list, service, local2);
						SPHealthAnalyzer.FindAndExecuteDatabaseMaintenanceRule(SPHealthAnalyzer.s_DatabasesAreFragmentedClassName, list, service, local2);
					}
					foreach (RuleExecutionParameters ruleExecutionParameters2 in list)
					{
						if (SPKillSwitch.IsActivated(guid, "9/6/2016", "findAndExecuteDatabaseMaintenanceRuleKillSwitch") || (!ruleExecutionParameters2.ClassName.Contains(SPHealthAnalyzer.s_StatisticsAreOutOfDateClassName) && !ruleExecutionParameters2.ClassName.Contains(SPHealthAnalyzer.s_DatabasesAreFragmentedClassName)))
						{
							ruleExecutionParameters2.Service = service;
							SPHealthAnalyzer.ExecuteRule(ruleExecutionParameters2, local2);
						}
					}
				}
				count = list.Count;
			}
			return count;
		}

		// Token: 0x0600754D RID: 30029 RVA: 0x0035FB68 File Offset: 0x0035DD68
		private static void FindAndExecuteDatabaseMaintenanceRule(string classname, List<RuleExecutionParameters> rulesToExecute, SPService service, SPHealthReportsList reports)
		{
			try
			{
				RuleExecutionParameters ruleExecutionParameters = rulesToExecute.Find((RuleExecutionParameters a) => a.ClassName.Contains(classname));
				if (ruleExecutionParameters != null)
				{
					ruleExecutionParameters.Service = service;
					SPHealthAnalyzer.ExecuteRule(ruleExecutionParameters, reports);
				}
				else
				{
					ULS.SendTraceTag(36275782U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Health rule {0} was not found in RuleExecutionParameters", new object[] { classname });
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20014940U, ULSCat.msoulscat_WSS_Health, ex, string.Format(CultureInfo.InvariantCulture, "FindAndExecuteDatabaseMaintenanceRule: A health rule of type {0} failed to execute. {1}.", new object[]
				{
					classname,
					ex.ToString()
				}), new object[0]);
			}
		}

		// Token: 0x0600754E RID: 30030 RVA: 0x0035FC34 File Offset: 0x0035DE34
		internal static void ExecuteRule(RuleExecutionParameters executionParameters, SPHealthReportsList reports)
		{
			if (reports == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "reports" }));
			}
			if (executionParameters == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "exceptionParameters" }));
			}
			SPHealthAnalysisRule sphealthAnalysisRule = SPHealthAnalyzer.CreateRuleInstanceFromTypeName(executionParameters.ClassName);
			if (sphealthAnalysisRule == null)
			{
				ULS.SendTraceTag(36275783U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "ExecuteRule was called for {0} but could not find corresponding SPHealthAnalysisRule", new object[] { executionParameters.ClassName });
				return;
			}
			ULS.SendTraceTag(36275784U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "ExecuteRule: executing rule {0} ", new object[] { executionParameters.ClassName });
			SPHealthCheckStatus sphealthCheckStatus;
			SPHealthCheckErrorLevel sphealthCheckErrorLevel;
			SPHealthAnalyzer.ExecuteRuleCore(sphealthAnalysisRule, executionParameters.RepairErrorsAutomatically, out sphealthCheckStatus, out sphealthCheckErrorLevel);
			for (int i = 0; i < 10; i++)
			{
				try
				{
					lock (sphealthAnalysisRule.GetType())
					{
						reports.AddItem(sphealthAnalysisRule, sphealthCheckStatus, sphealthCheckErrorLevel, executionParameters.Service, executionParameters.RuleListItemUrl);
					}
					break;
				}
				catch (SPException)
				{
					Thread.Sleep(1000);
				}
			}
		}

		// Token: 0x0600754F RID: 30031 RVA: 0x0035FD70 File Offset: 0x0035DF70
		private static void ExecuteRuleCore(SPHealthAnalysisRule rule, bool repairAutomatically, out SPHealthCheckStatus status, out SPHealthCheckErrorLevel effectiveSeverity)
		{
			string assemblyQualifiedName = rule.GetType().AssemblyQualifiedName;
			using (new SPMonitoredScope("Health Rule Execution: " + assemblyQualifiedName, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(30000U),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				ULS.SendTraceTag(946238256U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Invoking the Check() method");
				try
				{
					status = rule.Check();
					effectiveSeverity = rule.ErrorLevel;
					ULS.SendTraceTag(946238257U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Finished invoking the Check() method.  The rule {0}.", new object[] { status.ToString() });
					if (status == SPHealthCheckStatus.Failed)
					{
						if (repairAutomatically)
						{
							SPRepairableHealthAnalysisRule sprepairableHealthAnalysisRule = rule as SPRepairableHealthAnalysisRule;
							if (sprepairableHealthAnalysisRule != null)
							{
								SPHealthAnalyzer.AttemptRepair(sprepairableHealthAnalysisRule, ref status);
							}
						}
						else
						{
							ULS.SendTraceTag(946238258U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Automatic repair is not possible for this error.");
							SPHealthAnalyzer.EventLogRuleFailure(rule, false);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(946238259U, ULSCat.msoulscat_WSS_Health, ex, string.Format(CultureInfo.InvariantCulture, "A health rule of type {0} failed to execute. {1}.", new object[]
					{
						assemblyQualifiedName,
						ex.ToString()
					}), new object[0]);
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

		// Token: 0x06007550 RID: 30032 RVA: 0x0035FF04 File Offset: 0x0035E104
		private static void AttemptRepair(SPRepairableHealthAnalysisRule rule, ref SPHealthCheckStatus status)
		{
			ULS.SendTraceTag(946238260U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "{0}. Automatic repair is being attempted.", new object[] { rule.Explanation });
			SPHealthRepairStatus sphealthRepairStatus = SPHealthRepairStatus.Failed;
			using (new SPMonitoredScope(string.Concat(new string[]
			{
				"Calling ",
				rule.GetType().Namespace,
				".",
				rule.GetType().Name,
				".Repair"
			}), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				sphealthRepairStatus = rule.Repair();
			}
			if (sphealthRepairStatus == SPHealthRepairStatus.Failed)
			{
				ULS.SendTraceTag(1675475U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The automatic repair {0} failed. {1}", new object[]
				{
					sphealthRepairStatus.ToString(),
					rule.Remedy
				});
			}
			else
			{
				ULS.SendTraceTag(946238261U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The automatic repair {0}.", new object[] { sphealthRepairStatus.ToString() });
			}
			if (sphealthRepairStatus == SPHealthRepairStatus.Succeeded)
			{
				status = SPHealthCheckStatus.Passed;
				ULSEvent.eventULS2152.Send(SPResource.GetString("HealthRuleAutomaticRepairSucceeded", new object[] { rule.Summary }));
				return;
			}
			SPHealthAnalyzer.EventLogRuleFailure(rule, true);
		}

		// Token: 0x06007551 RID: 30033 RVA: 0x00360050 File Offset: 0x0035E250
		internal static string GenerateRemedyString(SPHealthAnalysisRule rule)
		{
			if (rule.KnowledgeBaseArticleId != 0L)
			{
				return rule.Remedy + " " + SPResource.GetString("HealthRule_KBLink", new object[] { rule.KnowledgeBaseArticleId.ToString(CultureInfo.InvariantCulture) });
			}
			return rule.Remedy;
		}

		// Token: 0x06007552 RID: 30034 RVA: 0x003600A8 File Offset: 0x0035E2A8
		private static void EventLogRuleFailure(SPHealthAnalysisRule rule, bool repairAttempted)
		{
			StringBuilder stringBuilder = new StringBuilder(rule.Summary);
			stringBuilder.AppendLine();
			stringBuilder.Append(rule.Explanation);
			stringBuilder.AppendLine();
			if (repairAttempted)
			{
				stringBuilder.AppendLine(SPResource.GetString("RepairFailed", new object[0]));
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine(SPHealthAnalyzer.GenerateRemedyString(rule));
			switch (rule.ErrorLevel)
			{
			case SPHealthCheckErrorLevel.Error:
				ULSEvent.eventWSSHealthAnalyzerError_s.Send(stringBuilder.ToString());
				return;
			case SPHealthCheckErrorLevel.Warning:
				ULSEvent.eventWSSHealthAnalyzerWarning_s.Send(stringBuilder.ToString());
				return;
			case SPHealthCheckErrorLevel.Information:
				ULSEvent.eventWSSHealthAnalyzerInformation_s.Send(stringBuilder.ToString());
				return;
			default:
				return;
			}
		}

		// Token: 0x06007553 RID: 30035 RVA: 0x00360158 File Offset: 0x0035E358
		internal static SPHealthAnalysisRule CreateRuleInstanceFromTypeName(string typeName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				return null;
			}
			Type type = SPHealthAnalyzer.LookupType(typeName);
			if (type == null)
			{
				return null;
			}
			return SPHealthAnalyzer.GetInstanceFromType(type);
		}

		// Token: 0x06007554 RID: 30036 RVA: 0x00360188 File Offset: 0x0035E388
		internal static Type LookupType(string typeName)
		{
			Type type = Type.GetType(typeName);
			if (type == null)
			{
				ULS.SendTraceTag(946238263U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The Type {0} could not be loaded.  Make sure that dll containing this type is in the global assembly cache.", new object[] { typeName });
				return null;
			}
			return type;
		}

		// Token: 0x06007555 RID: 30037 RVA: 0x003601CC File Offset: 0x0035E3CC
		internal static SPHealthAnalysisRule GetInstanceFromType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "type" }));
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			if (constructor == null)
			{
				throw new MissingMethodException();
			}
			SPHealthAnalysisRule sphealthAnalysisRule = (SPHealthAnalysisRule)constructor.Invoke(new object[0]);
			if (sphealthAnalysisRule == null)
			{
				throw new ArgumentException("type");
			}
			return sphealthAnalysisRule;
		}

		// Token: 0x040043B5 RID: 17333
		private static SPVolatileCache<string, SPHealthCheckSchedule> s_LocalizedScheduleCache;

		// Token: 0x040043B6 RID: 17334
		private static SPVolatileCache<string, SPHealthCheckScope> s_LocalizedScopeCache;

		// Token: 0x040043B7 RID: 17335
		private static SPVolatileCache<string, SPHealthCategory> s_LocalizedCategoryCache;

		// Token: 0x040043B8 RID: 17336
		private static string s_StatisticsAreOutOfDateClassName = "Microsoft.SharePoint.Administration.Health.StatisticsAreOutOfDate";

		// Token: 0x040043B9 RID: 17337
		private static string s_DatabasesAreFragmentedClassName = "Microsoft.SharePoint.Administration.Health.DatabasesAreFragmented";
	}
}
