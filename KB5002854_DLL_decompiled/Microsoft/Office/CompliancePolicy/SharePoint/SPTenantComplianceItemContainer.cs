using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPTenantComplianceItemContainer : SPComplianceItemContainer
{
	private const int DefaultEventReceiverStampingTimeInMinutes = 60;

	private Guid siteSubscriptionId;

	private string policyStoreUrl;

	private SPSiteSubscription siteSubscription;

	private SPContentDatabase contentDatabase;

	private SPJobState jobState;

	private TimerJobUtility tju;

	private Workload workload = (SPGlobal.IsSPO ? Workload.SharePoint : Workload.SharePointOnPremises);

	private SPSite policyStoreSite;

	private bool disposed;

	public Guid SiteSubscriptionId => siteSubscriptionId;

	public SPSiteSubscription SiteSubscription => siteSubscription;

	public string PolicyStoreUrl => policyStoreUrl;

	public override Workload Workload => workload;

	public override string Id => siteSubscriptionId.ToString();

	public override bool HasItems => false;

	public override string Template => string.Empty;

	public override bool SupportsAssociation => false;

	public override bool SupportsTemplateBinding => false;

	public override int Level => 0;

	public override List<ComplianceItemContainer> Ancestors => null;

	public override SPWeb SearchContextWeb
	{
		get
		{
			EnsurePolicyCenterSiteInitialization();
			return policyStoreSite.RootWeb;
		}
	}

	public override string SearchScopePath => null;

	private TimerJobUtility TJUtility
	{
		get
		{
			if (tju == null)
			{
				tju = new TimerJobUtility("PolicyProcessing", jobState);
				tju.CancellationGranularity = IterationGranularity.Item;
				tju.ResumeGranularity = IterationGranularity.List;
			}
			return tju;
		}
	}

	public override Guid WebApplicationId
	{
		get
		{
			EnsurePolicyCenterSiteInitialization();
			return ((SPPersistedObject)policyStoreSite.WebApplication).Id;
		}
	}

	public SPTenantComplianceItemContainer(Guid tenantId, string policyStoreUrl, BindingMetadata scopeInfo)
	{
		if (string.IsNullOrWhiteSpace(policyStoreUrl))
		{
			throw new ArgumentNullException("policyStoreUrl");
		}
		if (scopeInfo == null)
		{
			throw new ArgumentNullException("scopeInfo");
		}
		siteSubscriptionId = tenantId;
		this.policyStoreUrl = policyStoreUrl;
		workload = scopeInfo.Workload;
	}

	public SPTenantComplianceItemContainer(SPContentDatabase contentDatabase, Guid siteSubscriptionId, string policyStoreUrl, SPJobState jobState)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (siteSubscriptionId != Guid.Empty)
		{
			siteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
			if (siteSubscription == null)
			{
				throw new ArgumentException("siteSubscriptionId is invalid");
			}
		}
		this.contentDatabase = contentDatabase;
		this.siteSubscriptionId = siteSubscriptionId;
		if (string.IsNullOrEmpty(policyStoreUrl))
		{
			this.policyStoreUrl = SPComplianceUtility.GetPolicyCenterUrl(siteSubscriptionId, contentDatabase.WebApplication);
		}
		else
		{
			this.policyStoreUrl = policyStoreUrl;
		}
		this.jobState = jobState;
	}

	public SPTenantComplianceItemContainer(SPContentDatabase contentDatabase, Guid siteSubscriptionId, Workload workLoad, string policyStoreUrl, SPJobState jobState)
		: this(contentDatabase, siteSubscriptionId, policyStoreUrl, jobState)
	{
		workload = workLoad;
	}

	public SPTenantComplianceItemContainer(Guid tenantId, string policyStoreUrl, BindingScopeInfo scopeInfo)
	{
		if (string.IsNullOrWhiteSpace(policyStoreUrl))
		{
			throw new ArgumentNullException("policyStoreUrl");
		}
		siteSubscriptionId = tenantId;
		this.policyStoreUrl = policyStoreUrl;
		workload = scopeInfo.Workload;
	}

	public override bool SupportsBinding(Workload workLoad, string scope)
	{
		return true;
	}

	public override bool SupportsPolicy(PolicyScenario scenario)
	{
		return false;
	}

	public override void UpdatePolicy(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rules)
	{
	}

	public override bool AddPolicy(PolicyDefinitionConfig definition, PolicyRule rule)
	{
		//IL_04ae: Expected O, but got Unknown
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Expected O, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Expected O, but got Unknown
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Expected O, but got Unknown
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected O, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected O, but got Unknown
		if (definition == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (definition.Scenario == PolicyScenario.Hold)
		{
			EnsurePolicyCenterSiteInitialization();
			if (SPComplianceUtility.IsGlobalHoldFlightEnabled(policyStoreSite))
			{
				if (siteSubscription == null)
				{
					return false;
				}
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "HoldApplication - siteSubscriptionId {0}", new object[1] { siteSubscriptionId }), TaggingUtilities.ReserveTag(20242894u), TaggingUtilities.ReserveTag(20242895u), TaggingUtilities.ReserveTag(20242896u), string.Empty, siteSubscriptionId, null, null, (SPLogType)1);
				bool flag = false;
				int stampingTimeInMinutes = 0;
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
						if (complianceRetentionAction == RetentionComplianceAction.Delete || legacyRule)
						{
							ULS.SendTraceTag(19206860u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "This is for retention only, no hold related. Skip and return as Success. PolicyId: {0}", definition.Identity);
							sPReliabilityMonitor.Success();
							return false;
						}
						SPComplianceUtility.GetBasedFieldsForHold(rule, legacyRule, out var holdPeriodSourceColumn, out var holdInDays);
						TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
						HoldWorkLoad holdWorkLoad = GetHoldWorkLoad(workload);
						HoldInfo holdInfo = tenantHoldSettings.GetWorkLoadHolds(holdWorkLoad).FirstOrDefault((HoldInfo h) => h.HoldId == definition.Identity);
						string errorMessage = string.Empty;
						HoldStatus holdStatus = HoldStatus.Success;
						if (holdInfo == null)
						{
							holdInfo = new HoldInfo();
							holdInfo.CaseId = HoldInfo.POLICY_BASED_HOLD_CASE_ID;
							holdInfo.Culture = CultureInfo.InvariantCulture;
							holdInfo.HoldAddedDate = DateTime.UtcNow;
							holdInfo.HoldId = definition.Identity;
							holdInfo.ItemHoldPeriod = holdInDays;
							holdInfo.ItemHoldPeriodType = HoldPeriodType.Day;
							holdInfo.ItemHoldPeriodSourceColumn = holdPeriodSourceColumn;
							holdInfo.ServerRelativeUrl = string.Empty;
							holdInfo.Origin = HoldOrigin.Policy;
							holdInfo.WorkLoad = holdWorkLoad;
							holdInfo.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(siteSubscription).Days;
							holdStatus = tenantHoldSettings.AddHold(holdInfo, out errorMessage);
						}
						else
						{
							if (holdInDays != holdInfo.ItemHoldPeriod || holdInfo.ItemHoldPeriodSourceColumn != holdPeriodSourceColumn)
							{
								flag = true;
								holdInfo.ItemHoldPeriod = holdInDays;
								holdInfo.ItemHoldPeriodSourceColumn = holdPeriodSourceColumn;
							}
							if (flag)
							{
								holdStatus = tenantHoldSettings.UpdateHold(holdInfo, out errorMessage);
							}
						}
						switch (holdStatus)
						{
						case HoldStatus.Success:
							ULS.SendTraceTag(22889684u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding/updating a hold: {0}", holdInfo.ToString());
							tenantHoldSettings.Update();
							ULS.SendTraceTag(18633947u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully added a hold.  Hold added: {0}", holdInfo.ToString());
							if (!flag)
							{
								if (!StampingTenantHoldEventReceiver(out stampingTimeInMinutes))
								{
									ULS.SendTraceTag(18633952u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to to add event tenant hold receivers for hold to tenant. Tenant: {0}, Hold: {1}", siteSubscriptionId, holdInfo.ToString());
									sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"The stamping task failed on tenant {siteSubscriptionId.ToString()}."));
									throw new ComplianceTaskTransientException("Failed to add tenant hold event receivers to the tenant", UnifiedPolicyErrorCode.InternalError);
								}
								if (stampingTimeInMinutes > 60)
								{
									sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"The stamping task finished successfully but took more than {60} minutes on tenant {siteSubscriptionId.ToString()}"));
								}
								else
								{
									sPReliabilityMonitor.Success();
								}
							}
							else
							{
								sPReliabilityMonitor.Success();
							}
							break;
						case HoldStatus.Failure:
							ULS.SendTraceTag(18633950u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add a policy-based hold, which happens if the hold already exists.  Hold: {1}. Error message: {0}", errorMessage, holdInfo.ToString());
							sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException("Failed to add a policy-based hold: " + errorMessage));
							break;
						default:
						{
							string text = $"Unexpected status '{holdStatus}' returned while attempting to add a policy-based hold.  Hold: {holdInfo.ToString()}. Hold error {errorMessage}.";
							ULS.SendTraceTag(18633951u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
							sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException(text));
							break;
						}
						}
					}
					catch (UnauthorizedAccessException ex)
					{
						ULS.SendTraceTag(18633948u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site was not writeable. Hold: {0}", definition.Identity.ToString());
						sPReliabilityMonitor.UnexpectedFailure(ex);
						throw new ComplianceTaskPermanentException("Site is readonly or not accessible", ex, UnifiedPolicyErrorCode.SiteInReadonlyOrNotAccessible);
					}
					catch (SPException ex2)
					{
						SPException ex3 = ex2;
						ULS.SendTraceTag(18633949u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site threw an unknown exception. Hold: {0}. Exception: {1}", definition.Identity.ToString(), ((object)ex3).ToString());
						sPReliabilityMonitor.UnexpectedFailure((Exception)(object)ex3);
						throw;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(22602463u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add or update a policy-based hold as the site threw an unknown exception. Hold: {0}. Exception: {1}", definition.Identity.ToString(), ex4.ToString());
						sPReliabilityMonitor.UnexpectedFailure(ex4);
						throw;
					}
				}
				else if (workload == Workload.OneDriveForBusiness)
				{
					ULS.SendTraceTag(21283554u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Registering item deleting event receiver for tag to tenant: {0}", siteSubscriptionId);
					try
					{
						if (!StampingTenantHoldEventReceiver(out stampingTimeInMinutes, (SPEventReceiverType)3))
						{
							ULS.SendTraceTag(21283555u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to to add item deleting event receiver for tag to tenant: {0}", siteSubscriptionId);
							sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"The stamping task failed on tenant {siteSubscriptionId.ToString()}."));
							throw new ComplianceTaskTransientException("Failed to add item deleting event receiver for tags", UnifiedPolicyErrorCode.InternalError);
						}
						if (stampingTimeInMinutes > 60)
						{
							sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"The stamping task for OD4B tags finished successfully but took more than {60} minutes on tenant {siteSubscriptionId.ToString()}"));
						}
						else
						{
							sPReliabilityMonitor.Success();
						}
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(22889685u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to to add item deleting event receiver for tag to tenant: {0}. Exception: {1}", siteSubscriptionId, ex5.ToString());
						sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"The stamping task failed on tenant {siteSubscriptionId.ToString()}."));
						throw;
					}
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
		}
		return false;
	}

	public override bool HasPolicy(Guid policyId, PolicyScenario scenario)
	{
		return false;
	}

	public override bool RemovePolicy(Guid policyId, PolicyScenario scenario, PolicyRule originalRule = null)
	{
		//IL_0361: Expected O, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected O, but got Unknown
		EnsurePolicyCenterSiteInitialization();
		switch (scenario)
		{
		case PolicyScenario.Dlp:
			try
			{
				SPComplianceUtility.UnExecuteDlpRule(originalRule, this, policyStoreSite, policyId);
				return base.PolicyApplicationContext.HostStateProvider.IsShuttingDown();
			}
			catch (PolicyEvaluationTransientException ex5)
			{
				throw new ComplianceTaskTransientException(ex5.Message, ex5, UnifiedPolicyErrorCode.InternalError);
			}
			catch (PolicyEvaluationPermanentException ex6)
			{
				throw new ComplianceTaskPermanentException(ex6.Message, ex6, UnifiedPolicyErrorCode.InternalError);
			}
		case PolicyScenario.Hold:
		{
			if (!SPComplianceUtility.IsGlobalHoldFlightEnabled(policyStoreSite) || SPComplianceUtility.IsTagBasedRule(originalRule) || siteSubscription == null)
			{
				break;
			}
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "HoldRemoval - siteSubscriptionId {0}", new object[1] { siteSubscriptionId }), TaggingUtilities.ReserveTag(20242897u), TaggingUtilities.ReserveTag(20242898u), TaggingUtilities.ReserveTag(20242899u), string.Empty, siteSubscriptionId, null, null, (SPLogType)1))
			{
				try
				{
					if (originalRule == null || SPComplianceUtility.IsApplyTagRule(originalRule))
					{
						sPReliabilityMonitor.Success();
						return false;
					}
					bool legacyRule = false;
					RetentionComplianceAction complianceRetentionAction = SPComplianceUtility.GetComplianceRetentionAction(originalRule, out legacyRule);
					if (complianceRetentionAction == RetentionComplianceAction.Delete || legacyRule)
					{
						ULS.SendTraceTag(23131401u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "This is for retention only, no hold related. Skip and return as Success. PolicyId: {0}, ruleId: {1}", policyId, originalRule.ImmutableId);
						sPReliabilityMonitor.Success();
						return false;
					}
					TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
					HoldWorkLoad holdWorkLoad = GetHoldWorkLoad(workload);
					HoldInfo holdInfo = tenantHoldSettings.GetWorkLoadHolds(holdWorkLoad).FirstOrDefault((HoldInfo h) => h.HoldId == policyId);
					string errorMessage = string.Empty;
					if (holdInfo != null)
					{
						HoldStatus holdStatus = tenantHoldSettings.ReleaseFromHold(holdInfo.CaseId, holdInfo.HoldId, holdInfo.WorkLoad, out errorMessage);
						switch (holdStatus)
						{
						case HoldStatus.Success:
							tenantHoldSettings.Update();
							ULS.SendTraceTag(18633953u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully remove a tenant hold.  Hold removed: {0}", holdInfo.ToString());
							sPReliabilityMonitor.Success();
							break;
						case HoldStatus.Failure:
							ULS.SendTraceTag(18633984u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to remove tenant hold, which happens if the hold already exists.  Hold: {1}. Error message: {0}", errorMessage, holdInfo.ToString());
							sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException("Failed to remove tenant hold: " + errorMessage));
							break;
						default:
						{
							string text = $"Unexpected status '{holdStatus}' returned while attempting to remove a tenant hold.  Hold: {holdInfo.ToString()}. Hold error {errorMessage}.";
							ULS.SendTraceTag(18633985u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
							sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException(text));
							break;
						}
						}
					}
					else
					{
						ULS.SendTraceTag(22684033u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "The tenant hold {0} doesn't exist", policyId.ToString());
						sPReliabilityMonitor.Success();
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					ULS.SendTraceTag(18633954u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to remove a tenant hold. Hold: {0}, WorkLoad: {1}", policyId.ToString(), workload.ToString());
					sPReliabilityMonitor.UnexpectedFailure(ex);
					throw new ComplianceTaskPermanentException("Site is readonly or not accessible", ex, UnifiedPolicyErrorCode.SiteInReadonlyOrNotAccessible);
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(18633955u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to remove tenant hold as the site threw an unknown exception. Hold: {0}, WorkLoad: {1}. Exception: {2}", policyId.ToString(), workload.ToString(), ((object)ex3).ToString());
					sPReliabilityMonitor.UnexpectedFailure((Exception)(object)ex3);
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(22602464u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to remove tenant hold as the site threw an unknown exception. Hold: {0}, Workload: {1}. Exception: {2}", policyId.ToString(), workload.ToString(), ex4.ToString());
					sPReliabilityMonitor.UnexpectedFailure(ex4);
					throw;
				}
			}
			break;
		}
		}
		return false;
	}

	public override bool ForEachChildContainer(Func<ComplianceItemContainer, bool> containerHandler, Func<ComplianceItemContainer, Exception, bool> exHandler)
	{
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		bool yielded = false;
		bool flag = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "RunComplianceService - siteSubscriptionId {0}", new object[1] { siteSubscriptionId }), TaggingUtilities.ReserveTag(19968132u), TaggingUtilities.ReserveTag(19968133u), TaggingUtilities.ReserveTag(19968134u), string.Empty, siteSubscriptionId, null, null, (SPLogType)1))
		{
			try
			{
				if (siteSubscription != null)
				{
					SPPolicyStore policyStore = new SPPolicyStore(policyStoreUrl);
					try
					{
						uint pageSize = 1000u;
						string tenantProperty = SPComplianceUtility.GetTenantProperty(siteSubscription, SPComplianceConstants.LastTenantPolicyProcessedSiteAndDb);
						Guid lastSiteIdGuid = Guid.Empty;
						Guid lastDbIdGuid = Guid.Empty;
						if (!string.IsNullOrEmpty(tenantProperty))
						{
							string[] array = tenantProperty.Split(';');
							if (array.Length == 2)
							{
								string empty = string.Empty;
								string empty2 = string.Empty;
								empty = array[0];
								empty2 = array[1];
								if (!Guid.TryParse(empty, out lastSiteIdGuid) || Guid.TryParse(empty2, out lastDbIdGuid))
								{
									lastSiteIdGuid = Guid.Empty;
									lastDbIdGuid = Guid.Empty;
								}
							}
						}
						try
						{
							EnsurePolicyCenterSiteInitialization();
							SPSiteQuery val = new SPSiteQuery(policyStoreSite.WebApplication);
							val.SiteSubscriptionId = siteSubscriptionId;
							val.PageSize = pageSize;
							if (lastSiteIdGuid != Guid.Empty && lastDbIdGuid != Guid.Empty)
							{
								val.DatabaseIdStart = lastDbIdGuid;
								val.SiteIdStart = lastSiteIdGuid;
							}
							SPSiteInfoCollection sites = val.Execute();
							SPTenantSiteCollectionIterator tenantSitesIterator = new SPTenantSiteCollectionIterator();
							tenantSitesIterator.ProcessSites(sites, delegate(SPSite site)
							{
								SPSiteComplianceItemContainer sPSiteComplianceItemContainer = null;
								lastDbIdGuid = site.ContentDatabaseId;
								lastSiteIdGuid = site.SiteId;
								try
								{
									if (site.IsReadLocked)
									{
										ULS.SendTraceTag(16848844u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[SPTenantComplianceItemContainer-CreateSiteContainer] SPSite [ID={0}, URL={1}] is read locked. Cannot process. Skip this site.", site.ID, site.Url);
										return;
									}
									sPSiteComplianceItemContainer = new SPSiteComplianceItemContainer(site);
									bool flag2 = policyStore.GetAssociationForContainerOrTemplate(sPSiteComplianceItemContainer) != null;
									if (SPComplianceUtility.IsSiteLevelPolicyAdminFeatureEnabled(sPSiteComplianceItemContainer.Site) != flag2)
									{
										SPComplianceUtility.ToggleSiteLevelPolicyAdminFeature(sPSiteComplianceItemContainer.Site);
									}
								}
								catch (Exception ex3)
								{
									ULS.SendTraceTag(7153234u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to open container for tenant {0}. Exception : {1} ", Id, ex3);
									sPSiteComplianceItemContainer = null;
								}
								try
								{
									if (containerHandler(sPSiteComplianceItemContainer))
									{
										yielded = true;
										tenantSitesIterator.Cancel = true;
										ULS.SendTraceTag(7926862u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Yield to process container {0} for tenant {1}.", (sPSiteComplianceItemContainer == null) ? string.Empty : sPSiteComplianceItemContainer.Id, Id);
										throw new Exception("The task yielded");
									}
								}
								finally
								{
									sPSiteComplianceItemContainer?.Dispose();
								}
							}, (SPSite site1, Exception e) => exHandler(null, e));
						}
						catch (Exception ex)
						{
							flag = true;
							ULS.SendTraceTag(19732298u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process sites for  tenant container {0}. Exception : {1} ", Id, ex);
						}
						finally
						{
							tenantProperty = string.Empty;
							if ((yielded || flag) && lastSiteIdGuid != Guid.Empty && lastDbIdGuid != Guid.Empty)
							{
								tenantProperty = $"{lastSiteIdGuid};{lastDbIdGuid}";
							}
							SPComplianceUtility.SetTenantProperty(siteSubscription, SPComplianceConstants.LastTenantPolicyProcessedSiteAndDb, tenantProperty);
						}
					}
					finally
					{
						if (policyStore != null)
						{
							((IDisposable)policyStore).Dispose();
						}
					}
				}
				else
				{
					SPWebServiceCollection val2 = new SPWebServiceCollection(SPFarm.Local);
					foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val2)
					{
						foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
						{
							if ((SPPersistedObject)(object)contentDatabase != (SPPersistedObject)null && (SPPersistedObject)(object)contentDatabase.WebApplication != (SPPersistedObject)null && ((SPPersistedObject)contentDatabase.WebApplication).Id != ((SPPersistedObject)item2).Id)
							{
								ULS.SendTraceTag(37004033u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[SPTenantComplianceItemContainer-ForEachChildContainer] webApp ID={0} is skipped because it is not in current contentDatabase ID={1}.", ((SPPersistedObject)item2).Id, ((SPPersistedObject)contentDatabase).Id);
								continue;
							}
							string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(Guid.Empty, item2);
							if (string.IsNullOrEmpty(policyCenterUrl))
							{
								ULS.SendTraceTag(37004034u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[SPTenantComplianceItemContainer-ForEachChildContainer] policy center url is empty for webApp: ID={0}. Skip this webApp.", ((SPPersistedObject)item2).Id);
								continue;
							}
							SPPolicyStore policyStore2 = new SPPolicyStore(policyCenterUrl);
							try
							{
								if (item2.IsAdministrationWebApplication)
								{
									continue;
								}
								SPSiteCollection sites2 = item2.Sites;
								TJUtility.ProcessSites(sites2, delegate(SPSite site)
								{
									SPSiteComplianceItemContainer sPSiteComplianceItemContainer = null;
									try
									{
										if (site.IsReadLocked)
										{
											ULS.SendTraceTag(16848845u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[SPTenantComplianceItemContainer-CreateSiteContainer] SPSite [ID={0}, URL={1}] is read locked. Cannot process. Skip this site.", site.ID, site.Url);
											return;
										}
										sPSiteComplianceItemContainer = new SPSiteComplianceItemContainer(site, TJUtility);
										bool flag2 = policyStore2.GetAssociationForContainerOrTemplate(sPSiteComplianceItemContainer) != null;
										if (SPComplianceUtility.IsSiteLevelPolicyAdminFeatureEnabled(sPSiteComplianceItemContainer.Site) != flag2)
										{
											SPComplianceUtility.ToggleSiteLevelPolicyAdminFeature(sPSiteComplianceItemContainer.Site);
										}
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(7153235u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to open container for tenant {0}. Exception : {1} ", Id, ex3);
										sPSiteComplianceItemContainer = null;
									}
									try
									{
										if (containerHandler(sPSiteComplianceItemContainer))
										{
											yielded = true;
											TJUtility.Cancel = true;
											ULS.SendTraceTag(7926863u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Yield to process container {0} for tenant {1}.", (sPSiteComplianceItemContainer == null) ? string.Empty : sPSiteComplianceItemContainer.Id, Id);
											throw new Exception("The task yielded");
										}
									}
									finally
									{
										sPSiteComplianceItemContainer?.Dispose();
									}
								}, (SPSite site1, Exception e) => exHandler(null, e));
							}
							finally
							{
								if (policyStore2 != null)
								{
									((IDisposable)policyStore2).Dispose();
								}
							}
						}
					}
				}
				if (yielded || flag)
				{
					sPReliabilityMonitor.UnexpectedFailure(new Exception("The task yielded or failed"));
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				ULS.SendTraceTag(6094946u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Policy Processing has failed for Tenant {0}. Exception : {1} ", siteSubscriptionId, ex2);
			}
		}
		return yielded;
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && policyStoreSite != null)
			{
				policyStoreSite.Close();
			}
			policyStoreSite = null;
			disposed = true;
		}
	}

	private void EnsurePolicyCenterSiteInitialization()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (policyStoreSite == null)
		{
			policyStoreSite = new SPSite(policyStoreUrl, SPUserToken.SystemAccount);
		}
	}

	internal static HoldWorkLoad GetHoldWorkLoad(Workload workLoad)
	{
		HoldWorkLoad holdWorkLoad = HoldWorkLoad.SharePoint;
		return workLoad switch
		{
			Workload.SharePointOnPremises => HoldWorkLoad.SharePoint, 
			Workload.OneDriveForBusiness => HoldWorkLoad.OD4B, 
			Workload.SharePoint => HoldWorkLoad.SPO, 
			Workload.ModernGroup => HoldWorkLoad.ModernGroup, 
			_ => HoldWorkLoad.SharePoint, 
		};
	}

	private bool StampingTenantHoldEventReceiver(out int stampingTimeInMinutes, SPEventReceiverType? eventReceiverType = null)
	{
		//IL_00ab: Expected O, but got Unknown
		//IL_029d: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = TimeSpan.Zero;
		string tenantProperty = SPComplianceUtility.GetTenantProperty(siteSubscription, SPComplianceConstants.TenantHoldErStampInfo);
		Dictionary<string, List<HoldDatabaseErStampInfo>> dictionary = new Dictionary<string, List<HoldDatabaseErStampInfo>>();
		if (string.IsNullOrEmpty(tenantProperty))
		{
			foreach (SPEventReceiverType holdEventReceiverType in SPComplianceUtility.HoldEventReceiverTypes)
			{
				if (eventReceiverType.HasValue && holdEventReceiverType != eventReceiverType.Value)
				{
					continue;
				}
				Dictionary<SPContentDatabase, string> dictionary2 = new Dictionary<SPContentDatabase, string>();
				try
				{
					string eventReceiverClass;
					string tenantReceiverName = GetTenantReceiverName(holdEventReceiverType, out eventReceiverClass);
					siteSubscription.RegisterEventReceiver(tenantReceiverName, (SPEventReceiverSynchronization)0, holdEventReceiverType, 999, SPComplianceConstants.PolicyAssemblyFullName, eventReceiverClass, (IEnumerable<int>)SPComplianceConstants.ExcludedSiteTemplateIds, ref dictionary2);
					timeSpan = DateTime.UtcNow.Subtract(utcNow);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (dictionary2.Count > 0)
					{
						List<HoldDatabaseErStampInfo> list = new List<HoldDatabaseErStampInfo>();
						foreach (SPContentDatabase key in dictionary2.Keys)
						{
							list.Add(new HoldDatabaseErStampInfo(((SPPersistedObject)key).Name, 1));
						}
						dictionary.Add(((object)holdEventReceiverType).ToString(), list);
					}
					ULS.SendTraceTag(18633986u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Fail to bulk registering event receiver for Tenant {0}. Exception : {1} ", siteSubscriptionId, ex2);
				}
			}
			if (dictionary.Count != 0)
			{
				SPComplianceUtility.SetTenantProperty(siteSubscription, SPComplianceConstants.TenantHoldErStampInfo, JsonUtils.Serialize(dictionary));
			}
		}
		else
		{
			dictionary = JsonUtils.Deserialize<Dictionary<string, List<HoldDatabaseErStampInfo>>>(tenantProperty);
			List<string> list2 = new List<string>();
			foreach (string key2 in dictionary.Keys)
			{
				if (!Enum.TryParse<SPEventReceiverType>(key2, out SPEventReceiverType result))
				{
					ULS.SendTraceTag(18633987u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant: {0}, SPEventRecieverType {1} is not valid", siteSubscriptionId, key2);
					continue;
				}
				string eventReceiverClass2;
				string tenantReceiverName2 = GetTenantReceiverName(result, out eventReceiverClass2);
				List<HoldDatabaseErStampInfo> list3 = dictionary[key2];
				for (int i = 0; i < list3.Count; i++)
				{
					HoldDatabaseErStampInfo dbInfo = list3[i];
					SPContentDatabase val = siteSubscription.GetDiskUsedDatabases().FirstOrDefault((SPContentDatabase db) => ((SPPersistedObject)db).Name == dbInfo.Name);
					try
					{
						if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
						{
							siteSubscription.RegisterEventReceiverOnDB(val, tenantReceiverName2, (SPEventReceiverSynchronization)0, result, 999, SPComplianceConstants.PolicyAssemblyFullName, eventReceiverClass2, (IEnumerable<int>)new List<int>());
							list3.RemoveAt(i);
						}
						timeSpan = DateTime.UtcNow.Subtract(utcNow);
					}
					catch (SPException ex3)
					{
						SPException ex4 = ex3;
						dbInfo.NumberOfRetries++;
						if (dbInfo.NumberOfRetries > 5)
						{
							SPComplianceUtility.SetTenantProperty(siteSubscription, SPComplianceConstants.TenantHoldErStampInfo, JsonUtils.Serialize(dictionary));
							ULS.SendTraceTag(18633988u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant: {0}, SPEventRecieverType {1}, DB: {2} has failed after retrying {3} times. Exception: {4}", siteSubscriptionId, key2, dbInfo.Name, 5, ((object)ex4).ToString());
							throw new PolicyEvaluationPermanentException(string.Format(CultureInfo.InvariantCulture, "Tenant: {0}, SPEventRecieverType {1}, DB: {2} has failed after retrying {3} times.", siteSubscriptionId, key2, dbInfo.Name, 5));
						}
					}
				}
				if (list3.Count == 0)
				{
					list2.Add(key2);
				}
			}
			foreach (string item in list2)
			{
				dictionary.Remove(item);
			}
			if (dictionary.Count != 0)
			{
				SPComplianceUtility.SetTenantProperty(siteSubscription, SPComplianceConstants.TenantHoldErStampInfo, JsonUtils.Serialize(dictionary));
			}
			else
			{
				SPComplianceUtility.SetTenantProperty(siteSubscription, SPComplianceConstants.TenantHoldErStampInfo, string.Empty);
			}
		}
		stampingTimeInMinutes = Convert.ToInt32(timeSpan.TotalMinutes);
		return dictionary.Count == 0;
	}

	internal static string GetTenantReceiverName(SPEventReceiverType receiverType, out string eventReceiverClass)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		string text = "TenantHoldSiteEventReceiver";
		if ((int)receiverType <= 8)
		{
			switch (receiverType - 1)
			{
			case 0:
			case 1:
			case 2:
				goto IL_004a;
			}
			if ((int)receiverType != 8)
			{
				goto IL_0095;
			}
		}
		else if ((int)receiverType != 11)
		{
			if ((int)receiverType != 105)
			{
				switch (receiverType - 201)
				{
				case 0:
				case 1:
				case 2:
					break;
				default:
					goto IL_0095;
				}
				text = "TenantHoldWebEventReceiver";
				eventReceiverClass = typeof(TenantHoldWebEventReceiver).ToString();
			}
			else
			{
				text = "TenantHoldListEventReceiver";
				eventReceiverClass = typeof(TenantHoldListEventReceiver).ToString();
			}
			goto IL_00ac;
		}
		goto IL_004a;
		IL_00ac:
		return text;
		IL_004a:
		text = "TenantHoldSiteEventReceiver";
		eventReceiverClass = typeof(TenantHoldSiteEventReceiver).ToString();
		goto IL_00ac;
		IL_0095:
		text = "TenantHoldSiteEventReceiver";
		eventReceiverClass = typeof(TenantHoldSiteEventReceiver).ToString();
		goto IL_00ac;
	}
}
