using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyStoreProxy : IDisposable
{
	private static string policyTipOnSubstrateEaserEggId = "5B43AEF4-1AE4-4A02-A14A-0E62AFC36212";

	private SPWeb web;

	private string policyStoreUrl;

	private SPSite reviewCenterSite;

	private SPWeb reviewCenterWeb;

	private static readonly List<Type> restrictiveRuntimeActions = new List<Type> { typeof(SPRuntimeAccessControlAction) };

	public string PolicyStoreUrl => policyStoreUrl;

	public string ReviewCenterUrl => SPComplianceUtility.GetReviewCenterUrl(web);

	internal SPWeb ReviewCenterWeb
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected O, but got Unknown
			if (reviewCenterWeb == null)
			{
				string reviewCenterUrl = SPComplianceUtility.GetReviewCenterUrl(web);
				if (reviewCenterSite == null)
				{
					reviewCenterSite = new SPSite(reviewCenterUrl);
				}
				reviewCenterWeb = reviewCenterSite.OpenWeb(reviewCenterUrl, false);
			}
			return reviewCenterWeb;
		}
	}

	public SPPolicyStoreProxy(SPWeb web)
		: this(web, SPComplianceUtility.GetPolicyCenterUrl(web))
	{
	}

	internal SPPolicyStoreProxy(SPWeb web, string policyStoreUrl)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		this.web = web;
		this.policyStoreUrl = policyStoreUrl;
	}

	public PolicyDefinitionConfig GetPolicyDefinition(Guid policyDefinitionId, bool throwIfNull = true)
	{
		return ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetPolicyDefinition(policyDefinitionId, throwIfNull));
	}

	public SPPolicyRule GetPolicyRule(Guid policyRuleId, bool throwIfNull = true)
	{
		return ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetPolicyRule(policyRuleId, throwIfNull));
	}

	public List<SPPolicyRule> GetPolicyRules(Guid policyDefinitionId)
	{
		return ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetPolicyRules(policyDefinitionId));
	}

	public PolicyBindingConfig GetPolicyBinding(Guid policyBindingId, bool throwIfNull = true)
	{
		PolicyBindingConfig policyBindingConfig = ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetPolicyBinding(policyBindingId, throwIfNull));
		if (policyBindingConfig != null)
		{
			DoSecurityCheck(policyBindingConfig.Scope.ImmutableIdentity);
		}
		return policyBindingConfig;
	}

	public static SPPolicyBinding CreatePolicyBinding()
	{
		return new SPPolicyBinding();
	}

	public void UpdatePolicyBinding(SPPolicyBinding policyBinding)
	{
		if (policyBinding == null)
		{
			throw new ArgumentNullException("policyBinding");
		}
		DoSecurityCheck(policyBinding.Scope);
		ExecuteOnPolicyStore(readOnly: false, delegate(SPPolicyStore policyStore)
		{
			if (policyBinding.ObjectState != ChangeType.Add)
			{
				SPPolicyBinding sPPolicyBinding = policyStore.GetPolicyBinding(policyBinding.Identity) as SPPolicyBinding;
				DoSecurityCheck(sPPolicyBinding.Scope);
			}
			policyStore.UpdatePolicyBinding(policyBinding);
		});
	}

	public void DeletePolicyBinding(Guid policyBindingId)
	{
		ExecuteOnPolicyStore(readOnly: false, delegate(SPPolicyStore policyStore)
		{
			SPPolicyBinding sPPolicyBinding = policyStore.GetPolicyBinding(policyBindingId) as SPPolicyBinding;
			DoSecurityCheck(sPPolicyBinding.Scope);
			policyStore.DeletePolicyBinding(policyBindingId);
		});
	}

	public PolicyBindingConfig GetEffectiveRetentionBinding(ComplianceItemContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		return ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetEffectiveRetentionBinding(container));
	}

	public PolicyAssociationConfig GetPolicyAssociation(Guid policyAssociationId)
	{
		return ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetPolicyAssociation(policyAssociationId));
	}

	public PolicyAssociationConfig GetAssociationForContainerOrTemplate(ComplianceItemContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		return ExecuteOnPolicyStore(readOnly: true, (SPPolicyStore policyStore) => policyStore.GetAssociationForContainerOrTemplate(container));
	}

	public static SPPolicyTipOverrideResult OverridePolicyTip(string itemUrl, SPPolicyTipOverrideUserAction userAction, string justification, string[] rules, SPDlpClassificationResult[] classificationResults)
	{
		//IL_018e: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "OfficeClientOverridePolicyTip : userAction:{0}, itemUrl:{1}, clientApplication:{2}, clientVersion:{3}.", userAction.ToString(), itemUrl, SPComplianceUtility.GetOfficeClientApplication(), SPComplianceUtility.GetOfficeClientVersion()), TaggingUtilities.ReserveTag(8982860u), TaggingUtilities.ReserveTag(8982861u), TaggingUtilities.ReserveTag(8982862u), (SPLogType)0);
		ULS.SendTraceTag(7608409u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "OverridePolicyTip start. userAction: {0}", userAction);
		try
		{
			if (string.IsNullOrWhiteSpace(itemUrl))
			{
				throw new ArgumentNullException("itemUrl");
			}
			if (rules == null || !rules.Any())
			{
				throw new ArgumentException("rules is null or empty");
			}
			IEnumerable<Guid> ruleIds = rules.Select((string p) => Guid.Parse(p));
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new NotSupportedException("Only web callers are supported!");
			}
			Guid? tenantId = SPComplianceUtility.GetTenantId(SPContext.Current.Site);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			SPWeb val = SPContext.Current.Web;
			SPListItem listItem = val.GetListItem(itemUrl);
			if (listItem == null)
			{
				throw new SPException("item not found under the context web!", -2130247151);
			}
			DlpOverrideHelper.DlpOverrideResult overrideResult = new SPPolicyStoreProxy(val).SetComplianceItemUserAction(listItem, userAction, justification, ruleIds, classificationResults);
			SPPolicyTipOverrideResult result = ConvertToSPOverrideResult(overrideResult);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (NotSupportedException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8982863u), ex);
			throw;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (SPComplianceUtility.IsFileNotFoundException((Exception)(object)ex3))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9221001u), (Exception)(object)ex3);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982864u), (Exception)(object)ex3);
			}
			throw;
		}
		catch (Exception ex4)
		{
			if (SPComplianceUtility.IsFileNotFoundException(ex4))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9221002u), ex4);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982865u), ex4);
			}
			throw;
		}
	}

	public static SPPolicyEvaluationInfo GetPolicyEvaluationInfo(string itemUrl, SPPolicyScenario policyScenario, SPPolicyEvaluationInfoEnums infos)
	{
		//IL_0257: Expected O, but got Unknown
		//IL_026e: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "OfficeClientGetDlpPolicyEvaluationInfo : scenario:{0}, evalution:{1}, clientApplication:{2}, clientVersion:{3}", policyScenario.ToString(), infos, SPComplianceUtility.GetOfficeClientApplication(), SPComplianceUtility.GetOfficeClientVersion()), TaggingUtilities.ReserveTag(8982866u), TaggingUtilities.ReserveTag(8982867u), TaggingUtilities.ReserveTag(8982868u), (SPLogType)0);
		ULS.SendTraceTag(7406867u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetPolicyEvaluationInfo start. Requested info: {0}", infos);
		string policyCenterUrl = null;
		try
		{
			if (string.IsNullOrWhiteSpace(itemUrl))
			{
				throw new ArgumentNullException("itemUrl");
			}
			if (policyScenario != SPPolicyScenario.Dlp)
			{
				throw new NotSupportedException(string.Concat(policyScenario, " is not supported!"));
			}
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new NotSupportedException("Only web callers are supported!");
			}
			Guid? tenantId = SPComplianceUtility.GetTenantId(SPContext.Current.Site);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			SPPolicyEvaluationInfo result = new SPPolicyEvaluationInfo();
			SPListItem item = null;
			string tenantId2 = string.Empty;
			bool shouldCallSubstrate = true;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Expected O, but got Unknown
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Expected O, but got Unknown
				//IL_0097: Unknown result type (might be due to invalid IL or missing references)
				SPSite val = new SPSite(SPContext.Current.Site.Url);
				try
				{
					SPWeb val2 = val.OpenWeb(SPContext.Current.Web.Url);
					try
					{
						policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(val2);
						CheckPolicyStoreUrl(policyCenterUrl);
						SPSite val3 = new SPSite(policyCenterUrl, SPUserToken.SystemAccount);
						try
						{
							tenantId2 = GetMsoTenantId(val3);
							item = val2.GetListItem(itemUrl);
							if (item == null)
							{
								throw new SPException("item not found under the context web!", -2130247151);
							}
							if (!SPComplianceUtility.IsIPDlpOnSubstrateFlightEnabled(item.Web.Site) && !item.Url.Contains(policyTipOnSubstrateEaserEggId))
							{
								shouldCallSubstrate = false;
								if ((infos & SPPolicyEvaluationInfoEnums.DlpAccessScope) == SPPolicyEvaluationInfoEnums.DlpAccessScope)
								{
									result.DlpAccessScope = GetAccessScopeForItem((SPSecurableObject)(object)item, val2);
								}
								if ((infos & SPPolicyEvaluationInfoEnums.ApplicablePolicies) == SPPolicyEvaluationInfoEnums.ApplicablePolicies)
								{
									result.ApplicablePolicies = GetApplicablePolicyIdsForItem(item, val3, policyScenario);
								}
								if ((infos & SPPolicyEvaluationInfoEnums.MatchedRules) == SPPolicyEvaluationInfoEnums.MatchedRules)
								{
									result.MatchedRules = GetMatchedPolicyRules(item, val3, policyScenario, tenantId2);
								}
								if ((infos & SPPolicyEvaluationInfoEnums.OverriddenRules) == SPPolicyEvaluationInfoEnums.OverriddenRules)
								{
									result.OverriddenRules = GetOverriddenRulesForItem(item, policyCenterUrl);
								}
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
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
			});
			if (shouldCallSubstrate)
			{
				ULS.SendTraceTag(36541446u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetPolicyEvaluationInfo Substrate flight is on. Calling substrate...");
				result = SPGriffinUtilities.GetComplianceItemPolicyEvaluationInfo(item, infos, policyCenterUrl);
			}
			ULS.SendTraceTag(7406868u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetPolicyEvaluationInfo successful. Matched Rules:{0}", (result.MatchedRules == null) ? string.Empty : string.Join(",", result.MatchedRules));
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (System.ServiceProcess.TimeoutException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9221003u), ex);
			throw;
		}
		catch (SearchQueryException ex2)
		{
			SearchQueryException ex3 = ex2;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9221004u), (Exception)(object)ex3);
			throw;
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			if (string.IsNullOrWhiteSpace(policyCenterUrl))
			{
				if (SPComplianceUtility.IsOfficeClientWithKnownFix())
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18179012u), $"Unexpected policy store url null exception from office client with known fixes. OfficeHeaders:{SPComplianceUtility.GetOfficeClientInfo()}. Exception:{ex5}");
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18179013u), $"Policy store url null exception from office client without fixes. OfficeHeaders:{SPComplianceUtility.GetOfficeClientInfo()}. Exception:{ex5}");
				}
			}
			else if (SPComplianceUtility.IsFileNotFoundException((Exception)(object)ex5))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9221005u), (Exception)(object)ex5);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982869u), (Exception)(object)ex5);
			}
			throw;
		}
		catch (Exception ex6)
		{
			if (SPComplianceUtility.IsFileNotFoundException(ex6))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9221006u), ex6);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982870u), ex6);
			}
			throw;
		}
	}

	public static void ApplyDlpActions(string itemUrl, string actionsPayload)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SubstrateApplyDlpActions : TODO"), TaggingUtilities.ReserveTag(25744791u), TaggingUtilities.ReserveTag(25744792u), TaggingUtilities.ReserveTag(25744793u), (SPLogType)0);
		try
		{
			SPGriffinUtilities.ValidateSubstrateCallPreconditions(sPReliabilityMonitor, itemUrl, actionsPayload);
			Dictionary<PolicyApplicationMode, List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>> dictionary = SPGriffinUtilities.DeserializeActionData(actionsPayload);
			if (dictionary.Count == 0)
			{
				ULS.SendTraceTag(36459282u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "No actions to execute");
				return;
			}
			SPGriffinUtilities.ApplyDlpActionsImpl(itemUrl, dictionary, sPReliabilityMonitor);
			ULS.SendTraceTag(25744796u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ApplyDlpActions successful for:{0}", itemUrl);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			if (SPComplianceUtility.IsFileNotFoundException(ex))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25744797u), ex);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25744798u), ex);
			}
			throw;
		}
	}

	public static List<SPComplianceTag> GetAvailableTagsForSite(string siteUrl)
	{
		return SPComplianceUtility.GetAvailableSPComplianceTagsForSite(siteUrl);
	}

	public static List<SPComplianceTag> GetAvailableTagsForSiteLabel()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPSite val = new SPSite(SPContext.Current.Site.Url);
		try
		{
			SPWeb val2 = val.OpenWeb(SPContext.Current.Web.Url);
			try
			{
				string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(val2);
				using SPPolicyStore sPPolicyStore = new SPPolicyStore(policyCenterUrl);
				return sPPolicyStore.GetComplianceTagsForSiteLabel();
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

	public static SPComplianceTag GetListComplianceTag(string listUrl)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new NotSupportedException("Only web callers are supported!");
		}
		SPList list = SPContext.Current.Web.GetList(listUrl);
		return SPComplianceUtility.GetListComplianceTag(list);
	}

	public static void SetListComplianceTag(string listUrl, string complianceTagValue, bool blockDelete, bool blockEdit, bool syncToItems)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new NotSupportedException("Only web callers are supported!");
		}
		SPList list = SPContext.Current.Web.GetList(listUrl);
		Utility.SetListDefaultTagSetting(list, complianceTagValue, blockDelete, syncToItems, eventBased: false, blockEdit);
	}

	public static void SetListComplianceTagWithMetaInfo(string listUrl, string complianceTagValue, bool blockDelete, bool blockEdit, DateTime complianceTagWrittenTime, string userEmailAddress, bool syncToItems)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new NotSupportedException("Only web callers are supported!");
		}
		SPList list = SPContext.Current.Web.GetList(listUrl);
		Utility.SetListDefaultTagSettingWithMetaInfo(SPContext.Current.Web, list, complianceTagValue, blockDelete, syncToItems, blockEdit, complianceTagWrittenTime, userEmailAddress);
	}

	internal SPDlpPolicyTip GetComplianceItemPolicyTip(SPListItem item, string languageCultureName)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CheckPolicyStoreUrl();
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)1))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_InsufficientUserPermissionsForItem));
		}
		if (SPComplianceUtility.IsIPDlpOnSubstrateFlightEnabled(item.Web.Site) || item.Url.Contains(policyTipOnSubstrateEaserEggId))
		{
			return SPGriffinUtilities.GetComplianceItemPolicyTipFromSubstrate(item, languageCultureName, PolicyStoreUrl);
		}
		SPDlpPolicyTip policyTipInfo = null;
		ComplianceItem complianceItem = null;
		IList<PolicyRule> matchedRules = null;
		ExecutionLog logger = new SPExecutionLog();
		string tenantId = string.Empty;
		CultureInfo policyTipCulture = CultureInfo.CurrentCulture;
		if (!string.IsNullOrWhiteSpace(languageCultureName))
		{
			try
			{
				policyTipCulture = CultureInfo.CreateSpecificCulture(languageCultureName);
			}
			catch
			{
				logger.LogOneEntry(TaggingUtilities.ReserveTag(19177473u), "GetComplianceItemPolicyTip", string.Empty, string.Empty, ExecutionLog.EventType.Information, "Invalid CultureInfo Name", string.Format(CultureInfo.InvariantCulture, "CultureInfo name {0} is not valid when processing item {1} in web {2} and site {3}", languageCultureName, item.UniqueId, item.Web.ID, item.Web.Site.ID), null);
			}
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(policyStoreUrl, SPUserToken.SystemAccount);
					try
					{
						Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(val2);
						if (msoTenantId.HasValue)
						{
							tenantId = msoTenantId.Value.ToString();
						}
						else
						{
							logger.LogOneEntry(TaggingUtilities.ReserveTag(9185420u), "GetComplianceItemPolicyTip", string.Empty, string.Empty, ExecutionLog.EventType.Information, "no tenant id", string.Format(CultureInfo.InvariantCulture, "No tenant id available when processing item {0} in web {1} and site {2}", new object[3]
							{
								item.UniqueId,
								item.Web.ID,
								item.Web.Site.ID
							}), null);
						}
						if (LoadItemAndMatchedRules(item, val2, logger, tenantId, out complianceItem, out matchedRules))
						{
							Uri complianceUrl = null;
							using (SPPolicyStore sPPolicyStore = new SPPolicyStore(val2.RootWeb))
							{
								complianceUrl = sPPolicyStore.ComplianceUrl;
							}
							policyTipInfo = ConstructPolicyTipInfo(complianceItem, matchedRules.First(), logger, tenantId, complianceUrl, policyTipCulture, val2);
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			return policyTipInfo;
		}
		catch (SyncAgentExceptionBase syncAgentExceptionBase)
		{
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185421u), "GetComplianceItemPolicyTip", tenantId, string.Empty, ExecutionLog.EventType.Information, "policy loading fails", $"GetComplianceItemPolicyTip for item {item.UniqueId} fails because the policy loading fails", syncAgentExceptionBase);
			throw new SPException(syncAgentExceptionBase.Message, (Exception)syncAgentExceptionBase);
		}
		catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
		{
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185422u), "GetComplianceItemPolicyTip", tenantId, string.Empty, ExecutionLog.EventType.Information, "policy evaluation fails", $"GetComplianceItemPolicyTip for item {item.UniqueId} fails because the policy evaluation fails", policyEvaluationExceptionBase);
			throw new SPException(policyEvaluationExceptionBase.Message, (Exception)policyEvaluationExceptionBase);
		}
		catch (SPException ex)
		{
			SPException exception = ex;
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185423u), "GetComplianceItemPolicyTip", tenantId, string.Empty, ExecutionLog.EventType.Information, "GetComplianceItemPolicyTip fails", $"GetComplianceItemPolicyTip for item {item.UniqueId} fails", (Exception)(object)exception);
			throw;
		}
	}

	internal DlpOverrideHelper.DlpOverrideResult SetComplianceItemUserAction(SPListItem item, SPPolicyTipOverrideUserAction userAction, string justification, IEnumerable<Guid> ruleIds = null, IEnumerable<SPDlpClassificationResult> classificationResults = null)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CheckPolicyStoreUrl();
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)4))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_InsufficientUserPermissionsForItem));
		}
		if (SPComplianceUtility.IsIPDlpOnSubstrateFlightEnabled(item.Web.Site) || item.Url.Contains(policyTipOnSubstrateEaserEggId))
		{
			return SPGriffinUtilities.SetComplianceItemUserAction(item, userAction, justification, ruleIds, PolicyStoreUrl);
		}
		ExecutionLog logger = new SPExecutionLog();
		string tenantId = string.Empty;
		ComplianceItem complianceItem = null;
		IList<PolicyRule> matchedRules = null;
		DlpOverrideHelper.DlpOverrideResult result = DlpOverrideHelper.DlpOverrideResult.None;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(policyStoreUrl, SPUserToken.SystemAccount);
					try
					{
						Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(val2);
						if (msoTenantId.HasValue)
						{
							tenantId = msoTenantId.Value.ToString();
						}
						else
						{
							logger.LogOneEntry(TaggingUtilities.ReserveTag(9185424u), "SetComplianceItemUserAction", string.Empty, string.Empty, ExecutionLog.EventType.Information, "no tenant id", string.Format(CultureInfo.InvariantCulture, "No tenant id available when processing item {0} in web {1} and site {2}", new object[3]
							{
								item.UniqueId,
								item.Web.ID,
								item.Web.Site.ID
							}), null);
						}
						if (LoadItemAndMatchedRules(item, val2, logger, tenantId, out complianceItem, out matchedRules, ruleIds, classificationResults))
						{
							ComplianceItemUserAction userAction2 = ConvertToUpeUserAction(userAction);
							result = DlpOverrideHelper.ReportFalsePositiveAndOverride(matchedRules, complianceItem, userAction2, justification, tenantId, logger, new SPPolicyParserFactory(), new SPPolicyEvaluationReporter(), ruleIds != null, new SPClassificationRuleStoreFactory(logger));
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			return result;
		}
		catch (SyncAgentExceptionBase syncAgentExceptionBase)
		{
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185425u), "SetComplianceItemUserAction", tenantId, string.Empty, ExecutionLog.EventType.Information, "policy loading fails", $"override for item {item.UniqueId} fails because the policy loading fails", syncAgentExceptionBase);
			throw new SPException(syncAgentExceptionBase.Message, (Exception)syncAgentExceptionBase);
		}
		catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
		{
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185426u), "SetComplianceItemUserAction", tenantId, string.Empty, ExecutionLog.EventType.Information, "policy evaluation fails", $"override for item {item.UniqueId} fails because the policy evaluation fails", policyEvaluationExceptionBase);
			throw new SPException(policyEvaluationExceptionBase.Message, (Exception)policyEvaluationExceptionBase);
		}
		catch (SPException ex)
		{
			SPException exception = ex;
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185427u), "SetComplianceItemUserAction", tenantId, string.Empty, ExecutionLog.EventType.Information, "override fails", $"override for item {item.UniqueId} fails", (Exception)(object)exception);
			throw;
		}
	}

	internal static SPDlpAccessScope GetAccessScopeForItem(SPSecurableObject securableObject, SPWeb web)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = false;
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)134217728);
		try
		{
			AccessInformation val2 = AccessInformation.ParseFromSecurableObject(securableObject, web, (AccessInformationOptions)0);
			flag = val2.IsSharedWithGuest;
			if (!flag)
			{
				foreach (SPObjectSharingInformationUser user in val2.Users)
				{
					if (user.User.IsShareByEmailGuestUser)
					{
						flag2 = true;
						break;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!flag && !flag2 && !HasAnonymousPerms(securableObject))
		{
			return SPDlpAccessScope.InternalUsersOnly;
		}
		return SPDlpAccessScope.IncludeExternalUsers;
	}

	internal static bool HasAnonymousPerms(SPSecurableObject securableObject)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I8
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions val = (SPBasePermissions)0;
		SPSecurableObject firstUniqueAncestorSecurableObject = securableObject.FirstUniqueAncestorSecurableObject;
		SPWeb val2 = (SPWeb)(object)((firstUniqueAncestorSecurableObject is SPWeb) ? firstUniqueAncestorSecurableObject : null);
		if (val2 != null)
		{
			val = val2.AnonymousPermMask64;
		}
		else
		{
			SPList val3 = (SPList)(object)((firstUniqueAncestorSecurableObject is SPList) ? firstUniqueAncestorSecurableObject : null);
			if (val3 != null)
			{
				val = val3.AnonymousPermMask64;
			}
		}
		return (long)(val & 1) == 1;
	}

	public int[] MarkReviewItemsForDeletion(int[] itemIds)
	{
		return SPComplianceUtility.MarkReviewItemsForDeletion(ReviewCenterWeb, itemIds);
	}

	public int[] RetagReviewItems(int[] itemIds, string newTag, bool newTagIsRecord, bool newTagBlockDelete, bool newTagIsEventBased)
	{
		return SPComplianceUtility.RetagReviewItems(ReviewCenterWeb, itemIds, newTag, newTagIsRecord, newTagBlockDelete, newTagIsEventBased);
	}

	public int[] RetagReviewItems(int[] itemIds, string newTagName, string[] newTagMetas)
	{
		return SPComplianceUtility.RetagReviewItems(ReviewCenterWeb, itemIds, newTagName, newTagMetas);
	}

	public int[] ExtendReviewItemsRetention(int[] itemIds, DateTime extensionDate)
	{
		return SPComplianceUtility.ExtendReviewItemsRetention(ReviewCenterWeb, itemIds, extensionDate);
	}

	public Stream OpenBinaryStreamForOriginalItem(int itemId)
	{
		return SPComplianceUtility.OpenBinaryStreamForOriginalItem(ReviewCenterWeb, itemId);
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		if (reviewCenterWeb != null)
		{
			reviewCenterWeb.Dispose();
		}
		if (reviewCenterSite != null)
		{
			reviewCenterSite.Dispose();
		}
	}

	internal static string[] GetOverriddenRulesForItem(SPListItem spListItem, string policyCenterUr)
	{
		ComplianceItem item = new SPListItemComplianceItem(spListItem);
		IEnumerable<Guid> overriddenRules = DlpOverrideHelper.GetOverriddenRules(item);
		return overriddenRules.Select((Guid p) => p.ToString()).ToArray();
	}

	internal static string[] GetMatchedPolicyRules(SPListItem item, SPSite elevatedPolicyCenterSite, SPPolicyScenario policyScenario, string tenantId)
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		ComplianceItem complianceItem = null;
		IList<PolicyRule> list = null;
		ExecutionLog logger = new SPExecutionLog();
		IList<PolicyConfigurationEntry> list2 = null;
		IEnumerable<Guid> ruleIds = null;
		string[] result = null;
		try
		{
			ComplianceItemProperties complianceItemProperties = GetComplianceItemProperties(item);
			SPPolicyStore sPPolicyStore = new SPPolicyStore(elevatedPolicyCenterSite.RootWeb);
			sPPolicyStore.UseCache = true;
			list2 = DlpOverrideHelper.LoadPolicyConfigurationsForOverrideWorkflow(sPPolicyStore, SPPolicyHelper.GetRuleParser(), SPPolicyHelper.GetRuleCreator(), complianceItemProperties, logger, item.UniqueId.ToString(), tenantId, ruleIds);
			if (list2.Any())
			{
				complianceItem = GetComplianceItemBySearch(item, from rw in list2.SelectMany((PolicyConfigurationEntry p) => p.PolicyRules)
					select rw.ActiveRule, elevatedPolicyCenterSite, logger, tenantId);
				PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(complianceItem);
				policyEvaluationContext.ApplicationMode = PolicyApplicationMode.ExecuteAction;
				policyEvaluationContext.ClassificationStore = new SPClassificationRuleStoreFactory(logger).GetClassificationRuleStore(new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "PolicyCenterSiteUrl", elevatedPolicyCenterSite.Url } });
				list = DlpOverrideHelper.GetMatchedRules(policyEvaluationContext, list2);
				if (list != null && list.Any())
				{
					result = list.Select((PolicyRule x) => x.ImmutableId.ToString()).ToArray();
				}
			}
			else
			{
				ULS.SendTraceTag(18450655u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetMatchedPolicyRules is skipped because there is no qualified rule. Item {0} in web {1} and site {2} of tenant {3}", item.UniqueId, item.Web.ID, item.Web.Site.ID, tenantId);
			}
			return result;
		}
		catch (SyncAgentExceptionBase syncAgentExceptionBase)
		{
			ULS.SendTraceTag(18450656u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetMatchedPolicyRules policy loading fails. Exception:{0}", syncAgentExceptionBase);
			throw new SPException(syncAgentExceptionBase.Message, (Exception)syncAgentExceptionBase);
		}
		catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
		{
			ULS.SendTraceTag(18450657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetMatchedPolicyRules policy evaluation fails. Exception:{0}", policyEvaluationExceptionBase);
			throw new SPException(policyEvaluationExceptionBase.Message, (Exception)policyEvaluationExceptionBase);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(18450658u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetMatchedPolicyRules failed with generic SPException. Exception:{0}", ex2);
			throw;
		}
	}

	internal static ComplianceItemProperties GetComplianceItemProperties(SPListItem item)
	{
		ComplianceItemProperties result = null;
		if (item != null && item.ParentList.Fields.Contains(IPFieldIds.UnifiedCompliancePolicyProperties))
		{
			string text = item[IPFieldIds.UnifiedCompliancePolicyProperties] as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					result = ComplianceItemProperties.Deserialize(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18450659u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetComplianceItemProperties failed because UnifiedCompliancePolicyProperties is corrupt. Exception detail:{0}", ex);
					throw;
				}
			}
		}
		return result;
	}

	internal static string GetMsoTenantId(SPSite elevatedPolicyCenterSite)
	{
		string result = string.Empty;
		Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(elevatedPolicyCenterSite);
		if (msoTenantId.HasValue)
		{
			result = msoTenantId.Value.ToString();
		}
		else
		{
			ULS.SendTraceTag(18452480u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "GetMsoTenantId failed because no tenant id when processing site: {0}. Reset as string.Empty.", elevatedPolicyCenterSite.ID);
		}
		return result;
	}

	internal static string[] GetApplicablePolicyIdsForItem(SPListItem item, SPSite elevatedSite, SPPolicyScenario policyScenario)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Guid> source = new List<Guid>();
		SPExecutionLog sPExecutionLog = new SPExecutionLog();
		Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(elevatedSite);
		string text = (msoTenantId.HasValue ? msoTenantId.ToString() : null);
		using (PolicyConfigProvider policyConfigProvider = new SPPolicyStore(elevatedSite.RootWeb))
		{
			((SPPolicyStore)policyConfigProvider).UseCache = true;
			string siteGroup = SPComplianceUtility.GetSiteGroup(item.Web.WebTemplateId);
			if (siteGroup == null)
			{
				sPExecutionLog.LogOneEntry(TaggingUtilities.ReserveTag(9185428u), "GetApplicablePolicyIdsForItem", text, string.Empty, ExecutionLog.EventType.Information, "web template of this item is not supported by DLP", $"GetApplicablePolicyIdsForItem: web template {item.Web.WebTemplateId} of item {item.UniqueId} of tenant {text} is not supported by DLP", null);
				throw new SPException("Web template of this item is not supported by DLP");
			}
			SPListItemComplianceItem sourceItem = new SPListItemComplianceItem(item, siteGroup);
			SPBindingEvaluator sPBindingEvaluator = new SPBindingEvaluator(policyConfigProvider, policyScenario.ToUpeScenario());
			BindingEvaluationContext context = new BindingEvaluationContext(sourceItem, text, sPExecutionLog);
			source = sPBindingEvaluator.GetApplicablePolicies(context);
		}
		return source.Select((Guid p) => p.ToString()).ToArray();
	}

	internal bool LoadItemAndMatchedRules(SPListItem spListItem, SPSite policyCenterSite, ExecutionLog logger, string tenantId, out ComplianceItem complianceItem, out IList<PolicyRule> matchedRules, IEnumerable<Guid> ruleIds = null, IEnumerable<SPDlpClassificationResult> spClassificationResults = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		complianceItem = null;
		matchedRules = new List<PolicyRule>();
		IList<PolicyConfigurationEntry> list = null;
		SPMonitoredScope val = new SPMonitoredScope("SPPolicyStoreProxy:LoadItemAndMatchedRules");
		try
		{
			ComplianceItemProperties policyTag = null;
			if (spListItem.ParentList.Fields.Contains(IPFieldIds.UnifiedCompliancePolicyProperties))
			{
				string text = spListItem[IPFieldIds.UnifiedCompliancePolicyProperties] as string;
				if (!string.IsNullOrWhiteSpace(text))
				{
					try
					{
						policyTag = ComplianceItemProperties.Deserialize(text);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8257670u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedCompliancePolicyProperties is corrupt. Reset as null.", ex);
					}
				}
			}
			list = DlpOverrideHelper.LoadPolicyConfigurationsForOverrideWorkflow(new SPPolicyStore(policyCenterSite.RootWeb), SPPolicyHelper.GetRuleParser(), SPPolicyHelper.GetRuleCreator(), policyTag, logger, spListItem.UniqueId.ToString(), tenantId, ruleIds);
			if (!list.Any())
			{
				logger.LogOneEntry(TaggingUtilities.ReserveTag(9185429u), "LoadItemAndMatchedRules", tenantId, string.Empty, ExecutionLog.EventType.Information, "no qualified rule", $"Override/ ShowPolicyTip for Item {spListItem.UniqueId} of tenant {tenantId} is skipped because there's no qualified rule", null);
				return false;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (ruleIds == null)
		{
			complianceItem = GetComplianceItemBySearch(spListItem, from rw in list.SelectMany((PolicyConfigurationEntry p) => p.PolicyRules)
				select rw.ActiveRule, policyCenterSite, logger, tenantId);
			PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(complianceItem);
			policyEvaluationContext.ApplicationMode = PolicyApplicationMode.ExecuteAction;
			policyEvaluationContext.ClassificationStore = new SPClassificationRuleStoreFactory(logger).GetClassificationRuleStore(new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "PolicyCenterSiteUrl", policyCenterSite.Url } });
			matchedRules = DlpOverrideHelper.GetMatchedRules(policyEvaluationContext, list);
		}
		else
		{
			complianceItem = new SPListItemComplianceItem(spListItem);
			complianceItem.ClassificationDiscovered = SPComplianceUtility.CollectClassificationResults(spClassificationResults);
			matchedRules = (from rw in list.SelectMany((PolicyConfigurationEntry p) => p.PolicyRules)
				select rw.ActiveRule).ToList();
		}
		if (!matchedRules.Any())
		{
			logger.LogOneEntry(TaggingUtilities.ReserveTag(9185430u), "LoadItemAndMatchedRules", tenantId, string.Empty, ExecutionLog.EventType.Information, "item does not hit any rule", $"Override/ ShowPolicyTip for item {spListItem.UniqueId} of tenant {tenantId} is skipped because it no longer hits any rule", null);
			return false;
		}
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser != null)
		{
			complianceItem.RuleOverrideActionUser = currentUser.Email;
		}
		return true;
	}

	internal static ComplianceItem GetComplianceItemBySearch(SPListItem spListItem, IEnumerable<PolicyRule> rules, SPSite policyCenterSite, ExecutionLog logger, string tenantId, bool throwIfNotFound = true)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		HashSet<string> hashSet = new HashSet<string>(SearchPropertyNames.DefaultProperties);
		ISet<string> metadataNames = new HashSet<string>();
		if (rules.Any())
		{
			foreach (PolicyRule rule in rules)
			{
				hashSet.UnionWith(SPComplianceUtility.ExtractSearchPropertiesFromCondition(rule.Condition, metadataNames));
			}
		}
		ISearchProvider searchEngine = SearchAndProcessUtilities.GetSearchEngine(policyCenterSite);
		SearchParameters searchParameters = new SearchParameters();
		searchParameters.KeywordQuery = string.Concat("UniqueID=\"{", spListItem.UniqueId, "}\"");
		searchParameters.EnableQueryRules = false;
		searchParameters.EnableStemming = false;
		searchParameters.SearchProperties = hashSet;
		searchParameters.PageSize = 1;
		searchParameters.ClientType = "DLPSearch";
		searchParameters.Credentials = SPComplianceUtility.GetAppAuthCredentials(policyCenterSite);
		SPMonitoredScope val = new SPMonitoredScope("SPPolicyStoreProxy:GetComplianceItemBySearch");
		try
		{
			string text = $"Performing search on provider {searchEngine.GetType()} with params: {searchParameters.ToString()}";
			logger.LogOneEntry("GetComplianceItemBySearch", tenantId, string.Empty, ExecutionLog.EventType.Information, text, text, null);
			ISearchEnumerator searchEnumerator = searchEngine.PerformSearch(searchParameters, policyCenterSite.RootWeb);
			if (!searchEnumerator.MoveNext())
			{
				if (throwIfNotFound)
				{
					SPException ex = new SPException("Override/ ShowPolicyTip error: item not found");
					logger.LogOneEntry(TaggingUtilities.ReserveTag(9185431u), "GetComplianceItemBySearch", tenantId, string.Empty, ExecutionLog.EventType.Error, "item is not found unexpectedly", $"Override/ ShowPolicyTip error: item {spListItem.UniqueId} of tenant {tenantId} is not found", (Exception)(object)ex);
					throw ex;
				}
				return null;
			}
			IDictionary<string, object> searchResult = searchEnumerator.Current as IDictionary<string, object>;
			return new SPListItemComplianceItem(spListItem, searchResult, metadataNames);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static SPDlpPolicyTip ConstructPolicyTipInfo(ComplianceItem complianceItem, PolicyRule rule, ExecutionLog logger, string tenantId, Uri complianceUrl, CultureInfo policyTipLanguageCulture, SPSite cpcSite)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> effectiveActions = PolicyUtils.GetEffectiveActions(rule);
		NotifyUserAction notifyUserAction = effectiveActions.First((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action) => action is NotifyUserAction) as NotifyUserAction;
		string text = null;
		if (effectiveActions.Any((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action p) => PolicyUtils.IsRestrictiveAction(p) && complianceItem.ComplianceItemProperties.Rules[rule.ImmutableId].Actions.ContainsKey(p.Name)))
		{
			text = Utility.GetResxResourceString(SPGenerateIncidentReportAction.ActionDescriptionResources[typeof(SPBlockAccessAction)], policyTipLanguageCulture);
		}
		else if (effectiveActions.Any((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action p) => IsRestrictiveRuntimeAction(p) && complianceItem.ComplianceItemProperties.Rules[rule.ImmutableId].Actions.ContainsKey(p.Name)))
		{
			text = Utility.GetResxResourceString(SPGenerateIncidentReportAction.ActionDescriptionResources[typeof(SPRuntimeAccessControlAction)], policyTipLanguageCulture);
		}
		PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(complianceItem);
		policyEvaluationContext.ClassificationStore = new SPClassificationRuleStoreFactory(logger).GetClassificationRuleStore(new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "PolicyCenterSiteUrl", cpcSite.Url } });
		policyEvaluationContext.CurrentRule = rule;
		string[] array = SPGenerateIncidentReportAction.GetMatchedConditionsDescriptions(policyEvaluationContext, policyTipLanguageCulture).ToArray();
		SPRuleOverrideOptions overrideOptions = SPComplianceUtility.ConvertToSpOverrideOptions(notifyUserAction.OverrideOption);
		SPNotifyUserAction sPNotifyUserAction = (SPNotifyUserAction)notifyUserAction;
		string policyTipContent = sPNotifyUserAction.GetPolicyTipContent(policyTipLanguageCulture);
		logger.LogOneEntry(TaggingUtilities.ReserveTag(19177474u), "ConstructPolicyTipInfo", tenantId, string.Empty, ExecutionLog.EventType.Information, "Localized policy tip", string.Format(policyTipLanguageCulture, "InputLocale:{0}, LCID:{1}, appliedActionText:{2}, matchedDescription:{3}, generalText:{4}", policyTipLanguageCulture.Name, policyTipLanguageCulture.LCID, text, string.Join(",", array), policyTipContent), null);
		SPDlpPolicyTip val = new SPDlpPolicyTip();
		val.GeneralText = policyTipContent;
		val.OverrideOptions = overrideOptions;
		val.AppliedActionsText = text;
		val.ComplianceUrl = complianceUrl;
		val.LastProcessedTime = complianceItem.ComplianceItemProperties.LastPolicyEvaluatedTimeUtc;
		val.MatchedConditionDescriptions = array;
		val.TwoLetterISOLanguageName = policyTipLanguageCulture.TwoLetterISOLanguageName;
		return val;
	}

	internal bool DoSecurityCheck(string containerId, bool throwIfFails = true)
	{
		SPContainerId containerId2 = SPComplianceUtility.DeSerializeSPContainerId(containerId);
		return DoSecurityCheck(containerId2, throwIfFails);
	}

	internal bool DoSecurityCheck(SPContainerId containerId, bool throwIfFails = true)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1073741824))
		{
			if (throwIfFails)
			{
				throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_InsufficientUserPermissions));
			}
			return false;
		}
		if ((containerId.SiteId == Guid.Empty || web.Site.ID == containerId.SiteId || web.Site.Url == containerId.SiteUrl.ToString()) && (containerId.WebId == Guid.Empty || web.ID == containerId.WebId))
		{
			return true;
		}
		if (throwIfFails)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ScopeNotPermitted));
		}
		return false;
	}

	internal void CheckPolicyStoreUrl()
	{
		CheckPolicyStoreUrl(policyStoreUrl);
	}

	internal static void CheckPolicyStoreUrl(string policyCenterUrl)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyStoreUrlNull));
		}
	}

	internal static ComplianceItemUserAction ConvertToUpeUserAction(SPPolicyTipOverrideUserAction spUserAction)
	{
		return spUserAction switch
		{
			SPPolicyTipOverrideUserAction.Override => ComplianceItemUserAction.Override, 
			SPPolicyTipOverrideUserAction.ReportFalsePositive => ComplianceItemUserAction.ReportFalsePositive, 
			SPPolicyTipOverrideUserAction.ReportFalsePositiveAndOverride => ComplianceItemUserAction.ReportFalsePositiveAndOverride, 
			_ => throw new NotSupportedException(string.Concat(spUserAction, " is not supported for user action!")), 
		};
	}

	internal static SPPolicyTipOverrideResult ConvertToSPOverrideResult(DlpOverrideHelper.DlpOverrideResult overrideResult)
	{
		return overrideResult switch
		{
			DlpOverrideHelper.DlpOverrideResult.None => SPPolicyTipOverrideResult.None, 
			DlpOverrideHelper.DlpOverrideResult.FalsePositiveReported => SPPolicyTipOverrideResult.FalsePositiveReported, 
			DlpOverrideHelper.DlpOverrideResult.Overridden => SPPolicyTipOverrideResult.Overridden, 
			DlpOverrideHelper.DlpOverrideResult.FalsePositiveReportedAndOverridden => SPPolicyTipOverrideResult.FalsePositiveReportedAndOverridden, 
			_ => throw new NotSupportedException(string.Concat(overrideResult, " is not supported for override result!")), 
		};
	}

	public static bool IsRestrictiveRuntimeAction(Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action)
	{
		return restrictiveRuntimeActions.Any((Type p) => p.IsAssignableFrom(action.GetType()));
	}

	private T ExecuteOnPolicyStore<T>(bool readOnly, Func<SPPolicyStore, T> action) where T : class
	{
		T result = null;
		ExecuteOnPolicyStore(readOnly, delegate(SPPolicyStore policyStore)
		{
			result = action(policyStore);
		});
		return result;
	}

	private void ExecuteOnPolicyStore(bool readOnly, Action<SPPolicyStore> action)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		CheckPolicyStoreUrl();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(policyStoreUrl, SPUserToken.SystemAccount);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					if (val2 == null)
					{
						ULS.SendTraceTag(9049750u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "ExecuteOnPolicyStore: Policy center root web not available.");
						throw new InvalidOperationException("Policy center root web not available.");
					}
					using SPPolicyStore obj = new SPPolicyStore(val2);
					if (!readOnly)
					{
						val.AllowUnsafeUpdates = true;
						val2.AllowUnsafeUpdates = true;
					}
					action(obj);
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
		});
	}
}
