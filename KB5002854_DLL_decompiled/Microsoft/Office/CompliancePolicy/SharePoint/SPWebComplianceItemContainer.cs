using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPWebComplianceItemContainer : SPComplianceItemContainer
{
	private SPSiteComplianceItemContainer parentSite;

	private SPWeb spWeb;

	private bool disposed;

	private SPContainerId containerId;

	private bool isOnHold;

	private List<ComplianceItemContainer> parents;

	private SPSite policyStoreSite;

	private static Guid RemoveDuplicateHoldKillSwitch = new Guid("9A16C9AE-59F8-4193-81BC-0406A8A2A578");

	internal bool IsOnHold => isOnHold;

	internal SPWeb Web => spWeb;

	public override bool HasItems => false;

	public override SPWeb SearchContextWeb
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			if (policyStoreSite == null)
			{
				policyStoreSite = new SPSite(SPComplianceUtility.GetPolicyCenterUrl(spWeb.Site.RootWeb), SPUserToken.SystemAccount);
			}
			return policyStoreSite.RootWeb;
		}
	}

	public override string SearchScopePath => spWeb.Path.DecodedUrl;

	public override bool SupportsTemplateBinding => false;

	public override string Id => containerId.ToString();

	public override List<ComplianceItemContainer> Ancestors
	{
		get
		{
			if (parents == null)
			{
				parents = new List<ComplianceItemContainer>();
				if (spWeb.ParentWeb != null)
				{
					SPWebComplianceItemContainer sPWebComplianceItemContainer = new SPWebComplianceItemContainer(parentSite, spWeb.ParentWeb);
					parents.Add(sPWebComplianceItemContainer);
					parents.AddRange(sPWebComplianceItemContainer.Ancestors);
				}
				else
				{
					parents.Add(parentSite);
				}
			}
			return parents;
		}
	}

	public override string Template => null;

	public override bool SupportsAssociation => false;

	public override int Level => 0;

	public override Guid WebApplicationId => ((SPPersistedObject)spWeb.Site.WebApplication).Id;

	public SPWebComplianceItemContainer(SPSiteComplianceItemContainer parentSite, SPWeb spWeb)
	{
		if (parentSite == null)
		{
			throw new ArgumentNullException("parentSite");
		}
		if (spWeb == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		Initialize(parentSite, spWeb, null);
	}

	public SPWebComplianceItemContainer(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Initialize(new SPSiteComplianceItemContainer(web.Site), web, null);
	}

	public SPWebComplianceItemContainer(SPSiteComplianceItemContainer parentSite, SPWeb spWeb, ContentIterator contentIterator)
	{
		if (parentSite == null)
		{
			throw new ArgumentNullException("parentSite");
		}
		if (spWeb == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		Initialize(parentSite, spWeb, contentIterator);
	}

	private static bool ShouldRemoveDuplicateHold()
	{
		return !SPKillSwitch.IsActivated(RemoveDuplicateHoldKillSwitch, "04/02/2018", "RemoveDuplicateHold");
	}

	protected override void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			if (spWeb != null)
			{
				spWeb.Close();
			}
			if (policyStoreSite != null)
			{
				policyStoreSite.Close();
			}
		}
		spWeb = null;
		policyStoreSite = null;
		disposed = true;
	}

	public override bool SupportsPolicy(PolicyScenario scenario)
	{
		if (Web.IsAppWeb)
		{
			return false;
		}
		return true;
	}

	public override bool ForEachChildContainer(Func<ComplianceItemContainer, bool> containerHandler, Func<ComplianceItemContainer, Exception, bool> exHandler)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		bool yielded = false;
		SPMonitoredScope val = new SPMonitoredScope("SPWebComplianceItemContainer:ForEachChildContainer");
		try
		{
			base.ContentIterator.ProcessLists(spWeb.Lists, delegate(SPList list)
			{
				SPListComplianceItemContainer sPListComplianceItemContainer = null;
				try
				{
					sPListComplianceItemContainer = new SPListComplianceItemContainer(this, list, base.ContentIterator);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7153236u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to open container for web {0}. Exception : {1} ", Id, ex);
					return;
				}
				try
				{
					if (containerHandler(sPListComplianceItemContainer))
					{
						yielded = true;
						ULS.SendTraceTag(7926864u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Yield to process container {0} for tenant {1}.", (sPListComplianceItemContainer == null) ? string.Empty : sPListComplianceItemContainer.Id, Id);
						base.ContentIterator.Cancel = true;
						throw new ComplianceTaskTransientException("The task yielded");
					}
				}
				finally
				{
					sPListComplianceItemContainer?.Dispose();
				}
			}, (SPList list1, Exception e) => exHandler(null, e));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return yielded;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SPWeb: {0}", new object[1] { spWeb.Url });
	}

	public override bool ShouldProcessPeriodicPolicies(int periodicProcessingDays)
	{
		if (periodicProcessingDays <= 0)
		{
			return true;
		}
		DateTime result = DateTime.MinValue;
		if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.LastPolicyProcessTimeTag) && !DateTime.TryParse(((StringDictionary)(object)spWeb.Properties)[SPComplianceConstants.LastPolicyProcessTimeTag], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out result))
		{
			result = DateTime.MinValue;
		}
		return DateTime.UtcNow.Subtract(result).TotalDays >= (double)periodicProcessingDays;
	}

	public override void UpdatePolicy(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rules)
	{
		List<PolicyScenario> list = new List<PolicyScenario>();
		list.Add(PolicyScenario.Hold);
		list.Add(PolicyScenario.CaseHold);
		List<PolicyScenario> list2 = list;
		foreach (PolicyScenario item in list2)
		{
			rules.TryGetValue(item, out var value);
			UpdatePolicy(value);
		}
	}

	private void UpdatePolicy(List<PolicyRuleConfig> holdRules)
	{
		if (holdRules == null)
		{
			return;
		}
		holdRules = (from rule in holdRules
			group rule by new { rule.Identity, rule.PolicyDefinitionConfigId } into rules1
			select rules1.First()).ToList();
		Dictionary<Guid, HoldInfo> allPolicyHolds = GetAllPolicyHolds(parentSite.holdSettings);
		foreach (PolicyRuleConfig holdRule in holdRules)
		{
			PolicyRule policyRule = SPComplianceUtility.DeSerializePolicyRule(holdRule.RuleBlob);
			if (policyRule != null)
			{
				IEnumerable<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> source = policyRule.Actions.Where((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action a) => a is HoldAction);
				if (source.Count() > 1)
				{
					throw new ComplianceTaskPermanentException(string.Format(CultureInfo.InvariantCulture, "Rule {0} has too many actions for a binding whose Scenario is Hold.  Number of actions: {1}", new object[2]
					{
						policyRule.Name,
						source.Count()
					}), UnifiedPolicyErrorCode.InternalError);
				}
				HoldAction holdAction = (HoldAction)source.FirstOrDefault();
				int num = 0;
				if (holdAction != null)
				{
					num = holdAction.HoldDurationDays;
				}
				if (!(policyRule.Condition is QueryPredicate queryPredicate))
				{
					throw new ComplianceTaskPermanentException(string.Format(CultureInfo.InvariantCulture, "Rule {0} has Hold action but contains no Query Predicate. ", new object[1] { policyRule.Name }), UnifiedPolicyErrorCode.InternalError);
				}
				string text = KqlHelpers.GenerateKqlQuery(queryPredicate, SPComplianceUtility.CommonQueryParameterToSharePointQueryParameterMapping);
				HoldInfo holdInfo = (allPolicyHolds.ContainsKey(holdRule.PolicyDefinitionConfigId) ? allPolicyHolds[holdRule.PolicyDefinitionConfigId] : null);
				ULS.SendTraceTag(6652450u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Site={1};Web={2}. Adding hold: {2}, query: {3}, holdInDays: {4}.", containerId.TenantId, containerId.SiteId, containerId.WebId, holdRule.PolicyDefinitionConfigId, text, num);
				AuditOverwriteUserScope val = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyRule.Name, policyRule.ImmutableId.ToString(), (UserType)7, containerId.TenantId.ToString());
				try
				{
					PlaceOnHold(parentSite.holdSettings, holdInfo, holdRule.PolicyDefinitionConfigId, text, CommonUtilities.GetServerRelativeUrlFromFullUrl(Web.Url), num);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				if (holdInfo != null)
				{
					allPolicyHolds.Remove(holdInfo.HoldId);
				}
			}
		}
		foreach (Guid key in allPolicyHolds.Keys)
		{
			ULS.SendTraceTag(6652451u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Site ={1};Web={2}. Removing hold: {2}.", containerId.TenantId, containerId.SiteId, containerId.WebId, key);
			RemoveHold(parentSite.holdSettings, key);
		}
	}

	public override bool SupportsBinding(Workload workLoad, string scope)
	{
		if (scope == "All")
		{
			return false;
		}
		return true;
	}

	public override void SetLastProcessedTime(DateTime processTime)
	{
		if (spWeb.Properties != null)
		{
			if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.LastPolicyProcessTimeTag))
			{
				((StringDictionary)(object)spWeb.Properties)[SPComplianceConstants.LastPolicyProcessTimeTag] = processTime.ToString();
			}
			else
			{
				((StringDictionary)(object)spWeb.Properties).Add(SPComplianceConstants.LastPolicyProcessTimeTag, processTime.ToString());
			}
			spWeb.Properties.Update();
		}
	}

	public override bool AddPolicy(PolicyDefinitionConfig definition, PolicyRule rule)
	{
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected O, but got Unknown
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected O, but got Unknown
		if (definition == null)
		{
			throw new ComplianceTaskTransientException("Policy definition does not exist", UnifiedPolicyErrorCode.InternalError);
		}
		if (rule == null)
		{
			throw new ComplianceTaskTransientException("Policy rule does not exist", UnifiedPolicyErrorCode.InternalError);
		}
		if (definition.Identity.Equals(Guid.Empty))
		{
			throw new ComplianceTaskTransientException("The Identity property of the definition cannot be an empty Guid.", UnifiedPolicyErrorCode.InternalError);
		}
		if (definition.Scenario == PolicyScenario.DeviceSettings || definition.Scenario == PolicyScenario.Dlp || definition.Scenario == PolicyScenario.Retention)
		{
			ULS.SendTraceTag(4773571u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "This type {0} does not implement this PolicyScenario: {1}", GetType().FullName, definition.Scenario);
			return false;
		}
		if (definition.Scenario == PolicyScenario.Hold || definition.Scenario == PolicyScenario.CaseHold)
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "HoldApplication - SiteId {0}", new object[1] { Id }), TaggingUtilities.ReserveTag(20449298u), TaggingUtilities.ReserveTag(20449299u), TaggingUtilities.ReserveTag(20449300u), (SPLogType)1))
			{
				if (!SPComplianceUtility.IsTagBasedRule(rule))
				{
					if (SPComplianceUtility.IsApplyTagRule(rule))
					{
						sPReliabilityMonitor.Success();
						return false;
					}
					try
					{
						bool legacyRule = false;
						RetentionComplianceAction complianceRetentionAction = SPComplianceUtility.GetComplianceRetentionAction(rule, out legacyRule);
						if (complianceRetentionAction == RetentionComplianceAction.Delete)
						{
							ULS.SendTraceTag(19662803u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "This is for retention only, no hold related. Skip and return as Success. PolicyId: {0}", definition.Identity);
							sPReliabilityMonitor.Success();
							return false;
						}
						SPComplianceUtility.GetBasedFieldsForHold(rule, legacyRule, out var holdPeriodSourceColumn, out var holdInDays);
						if (!(rule.Condition is QueryPredicate queryPredicate))
						{
							ULS.SendTraceTag(22602465u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "queryPredicate is null. PolicyId: {0}; Tenant: {1}.", definition.Identity, containerId.TenantId);
							throw new ComplianceTaskPermanentException(string.Format(CultureInfo.InvariantCulture, "Rule {0} has Hold action but contains no Query Predicate. ", new object[1] { rule.Name }), UnifiedPolicyErrorCode.InternalError);
						}
						string text = (legacyRule ? KqlHelpers.GenerateKqlQuery(queryPredicate, SPComplianceUtility.CommonQueryParameterToSharePointQueryParameterMapping) : "size>=0");
						ULS.SendTraceTag(6652480u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Site={1};Web={2}. Adding hold: {3}, query: {4}, holdInDays: {5}, Scenario: {6}, holdSourceColumn: {7}", containerId.TenantId, containerId.SiteId, containerId.WebId, definition.Identity, text, holdInDays, definition.Scenario, holdPeriodSourceColumn.ToString());
						AuditOverwriteUserScope val = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(rule.Name, rule.ImmutableId.ToString(), (UserType)7, containerId.TenantId.ToString());
						try
						{
							PlaceOnHold(parentSite.holdSettings, definition.Identity, text, CommonUtilities.GetServerRelativeUrlFromFullUrl(Web.Url), holdInDays, holdPeriodSourceColumn, base.IsExempt);
							sPReliabilityMonitor.Success();
							return false;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"Fail to apply hold on site {Id}; error: {ex.ToString()}"));
						throw;
					}
				}
				if (Web.WebTemplateId == 21)
				{
					try
					{
						SPEventReceiverDefinitionCollection eventReceivers = Web.Site.EventReceivers;
						Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, "PreservationSiteEventReceiver", typeof(PreservationSiteEventReceiver), (SPEventReceiverType)3, 1000);
						sPReliabilityMonitor.Success();
					}
					catch (Exception ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"Fail to apply hold on site {Id}; unexptected error: {ex2.ToString()}"));
					}
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			return false;
		}
		ULS.SendTraceTag(4773572u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "There is a new PolicyScenario value, but this code has not been updated to use or ignore it.  PolicyScenario: {0}", definition.Scenario);
		return false;
	}

	public override bool HasPolicy(Guid policyId, PolicyScenario scenario)
	{
		if (scenario == PolicyScenario.Hold || scenario == PolicyScenario.CaseHold)
		{
			ULS.SendTraceTag(16872803u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HasPolicy called with PolicyScenario= {0}", scenario);
			return parentSite.holdSettings.GetPolicyHold(policyId) != null;
		}
		ULS.SendTraceTag(6358432u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "This type {0} does not implement this PolicyScenario: {1} for HasPolicy method", GetType().FullName, scenario);
		return false;
	}

	public override bool RemovePolicy(Guid id, PolicyScenario scenario, PolicyRule originalRule = null)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		if (id.Equals(Guid.Empty))
		{
			throw new ArgumentException("The policy id cannot be empty.");
		}
		switch (scenario)
		{
		case PolicyScenario.Retention:
		case PolicyScenario.Dlp:
		case PolicyScenario.DeviceSettings:
			ULS.SendTraceTag(4773573u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "This type {0} does not implement this PolicyScenario: {1}", GetType().FullName, scenario);
			return false;
		case PolicyScenario.Hold:
		case PolicyScenario.CaseHold:
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "HoldRemoval - SiteId {0}, HoldId {1}", new object[2] { Id, id }), TaggingUtilities.ReserveTag(20449301u), TaggingUtilities.ReserveTag(20449302u), TaggingUtilities.ReserveTag(20449303u), (SPLogType)1);
			try
			{
				if (!SPComplianceUtility.IsTagBasedRule(originalRule))
				{
					ULS.SendTraceTag(6652481u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Site={1};Web={2}. Removing hold: {3}. Scenario={4}.", containerId.TenantId, containerId.SiteId, containerId.WebId, id, scenario);
					RemoveHold(parentSite.holdSettings, id);
				}
				sPReliabilityMonitor.Success();
				return false;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"Fail to remove hold from site {Id}; Error: {ex.ToString()}"));
				throw;
			}
		}
		default:
			ULS.SendTraceTag(4773574u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "There is a new PolicyScenario value, but this code has not been updated to use or ignore it.  PolicyScenario: {0}", scenario);
			return false;
		}
	}

	private void Initialize(SPSiteComplianceItemContainer parentSite, SPWeb spWeb, ContentIterator contentIterator)
	{
		this.parentSite = parentSite;
		this.spWeb = spWeb;
		containerId = SPContainerId.CreateFromWeb(spWeb);
		isOnHold = parentSite.holdSettings != null && parentSite.holdSettings.IsOnHold(spWeb.ServerRelativeUrl);
		base.ContentIterator = contentIterator;
	}

	private static void PlaceOnHold(HoldSettings holdSettings, Guid holdIdToUse, string query, string serverRelativeUrl, int holdDurationInDays, HoldPeriodSourceColumn holdPeriodSourceColumn, bool isExempt)
	{
		//IL_0254: Expected O, but got Unknown
		if (holdSettings == null)
		{
			throw new ArgumentNullException("holdSettings");
		}
		if (Guid.Empty.Equals(holdIdToUse))
		{
			throw new ArgumentException("The holdIdToUse cannot be empty.");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (serverRelativeUrl == null)
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		if (!string.IsNullOrEmpty(serverRelativeUrl) && !serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			serverRelativeUrl += '/';
		}
		string errorMessage = string.Empty;
		HoldStatus holdStatus = HoldStatus.Failure;
		HoldInfo holdInfo = holdSettings.GetAllHolds().FirstOrDefault((HoldInfo h) => h.Origin == HoldOrigin.Policy && h.HoldId.Equals(holdIdToUse) && string.Compare(h.ServerRelativeUrl, serverRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0);
		if (holdInfo != null)
		{
			holdSettings.PopulateHoldQueryInfo(holdInfo);
			if (!string.Equals(holdInfo.Query, query, StringComparison.Ordinal) || holdDurationInDays != holdInfo.ItemHoldPeriod || isExempt != holdInfo.IsExcluded)
			{
				holdInfo.Query = query;
				holdInfo.Action = (DiscoveryActionType)1;
				holdInfo.ItemHoldPeriod = holdDurationInDays;
				holdInfo.ItemHoldPeriodType = HoldPeriodType.Day;
				holdInfo.ItemHoldPeriodSourceColumn = holdPeriodSourceColumn;
				holdInfo.IsExcluded = isExempt;
				holdStatus = holdSettings.UpdateHold(holdInfo, out errorMessage);
			}
		}
		else
		{
			holdInfo = new HoldInfo();
			holdInfo.Action = (DiscoveryActionType)0;
			holdInfo.CaseId = HoldInfo.POLICY_BASED_HOLD_CASE_ID;
			holdInfo.Culture = CultureInfo.InvariantCulture;
			holdInfo.HoldAddedDate = DateTime.UtcNow;
			holdInfo.HoldId = holdIdToUse;
			holdInfo.Query = query;
			holdInfo.ServerRelativeUrl = serverRelativeUrl;
			holdInfo.Origin = HoldOrigin.Policy;
			holdInfo.ItemHoldPeriod = holdDurationInDays;
			holdInfo.ItemHoldPeriodType = HoldPeriodType.Day;
			holdInfo.ItemHoldPeriodSourceColumn = holdPeriodSourceColumn;
			holdInfo.IsExcluded = isExempt;
			holdInfo.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(holdSettings.GetSiteSubscription()).Days;
			holdStatus = holdSettings.AddHold(holdInfo, out errorMessage);
		}
		switch (holdStatus)
		{
		case HoldStatus.Success:
			try
			{
				holdSettings.Update();
				ULS.SendTraceTag(4773575u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully added a hold.  Hold added: {0}", holdInfo.ToString());
				break;
			}
			catch (UnauthorizedAccessException innerException)
			{
				ULS.SendTraceTag(5874459u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site was not writeable. Hold: {0}", holdInfo.ToString());
				throw new ComplianceTaskPermanentException("Site is readonly or not accessible", innerException, UnifiedPolicyErrorCode.SiteInReadonlyOrNotAccessible);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (ex2.ErrorCode == -2130245277)
				{
					ULS.SendTraceTag(5874460u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site was out of quota. Hold: {0}", holdInfo.ToString());
					throw new ComplianceTaskPermanentException("Site is out of quota", (Exception)(object)ex2, UnifiedPolicyErrorCode.SiteOutOfQuota);
				}
				ULS.SendTraceTag(5874461u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site threw an unknown exception. Hold: {0}", holdInfo.ToString());
				throw;
			}
		case HoldStatus.Failure:
			ULS.SendTraceTag(4773576u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add a policy-based hold, which happens if the hold already exists.  Hold: {1}. Error message: {0}", errorMessage, holdInfo.ToString());
			break;
		default:
			ULS.SendTraceTag(4773577u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Unexpected status '{0}' returned while attempting to add a policy-based hold.  Hold: {2}. Error message: {1}", holdStatus, errorMessage, holdInfo.ToString());
			break;
		}
	}

	private static void PlaceOnHold(HoldSettings holdSettings, HoldInfo hold, Guid holdIdToUse, string query, string serverRelativeUrl, int holdDurationInDays)
	{
		//IL_0187: Expected O, but got Unknown
		if (holdSettings == null)
		{
			throw new ArgumentNullException("holdSettings");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (serverRelativeUrl == null)
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		string errorMessage = string.Empty;
		HoldStatus holdStatus = HoldStatus.Failure;
		if (hold != null)
		{
			holdSettings.PopulateHoldQueryInfo(hold);
			if (!string.Equals(hold.Query, query, StringComparison.Ordinal) || holdDurationInDays != hold.ItemHoldPeriod)
			{
				hold.Query = query;
				hold.Action = (DiscoveryActionType)1;
				hold.ItemHoldPeriod = holdDurationInDays;
				hold.ItemHoldPeriodType = HoldPeriodType.Day;
				hold.ItemHoldPeriodSourceColumn = HoldPeriodSourceColumn.Modified;
				holdStatus = holdSettings.UpdateHold(hold, out errorMessage);
			}
		}
		else
		{
			hold = new HoldInfo();
			hold.Action = (DiscoveryActionType)0;
			hold.CaseId = HoldInfo.POLICY_BASED_HOLD_CASE_ID;
			hold.Culture = CultureInfo.InvariantCulture;
			hold.HoldAddedDate = DateTime.UtcNow;
			hold.HoldId = holdIdToUse;
			hold.Query = query;
			hold.ServerRelativeUrl = serverRelativeUrl;
			hold.Origin = HoldOrigin.Policy;
			hold.ItemHoldPeriod = holdDurationInDays;
			hold.ItemHoldPeriodType = HoldPeriodType.Day;
			hold.ItemHoldPeriodSourceColumn = HoldPeriodSourceColumn.Modified;
			hold.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(holdSettings.GetSiteSubscription()).Days;
			holdStatus = holdSettings.AddHold(hold, out errorMessage);
		}
		switch (holdStatus)
		{
		case HoldStatus.Success:
			try
			{
				holdSettings.Update();
				ULS.SendTraceTag(6559306u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully added a hold.  Hold added: {0}", hold.ToString());
				break;
			}
			catch (UnauthorizedAccessException innerException)
			{
				ULS.SendTraceTag(6559307u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site was not writeable");
				throw new ComplianceTaskPermanentException("Site is readonly or not accessible", innerException, UnifiedPolicyErrorCode.SiteInReadonlyOrNotAccessible);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (ex2.ErrorCode == -2130245277)
				{
					ULS.SendTraceTag(6559308u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to add or update a policy-based hold as the site was out of quota");
					throw new ComplianceTaskPermanentException("Site is out of quota", (Exception)(object)ex2, UnifiedPolicyErrorCode.SiteOutOfQuota);
				}
				ULS.SendTraceTag(6559309u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to add or update a policy-based hold as the site threw an unknown exception");
				throw;
			}
		case HoldStatus.Failure:
			ULS.SendTraceTag(6559310u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add a policy-based hold, which happens if the hold already exists.  Error message: {0}", errorMessage);
			break;
		default:
			ULS.SendTraceTag(6559311u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Unexpected status '{0}' returned while attempting to add a policy-based hold.  Error message: {1}", holdStatus, errorMessage);
			break;
		}
	}

	private void RemoveHold(HoldSettings holdSettings, Guid associatedId)
	{
		//IL_0199: Expected O, but got Unknown
		if (holdSettings == null)
		{
			throw new ArgumentNullException("holdSettings");
		}
		if (Guid.Empty.Equals(associatedId))
		{
			throw new ArgumentException("The associatedId cannot be empty.");
		}
		if (ShouldRemoveDuplicateHold())
		{
			List<HoldInfo> policyHolds = holdSettings.GetPolicyHolds(associatedId);
			HoldInfo matchingWebHold = GetMatchingWebHold(policyHolds, associatedId);
			if (matchingWebHold != null)
			{
				ULS.SendTraceTag(36557830u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant: {0} - Remove hold {1} from web {2}:{3}", containerId.TenantId, matchingWebHold.HoldId, spWeb.ID, spWeb.Url);
				RemoveAMatchingHold(holdSettings, matchingWebHold);
				policyHolds.Remove(matchingWebHold);
			}
			if (!spWeb.IsRootWeb || spWeb.WebTemplateId != 21)
			{
				return;
			}
			ULS.SendTraceTag(36557831u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant: {0} - Looking for redundant holds due to renaming in web {1}:{2} for hold {3}", containerId.TenantId, spWeb.ID, spWeb.Url, associatedId);
			{
				foreach (HoldInfo item in policyHolds)
				{
					SPWeb val = null;
					bool flag = true;
					try
					{
						if (string.IsNullOrEmpty(item.ServerRelativeUrl))
						{
							flag = false;
						}
						else
						{
							val = parentSite.Site.OpenWeb(item.ServerRelativeUrl);
							flag = val != null && val.Exists;
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(36557832u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPException: Tenant: {0} - Fail to open webRemove hold {1} from web {2}:{3}. Exception: {4}", containerId.TenantId, associatedId, spWeb.ID, spWeb.Url, ((object)ex2).ToString());
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(36557833u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GenericException: Tenant: {0} - Remove hold {1} from web {2}:{3}. Exception: {4}", containerId.TenantId, associatedId, spWeb.ID, spWeb.Url, ex3.ToString());
					}
					finally
					{
						if (val != null)
						{
							val.Dispose();
						}
					}
					if (!flag)
					{
						RemoveAMatchingHold(holdSettings, item);
					}
				}
				return;
			}
		}
		HoldInfo policyHold = holdSettings.GetPolicyHold(associatedId);
		if (policyHold != null)
		{
			RemoveAMatchingHold(holdSettings, policyHold);
		}
	}

	private HoldInfo GetMatchingWebHold(List<HoldInfo> allMatchingHolds, Guid associatedId)
	{
		foreach (HoldInfo allMatchingHold in allMatchingHolds)
		{
			if (allMatchingHold.ServerRelativeUrl != null && string.Compare(allMatchingHold.ServerRelativeUrl.TrimEnd('/'), spWeb.ServerRelativeUrl.TrimEnd('/'), StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				return allMatchingHold;
			}
		}
		return null;
	}

	private void RemoveAMatchingHold(HoldSettings holdSettings, HoldInfo matchingHold)
	{
		//IL_0151: Expected O, but got Unknown
		string errorMessage;
		HoldStatus holdStatus = holdSettings.ReleaseHold(matchingHold, out errorMessage);
		switch (holdStatus)
		{
		case HoldStatus.Success:
			ULS.SendTraceTag(4773578u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Successfully deleted a hold.  Hold deleted: {0}", matchingHold.ToString());
			break;
		case HoldStatus.Failure:
			ULS.SendTraceTag(4773579u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Failed in an attempt to delete a policy-based hold because the hold doesn't exist.  Error message: {0}", errorMessage);
			break;
		default:
			ULS.SendTraceTag(4773580u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Unexpected status '{0}' returned while attempting to delete a policy-based hold.  Error message: {1}; Hold to delete: {2}", holdStatus, errorMessage, matchingHold.ToString());
			break;
		}
		try
		{
			AuditOverwriteUserScope val = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(matchingHold.HoldId.ToString(), matchingHold.HoldId.ToString(), (UserType)7, containerId.TenantId.ToString());
			try
			{
				holdSettings.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException innerException)
		{
			ULS.SendTraceTag(6652482u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to release or update a policy-based hold as the site was not writeable. HoldId: {0}", matchingHold.HoldId);
			throw new ComplianceTaskPermanentException("Site is readonly or not accessible", innerException, UnifiedPolicyErrorCode.SiteInReadonlyOrNotAccessible);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130245277)
			{
				ULS.SendTraceTag(6652483u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to release or update a policy-based hold as the site was out of quota. HoldId: {0}", matchingHold.HoldId);
				throw new ComplianceTaskPermanentException("Site is out of quota", (Exception)(object)ex2, UnifiedPolicyErrorCode.SiteOutOfQuota);
			}
			ULS.SendTraceTag(6652484u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to release or update a policy-based hold as the site threw an unknown exception. HoldId: {0}", matchingHold.HoldId);
			throw;
		}
	}

	private static Dictionary<Guid, HoldInfo> GetAllPolicyHolds(HoldSettings holdSettings)
	{
		Dictionary<Guid, HoldInfo> dictionary = new Dictionary<Guid, HoldInfo>();
		List<HoldInfo> list = holdSettings.GetAllHolds().FindAll((HoldInfo hold) => hold.Origin == HoldOrigin.Policy);
		foreach (HoldInfo item in list)
		{
			dictionary.Add(item.HoldId, item);
		}
		return dictionary;
	}
}
