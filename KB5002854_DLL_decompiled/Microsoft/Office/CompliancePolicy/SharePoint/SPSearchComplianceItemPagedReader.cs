using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPSearchComplianceItemPagedReader : ComplianceItemPagedReader
{
	private static readonly ISet<string> DLPUnsupportedContentClasses = new HashSet<string>(new string[1] { "STS_ListItem_1310" }, StringComparer.OrdinalIgnoreCase);

	private static SPExecutionLog Logger = new SPExecutionLog();

	private SPComplianceItemContainer container;

	private IEnumerable<ComplianceItemContainer> exclusiveContainers;

	private ISearchProvider searchProvider;

	private ISearchEnumerator searchResults;

	internal static string CreatedManagedProperty = "Created";

	internal static string ModifiedManagedProperty = "LastModifiedTime";

	internal static string LastModifiedForRetentionManagedProperty = "LastModifiedTimeForRetention";

	internal static string TaggedManagedProperty = "ComplianceTagWrittenTime";

	internal static string ComplianceTagProperty = "ComplianceTag";

	internal static string HashTagProperty = "STSHashtagsCollection";

	private HashSet<string> searchProperties = SearchPropertyNames.DefaultProperties;

	private ISet<string> metadataNames = new HashSet<string>();

	private IDictionary<Guid, bool> siteEligibilityCheckResult = new Dictionary<Guid, bool>();

	private bool inLastPage;

	private string exclusiveComplianceTag;

	private bool bIncludeAllWorkloads;

	private bool untaggingquery;

	private string complianceTagforquery;

	private string retentionquerybasedonfield;

	private DateTime retentionquerybackdateutc = DateTime.MinValue;

	private bool includeListItem;

	private static Guid UseBasicPropertiesKillSwitch = new Guid("EE64DE04-5557-4B3E-9EDE-86A6501569EB");

	private static Guid UseFolderFilterKillSwitch = new Guid("E9A814F2-5DD8-4049-9435-C3A82977A18F");

	private static Guid UseNonEaxctMatchKillSwitch = new Guid("FBB6E44F-CC3A-4EE8-A82E-A8DE114CB43F");

	private static Guid SetRetentionSearchClientKillSwitch = new Guid("A76D0E94-75F5-42DF-B45F-38B177A6EBDB");

	public bool InLastPage => inLastPage;

	public string ExclusiveComplianceTag
	{
		get
		{
			return exclusiveComplianceTag;
		}
		set
		{
			exclusiveComplianceTag = value;
		}
	}

	public bool IncludeAllWorkloads
	{
		get
		{
			return bIncludeAllWorkloads;
		}
		set
		{
			bIncludeAllWorkloads = value;
		}
	}

	public ICredentials Credentials { get; set; }

	public string ComplianceTagForQuery
	{
		get
		{
			return complianceTagforquery;
		}
		set
		{
			complianceTagforquery = value;
		}
	}

	public DateTime RetentionQueryBackDateUTC
	{
		get
		{
			return retentionquerybackdateutc;
		}
		set
		{
			retentionquerybackdateutc = value;
		}
	}

	public string RetentionQueryBasedonField
	{
		get
		{
			return retentionquerybasedonfield;
		}
		set
		{
			retentionquerybasedonfield = value;
		}
	}

	public bool UnTaggingQuery
	{
		get
		{
			return untaggingquery;
		}
		set
		{
			untaggingquery = value;
		}
	}

	public bool IncludeListItem
	{
		get
		{
			return includeListItem;
		}
		set
		{
			includeListItem = value;
		}
	}

	public Guid? SourceId { get; set; }

	public override string PageCookie => null;

	protected override bool EnableClientFiltering
	{
		protected internal get
		{
			if (base.EvaluationContext != null)
			{
				return base.EvaluationContext.ApplicationMode != PolicyApplicationMode.UnExecuteRule;
			}
			return false;
		}
	}

	private static bool ShouldUseBasicPropertiesForRetention()
	{
		return !SPKillSwitch.IsActivated(UseBasicPropertiesKillSwitch, "11/29/2016", "UseBasicPropertiesForRetention");
	}

	private static bool ShouldUseFolderFilterKillSwitch()
	{
		return !SPKillSwitch.IsActivated(UseFolderFilterKillSwitch, "01/23/2018", "UseFolderFilterKillSwitch");
	}

	private static bool ShouldUseNOnExactMatchForCommplianceTagKillSwitch()
	{
		return !SPKillSwitch.IsActivated(UseNonEaxctMatchKillSwitch, "10/17/2017", "UseNonEaxctMatchKillSwitch");
	}

	private static bool ShouldSetRetentionSearchClient()
	{
		return !SPKillSwitch.IsActivated(SetRetentionSearchClientKillSwitch, "01/23/2018", "SetRetentionSearchClientKillSwitch");
	}

	public SPSearchComplianceItemPagedReader(SPComplianceItemContainer container)
		: this(container, null, filterResults: false)
	{
	}

	public SPSearchComplianceItemPagedReader(SPComplianceItemContainer container, IEnumerable<ComplianceItemContainer> exclusiveContainers, bool filterResults)
		: base(200, filterResults)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		if (!(container is SPListComplianceItemContainer) && !(container is SPWebComplianceItemContainer) && !(container is SPSiteComplianceItemContainer) && !(container is SPTemplateComplianceItemContainer) && !(container is SPTenantComplianceItemContainer))
		{
			throw new ArgumentException("Container type is not supported by sp paged reader: " + container.GetType().ToString());
		}
		if (exclusiveContainers != null && exclusiveContainers.Any((ComplianceItemContainer p) => p == null))
		{
			throw new ArgumentNullException("exclusiveContainers");
		}
		if (container.SearchContextWeb == null)
		{
			throw new ArgumentException("container.SearchContextWeb is null");
		}
		SPSite site = container.SearchContextWeb.Site;
		this.container = container;
		searchProvider = SearchAndProcessUtilities.GetSearchEngine(site);
		this.exclusiveContainers = exclusiveContainers;
		string policyCenterUrlForSiteSubscription = SPComplianceUtility.GetPolicyCenterUrlForSiteSubscription(site.SiteSubscription, site.WebApplication);
		workloadPropertiesDict.TryAdd("PolicyCenterSiteUrl", policyCenterUrlForSiteSubscription);
	}

	public override IEnumerable<ComplianceItem> GetNextPage()
	{
		if (string.IsNullOrWhiteSpace(base.Query))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Query:'{0}'", new object[1] { base.Query }));
		}
		if (base.PageSize <= 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "PageSize:{0}", new object[1] { base.PageSize }));
		}
		if (inLastPage)
		{
			ULS.SendTraceTag(19256285u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Already in the last page. No more query is needed.");
			yield break;
		}
		SPMonitoredScope monScope = new SPMonitoredScope("SPSearchComplianceItemPagedReader:GetNextPage");
		try
		{
			if (!CheckContainer(container))
			{
				inLastPage = true;
				yield break;
			}
			if (searchResults == null)
			{
				SearchParameters searchParameters = new SearchParameters();
				searchParameters.KeywordQuery = base.Query;
				searchParameters.ContextualScopePath = container.SearchScopePath;
				searchParameters.EnableQueryRules = false;
				searchParameters.EnableStemming = false;
				searchParameters.SearchProperties = searchProperties;
				searchParameters.PageSize = base.PageSize;
				searchParameters.Credentials = Credentials;
				SearchParameters searchParameters2 = searchParameters;
				searchParameters2.FailOnParseException = true;
				if (ShouldUseBasicPropertiesForRetention() && container is SPListComplianceItemContainer)
				{
					searchParameters2.SearchProperties = SearchPropertyNames.BasicProperties;
				}
				if (base.Scenario.HasValue && base.Scenario == PolicyScenario.Dlp)
				{
					if (ShouldSetRetentionSearchClient() && !string.IsNullOrWhiteSpace(ExclusiveComplianceTag))
					{
						searchParameters2.ClientType = "IPAutoLabelSearch";
					}
					else
					{
						searchParameters2.ClientType = "DLPSearch";
					}
				}
				else if (ShouldSetRetentionSearchClient() && base.Scenario.HasValue && base.Scenario == PolicyScenario.Hold)
				{
					searchParameters2.ClientType = "IPRetentionSearch";
				}
				if (SourceId.HasValue)
				{
					searchParameters2.SourceId = SourceId;
				}
				ULS.SendTraceTag(24159264u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Performing search on provider {searchProvider.GetType()} with params: {searchParameters2.ToString()}");
				searchResults = searchProvider.PerformSearch(searchParameters2, container.SearchContextWeb);
			}
			SPComplianceSearchResultCollection searchResultCollection = new SPComplianceSearchResultCollection(searchResults, openSiteAsSystemAccount: true, base.PageSize);
			int itemsFoundInCurrentPage = 0;
			int itemsReturnedFromCurrentPage = 0;
			foreach (SPComplianceSearchResultItem searchResultItem in searchResultCollection)
			{
				itemsFoundInCurrentPage++;
				if (!TryGetSPListItemComplianceItem(searchResultItem, out var complianceItem))
				{
					ULS.SendTraceTag(18650123u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to create SPListItemComplianceItem from search result {0}.", searchResultItem);
				}
				else if (!IsSupportedContentClass(complianceItem.ContentClass))
				{
					ULS.SendTraceTag(18650124u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Document record {0} content class [{1}] is not supported for scenario [{2}].", complianceItem.Id, complianceItem.ContentClass, base.Scenario);
				}
				else if (!CheckDlpPolicyEvaluationEligibility(complianceItem.ListItem))
				{
					ULS.SendTraceTag(18718813u, ULSCat.msoulscat_DLC_PerfOptics, ULSTraceLevel.Medium, "SPListItemComplianceItem {0} is not eligible for evaluation.", complianceItem.Id);
				}
				else
				{
					itemsReturnedFromCurrentPage++;
					yield return complianceItem;
				}
			}
			ULS.SendTraceTag(24159265u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Number of items found in current page: {0}; items returned from current page: {1}.", itemsFoundInCurrentPage, itemsReturnedFromCurrentPage);
			inLastPage = searchResultCollection.HitsEndOfSearchEnumerator;
		}
		finally
		{
			((IDisposable)monScope)?.Dispose();
		}
	}

	internal bool CheckDlpPolicyEvaluationEligibility(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (base.Scenario != PolicyScenario.Dlp)
		{
			return true;
		}
		bool result = true;
		SPSite site = listItem.Web.Site;
		if (siteEligibilityCheckResult.ContainsKey(site.ID))
		{
			result = siteEligibilityCheckResult[site.ID];
		}
		else if (!SPComplianceUtility.IsSiteCompatibleWithCompliancePolicyFeature(site, logWindowsEvent: true))
		{
			ULS.SendTraceTag(18658783u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPSite [ID={0}, URL={1}] is not compatible with compliance policy feature.", site.ID, site.Url);
			result = false;
			siteEligibilityCheckResult[site.ID] = false;
		}
		else if (SPComplianceUtility.IsCompliancePolicyFeaturePartiallyProvisioned(listItem, logWindowsEvent: true))
		{
			ULS.SendTraceTag(18229275u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPListItem [ID={0}, URL={1}] is not eligible for DLP policy evaluation. Compliance policy feature of SPSite [ID={2}, URL={3}] was partially provisioned.", ((SPItem)listItem).ID, listItem.Url, site.ID, site.Url);
			result = false;
			siteEligibilityCheckResult[site.ID] = false;
		}
		else
		{
			siteEligibilityCheckResult[site.ID] = true;
		}
		return result;
	}

	private bool IsSupportedContentClass(string contentClass)
	{
		if (string.IsNullOrWhiteSpace(contentClass))
		{
			return false;
		}
		if (!contentClass.StartsWith("STS_ListItem_", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (base.Scenario.HasValue)
		{
			PolicyScenario value = base.Scenario.Value;
			if (value == PolicyScenario.Dlp && DLPUnsupportedContentClasses.Contains(contentClass))
			{
				return false;
			}
		}
		return true;
	}

	private Dictionary<Condition, bool> ConstructPostProcessingPredicateList()
	{
		Dictionary<Condition, bool> dictionary = new Dictionary<Condition, bool>();
		if (base.CustomizedCondition != null)
		{
			AndCondition rootCondition = base.CustomizedCondition as AndCondition;
			Dictionary<Condition, int> dictionary2 = PolicyUtils.LookUpConditionWithNotCondition(rootCondition, typeof(SPIsMemberOfPredicate)) as Dictionary<Condition, int>;
			foreach (KeyValuePair<Condition, int> item in dictionary2)
			{
				if (item.Key is SPIsMemberOfPredicate sPIsMemberOfPredicate && sPIsMemberOfPredicate.Property.Name.Equals("Item.SharedBy"))
				{
					dictionary.Add(sPIsMemberOfPredicate, item.Value % 2 == 1);
				}
			}
		}
		return dictionary;
	}

	private bool ShouldDropComplianceItem(ComplianceItem item, Dictionary<Condition, bool> predicates)
	{
		try
		{
			if (predicates.Any())
			{
				PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(item);
				policyEvaluationContext.ExecutionLog = base.EvaluationContext.ExecutionLog;
				foreach (KeyValuePair<Condition, bool> predicate in predicates)
				{
					Condition key = predicate.Key;
					if (predicate.Value ? key.Evaluate(policyEvaluationContext) : (!key.Evaluate(policyEvaluationContext)))
					{
						return true;
					}
				}
			}
		}
		catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
		{
			ULS.SendTraceTag(8970715u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPSearchComplianceItemPagedReader: ShouldDropComplianceItem - throw policy evaluation exception for item {0}: exception: {1}, StackTrace: {2}.", item.Id, policyEvaluationExceptionBase.Message, policyEvaluationExceptionBase.StackTrace);
			return true;
		}
		return false;
	}

	protected override string GenerateQuery()
	{
		if (base.CustomizedCondition == null)
		{
			base.Query = GenerateQuery((QueryPredicate)base.Condition);
			searchProperties = SearchPropertyNames.DefaultProperties;
		}
		else
		{
			base.Query = GenerateQueryFromCustomizedCondition(base.CustomizedCondition);
			metadataNames = new HashSet<string>();
			searchProperties = SPComplianceUtility.ExtractSearchPropertiesFromCondition(base.CustomizedCondition, metadataNames);
			searchProperties.UnionWith(SearchPropertyNames.DefaultProperties);
		}
		ULS.SendTraceTag(4206848u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "FeatureName={0} SPSearchComplianceItemPagedReader:GenerateQuery: {1}", "IPSiteLevelPolicy", base.Query);
		searchResults = null;
		inLastPage = false;
		return base.Query;
	}

	internal string GenerateQueryForEventTag(string tagName, Dictionary<Workload, string> assetContentQuery, DateTime? eventTime = null)
	{
		if (!string.IsNullOrEmpty(tagName))
		{
			string value = ((eventTime.HasValue && eventTime.HasValue) ? string.Format(" AND {0} <> \"{1}\"", SPComplianceConstants.TagEventDateProperty, eventTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)) : string.Empty);
			StringBuilder stringBuilder = new StringBuilder();
			GenerateQueryPrefix(stringBuilder);
			if (assetContentQuery == null || !assetContentQuery.ContainsKey(Workload.SharePoint) || string.IsNullOrEmpty(assetContentQuery[Workload.SharePoint]))
			{
				if (ShouldUseNOnExactMatchForCommplianceTagKillSwitch())
				{
					stringBuilder.Append($" AND {ComplianceTagProperty}:\"{tagName}\"");
				}
				else
				{
					stringBuilder.Append($" AND {ComplianceTagProperty}=\"{tagName}\"");
				}
			}
			else if (ShouldUseNOnExactMatchForCommplianceTagKillSwitch())
			{
				stringBuilder.Append($" AND ({ComplianceTagProperty}:\"{tagName}\" AND ({assetContentQuery[Workload.SharePoint]}))");
			}
			else
			{
				stringBuilder.Append($" AND ({ComplianceTagProperty}=\"{tagName}\" AND ({assetContentQuery[Workload.SharePoint]}))");
			}
			stringBuilder.Append(value);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(23094094u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Event tag query for tag {0}: {1}", tagName, text);
			return text;
		}
		ULS.SendTraceTag(22545115u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tag name is null or empty");
		return string.Empty;
	}

	protected override void Dispose(bool isDisposing)
	{
	}

	private string GenerateQueryFromCustomizedCondition(Condition customizedCondition)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		SPSite val = null;
		try
		{
			workloadPropertiesDict.TryGetValue("PolicyCenterSiteUrl", out var value);
			string text = value as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(18748636u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateQueryFromCustomizedCondition: compliance policy center site is null or empty hence skip opening it");
			}
			else
			{
				ULS.SendTraceTag(18748637u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "GenerateQueryFromCustomizedCondition: attempt to open compliance policy center site: {0}", text);
				val = new SPSite(text, SPUserToken.SystemAccount);
			}
			StringBuilder stringBuilder = new StringBuilder();
			GenerateQueryPrefix(stringBuilder);
			if (SPComplianceUtility.IsDlpQueryFilterRestictionFlightEnabled() && base.Scenario == PolicyScenario.Dlp)
			{
				if (!IncludeListItem)
				{
					stringBuilder.Append(" AND (NOT (IsOneNotePage:\"1\"))");
					stringBuilder.Append(" AND (IsDocument:\"1\")");
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " AND ContentClass:STS_ListItem AND ((NOT ContentTypeId: 0x0120*) OR (IsDocument:\"1\"))");
				}
			}
			if (!string.IsNullOrWhiteSpace(ExclusiveComplianceTag))
			{
				stringBuilder.Append(" AND (ComplianceTag <> \"");
				stringBuilder.Append(ExclusiveComplianceTag);
				stringBuilder.Append("\")");
			}
			IKqlWorkloadConfiguration workloadConfig = new KqlWorkloadConfiguration(SPComplianceUtility.CommonQueryParameterToSharePointQueryParameterMapping, SPComplianceUtility.CommonQueryParameterToSharePointQueryParameterValueMapping, SPEqualPredicate.GetAccessScopeExternalKql, val);
			string value2 = KqlHelpers.GenerateKqlQuery(customizedCondition, workloadConfig, new SPClassificationRuleStore(Logger, val));
			if (!string.IsNullOrWhiteSpace(value2))
			{
				stringBuilder.Append(" AND (");
				stringBuilder.Append(value2);
				stringBuilder.Append(")");
			}
			if (!SPGlobal.IsSPO)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " AND (WebApplicationId:\"{0}\")", new object[1] { container.WebApplicationId }));
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18748638u, ULSCat.msoulscat_DLC_Policy, ex, "SPSearchComplianceItemPagedReader.GenerateQueryFromCustomizedCondition: exception was thrown.");
			throw;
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

	private void GenerateQueryPrefix(StringBuilder sb)
	{
		if (container is SPWebComplianceItemContainer)
		{
			SPWebComplianceItemContainer sPWebComplianceItemContainer = container as SPWebComplianceItemContainer;
			sb.Append($"(SiteID:\"{sPWebComplianceItemContainer.Web.Site.ID}\") AND (WebId:\"{sPWebComplianceItemContainer.Web.ID}\")");
		}
		else if (container is SPSiteComplianceItemContainer)
		{
			sb.Append($"(SiteID:\"{((SPSiteComplianceItemContainer)container).Site.ID}\")");
		}
		else if (container is SPTemplateComplianceItemContainer)
		{
			if (SPGlobal.IsSPO)
			{
				sb.Append(string.Format(CultureInfo.InvariantCulture, "(SiteGroup:\"{0}\")", new object[1] { SPComplianceUtility.LogicalWorkloadSearchValueMapping[container.Workload] }));
				sb.Append($" AND (SiteTemplate:\"{SPComplianceUtility.GetTemplatePrefix(((SPTemplateComplianceItemContainer)container).Template)}\")");
				return;
			}
			sb.Append(string.Format(CultureInfo.InvariantCulture, "({0})", new object[1] { string.Join(" OR ", from p in SPComplianceUtility.LogicalWorkloadSearchValueMapping.Values.Distinct()
				select "SiteGroup:\"" + p + "\"") }));
			sb.Append($" AND (SiteTemplate:\"{SPComplianceUtility.GetTemplatePrefix(((SPTemplateComplianceItemContainer)container).Template)}\")");
		}
		else
		{
			if (!(container is SPTenantComplianceItemContainer))
			{
				return;
			}
			if (SPGlobal.IsSPO && !IncludeAllWorkloads)
			{
				sb.Append(string.Format(CultureInfo.InvariantCulture, "(SiteGroup:\"{0}\")", new object[1] { SPComplianceUtility.LogicalWorkloadSearchValueMapping[container.Workload] }));
				if (base.Scenario == PolicyScenario.Hold || !string.IsNullOrWhiteSpace(ExclusiveComplianceTag))
				{
					if (container.Workload == Workload.SharePoint)
					{
						sb.Append(string.Format(CultureInfo.InvariantCulture, " AND NOT (SiteTemplate:\"{0}\")", new object[1] { SPComplianceConstants.GroupSiteTemplate }));
					}
					else if (container.Workload == Workload.ModernGroup)
					{
						sb.Append(string.Format(CultureInfo.InvariantCulture, " AND (SiteTemplate:\"{0}\")", new object[1] { SPComplianceConstants.GroupSiteTemplate }));
					}
				}
			}
			else
			{
				SPTenantComplianceItemContainer sPTenantComplianceItemContainer = container as SPTenantComplianceItemContainer;
				if (SPGlobal.IsSPO && IncludeAllWorkloads && SPComplianceUtility.IsIPUnifiedRetentionSubstrateFlightEnabled(sPTenantComplianceItemContainer.SearchContextWeb.Site))
				{
					sb.Append(string.Format(CultureInfo.InvariantCulture, "({0})", new object[1] { string.Join(" OR ", from p in SPComplianceUtility.LogicalWorkloadSearchValueMapping.Values.Distinct()
						where string.Compare(p, "OneDrive", StringComparison.InvariantCultureIgnoreCase) == 1
						select "SiteGroup:\"" + p + "\"") }));
				}
				else
				{
					sb.Append(string.Format(CultureInfo.InvariantCulture, "({0})", new object[1] { string.Join(" OR ", from p in SPComplianceUtility.LogicalWorkloadSearchValueMapping.Values.Distinct()
						select "SiteGroup:\"" + p + "\"") }));
				}
			}
			if (exclusiveContainers == null || !exclusiveContainers.Any() || !base.Scenario.HasValue)
			{
				return;
			}
			if (base.Scenario.Value == PolicyScenario.Dlp)
			{
				if (SPComplianceUtility.IsIPDlpExceptionLocationFlightEnabled())
				{
					sb.Append(string.Format(CultureInfo.InvariantCulture, " AND (NOT ({0}))", new object[1] { string.Join(" OR ", exclusiveContainers.Select((ComplianceItemContainer p) => $"(SiteID:\"{((SPSiteComplianceItemContainer)p).Site.ID}\")")) }));
				}
			}
			else if (base.Scenario.Value == PolicyScenario.Hold)
			{
				sb.Append(string.Format(CultureInfo.InvariantCulture, " AND (NOT ({0}))", new object[1] { string.Join(" OR ", exclusiveContainers.Select((ComplianceItemContainer p) => $"(SiteTemplate:\"{SPComplianceUtility.GetTemplatePrefix(((SPTemplateComplianceItemContainer)p).Template)}\")")) }));
			}
		}
	}

	private string GenerateQuery(QueryPredicate condition)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (condition != null && condition.SubCondition != null)
		{
			GenerateQueryPrefix(stringBuilder);
			if (condition.SubCondition is AndCondition andCondition)
			{
				foreach (Condition subCondition in andCondition.SubConditions)
				{
					if (subCondition != null)
					{
						GenerateQuery(subCondition, stringBuilder);
					}
				}
			}
			else
			{
				GenerateQuery(condition.SubCondition, stringBuilder);
			}
		}
		return stringBuilder.ToString();
	}

	private void GenerateQuery(Condition condition, StringBuilder query)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		if (condition is EqualPredicate)
		{
			EqualPredicate equalPredicate = condition as EqualPredicate;
			if (SPEqualPredicate.ShouldApplyAccessScopeWorkaround(equalPredicate))
			{
				if (query.Length == 0)
				{
					query.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { SPEqualPredicate.SPAccessScopeExternalPredicateKql });
				}
				else
				{
					query.AppendFormat(CultureInfo.InvariantCulture, " AND {0}", new object[1] { SPEqualPredicate.SPAccessScopeExternalPredicateKql });
				}
				return;
			}
			string name = equalPredicate.Property.Name;
			string text = (string)equalPredicate.Value.ParsedValue;
			GetTagField(name, out var fieldName);
			if (string.IsNullOrEmpty(fieldName))
			{
				ULS.SendTraceTag(19146970u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPSearchComplianceItemPagedReader:Property cannot be translated to Field name");
				throw new SPException("Property cannot be translated to Field name");
			}
			string text2 = "=";
			if (ShouldUseNOnExactMatchForCommplianceTagKillSwitch())
			{
				text2 = ":";
			}
			ComplianceTagForQuery = text;
			if (query.Length == 0)
			{
				query.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}\"{2}\"", new object[3] { fieldName, text2, text });
			}
			else
			{
				query.AppendFormat(CultureInfo.InvariantCulture, " AND {0}{1}\"{2}\"", new object[3] { fieldName, text2, text });
			}
			if (RetentionQueryBasedonField == TaggedManagedProperty && RetentionQueryBackDateUTC != DateTime.MinValue && UnTaggingQuery)
			{
				text2 = "<";
				query.AppendFormat(CultureInfo.InvariantCulture, " AND {0}{1}\"{2}\"", new object[3]
				{
					RetentionQueryBasedonField,
					text2,
					RetentionQueryBackDateUTC.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
				});
				query.AppendFormat(CultureInfo.InvariantCulture, " AND (ContentClass:STS_ListItem_DocumentLibrary OR ContentClass:STS_ListItem_MySiteDocumentLibrary)");
			}
			return;
		}
		string empty = string.Empty;
		int num = int.MinValue;
		GreaterThanPredicate greaterThanPredicate = null;
		GreaterThanOrEqualPredicate greaterThanOrEqualPredicate = null;
		greaterThanPredicate = condition as GreaterThanPredicate;
		greaterThanOrEqualPredicate = condition as GreaterThanOrEqualPredicate;
		if (greaterThanPredicate != null)
		{
			empty = greaterThanPredicate.Property.Name;
			num = (int)greaterThanPredicate.Value.ParsedValue;
		}
		else
		{
			if (greaterThanOrEqualPredicate == null)
			{
				throw new NotSupportedException($"The condition: {condition.ToString()} is not supported");
			}
			empty = greaterThanOrEqualPredicate.Property.Name;
			num = (int)greaterThanOrEqualPredicate.Value.ParsedValue;
		}
		SPSite site = container.SearchContextWeb.Site;
		bool useNewModifiedDateManagedProperty = site != null && SPComplianceUtility.IsIPNewModifiedDateRetentionFlightEnabled(site);
		GetBackDate(empty, num, out var backDate, out var fieldName2, useNewModifiedDateManagedProperty);
		if (string.IsNullOrEmpty(fieldName2))
		{
			ULS.SendTraceTag(4297109u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPSearchComplianceItemPagedReader:Property cannot be translated to field name");
			throw new SPException("Property cannot be translated to field name");
		}
		RetentionQueryBasedonField = fieldName2;
		RetentionQueryBackDateUTC = backDate;
		string text3 = "<";
		if (query.Length == 0)
		{
			query.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}\"{2}\"", new object[3]
			{
				fieldName2,
				text3,
				backDate.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
			});
		}
		else
		{
			query.AppendFormat(CultureInfo.InvariantCulture, " AND {0}{1}\"{2}\"", new object[3]
			{
				fieldName2,
				text3,
				backDate.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
			});
		}
		if (!IncludeListItem)
		{
			query.AppendFormat(CultureInfo.InvariantCulture, " AND (ContentClass:STS_ListItem_DocumentLibrary OR ContentClass:STS_ListItem_MySiteDocumentLibrary)");
			if (ShouldUseFolderFilterKillSwitch())
			{
				query.AppendFormat(CultureInfo.InvariantCulture, " AND ((IsDocument:\"1\") OR (NOT ContentTypeId: 0x0120*))");
			}
		}
		else
		{
			query.AppendFormat(CultureInfo.InvariantCulture, " AND ContentClass:STS_ListItem AND ((NOT ContentTypeId: 0x0120*) OR (IsDocument:\"1\"))");
		}
	}

	internal static void GetBackDate(string propertyName, int value, out DateTime backDate, out string fieldName, bool useNewModifiedDateManagedProperty = false)
	{
		fieldName = string.Empty;
		backDate = DateTime.MinValue;
		DateTime utcNow = DateTime.UtcNow;
		switch (propertyName)
		{
		case "Item.AgeInDays":
		case "Item.CreationAgeInDays":
			backDate = utcNow.AddDays(-value);
			fieldName = CreatedManagedProperty;
			break;
		case "Item.AgeInMonths":
		case "Item.CreationAgeInMonths":
			backDate = utcNow.AddMonths(-value);
			fieldName = CreatedManagedProperty;
			break;
		case "Item.AgeInYears":
		case "Item.CreationAgeInYears":
			backDate = utcNow.AddYears(-value);
			fieldName = CreatedManagedProperty;
			break;
		case "Item.ModifiedAgeInDays":
		case "Item.ModificationAgeInDays":
			backDate = utcNow.AddDays(-value);
			fieldName = (useNewModifiedDateManagedProperty ? LastModifiedForRetentionManagedProperty : ModifiedManagedProperty);
			break;
		case "Item.ModifiedAgeInMonths":
		case "Item.ModificationAgeInMonths":
			backDate = utcNow.AddMonths(-value);
			fieldName = (useNewModifiedDateManagedProperty ? LastModifiedForRetentionManagedProperty : ModifiedManagedProperty);
			break;
		case "Item.ModifiedAgeInYears":
		case "Item.ModificationAgeInYears":
			backDate = utcNow.AddYears(-value);
			fieldName = (useNewModifiedDateManagedProperty ? LastModifiedForRetentionManagedProperty : ModifiedManagedProperty);
			break;
		case "Item.TaggedAgeInDays":
			backDate = utcNow.AddDays(-value);
			fieldName = TaggedManagedProperty;
			break;
		case "Item.TaggedAgeInMonths":
			backDate = utcNow.AddMonths(-value);
			fieldName = TaggedManagedProperty;
			break;
		case "Item.TaggedAgeInYears":
			backDate = utcNow.AddYears(-value);
			fieldName = TaggedManagedProperty;
			break;
		case "Item.EventAgeInDays":
			backDate = utcNow.AddDays(-value);
			fieldName = (RetentionService.ShouldUseLabelEventDate() ? SPComplianceConstants.TagEventDateProperty : TaggedManagedProperty);
			break;
		case "Item.EventAgeInMonths":
			backDate = utcNow.AddMonths(-value);
			fieldName = (RetentionService.ShouldUseLabelEventDate() ? SPComplianceConstants.TagEventDateProperty : TaggedManagedProperty);
			break;
		case "Item.EventAgeInYears":
			backDate = utcNow.AddYears(-value);
			fieldName = (RetentionService.ShouldUseLabelEventDate() ? SPComplianceConstants.TagEventDateProperty : TaggedManagedProperty);
			break;
		}
	}

	private static void GetTagField(string propertyName, out string fieldName)
	{
		fieldName = string.Empty;
		string text;
		if ((text = propertyName) != null && text == "Item.ComplianceTag")
		{
			fieldName = ComplianceTagProperty;
		}
	}

	private static bool CheckContainer(ComplianceItemContainer complianceContainer)
	{
		//IL_00ca: Expected O, but got Unknown
		try
		{
			SPSite val = null;
			if (complianceContainer is SPListComplianceItemContainer sPListComplianceItemContainer)
			{
				val = sPListComplianceItemContainer.List.ParentWeb.Site;
			}
			else if (complianceContainer is SPSiteComplianceItemContainer sPSiteComplianceItemContainer)
			{
				val = sPSiteComplianceItemContainer.Site;
			}
			if (val != null && val.IsReadLocked)
			{
				ULS.SendTraceTag(16848842u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[CheckContainer] SPSite [ID={0}, URL={1}] is read locked. Cannot process. Skip this site.", val.ID, val.Url);
				return false;
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendExceptionTag(18650126u, ULSCat.msoulscat_DLC_Policy, ex, "[CheckContainer] Container does not exist.");
			return false;
		}
		catch (DirectoryNotFoundException ex2)
		{
			ULS.SendExceptionTag(18650127u, ULSCat.msoulscat_DLC_Policy, ex2, "[CheckContainer] Container does not exist.");
			return false;
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (SPComplianceUtility.IsFileNotFoundException((Exception)(object)ex4))
			{
				ULS.SendExceptionTag(18650128u, ULSCat.msoulscat_DLC_Policy, (Exception)(object)ex4, "[CheckContainer] Container does not exist.");
				return false;
			}
			throw;
		}
		catch (COMException ex5)
		{
			if (SPComplianceUtility.IsFileNotFoundException(ex5))
			{
				ULS.SendExceptionTag(18650129u, ULSCat.msoulscat_DLC_Policy, ex5, "[CheckContainer] Container does not exist.");
				return false;
			}
			throw;
		}
		return true;
	}

	private bool TryGetSPListItemComplianceItem(SPComplianceSearchResultItem searchResultItem, out SPListItemComplianceItem complianceItem)
	{
		//IL_006b: Expected O, but got Unknown
		complianceItem = null;
		try
		{
			complianceItem = new SPListItemComplianceItem(searchResultItem, metadataNames);
			return true;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(18650130u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "The SPListItem object is no longer available at the location specified in search result: {0}.", searchResultItem);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendExceptionTag(18650131u, ULSCat.msoulscat_DLC_Policy, ex2, "Failed to construct SPListItemComplianceItem from {0}.", searchResultItem);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendExceptionTag(18650132u, ULSCat.msoulscat_DLC_Policy, (Exception)(object)ex4, "Failed to construct SPListItemComplianceItem from {0}. SPException error code: 0x{1:X8}.", searchResultItem, ex4.ErrorCode);
		}
		catch (COMException ex5)
		{
			ULS.SendExceptionTag(18650133u, ULSCat.msoulscat_DLC_Policy, ex5, "Failed to construct SPListItemComplianceItem from {0}. COMException error code: 0x{1:X8}.", searchResultItem, ex5.ErrorCode);
		}
		return false;
	}
}
