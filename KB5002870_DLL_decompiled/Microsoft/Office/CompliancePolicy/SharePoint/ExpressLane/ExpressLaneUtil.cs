using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Newtonsoft.Json;

namespace Microsoft.Office.CompliancePolicy.SharePoint.ExpressLane;

public static class ExpressLaneUtil
{
	private static readonly ISet<string> DLPUnsupportedContentClasses = new HashSet<string>(new string[1] { "STS_ListItem_1310" }, StringComparer.OrdinalIgnoreCase);

	internal static object GetSPDocumentRecordJSONArrayObject(SPContentDatabase contentDatabase)
	{
		throw new NotImplementedException();
	}

	internal static List<ExpressLaneTask> ConvertToExpressLaneTasks(SPContentDatabase contentDatabase, object jsonArrayObject)
	{
		List<ExpressLaneTask> list = new List<ExpressLaneTask>();
		if (jsonArrayObject != null)
		{
			List<SPComplianceDocRecord> list2 = JsonConvert.DeserializeObject<List<SPComplianceDocRecord>>(jsonArrayObject.ToString());
			Dictionary<Guid, List<SPComplianceDocRecord>> dictionary = new Dictionary<Guid, List<SPComplianceDocRecord>>();
			foreach (SPComplianceDocRecord item2 in list2)
			{
				if (VerifySPDocumentRecord(item2))
				{
					if (!dictionary.ContainsKey(((ComplianceItem)item2).TenantId.Value))
					{
						List<SPComplianceDocRecord> value = new List<SPComplianceDocRecord>();
						dictionary[((ComplianceItem)item2).TenantId.Value] = value;
					}
					dictionary[((ComplianceItem)item2).TenantId.Value].Add(item2);
				}
			}
			foreach (KeyValuePair<Guid, List<SPComplianceDocRecord>> item3 in dictionary)
			{
				Guid key = item3.Key;
				List<SPListItemComplianceItem> list3 = new List<SPListItemComplianceItem>();
				IEnumerable<List<SPComplianceDocRecord>> enumerable = from doc in item3.Value
					group doc by new { doc.SiteId, doc.WebId } into g
					select g.ToList();
				foreach (List<SPComplianceDocRecord> item4 in enumerable)
				{
					List<SPListItemComplianceItem> list4 = ConstructSPComplianceItemsForSPWeb(item4);
					if (list4 != null && list4.Any())
					{
						list3.AddRange(list4);
					}
				}
				ExpressLaneTask item = new SPDLPExpressLaneTask(contentDatabase, key, list3);
				list.Add(item);
			}
		}
		ULS.SendTraceTag(17368469u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[ExpressLaneUtil] ConvertToExpressLaneTasks: generated {0} tasks for ContentDatabase {1}.", list.Count, ((SPPersistedObject)contentDatabase).Name);
		return list;
	}

	private static List<SPListItemComplianceItem> ConstructSPComplianceItemsForSPWeb(List<SPComplianceDocRecord> docRecords)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		List<SPListItemComplianceItem> list = new List<SPListItemComplianceItem>();
		if (docRecords != null && docRecords.Any())
		{
			try
			{
				SPSite val = new SPSite(docRecords[0].SiteId.Value, SPUserToken.SystemAccount);
				try
				{
					SPWeb val2 = val.OpenWeb(docRecords[0].WebId.Value);
					try
					{
						if (val2 == null)
						{
							ULS.SendTraceTag(17368470u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: SPWeb [Id={0}] is not available.", docRecords[0].WebId);
							return list;
						}
						foreach (SPComplianceDocRecord docRecord in docRecords)
						{
							try
							{
								SPResourcePath serverRelativePathFromUniqueId = val2.GetServerRelativePathFromUniqueId(docRecord.ItemUniqueId.Value);
								SPListItem listItem = val2.GetListItem(serverRelativePathFromUniqueId);
								Dictionary<string, object> dictionary = new Dictionary<string, object>();
								dictionary.Add("ContentClass", docRecord.ContentClass);
								dictionary.Add("ViewableByExternalUsers", docRecord.ViewableByExternalUsers);
								dictionary.Add("ClassificationType", ((ComplianceItem)docRecord).ClassificationType);
								dictionary.Add("SensitiveMatchCount", ((ComplianceItem)docRecord).ClassificationCount);
								dictionary.Add("SensitiveMatchConfidence", ((ComplianceItem)docRecord).ClassificationConfidence);
								dictionary.Add("DocId", docRecord.ItemUniqueId.ToString());
								dictionary.Add("SiteID", docRecord.SiteId.ToString());
								IDictionary<string, object> searchResult = dictionary;
								SPListItemComplianceItem item = new SPListItemComplianceItem(listItem, searchResult, new HashSet<string>());
								list.Add(item);
							}
							catch (ArgumentNullException ex)
							{
								ULS.SendTraceTag(17368471u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: SPListItem Url is null for SPComplianceDocRecord: {0}. Exception: {1}", docRecord.ItemUniqueId, ex);
							}
							catch (DirectoryNotFoundException ex2)
							{
								ULS.SendTraceTag(17368472u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: SPListItem Url does not specify a valid path for SPComplianceDocRecord: {0}. Exception: {1}", docRecord.ItemUniqueId, ex2);
							}
							catch (Exception ex3)
							{
								if (SPComplianceUtility.IsFileNotFoundException(ex3))
								{
									ULS.SendTraceTag(17368473u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: Not found SPListItem for SPComplianceDocRecord: {0}. Exception: {1}", docRecord.ItemUniqueId, ex3);
								}
								else
								{
									ULS.SendTraceTag(17368474u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: Error constructing SPListItemComplianceItem for SPComplianceDocRecord: {0}. Exception: {1}", docRecord.ItemUniqueId, ex3);
								}
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex4)
			{
				if (SPComplianceUtility.IsFileNotFoundException(ex4))
				{
					ULS.SendTraceTag(17368475u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: Could find SPSite: {0}, SPWeb: {1}. Exception: {2}", docRecords[0].SiteId, docRecords[0].WebId, ex4);
				}
				else
				{
					ULS.SendTraceTag(17368476u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] ConstructSPComplianceItemsForSPWeb: Error happened when constructing SPListItemComplianceItem for SPSite: {0}, SPWeb: {1}. Exception: {2}", docRecords[0].SiteId, docRecords[0].WebId, ex4);
				}
			}
		}
		return list;
	}

	internal static bool VerifySPDocumentRecord(SPComplianceDocRecord docRecord)
	{
		bool result = true;
		if (docRecord == null)
		{
			ULS.SendTraceTag(17368477u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[ExpressLaneUtil] VerifySPDocumentRecord: Document record is null.");
			result = false;
		}
		else if (!IsSupportedContentClass(docRecord.ContentClass, PolicyScenario.Dlp))
		{
			ULS.SendTraceTag(17368478u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[ExpressLaneUtil] VerifySPDocumentRecord: Document record's content class is not supported for DLP scenario.");
			result = false;
		}
		return result;
	}

	internal static bool IsSupportedContentClass(string contentClass, PolicyScenario? scenario)
	{
		if (string.IsNullOrWhiteSpace(contentClass))
		{
			return false;
		}
		if (!contentClass.StartsWith("STS_ListItem_", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (scenario.HasValue)
		{
			PolicyScenario value = scenario.Value;
			if (value == PolicyScenario.Dlp && DLPUnsupportedContentClasses.Contains(contentClass))
			{
				return false;
			}
		}
		return true;
	}

	public static bool RunExpressLaneTasks(SPContentDatabase contentDatabase, string timerJobName, TimeSpan maxRunTime, DateTime startTime, SPJobState jobState)
	{
		bool flag = false;
		IList<ExpressLaneTask> list = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "RunExpressLaneTasks on ContentDatabase: {0}", new object[1] { ((SPPersistedObject)contentDatabase).Name }), TaggingUtilities.ReserveTag(17368479u), TaggingUtilities.ReserveTag(17368480u), TaggingUtilities.ReserveTag(17368481u), (SPLogType)0))
		{
			try
			{
				object sPDocumentRecordJSONArrayObject = GetSPDocumentRecordJSONArrayObject(contentDatabase);
				list = ConvertToExpressLaneTasks(contentDatabase, sPDocumentRecordJSONArrayObject);
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17368482u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} failed attempting to pull document records and convert to Express Lane tasks. Exception : {1}", timerJobName, ex);
				flag = true;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["TimerJobName"] = timerJobName;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17368483u), ex, dictionary);
			}
		}
		if (list != null && list.Count > 0)
		{
			foreach (ExpressLaneTask item in list)
			{
				using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "ExpressLane-Task-Execute: TenantId: {0}", new object[1] { item.TenantId }), TaggingUtilities.ReserveTag(17368512u), TaggingUtilities.ReserveTag(17368513u), TaggingUtilities.ReserveTag(17368514u), string.Empty, item.TenantId, null, null, (SPLogType)1))
				{
					try
					{
						if (jobState != null && jobState.ShouldStop)
						{
							ULS.SendTraceTag(17368515u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} is aborting as Stop signal is received", timerJobName);
							sPReliabilityMonitor2.Success();
							break;
						}
						item.Execute();
						sPReliabilityMonitor2.Success();
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(17368516u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} failed for executing Express Lane task: TenantId: {1}. Exception: {2}", timerJobName, item.TenantId, ex2);
						flag = true;
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						dictionary2["TimerJobName"] = timerJobName;
						dictionary2["TenantId"] = item.TenantId;
						sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(17368517u), ex2, dictionary2);
					}
				}
				if (!flag && DateTime.UtcNow - startTime > maxRunTime)
				{
					ULS.SendTraceTag(17368518u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} stopping as max runtime reached", timerJobName);
					flag = true;
					break;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(17368519u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} did not process any Express Lane tasks as 0 / null tasks returned.", timerJobName);
			flag = true;
		}
		return flag;
	}

	internal static IList<PolicyConfigurationEntry> LoadPolicyConfigurations(string tenantId, SPContentDatabase contentDatabase)
	{
		IList<PolicyConfigurationEntry> list = new List<PolicyConfigurationEntry>();
		try
		{
			SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(contentDatabase);
			using PolicyConfigProvider crudMgr = sPComplianceServiceProvider.GetPolicyStore(tenantId);
			PolicyConfigLoadingHelper.PolicyLoadingResult policyLoadingResult = PolicyConfigLoadingHelper.LoadPolicyConfigurations(crudMgr, PolicyScenario.Dlp, sPComplianceServiceProvider.GetRuleParser(), sPComplianceServiceProvider.GetRuleCreator());
			if (policyLoadingResult.DetailInfo == PolicyConfigLoadingHelper.PolicyLoadingDetails.Success)
			{
				list = policyLoadingResult.PolicyConfigurations;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Dlp Express Lane policy loading for tenant {0} begins.", new object[1] { tenantId }));
				if (policyLoadingResult.PartiallySuccessful)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " Partial policies were loaded."));
				}
				stringBuilder.Append(" Policies: ");
				foreach (PolicyConfigurationEntry item in list)
				{
					PolicyDefinitionConfig policyDefinitionConfig = item.PolicyDefinitionConfig;
					stringBuilder.Append(policyDefinitionConfig.Identity.ToString());
					stringBuilder.Append("; ");
				}
				ULS.SendTraceTag(17368520u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[ExpressLaneUtil] Load policy configurations has finished. CorrelationId: {0}. TenantId: {1}. Policy loaded: {2:n0}. Details: {3}", string.Empty, tenantId, list.Count, stringBuilder.ToString());
			}
			else
			{
				ULS.SendTraceTag(17368521u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[ExpressLaneUtil] No effective policy configurations found. CorrelationId: {0}. TenantId: {1}. Details: {2}", string.Empty, tenantId, policyLoadingResult.DetailInfo.ToString());
			}
			return list;
		}
		catch (PolicyConfigProviderTransientException ex)
		{
			throw new PolicyEvaluationTransientException(ex.Message, ex, ex.IsPerObjectException);
		}
		catch (PolicyConfigProviderPermanentException ex2)
		{
			throw new PolicyEvaluationPermanentException(ex2.Message, ex2, ex2.IsPerObjectException);
		}
	}

	internal static void EvaluateItems(string tenantId, IList<PolicyConfigurationEntry> policyConfiguration, IList<SPListItemComplianceItem> complianceItems, PolicyApplicationMode applicationMode, string correlationId)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		List<PolicyRule> rules = (from rw in policyConfiguration.SelectMany((PolicyConfigurationEntry p) => p.PolicyRules)
			select rw.ActiveRule).ToList();
		UpdateItemList(complianceItems, correlationId);
		SPSite val = null;
		try
		{
			foreach (SPListItemComplianceItem complianceItem in complianceItems)
			{
				if (!ShouldEvaluateSingleItem(complianceItem, applicationMode, correlationId))
				{
					continue;
				}
				if (val == null)
				{
					if (complianceItem.ListItem == null)
					{
						ULS.SendTraceTag(18748639u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] EvaluateItems: SPListItem is null for compliance item {0} in tenant {1}.", complianceItem.UniqueId, tenantId);
					}
					else
					{
						string text = null;
						try
						{
							SPSite site = complianceItem.ListItem.Web.Site;
							text = SPComplianceUtility.GetPolicyCenterUrlForSiteSubscription(site.SiteSubscription, site.WebApplication);
							val = new SPSite(text, SPUserToken.SystemAccount);
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(18748640u, ULSCat.msoulscat_DLC_Policy, ex, "[ExpressLaneUtil] EvaluateItems: exception was thrown when attempt to open compliance policy center site {0} in tenant {1}.", text, tenantId);
						}
					}
				}
				EvaluateSingleItem(tenantId, rules, complianceItem, applicationMode, correlationId, val);
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
		}
	}

	private static void UpdateItemList(IList<SPListItemComplianceItem> complianceItems, string correlationId)
	{
	}

	internal static bool ShouldEvaluateSingleItem(SPListItemComplianceItem complianceItem, PolicyApplicationMode applicationMode, string correlationId)
	{
		return true;
	}

	internal static void EvaluateSingleItem(string tenantId, IList<PolicyRule> rules, SPListItemComplianceItem complianceItem, PolicyApplicationMode applicationMode, string correlationId, SPSite cpcSite)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SPO DLP ExpressLane: EvaluateSingleItem on tenant: {0}", new object[1] { tenantId }), TaggingUtilities.ReserveTag(17368522u), TaggingUtilities.ReserveTag(17368523u), TaggingUtilities.ReserveTag(17368524u), (SPLogType)0);
		ULS.SendTraceTag(17368525u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[ExpressLaneUtil] EvaluateSingleItem for Tenant: {0}, Item: {1} under mode: {2}. Rule Count: {3}.", tenantId, complianceItem.UniqueId, applicationMode, rules.Count);
		try
		{
			PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(complianceItem, correlationId, null, null);
			policyEvaluationContext.ApplicationMode = applicationMode;
			policyEvaluationContext.TenantId = tenantId;
			policyEvaluationContext.ExecutionLog = new SPExecutionLog();
			policyEvaluationContext.ClassificationStore = new SPClassificationRuleStore(policyEvaluationContext.ExecutionLog, cpcSite);
			policyEvaluationContext.PolicyParserFactory = new RuleParser(new SPPolicyParserFactory(), SPPolicyParserFactory.HighestHonoredVersion).PolicyParserFactory;
			policyEvaluationContext.Auditor = new SPPolicyEvaluationReporter
			{
				EvaluationContext = policyEvaluationContext
			};
			PolicyEngine.Instance.Execute(policyEvaluationContext, rules);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17368526u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[ExpressLaneUtil] EvaluateSingleItem: Error evaluating SPListItemComplianceItem: {0}. Exception: {1}", complianceItem.UniqueId, ex);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["TenantId"] = tenantId;
			dictionary["ItemUniqueId"] = complianceItem.UniqueId;
			dictionary["PolicyApplicationMode"] = applicationMode;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17368527u), ex, dictionary);
		}
	}
}
