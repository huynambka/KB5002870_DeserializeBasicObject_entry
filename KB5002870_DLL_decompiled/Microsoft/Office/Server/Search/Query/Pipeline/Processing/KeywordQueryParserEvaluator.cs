using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BihConsumerInterop;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.SS14ImsLookup;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class KeywordQueryParserEvaluator : QueryPipelineEvaluatorBase<KeywordQueryParserOperator>
{
	internal sealed class TimeZoneConverter : ITimeZoneConverter
	{
		private const int SpDateTimeMin = 1601;

		private readonly SPTimeZone _timeZone;

		public bool ConvertTime { get; set; }

		internal TimeZoneConverter(SPTimeZone timeZone)
		{
			_timeZone = timeZone;
			ConvertTime = true;
		}

		public DateTime LocalTimeToUtc(DateTime dateTime)
		{
			if (!ConvertTime)
			{
				return dateTime;
			}
			if (dateTime.Year >= 1601)
			{
				return _timeZone.LocalTimeToUTC(dateTime);
			}
			return dateTime;
		}

		public DateTime UtcToLocalTime(DateTime dateTime)
		{
			if (!ConvertTime)
			{
				return dateTime;
			}
			if (dateTime.Year >= 1601)
			{
				return _timeZone.UTCToLocalTime(dateTime);
			}
			return dateTime;
		}
	}

	internal sealed class SchemaServiceWrapper : IPropertyLookup
	{
		private readonly ISchemaService _schemaService;

		private readonly Guid _searchServiceApplicationId;

		private readonly string _nodeName;

		private readonly Guid _tenantId;

		private readonly Guid _siteCollectionId;

		private readonly string _indexSystem;

		public SchemaServiceWrapper(ISchemaService schemaService, Guid searchServiceApplicationId, string nodeName, Guid tenantId, Guid siteCollectionId, string indexSystem)
		{
			_schemaService = schemaService;
			_searchServiceApplicationId = searchServiceApplicationId;
			_nodeName = nodeName;
			_tenantId = tenantId;
			_siteCollectionId = siteCollectionId;
			_indexSystem = indexSystem;
		}

		public PropertyInformation GetPropertyInformation(string name)
		{
			ISchemaCatalogLookup val = _schemaService.GetSchemaLookup();
			BehaviorPointData behaviorPointData = bihConsumerObject.BehaveAndGetData("KeywordQueryParserEvaluator::GetPropertyInformation");
			if (behaviorPointData != null && string.Equals(behaviorPointData.String, "makeSchemaLookupNull", StringComparison.InvariantCultureIgnoreCase))
			{
				val = null;
			}
			if (val == null)
			{
				SearchFoundationEvents.SendSchemaServiceNotAvailableEvent(_searchServiceApplicationId.ToString());
				ULS.SendTraceTag(2199971u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Schema service not available for search application {0}", new object[1] { _searchServiceApplicationId.ToString() });
				return null;
			}
			if (!QueryPipelineComponent.GetPropertyType(val, name, _tenantId, _siteCollectionId, _indexSystem, logMissingField: true, out var type, out var trueName))
			{
				return null;
			}
			if (type == typeof(List<float>))
			{
				type = typeof(float);
			}
			else if (type == typeof(List<double>))
			{
				type = typeof(double);
			}
			else if (type == typeof(List<decimal>))
			{
				type = typeof(decimal);
			}
			else if (type == typeof(List<int>))
			{
				type = typeof(int);
			}
			else if (type == typeof(List<long>))
			{
				type = typeof(long);
			}
			else if (type == typeof(List<DateTime>))
			{
				type = typeof(DateTime);
			}
			return new PropertyInformation(SpecialPropertyHandler.IsSpecialProperty(trueName) ? trueName : name, type);
		}
	}

	internal sealed class SpecialPropertyHandler : Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.ISpecialPropertyHandler
	{
		private const string ScopeManagedPropertyName = "Scope";

		private const string SiteManagedPropertyName = "Site";

		private const string PathManagedPropertyName = "Path";

		private const string PathScopeName = "Path";

		private const string SiteScopeName = "SitePath";

		private const string ContentClassManagedPropertyName = "Contentclass";

		private const string ContentClassScopeName = "Contentclass";

		private const string DuplicatesManagedPropertyName = "Duplicates";

		private const string FullTextIndexSpec = "FullTextIndex=";

		private const string DomainManagedPropertyName = "domain";

		private static readonly HashSet<string> SpecialProperties = new HashSet<string> { "Scope", "Site", "Path", "Contentclass", "Duplicates", "domain" };

		private readonly Guid _siteId;

		private readonly Guid _searchServiceApplicationId;

		private readonly string _nodeName;

		private readonly IPropertyLookup _propertyLookup;

		private ScopeCache _cache;

		private ScopeInformation _scopeInfo;

		private TreeNode _treeNode;

		private bool m_duplicatesQuery;

		private TimeZoneConverter _timeZoneConverter;

		internal bool DuplicatesQuery
		{
			get
			{
				return m_duplicatesQuery;
			}
			set
			{
				m_duplicatesQuery = value;
			}
		}

		internal string FullTextIndex { get; set; }

		internal static bool IsSpecialProperty(string property)
		{
			return SpecialProperties.Contains(property);
		}

		internal SpecialPropertyHandler(Guid searchServiceApplicationId, Guid siteId, string nodeName, IPropertyLookup propertyLookup, TimeZoneConverter timeZoneConverter)
		{
			_searchServiceApplicationId = searchServiceApplicationId;
			_siteId = siteId;
			_nodeName = nodeName;
			_propertyLookup = propertyLookup;
			_timeZoneConverter = timeZoneConverter;
		}

		public TreeNode CheckForSpecialProperty(string name, string value, PropertyOperator op, bool excluded)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Expected O, but got Unknown
			TreeNode val = null;
			if (name.Equals("Scope", StringComparison.OrdinalIgnoreCase))
			{
				val = CreateGeneralScopeFilter(value);
				if (val == null)
				{
					ULS.SendTraceTag(2200004u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to retrieve scope");
					throw new ScopeNotFoundException("Cannot find scope with name " + value);
				}
			}
			else if (name.Equals("Site", StringComparison.OrdinalIgnoreCase))
			{
				switch (op)
				{
				case PropertyOperator.Equal:
				case PropertyOperator.NotEqual:
					val = CreateSiteEqualsFilter(value);
					break;
				default:
					val = CreateSitePrefixFilter(value);
					break;
				}
			}
			else if (name.Equals("Path", StringComparison.OrdinalIgnoreCase))
			{
				switch (op)
				{
				case PropertyOperator.Equal:
				case PropertyOperator.NotEqual:
					val = CreatePathEqualsFilter(value);
					break;
				default:
					val = CreatePathPrefixFilter(value);
					break;
				}
			}
			else if (name.Equals("Contentclass", StringComparison.OrdinalIgnoreCase))
			{
				switch (op)
				{
				case PropertyOperator.Equal:
				case PropertyOperator.NotEqual:
					val = CreateContentClassEqualsFilter(value);
					break;
				default:
					val = CreateContentClassPrefixFilter(value);
					break;
				}
			}
			else if (name.Equals("Duplicates", StringComparison.OrdinalIgnoreCase))
			{
				DuplicatesQuery = true;
			}
			else if (name.StartsWith("RefinableDateInvariant", StringComparison.OrdinalIgnoreCase) && _timeZoneConverter != null)
			{
				_timeZoneConverter.ConvertTime = false;
			}
			if (val != null && ((excluded && op != PropertyOperator.NotEqual) || (!excluded && op == PropertyOperator.NotEqual)))
			{
				NotNode val2 = new NotNode();
				((UnaryNode)val2).Node = val;
				val = (TreeNode)(object)val2;
			}
			return val;
		}

		internal TreeNode CreateContentClassEqualsFilter(string contentClass)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			if (contentClass.Length > 1 && contentClass.EndsWith("*", StringComparison.Ordinal))
			{
				return CreateContentClassPrefixFilter(contentClass);
			}
			StringNode val = new StringNode(contentClass);
			val.Linguistics = false;
			StringNode node = val;
			ScopeNode val2 = new ScopeNode("Contentclass");
			((UnaryNode)val2).Node = (TreeNode)(object)node;
			return (TreeNode)(object)val2;
		}

		internal TreeNode CreateContentClassPrefixFilter(string contentClass)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			string text = contentClass;
			if (contentClass.EndsWith("*", StringComparison.Ordinal))
			{
				text = contentClass.Substring(0, contentClass.Length - 1);
			}
			if (text.Equals("", StringComparison.OrdinalIgnoreCase))
			{
				throw new ParseException("Content class wildcard query cannot be empty (\"\" or '*').");
			}
			ScopeNode val = new ScopeNode("Contentclass");
			((UnaryNode)val).Node = (TreeNode)new WildcardNode(text);
			return (TreeNode)(object)val;
		}

		internal TreeNode CreatePathEqualsFilter(string sitePath)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			StringNode val = new StringNode(UrlFunctions.NormalizePathUrlWithAppendix(sitePath));
			val.Linguistics = false;
			StringNode node = val;
			ScopeNode val2 = new ScopeNode("Path");
			((UnaryNode)val2).Node = (TreeNode)(object)node;
			return (TreeNode)(object)val2;
		}

		internal TreeNode CreatePathPrefixFilter(string sitePath)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			string text = (sitePath.EndsWith("*", StringComparison.Ordinal) ? UrlFunctions.NormalizePathUrl(sitePath.Substring(0, sitePath.Length - 1)) : UrlFunctions.NormalizePathUrlWithAppendix(sitePath));
			if (text.Equals("", StringComparison.OrdinalIgnoreCase))
			{
				throw new ParseException("Path wildcard query cannot be empty (\"\" or '*').");
			}
			ScopeNode val = new ScopeNode("Path");
			((UnaryNode)val).Node = (TreeNode)new WildcardNode(text);
			return (TreeNode)(object)val;
		}

		internal TreeNode CreateSiteEqualsFilter(string sitePath)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			StringNode val = new StringNode(UrlFunctions.NormalizeQuerySite(sitePath, enforceAppendix: true));
			val.Linguistics = false;
			StringNode node = val;
			BoundaryNode val2 = new BoundaryNode();
			val2.BoundaryMode = (BoundaryOperatorMode)2;
			((UnaryNode)val2).Node = (TreeNode)(object)node;
			BoundaryNode node2 = val2;
			ScopeNode val3 = new ScopeNode("SitePath");
			((UnaryNode)val3).Node = (TreeNode)(object)node2;
			return (TreeNode)(object)val3;
		}

		internal TreeNode CreateSitePrefixFilter(string sitePath)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected O, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			string text = (sitePath.EndsWith("*", StringComparison.Ordinal) ? UrlFunctions.NormalizeQuerySite(sitePath.Substring(0, sitePath.Length - 1), enforceAppendix: false) : UrlFunctions.NormalizeQuerySite(sitePath, enforceAppendix: true));
			if (text.Equals("", StringComparison.OrdinalIgnoreCase))
			{
				throw new ParseException("Site wildcard query cannot be empty (\"\" or '*').");
			}
			ScopeNode val = new ScopeNode("SitePath");
			((UnaryNode)val).Node = (TreeNode)new WildcardNode(text);
			return (TreeNode)(object)val;
		}

		internal TreeNode CreateGeneralScopeFilter(string scopeName)
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			SearchServiceApplication val = GetSearchServiceApplication();
			BehaviorPointData behaviorPointData = bihConsumerObject.BehaveAndGetData("KeywordQueryParserEvaluator::CreateGeneralScopeFilter");
			if (behaviorPointData != null && string.Equals(behaviorPointData.String, "nullSSA", StringComparison.InvariantCultureIgnoreCase))
			{
				val = null;
			}
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				SearchFoundationEvents.SendSsaNotAvailableEvent(_searchServiceApplicationId.ToString());
				throw new SearchQueryException(string.Format(CultureInfo.InvariantCulture, "Unable to find SearchServiceApplication with ID '{0}'", new object[1] { _searchServiceApplicationId }));
			}
			ScopeCache val2 = ScopeCache.GetScopeCache(val);
			if (behaviorPointData != null && string.Equals(behaviorPointData.String, "nullScopeCache", StringComparison.InvariantCultureIgnoreCase))
			{
				val2 = null;
			}
			if (val2 == null)
			{
				SearchFoundationEvents.SendScopeCacheNotAvailableEvent(_searchServiceApplicationId.ToString());
				throw new SearchQueryException(string.Format(CultureInfo.InvariantCulture, "Unable to find the scope cache related to SearchServiceApplication with ID '{0}'", new object[1] { _searchServiceApplicationId }));
			}
			ScopeInformation val3 = FindScopeInCache(scopeName, val2, _siteId);
			if (val3 == null)
			{
				ULS.SendTraceTag(922583u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ScopeFilterHandler::CreateGeneralScopeFilter Unable to find scope in scope cache.");
				return null;
			}
			if (!string.IsNullOrEmpty(val3.Filter))
			{
				return CreateScopeFilterFromFilterSpec(val3.Filter, scopeName);
			}
			return CreateScopeFilterFromRules(val2, val3);
		}

		internal TreeNode CreateScopeFilterFromFilterSpec(string filterSpec, string scopeName)
		{
			int num = filterSpec.IndexOf("FullTextIndex=");
			if (num != -1)
			{
				int num2 = ((num > 0 && filterSpec[num - 1] == ',') ? (num - 1) : num);
				int num3 = filterSpec.IndexOf(',', num);
				int num4;
				if (num3 == -1)
				{
					num3 = filterSpec.Length - 1;
					num4 = num3;
				}
				else
				{
					num4 = num3 - 1;
				}
				FullTextIndex = filterSpec.Substring(num + "FullTextIndex=".Length, num4 - num - "FullTextIndex=".Length + 1).Trim();
				filterSpec = filterSpec.Remove(num2, num3 - num2 + 1);
			}
			FqlParser fqlParser = new FqlParser();
			TreeNode treeNode;
			try
			{
				treeNode = fqlParser.Parse(filterSpec);
			}
			catch (ParseException ex)
			{
				ULS.SendTraceTag(2451593u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Scope ', gave parsing error: " + Logs.ExceptionInfo((Exception)ex));
				throw;
			}
			return TransformForBackwardCompatibility(treeNode, null);
		}

		internal TreeNode TransformForBackwardCompatibility(TreeNode treeNode, TreeNode parent)
		{
			ScopeNode val = (ScopeNode)(object)((treeNode is ScopeNode) ? treeNode : null);
			if (val == null)
			{
				List<TreeNode> directChildren = GetDirectChildren(treeNode);
				{
					foreach (TreeNode item in directChildren)
					{
						TransformForBackwardCompatibility(item, treeNode);
					}
					return treeNode;
				}
			}
			PropertyInformation propertyInformation = null;
			if (_propertyLookup != null)
			{
				propertyInformation = _propertyLookup.GetPropertyInformation(val.Scope);
				if (propertyInformation != null)
				{
					val.Scope = propertyInformation.Name;
				}
			}
			string scope = val.Scope;
			TreeNode val2 = null;
			if (scope.Equals("Path", StringComparison.OrdinalIgnoreCase) || scope.Equals("Site", StringComparison.OrdinalIgnoreCase))
			{
				bool exactMatch;
				string textFromNode = GetTextFromNode(((UnaryNode)val).Node, out exactMatch);
				if (textFromNode != null)
				{
					val2 = (exactMatch ? CreatePathEqualsFilter(textFromNode) : CreatePathPrefixFilter(textFromNode));
				}
			}
			else if (scope.Equals("domain", StringComparison.OrdinalIgnoreCase))
			{
				bool exactMatch2;
				string textFromNode2 = GetTextFromNode(((UnaryNode)val).Node, out exactMatch2);
				if (textFromNode2 != null)
				{
					val2 = (exactMatch2 ? CreateSiteEqualsFilter(textFromNode2) : CreateSitePrefixFilter(textFromNode2));
				}
			}
			else if (scope.Equals("Contentclass", StringComparison.OrdinalIgnoreCase))
			{
				bool exactMatch3;
				string textFromNode3 = GetTextFromNode(((UnaryNode)val).Node, out exactMatch3);
				if (textFromNode3 != null)
				{
					val2 = (exactMatch3 ? CreateContentClassEqualsFilter(textFromNode3) : CreateContentClassPrefixFilter(textFromNode3));
				}
			}
			else if (propertyInformation != null && propertyInformation.Type == typeof(bool))
			{
				StringNode val3 = null;
				if (((UnaryNode)val).Node is StringNode)
				{
					TreeNode node = ((UnaryNode)val).Node;
					val3 = (StringNode)(object)((node is StringNode) ? node : null);
				}
				else if (((UnaryNode)val).Node is NotNode)
				{
					TreeNode node2 = ((UnaryNode)val).Node;
					NotNode val4 = (NotNode)(object)((node2 is NotNode) ? node2 : null);
					if (((UnaryNode)val4).Node is StringNode)
					{
						TreeNode node3 = ((UnaryNode)val4).Node;
						val3 = (StringNode)(object)((node3 is StringNode) ? node3 : null);
					}
				}
				if (val3 != null)
				{
					string text = val3.Text;
					if ("true".Equals(text, StringComparison.InvariantCultureIgnoreCase))
					{
						val3.Text = "1";
					}
					else if ("false".Equals(text, StringComparison.InvariantCultureIgnoreCase))
					{
						val3.Text = "0";
					}
				}
			}
			if (val2 != null)
			{
				if (parent == null)
				{
					return val2;
				}
				KeywordQueryParserProducer.Replace(parent, treeNode, val2);
			}
			return val2 ?? treeNode;
		}

		internal static List<TreeNode> GetDirectChildren(TreeNode node)
		{
			List<TreeNode> list = new List<TreeNode>();
			if (node.FirstChild == null)
			{
				return list;
			}
			list.Add(node.FirstChild);
			for (node = node.FirstChild.NextSibling; node != null; node = node.NextSibling)
			{
				list.Add(node);
			}
			return list;
		}

		internal string GetTextFromNode(TreeNode node, out bool exactMatch)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Invalid comparison between Unknown and I4
			exactMatch = false;
			string result = null;
			StringNode val = (StringNode)(object)((node is StringNode) ? node : null);
			if (val != null)
			{
				result = val.Text;
			}
			else
			{
				BoundaryNode val2 = (BoundaryNode)(object)((node is BoundaryNode) ? node : null);
				if (val2 != null)
				{
					TreeNode node2 = ((UnaryNode)val2).Node;
					val = (StringNode)(object)((node2 is StringNode) ? node2 : null);
					if (val != null)
					{
						result = val.Text;
						exactMatch = (int)val2.BoundaryMode == 2;
					}
				}
			}
			return result;
		}

		internal TreeNode CreateScopeFilterFromRules(ScopeCache cache, ScopeInformation scopeInfo)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			_cache = cache;
			_scopeInfo = scopeInfo;
			SPSecurity.RunWithElevatedPrivileges(new CodeToRunElevated(DoCreateScopeFilterFromRules));
			return _treeNode;
		}

		internal void DoCreateScopeFilterFromRules()
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			try
			{
				Scope val = _cache.ScopesManager.AllScopes[_scopeInfo.ID];
				ScopeFilterGenerator val2 = new ScopeFilterGenerator(val.Rules);
				_treeNode = val2.CreateScopeFilter();
			}
			catch (KeyNotFoundException)
			{
				ULS.SendTraceTag(2200005u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to retrieve scope with ID=" + _scopeInfo.ID + ".");
				_treeNode = null;
			}
		}

		internal static ScopeInformation FindScopeInCache(string scopeName, ScopeCache cache, Guid siteId)
		{
			ScopeInformation result = default(ScopeInformation);
			if (cache.TryGetScope(siteId, scopeName, ref result))
			{
				return result;
			}
			if (cache.TryGetSharedScope(scopeName, ref result))
			{
				return result;
			}
			return null;
		}

		private SearchServiceApplication GetSearchServiceApplication()
		{
			return SearchServiceApplication.GetApplication(_searchServiceApplicationId);
		}
	}

	private sealed class KeywordQueryParserProducer : QueryPipelineProducerBase<KeywordQueryParserOperator>
	{
		private readonly string nodeName;

		private IUpdateableTreeNodeField _queryTreeField;

		private int _searchApplicationIdInputFieldPosition;

		private int _queryTextInputFieldPosition;

		private int _siteIdInputFieldPosition;

		private int _duplicatesQueryInputFieldPosition;

		private int _cultureInputFieldPosition;

		private int _timeZoneIdInputFieldPosition;

		private int _keywordInclusionInputFieldPosition;

		private int _queryTreeInputFieldPosition;

		private int _searchTermsInputFieldPosition;

		private int _tenantIdInputFieldPosition;

		private int _indexSystemInputFieldPosition;

		private int _bucketFieldInputFieldPosition;

		private IUpdateableStringField _searchTermsField;

		internal KeywordQueryParserProducer(IQueryPipelineService service, string nodeName)
			: base(service)
		{
			this.nodeName = nodeName;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Expected O, but got Unknown
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Expected O, but got Unknown
			_queryTextInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.QueryTextFieldName);
			_searchApplicationIdInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			_siteIdInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SiteIdFieldName);
			_duplicatesQueryInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.DuplicatesQueryFieldName);
			_cultureInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.CultureFieldName);
			_timeZoneIdInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.TimeZoneIdFieldName);
			_keywordInclusionInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.KeywordInclusionFieldName);
			_bucketFieldInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.BucketFieldName);
			if (((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.HasQueryTreeInput)
			{
				_queryTreeInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.QueryTreeFieldName);
			}
			_queryTreeField = (IUpdateableTreeNodeField)handler.GetHolderFor(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.QueryTreeFieldName);
			if (((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.HasSearchTermsInput)
			{
				_searchTermsInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SearchTermsFieldName);
			}
			_searchTermsField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SearchTermsFieldName);
			_tenantIdInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.TenantIdFieldName);
			_indexSystemInputFieldPosition = ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.IndexSystemFieldName);
		}

		internal TreeNode ParseKeywordQuery(string queryText, ParsingContext parsingContext, bool debugMode, out string searchTerms, bool failOnParseException = false)
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected O, but got Unknown
			try
			{
				KqlParser kqlParser = new KqlParser();
				return kqlParser.Parse(queryText, parsingContext, out searchTerms);
			}
			catch (ParseException ex)
			{
				if (failOnParseException)
				{
					ULS.SendTraceTag(18360012u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "Encounter ParseException and FailOnParseException is set to " + failOnParseException + ". Exception message: <name>" + ex.Message + "</name>");
					throw ex;
				}
				ULS.SendTraceTag(16831116u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "Encounter ParseException but will return a StringNode to wrap all query text. Exception message: <name>" + ex.Message + "</name>");
				searchTerms = string.Empty;
				StringNode val = new StringNode(queryText);
				val.Mode = (StringOperatorMode)2;
				return (TreeNode)(object)val;
			}
		}

		internal TreeNode ParseKeywordQuery(string queryText, ParsingContext parsingContext, bool debugMode, out string searchTerms, out bool hasParseException, bool failOnParseException = false)
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected O, but got Unknown
			try
			{
				KqlParser kqlParser = new KqlParser();
				TreeNode result = kqlParser.Parse(queryText, parsingContext, out searchTerms);
				hasParseException = false;
				return result;
			}
			catch (ParseException ex)
			{
				hasParseException = true;
				if (failOnParseException)
				{
					ULS.SendTraceTag(18653894u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Encounter ParseException and FailOnParseException is set to " + failOnParseException + ". Exception message: <name>" + ex.Message + "</name>");
					throw;
				}
				ULS.SendTraceTag(18653895u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "Encounter ParseException but will return a StringNode to wrap all query text. Exception message: <name>" + ex.Message + "</name>");
				searchTerms = string.Empty;
				StringNode val = new StringNode(queryText);
				val.Mode = (StringOperatorMode)2;
				return (TreeNode)(object)val;
			}
		}

		internal TreeNode ParseKeywordQueryOldParser(string queryText, ISchemaService schemaInfoGetter, Guid searchApplicationId, Guid siteId, out string searchTerms, out bool duplicatesQuery)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			searchTerms = null;
			duplicatesQuery = false;
			try
			{
				KeywordsInterpretation val = new KeywordsInterpretation();
				val.Parse(queryText, schemaInfoGetter, searchApplicationId, siteId);
				TreeNode iMSQueryTree = val.IMSQueryTree;
				searchTerms = val.SearchTerms;
				duplicatesQuery = val.DuplicatesQuery;
				return iMSQueryTree;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2200007u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : OLD Parser threw exception " + Logs.ExceptionInfo(ex));
				return null;
			}
		}

		private bool ContainsKqlStringNode(TreeNode node)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			StringNode val = (StringNode)(object)((node is StringNode) ? node : null);
			if (val != null && (int)val.Mode == 4)
			{
				return true;
			}
			for (TreeNode val2 = node.FirstChild; val2 != null; val2 = val2.NextSibling)
			{
				if (ContainsKqlStringNode(val2))
				{
					return true;
				}
			}
			return false;
		}

		private TreeNode ParseKqlStringNodes(TreeNode root, TreeNode parent, TreeNode treeNode, ParsingContext parsingContext, bool debugMode, StringBuilder searchTermsBuilder)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			StringNode val = (StringNode)(object)((treeNode is StringNode) ? treeNode : null);
			if (val != null && (int)val.Mode == 4)
			{
				if (((UnaryNode)val).Node != null)
				{
					ULS.SendTraceTag(2200009u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : StringNode with Mode=Kql' has a child that will be overwritten");
				}
				string searchTerms;
				TreeNode val2 = ParseKeywordQuery(val.Text, parsingContext, debugMode, out searchTerms);
				if (!string.IsNullOrEmpty(searchTerms))
				{
					if (searchTermsBuilder.Length > 0)
					{
						searchTermsBuilder.Append(' ');
					}
					searchTermsBuilder.Append(searchTerms);
				}
				if (treeNode == root)
				{
					return val2;
				}
				Replace(parent, (TreeNode)(object)val, val2);
			}
			else
			{
				IEnumerable<TreeNode> children = TreeNodeUtilities.GetChildren(treeNode);
				foreach (TreeNode item in children)
				{
					ParseKqlStringNodes(root, treeNode, item, parsingContext, debugMode, searchTermsBuilder);
				}
			}
			return root;
		}

		internal static void Replace(TreeNode parent, TreeNode child, TreeNode replacement)
		{
			if (parent.FirstChild == child)
			{
				replacement.NextSibling = child.NextSibling;
				parent.FirstChild = replacement;
				return;
			}
			TreeNode val = parent.FirstChild;
			while (val.NextSibling != null)
			{
				if (val.NextSibling == child)
				{
					replacement.NextSibling = child.NextSibling;
					val.NextSibling = replacement;
					break;
				}
				val = val.NextSibling;
			}
		}

		private string CombineSearchTerms(string s1, string s2)
		{
			if (string.IsNullOrEmpty(s1))
			{
				return s2;
			}
			if (string.IsNullOrEmpty(s2))
			{
				return s1;
			}
			return s1 + " " + s2;
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Expected O, but got Unknown
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Expected O, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Expected O, but got Unknown
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Expected O, but got Unknown
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Expected O, but got Unknown
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e3: Invalid comparison between Unknown and I4
			//IL_0551: Unknown result type (might be due to invalid IL or missing references)
			//IL_0558: Expected O, but got Unknown
			//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d2: Expected O, but got Unknown
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Expected O, but got Unknown
			//IL_0586: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			TreeNode val = null;
			if (((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.HasQueryTreeInput)
			{
				IUpdateableTreeNodeField val2 = (IUpdateableTreeNodeField)((IFieldTuple)record)[_queryTreeInputFieldPosition];
				if (!((IField)val2).IsNull())
				{
					val = val2.TreeNode;
					ULS.SendTraceTag(2200010u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Got input query tree");
				}
			}
			string s = null;
			if (((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.HasSearchTermsInput)
			{
				IStringField val3 = (IStringField)((IFieldTuple)record)[_searchTermsInputFieldPosition];
				if (!((IField)val3).IsNull())
				{
					s = val3.StringValue;
					ULS.SendTraceTag(2200011u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Got input search terms");
				}
			}
			Guid searchServiceApplicationId = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[_searchApplicationIdInputFieldPosition] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_searchApplicationIdInputFieldPosition]).GuidValue;
				searchServiceApplicationId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			string text = string.Empty;
			IStringField val4 = (IStringField)((IFieldTuple)record)[_queryTextInputFieldPosition];
			if (!((IField)val4).IsNull())
			{
				text = val4.StringValue;
			}
			Guid guid = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[_siteIdInputFieldPosition] != 0)
			{
				Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[_siteIdInputFieldPosition]).GuidValue;
				guid = (guidValue2.HasValue ? guidValue2.Value : Guid.Empty);
			}
			string name = "en-US";
			IStringField val5 = (IStringField)((IFieldTuple)record)[_cultureInputFieldPosition];
			if (!((IField)val5).IsNull())
			{
				name = val5.StringValue;
			}
			CultureInfo cultureInfo = new CultureInfo(name);
			int num = 2;
			IInt32Field val6 = (IInt32Field)((IFieldTuple)record)[_timeZoneIdInputFieldPosition];
			if (!((IField)val6).IsNull())
			{
				num = val6.Int32Value;
				ULS.SendTraceTag(2200012u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Got time zone ID: " + num);
			}
			SPTimeZone val7 = TimeZoneManager.LookupTimeZone(num);
			TimeZoneConverter timeZoneConverter = ((val7 == null) ? null : new TimeZoneConverter(val7));
			KeywordInclusion val8 = (KeywordInclusion)0;
			IInt32Field val9 = (IInt32Field)((IFieldTuple)record)[_keywordInclusionInputFieldPosition];
			if (!((IField)val9).IsNull())
			{
				int int32Value = val9.Int32Value;
				ULS.SendTraceTag(2200013u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Got keyword inclusion: " + int32Value);
				val8 = (KeywordInclusion)int32Value;
			}
			Guid tenantId = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[_tenantIdInputFieldPosition] != 0)
			{
				Guid? guidValue3 = ((IGuidField)((IFieldTuple)record)[_tenantIdInputFieldPosition]).GuidValue;
				tenantId = (guidValue3.HasValue ? guidValue3.Value : Guid.Empty);
			}
			string indexSystem = null;
			if ((int)(IStringField)((IFieldTuple)record)[_indexSystemInputFieldPosition] != 0)
			{
				indexSystem = ((IStringField)((IFieldTuple)record)[_indexSystemInputFieldPosition]).StringValue;
			}
			bool flag = false;
			CultureInfo cultureInfo2 = null;
			bool failOnParseException = false;
			IBucketField val10 = null;
			if (_bucketFieldInputFieldPosition >= 0)
			{
				IField obj = ((IFieldTuple)record)[_bucketFieldInputFieldPosition];
				val10 = (IBucketField)(object)((obj is IBucketField) ? obj : null);
				if (val10 != null)
				{
					IField obj2 = val10["DebugMode"];
					IBooleanField val11 = (IBooleanField)(object)((obj2 is IBooleanField) ? obj2 : null);
					if (val11 != null)
					{
						flag = val11.BooleanValue;
					}
					IField obj3 = val10["QueryDateTimeCulture"];
					IInt32Field val12 = (IInt32Field)(object)((obj3 is IInt32Field) ? obj3 : null);
					cultureInfo2 = ((val12 != null && !((IField)val12).IsNull()) ? new CultureInfo(val12.Int32Value) : cultureInfo);
					IField obj4 = val10["FailOnParseException"];
					IBooleanField val13 = (IBooleanField)(object)((obj4 is IBooleanField) ? obj4 : null);
					if (val13 != null)
					{
						failOnParseException = val13.BooleanValue;
					}
				}
			}
			if (cultureInfo2 == null)
			{
				cultureInfo2 = cultureInfo;
			}
			base.SearchServiceApplicationId = searchServiceApplicationId;
			ISchemaService queryPipelineService = (ISchemaService)base.QueryPipelineService;
			SchemaServiceWrapper propertyLookup = new SchemaServiceWrapper(queryPipelineService, searchServiceApplicationId, nodeName, tenantId, guid, indexSystem);
			SpecialPropertyHandler specialPropertyHandler = new SpecialPropertyHandler(searchServiceApplicationId, guid, nodeName, propertyLookup, timeZoneConverter);
			ParsingContext parsingContext = new ParsingContext();
			parsingContext.CultureInfo = cultureInfo2;
			parsingContext.FallbackCultureInfo = cultureInfo;
			parsingContext.TimeZoneConverter = timeZoneConverter;
			parsingContext.ImplicitAndBehavior = (int)val8 == 0;
			parsingContext.PropertyLookup = propertyLookup;
			parsingContext.SpecialPropertyHandler = specialPropertyHandler;
			ParsingContext parsingContext2 = parsingContext;
			TreeNode val14 = null;
			string searchTerms = string.Empty;
			if (val != null && ((RecordProducerBase<KeywordQueryParserOperator>)(object)this).Operator.ParseKqlStringNodes && ContainsKqlStringNode(val))
			{
				val = val.DeepCopy();
				StringBuilder stringBuilder = new StringBuilder(20);
				val = ParseKqlStringNodes(val, null, val, parsingContext2, flag, stringBuilder);
				if (stringBuilder.Length > 0)
				{
					string s2 = stringBuilder.ToString();
					s = CombineSearchTerms(s, s2);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				bool hasParseException = false;
				val14 = ParseKeywordQuery(text, parsingContext2, flag, out searchTerms, out hasParseException, failOnParseException);
				if (val10 != null)
				{
					IField obj5 = val10["HasParseException"];
					IUpdateableBooleanField val15 = (IUpdateableBooleanField)(object)((obj5 is IUpdateableBooleanField) ? obj5 : null);
					if (val15 != null)
					{
						val15.BooleanValue = val15.BooleanValue || hasParseException;
					}
				}
				if (_duplicatesQueryInputFieldPosition >= 0)
				{
					bool flag2 = false;
					IBooleanField val16 = (IBooleanField)((IFieldTuple)record)[_duplicatesQueryInputFieldPosition];
					if (!((IField)val16).IsNull())
					{
						flag2 = val16.BooleanValue;
					}
					if (parsingContext2.SpecialPropertyHandler is SpecialPropertyHandler specialPropertyHandler2)
					{
						IUpdateableBooleanField val17 = (IUpdateableBooleanField)((IFieldTuple)record)[_duplicatesQueryInputFieldPosition];
						val17.BooleanValue = flag2 || specialPropertyHandler2.DuplicatesQuery;
					}
				}
			}
			_searchTermsField.StringValue = CombineSearchTerms(s, searchTerms);
			TreeNode val18 = KeywordQueryImsTreeBuilder.CombineRestrictionTreesWithAndNode(val, val14);
			if (!string.IsNullOrEmpty(specialPropertyHandler.FullTextIndex))
			{
				ScopeNode val19 = new ScopeNode(specialPropertyHandler.FullTextIndex);
				((UnaryNode)val19).Node = val18;
				val18 = (TreeNode)(object)val19;
			}
			_queryTreeField.TreeNode = val18;
			if (val != null && val14 != null)
			{
				ULSTraceLevel val20 = (ULSTraceLevel)(flag ? 20 : 200);
				ULS.SendTraceTag(2200014u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val20, componentName + " : KQL-parser");
			}
			((TransformationBasedProducer<KeywordQueryParserOperator>)this).SetNextRecord();
		}
	}

	private const string hasParseExceptionFieldName = "HasParseException";

	private static string componentName = typeof(KeywordQueryParserEvaluator).FullName;

	private static readonly BihConsumerRetail bihConsumerObject = new BihConsumerRetail(string.Empty, "KeywordQueryParserEvaluator");

	private readonly string nodeName;

	internal KeywordQueryParserEvaluator(IQueryPipelineService service, string nodeName)
		: base(service)
	{
		this.nodeName = nodeName;
	}

	protected override IRecordProducer GetProducer(KeywordQueryParserOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new KeywordQueryParserProducer(base.QueryPipelineService, nodeName);
	}
}
