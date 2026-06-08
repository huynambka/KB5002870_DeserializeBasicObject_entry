using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.IndexTokenizer;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class IndexLookupTemplateExpansionEvaluator : ProducerEvaluator<IndexLookupTemplateExpansionOperator>
{
	internal class IndexLookupTemplateExpansionProducer : TransformationBasedProducer<IndexLookupTemplateExpansionOperator>
	{
		internal class Expansion
		{
			public bool PeopleIndex { get; set; }

			public string QueryField { get; set; }

			public string Query { get; set; }

			public string RetrieveField { get; set; }

			public ExpansionFunction ExpansionFunction { get; set; }
		}

		private sealed class TokenVisitor : TrackingQueryTreeNodeVisitor
		{
			private readonly Dictionary<string, string> templates;

			private bool visitChildren = true;

			public override bool VisitChildren => visitChildren;

			public IDictionary<string, KeyValuePair<string, IList<Tuple<TreeNode, TreeNode, string>>>> TemplateExpansions { get; private set; }

			public TokenVisitor(Dictionary<string, string> templates, TreeNode root)
				: base(root)
			{
				this.templates = templates;
				TemplateExpansions = new Dictionary<string, KeyValuePair<string, IList<Tuple<TreeNode, TreeNode, string>>>>();
			}

			public override void Visit(StringNode node)
			{
				if (templates.TryGetValue(node.Text, out var value))
				{
					visitChildren = false;
					AddExpansionInstance((TreeNode)(object)node, value, node.Text);
				}
				((TrackingQueryTreeNodeVisitor)this).Visit(node);
			}

			public override void Exit(StringNode node)
			{
				((TrackingQueryTreeNodeVisitor)this).Exit(node);
				visitChildren = true;
			}

			public override void Visit(TokenNode node)
			{
				if (templates.TryGetValue(node.Token, out var value))
				{
					AddExpansionInstance((TreeNode)(object)node, value, node.Token);
				}
				((TrackingQueryTreeNodeVisitor)this).Visit(node);
			}

			private void AddExpansionInstance(TreeNode node, string template, string treeToken)
			{
				if (!TemplateExpansions.TryGetValue(template, out var value))
				{
					value = new KeyValuePair<string, IList<Tuple<TreeNode, TreeNode, string>>>(treeToken, new List<Tuple<TreeNode, TreeNode, string>>());
					TemplateExpansions.Add(template, value);
				}
				value.Value.Add(Tuple.Create<TreeNode, TreeNode, string>(node, ((TrackingQueryTreeNodeVisitor)this).CurrentParent, ((TrackingQueryTreeNodeVisitor)this).CurrentScope));
			}
		}

		private sealed class SecurityTrimmerVisitor : QueryTreeNodeVisitor
		{
			private readonly string securityTrimmingScope;

			private bool visitChildren = true;

			private TreeNode candidateAndNot;

			public override bool VisitChildren => visitChildren;

			public TreeNode SecurityTree { get; private set; }

			public SecurityTrimmerVisitor(string securityTrimmingScope)
			{
				this.securityTrimmingScope = securityTrimmingScope;
			}

			public override void Visit(ScopeNode node)
			{
				if (string.Equals(node.Scope, securityTrimmingScope, StringComparison.OrdinalIgnoreCase))
				{
					SecurityTree = candidateAndNot;
					visitChildren = false;
				}
			}

			public override void Visit(AndNotNode node)
			{
				candidateAndNot = (TreeNode)(object)node;
			}

			public override void Exit(AndNotNode node)
			{
				candidateAndNot = null;
			}

			public override void Exit(ScopeNode node)
			{
				visitChildren = true;
			}
		}

		internal const string IndexTemplateExpansionProperty = "IndexTemplateExpansion";

		internal const string TemplateSeparator = "##";

		internal const string IndexTemplateExpansionWarning = "IndexTemplateExpansionFailed";

		internal const string IndexTemplateExpansions = "IndexTemplateExpansions";

		private const string Path = "Path";

		private const string SitePath = "SitePath";

		private const string KillSwitchIndexLookupTemplateExpansionLabel = "KillSwitchIndexLookupTemplateExpansion";

		private static readonly Guid killSwitchIndexLookupTemplateExpansion = new Guid("E44A9CA8-27A3-432C-8612-0FBF7193F4EE");

		private static readonly LogContext LogContext = new LogContext("[ IndexLookupTemplateExpansionProducer ] ");

		private static readonly Regex queryIndexTemplateStringRegEx = new Regex("(?<Function>(?<BE>ByteEncode\\()|(?<RE>RefinerEncode\\())?(?<PeopleIndex>People\\.)?(?<QueryField>\\w+)\\((?<Query>[^()]+)\\)\\.(?<RetrieveField>\\w+)(?(Function)\\)|)", RegexOptions.Compiled);

		private int correlationIdFieldIndex;

		private int indexSystemFieldIndex;

		private int tenantIdFieldIndex;

		private int timeoutFieldIndex;

		private int siteCollectionIdFieldIndex;

		private int languageFieldIndex;

		private int queryFieldIndex;

		private int propertyBagFieldIndex;

		private IndexTokenizer indexTokenizer;

		private QueryTreeWordBreaker queryTreeWordBreaker;

		private readonly IMarsLookupService lookupService;

		public IndexLookupTemplateExpansionProducer(IMarsLookupService lookupService)
		{
			this.lookupService = lookupService;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			propertyBagFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.PropertyBagFieldName);
			correlationIdFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.CorrelationIdFieldName);
			tenantIdFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.TenantIdFieldName);
			indexSystemFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.IndexSystemFieldName);
			siteCollectionIdFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SiteCollectionIdFieldName);
			timeoutFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.TimeoutFieldName);
			languageFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.LanguageFieldName);
			queryFieldIndex = ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.QueryFieldName);
			InitializeLinguistics();
		}

		internal void InitializeLinguistics()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			indexTokenizer = new IndexTokenizer();
			queryTreeWordBreaker = new QueryTreeWordBreaker(1f);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (!KillSwitch.IsActivated(killSwitchIndexLookupTemplateExpansion, "09/14/2017", "KillSwitchIndexLookupTemplateExpansion"))
			{
				Guid correlationId = GetCorrelationId(record);
				bool flag = LogCorrelationId(correlationId);
				try
				{
					ReplaceTemplatizedNodes(record, correlationId);
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(24953866u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, LogContext.Format("IndexLookupTemplateExpansionProducer threw an exception: {0}", new object[1] { Logs.ExceptionInfo(ex2) }));
				}
				finally
				{
					if (flag)
					{
						ULS.CorrelationEnd();
					}
				}
			}
			stopwatch.Stop();
			ULS.SendTraceTag(24953867u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, LogContext.Format("IndexLookup template expansion has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
			base.SetNextRecord();
		}

		private void ReplaceTemplatizedNodes(IRecord record, Guid correlationId)
		{
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			IUpdateableBucketField propertyBagField = GetPropertyBagField(record);
			Guid tenantId = GetTenantId(record);
			TimeSpan timeout = GetTimeout(record);
			string indexSystemName = GetIndexSystemName(record);
			Guid siteCollectionId = GetSiteCollectionId(record);
			string language = GetLanguage(record);
			TreeNode val = GetQuery(record);
			IDictionary<string, KeyValuePair<string, IList<Tuple<TreeNode, TreeNode, string>>>> template = GetTemplate(propertyBagField, val);
			if (template == null)
			{
				return;
			}
			IUpdateableListField<string> val2 = (IUpdateableListField<string>)(object)((FieldImplDescriptorBase<ListType>)(object)StandardFields.ListDescriptor<string>((ITypeDescriptor)(object)BuiltInTypes.StringType)).CreateField();
			val2.List = new List<string>();
			IUpdateableListField<string> val3 = (IUpdateableListField<string>)(object)((FieldImplDescriptorBase<ListType>)(object)StandardFields.ListDescriptor<string>((ITypeDescriptor)(object)BuiltInTypes.StringType)).CreateField();
			val3.List = new List<string>();
			foreach (KeyValuePair<string, KeyValuePair<string, IList<Tuple<TreeNode, TreeNode, string>>>> item in template)
			{
				Expansion expandParameters = GetExpandParameters(item.Key);
				if (expandParameters == null)
				{
					ULS.SendTraceTag(24953868u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Unable to parse expansion template");
					((IUpdateableListField)val2).Add((IField)(object)StandardFields.GetStandardStringField($"Unable to parse template '{item.Key}'"));
					continue;
				}
				TreeNode securityTrimmingTree = null;
				if (!expandParameters.PeopleIndex)
				{
					securityTrimmingTree = GetSecurityTrimmingTree(val, ((RecordProducerBase<IndexLookupTemplateExpansionOperator>)(object)this).Operator.SecurityTrimmingScope);
				}
				TreeNode val4 = BuildQueryTree(expandParameters, indexSystemName, tenantId, siteCollectionId, language, securityTrimmingTree);
				if (val4 == null)
				{
					ULS.SendTraceTag(24953869u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Unable to build new query tree");
					((IUpdateableListField)val2).Add((IField)(object)StandardFields.GetStandardStringField($"Unable build query tree from template '{item.Key}'"));
					continue;
				}
				IQuery val5 = QueryTreeSerializer.ToCheetah(val4, null, correlationId, tenantId);
				byte[] array = Packer.Pack((ICheetahMessage)(object)val5);
				FieldSpec fieldSpec = GetFieldSpec(expandParameters.RetrieveField, indexSystemName, tenantId, siteCollectionId);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				QueryResult val6 = lookupService.ExecuteQueryWithPropertyBag(array, (long?)null, tenantId, Guid.Empty, correlationId, string.Empty, 1, 0, string.Empty, (IList<FieldSpec>)new List<FieldSpec> { fieldSpec }, "-[docid]", (IEnumerable<string>)null, indexSystemName, string.Empty, 1, timeout, MarsLookupUtils.DefaultIndexScope, (QueryHints)0, (IDictionary<string, object>)dictionary, true);
				IUpdateableField valueField = GetValueField(fieldSpec);
				if (val6 == null || val6.DocIds == null || val6.DocIds.Length == 0)
				{
					ULS.SendTraceTag(24953870u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "No items found, unable to bind query parameter to index");
					((IUpdateableListField)val2).Add((IField)(object)StandardFields.GetStandardStringField($"Query template '{item.Key}' not expanded due to 0 results"));
					continue;
				}
				val6.FieldResults[0].TransferValueToField(0, valueField);
				string transformedString = GetTransformedString(valueField, expandParameters.ExpansionFunction);
				val3.Add(item.Value.Key + "##" + item.Key + "##" + transformedString);
				foreach (Tuple<TreeNode, TreeNode, string> item2 in item.Value.Value)
				{
					TreeNode val7 = BuildQueryTree(item2.Item3, transformedString, fieldSpec, indexSystemName, tenantId, siteCollectionId, language);
					if (val7 != null)
					{
						TreeNode val8 = ReplaceNode(val, item2.Item1, item2.Item2, val7);
						if (item2.Item2 == null)
						{
							val = val8;
						}
					}
				}
			}
			if (((IListField)val2).Count > 0)
			{
				propertyBagField.AddField("IndexTemplateExpansionFailed", (IField)(object)val2, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
			}
			if (((IListField)val3).Count > 0)
			{
				propertyBagField.AddField("IndexTemplateExpansions", (IField)(object)val3, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
			}
			((IUpdateableTreeNodeField)((IFieldTuple)record)[queryFieldIndex]).TreeNode = val;
		}

		internal static string GetTransformedString(IUpdateableField resultField, ExpansionFunction function)
		{
			return TransformResult(GetStringResult(resultField), function);
		}

		internal static TreeNode ReplaceNode(TreeNode root, TreeNode oldNode, TreeNode oldNodeParent, TreeNode newNode)
		{
			if (oldNodeParent == null)
			{
				return newNode;
			}
			UnaryNode val = (UnaryNode)(object)((oldNodeParent is UnaryNode) ? oldNodeParent : null);
			if (val != null)
			{
				val.Node = newNode;
			}
			else
			{
				TreeNode firstChild = oldNodeParent.FirstChild;
				TreeNode nextSibling = firstChild.NextSibling;
				if (object.ReferenceEquals(firstChild, oldNode))
				{
					newNode.NextSibling = nextSibling;
					oldNodeParent.FirstChild = newNode;
				}
				TreeNode val2 = firstChild;
				while (nextSibling != null)
				{
					if (object.ReferenceEquals(nextSibling, oldNode))
					{
						newNode.NextSibling = oldNode.NextSibling;
						val2.NextSibling = newNode;
						break;
					}
					val2 = nextSibling;
					nextSibling = nextSibling.NextSibling;
				}
			}
			return root;
		}

		private IUpdateableField GetValueField(FieldSpec fieldSpecs)
		{
			return FieldImplRegistry.Singleton.StandardImplementation(GetField(fieldSpecs)).CreateField();
		}

		private ITypeDescriptor GetField(FieldSpec fieldSpec)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected I4, but got Unknown
			IndexSystemFieldType fieldType = fieldSpec.FieldType;
			return (ITypeDescriptor)((fieldType - 1) switch
			{
				6 => BuiltInTypes.BlobType, 
				5 => BuiltInTypes.BooleanType, 
				4 => BuiltInTypes.DateTimeType, 
				3 => BuiltInTypes.DecimalType, 
				2 => BuiltInTypes.DoubleType, 
				1 => BuiltInTypes.Int32Type, 
				0 => BuiltInTypes.StringType, 
				_ => throw new ArgumentException("Unsupported field type"), 
			});
		}

		private FieldSpec GetFieldSpec(string fieldName, string indexSystemName, Guid tenantId, Guid siteCollectionId)
		{
			ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
			int schemaId = schemaLookup.GetSchemaId(tenantId, siteCollectionId, indexSystemName);
			bool skipped;
			FieldSpec fieldSpec = schemaLookup.GetFieldSpec(schemaId, fieldName, (string x) => true, out skipped);
			fieldSpec.PhysicalName = schemaLookup.GetPhysicalFieldName(schemaId, fieldSpec.Name);
			return fieldSpec;
		}

		internal static IDictionary<string, KeyValuePair<string, IList<Tuple<TreeNode, TreeNode, string>>>> GetTemplate(IUpdateableBucketField propertyBag, TreeNode query)
		{
			if (propertyBag == null || query == null)
			{
				return null;
			}
			if (!(((IBucketField)propertyBag)["IndexTemplateExpansion"] is IListField<string> val) || ((IListField)val).Count == 0)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(((IListField)val).Count);
			foreach (string item in val.FieldEnumerable)
			{
				int num = item.IndexOf("##", StringComparison.Ordinal);
				if (num >= 0)
				{
					string key = item.Substring(0, num);
					string value = item.Substring(num + "##".Length, item.Length - (num + "##".Length));
					dictionary[key] = value;
				}
			}
			TokenVisitor tokenVisitor = new TokenVisitor(dictionary, query);
			query.Accept((IQueryTreeNodeVisitor)(object)tokenVisitor);
			return tokenVisitor.TemplateExpansions;
		}

		internal static TreeNode GetSecurityTrimmingTree(TreeNode query, string securityTrimmingScope)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (string.IsNullOrWhiteSpace(securityTrimmingScope))
			{
				throw new ArgumentException("securityTrimmingScope is not set");
			}
			SecurityTrimmerVisitor securityTrimmerVisitor = new SecurityTrimmerVisitor(securityTrimmingScope);
			query.Accept((IQueryTreeNodeVisitor)(object)securityTrimmerVisitor);
			return securityTrimmerVisitor.SecurityTree;
		}

		internal TreeNode BuildQueryTree(Expansion expansion, string indexSystemName, Guid tenantId, Guid siteCollectionId, string language, TreeNode securityTrimmingTree)
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected O, but got Unknown
			if (expansion == null)
			{
				throw new ArgumentNullException("expansion");
			}
			if (string.IsNullOrWhiteSpace(expansion.QueryField))
			{
				throw new ArgumentException("Empty query field");
			}
			if (string.IsNullOrWhiteSpace(expansion.Query))
			{
				throw new ArgumentException("Empty query");
			}
			if (!expansion.PeopleIndex && securityTrimmingTree == null)
			{
				ULS.SendTraceTag(24953871u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Non-people queries must have security trimming, but this is missing");
				return null;
			}
			TreeNode val = GetLookupExpression(expansion.Query, expansion.QueryField, indexSystemName, tenantId, siteCollectionId, language);
			if (val != null)
			{
				if (expansion.PeopleIndex)
				{
					AndNode val2 = new AndNode();
					((GroupNode)val2).AddNode(val);
					((GroupNode)val2).AddNode(CreatePeopleScope());
					val = (TreeNode)(object)val2;
				}
				else
				{
					AndNode val3 = new AndNode();
					((GroupNode)val3).AddNode(val);
					((GroupNode)val3).AddNode(securityTrimmingTree);
					val = (TreeNode)(object)val3;
				}
			}
			return val;
		}

		private TreeNode CreatePeopleScope()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			ScopeNode val = new ScopeNode("contentclass");
			((UnaryNode)val).Node = (TreeNode)new TokenNode("urn:content-class:spspeople");
			return (TreeNode)(object)val;
		}

		internal TreeNode BuildQueryTree(string scope, string resultString, FieldSpec fieldSpec, string indexSystemName, Guid tenantId, Guid siteCollectionId, string language)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Invalid comparison between Unknown and I4
			string normalizedScope = null;
			IndexSystemField val = null;
			if (scope != null)
			{
				val = GetIndexSystemField(scope, indexSystemName, tenantId, siteCollectionId, out normalizedScope);
			}
			if ((scope == null || val == null || (int)val.Type == 1) && !string.IsNullOrWhiteSpace(resultString))
			{
				return ((UnaryNode)GetStringTree(resultString, scope, indexSystemName, tenantId, siteCollectionId, language, normalizedScope, val)).Node;
			}
			ULS.SendTraceTag(24953872u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Unable to build a new query tree, no data found in the requested field");
			return null;
		}

		internal static string TransformResult(string result, ExpansionFunction function)
		{
			if (string.IsNullOrEmpty(result))
			{
				return result;
			}
			switch (function)
			{
			case ExpansionFunction.None:
				return result;
			case ExpansionFunction.ByteEncode:
			{
				byte[] bytes = Encoding.UTF8.GetBytes(result);
				return string.Concat(bytes.Select((byte b) => b.ToString("X2", CultureInfo.InvariantCulture)));
			}
			case ExpansionFunction.RefinerEncode:
				return result;
			default:
				return result;
			}
		}

		private static IndexSystemField GetIndexSystemField(string scope, string indexSystemName, Guid tenantId, Guid siteCollectionId, out string normalizedScope)
		{
			ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
			int schemaId = schemaLookup.GetSchemaId(tenantId, siteCollectionId, indexSystemName);
			return schemaLookup.GetIndexField(schemaId, scope, ref normalizedScope);
		}

		private static string GetStringResult(IUpdateableField resultField)
		{
			if (((IField)resultField).IsNull())
			{
				return null;
			}
			return resultField.Value.ToString();
		}

		private TreeNode GetLookupExpression(string query, string scope, string indexSystemName, Guid tenantId, Guid siteCollectionId, string language)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			string normalizedScope;
			IndexSystemField indexSystemField = GetIndexSystemField(scope, indexSystemName, tenantId, siteCollectionId, out normalizedScope);
			if (indexSystemField == null || (int)indexSystemField.Type == 1)
			{
				return (TreeNode)(object)GetStringTree(query, scope, indexSystemName, tenantId, siteCollectionId, language, normalizedScope, indexSystemField);
			}
			return null;
		}

		private ScopeNode GetStringTree(string query, string scope, string indexSystemName, Guid tenantId, Guid siteCollectionId, string language, string normalizedScope, IndexSystemField field)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected O, but got Unknown
			ScopeNode val = new ScopeNode(normalizedScope ?? scope);
			StringOperatorMode mode = (StringOperatorMode)1;
			if (query.StartsWith("\"") && query.EndsWith("\""))
			{
				mode = (StringOperatorMode)0;
				query = query.Substring(1, query.Length - 2);
			}
			StringNode val2 = new StringNode(query);
			val2.Mode = mode;
			StringNode val3 = (StringNode)(object)(((UnaryNode)val).Node = (TreeNode)(object)val2);
			if (field != null)
			{
				if (string.Equals(val.Scope, "Path", StringComparison.Ordinal) || string.Equals(val.Scope, "SitePath", StringComparison.Ordinal))
				{
					((UnaryNode)val3).Node = CreateNormalizedUrlToken(query);
				}
				else if (field.NoWordBreaker)
				{
					((UnaryNode)val3).Node = (TreeNode)new TokenNode(query);
				}
				else
				{
					Tokenize((TreeNode)(object)val, field.ExpandSegments, field.LanguageNeutralWordBreaker, indexSystemName, tenantId, siteCollectionId, language);
				}
				if (field.TokenNormalization)
				{
					IndexNormalize((TreeNode)(object)val3);
				}
			}
			else
			{
				Tokenize((TreeNode)(object)val, isExpandedSegmentsEnabled: false, isLanguageNeutralWordbreakerEnabled: false, indexSystemName, tenantId, siteCollectionId, language);
				IndexNormalize((TreeNode)(object)val3);
			}
			return val;
		}

		private TreeNode CreateNormalizedUrlToken(string path)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			return (TreeNode)new TokenNode(UrlFunctions.NormalizePathUrlWithAppendix(path));
		}

		private void Tokenize(TreeNode query, bool isExpandedSegmentsEnabled, bool isLanguageNeutralWordbreakerEnabled, string indexSystem, Guid tenantId, Guid siteCollectionId, string language)
		{
			queryTreeWordBreaker.ProcessQueryTree((string w, string x, Guid y, Guid z) => isExpandedSegmentsEnabled, (string w, string x, Guid y, Guid z) => isLanguageNeutralWordbreakerEnabled, indexSystem, tenantId, siteCollectionId, language, query, isEDiscovery: false);
		}

		private void IndexNormalize(TreeNode query)
		{
			indexTokenizer.TokenizeQuery(query, (TokenNormalization)0, true);
		}

		internal static Expansion GetExpandParameters(string queryIndexTemplateString)
		{
			Match match = queryIndexTemplateStringRegEx.Match(queryIndexTemplateString);
			if (match.Success)
			{
				Expansion expansion = new Expansion();
				expansion.PeopleIndex = match.Groups["PeopleIndex"].Success;
				expansion.QueryField = match.Groups["QueryField"].Value;
				expansion.Query = match.Groups["Query"].Value;
				expansion.RetrieveField = match.Groups["RetrieveField"].Value;
				Expansion expansion2 = expansion;
				if (match.Groups["Function"].Success)
				{
					if (match.Groups["BE"].Success)
					{
						expansion2.ExpansionFunction = ExpansionFunction.ByteEncode;
					}
					else
					{
						expansion2.ExpansionFunction = ExpansionFunction.RefinerEncode;
					}
				}
				return expansion2;
			}
			return null;
		}

		private Guid GetCorrelationId(IRecord record)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			Guid result = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[correlationIdFieldIndex] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[correlationIdFieldIndex]).GuidValue;
				result = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			return result;
		}

		private string GetIndexSystemName(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((IStringField)((IFieldTuple)record)[indexSystemFieldIndex]).StringValue;
		}

		private Guid GetSiteCollectionId(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((IGuidField)((IFieldTuple)record)[siteCollectionIdFieldIndex]).GuidValue ?? Guid.Empty;
		}

		private Guid GetTenantId(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((IGuidField)((IFieldTuple)record)[tenantIdFieldIndex]).GuidValue ?? Guid.Empty;
		}

		private string GetLanguage(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((IStringField)((IFieldTuple)record)[languageFieldIndex]).StringValue;
		}

		private TreeNode GetQuery(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ((ITreeNodeField)((IFieldTuple)record)[queryFieldIndex]).TreeNode;
		}

		private IUpdateableBucketField GetPropertyBagField(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (IUpdateableBucketField)((IFieldTuple)record)[propertyBagFieldIndex];
		}

		private TimeSpan GetTimeout(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			long num = ((IInt32Field)((IFieldTuple)record)[timeoutFieldIndex]).Int32Value;
			return (num < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num);
		}

		private bool LogCorrelationId(Guid correlationIdToSet)
		{
			bool result = false;
			if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
			{
				ULS.CorrelationStart(correlationIdToSet);
				result = true;
			}
			return result;
		}
	}

	private readonly IMarsLookupService marsLookupService;

	public IndexLookupTemplateExpansionEvaluator(IMarsLookupService marsLookupService)
	{
		this.marsLookupService = marsLookupService;
	}

	protected override IRecordProducer GetProducer(IndexLookupTemplateExpansionOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new IndexLookupTemplateExpansionProducer(marsLookupService);
	}
}
