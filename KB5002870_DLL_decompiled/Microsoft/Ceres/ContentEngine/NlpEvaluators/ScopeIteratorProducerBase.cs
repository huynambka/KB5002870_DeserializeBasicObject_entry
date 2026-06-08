using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal abstract class ScopeIteratorProducerBase<T> : SingleOutputProducer<T> where T : ScopeIteratorOperatorBase<T>
{
	private delegate bool ProcessScopeNodePredicate(string fieldName, int schemaId, out string normalizedFieldName);

	private sealed class ScopesEvaluationWrapper
	{
		private HashSet<string> scopes = new HashSet<string>();

		private ScopeNodeVisitor visitor;

		public void UpdateScopes(IEnumerable<string> newScopes)
		{
			scopes = new HashSet<string>(newScopes, StringComparer.OrdinalIgnoreCase);
		}

		public void UpdateScopeVisitor(ScopeNodeVisitor updateVisitor)
		{
			visitor = updateVisitor;
		}

		public bool EvaluateReturnScopes(string fieldName, int schemaId, out string normalizedFieldName)
		{
			normalizedFieldName = fieldName;
			if (scopes.Count == 0)
			{
				return true;
			}
			return scopes.Contains(fieldName);
		}

		public bool EvaluateBasedOnScopesVisitor(string scope)
		{
			if (visitor != null)
			{
				return visitor.InScope(scope);
			}
			return true;
		}
	}

	private sealed class ScopeNodeVisitor : QueryTreeNodeVisitor
	{
		private Func<TreeNode, string, TreeNode> callback;

		private readonly bool processScopeNodeNotScopeChildNode;

		private readonly bool processAllButSpecifiedScopes;

		private readonly bool iterateAllScopeNodes;

		private readonly Stack<TreeNode> parents = new Stack<TreeNode>();

		private TreeNode rootNode;

		private readonly ProcessScopeNodePredicate processScopeNodePredicate;

		private readonly int schemaId;

		public TreeNode Root => rootNode;

		public ScopeNodeVisitor(bool iterateAllScopeNodes, Func<TreeNode, string, TreeNode> callback, bool processScopeNodeNotScopeChildNode, bool processAllButSpecifiedScopes, TreeNode rootNode, ProcessScopeNodePredicate processScopeNodePredicate, int schemaId)
		{
			this.iterateAllScopeNodes = iterateAllScopeNodes;
			this.callback = callback;
			this.processScopeNodeNotScopeChildNode = processScopeNodeNotScopeChildNode;
			this.processAllButSpecifiedScopes = processAllButSpecifiedScopes;
			this.rootNode = rootNode;
			this.schemaId = schemaId;
			this.processScopeNodePredicate = processScopeNodePredicate;
		}

		public override void Visit(ScopeNode node)
		{
			string normalizedFieldName = node.Scope;
			if (iterateAllScopeNodes || (processScopeNodePredicate(node.Scope, schemaId, out normalizedFieldName) ^ processAllButSpecifiedScopes))
			{
				ProcessScopeNode(node, normalizedFieldName);
			}
			parents.Push((TreeNode)(object)node);
		}

		public bool InScope(string scope)
		{
			if (iterateAllScopeNodes)
			{
				return false;
			}
			string normalizedFieldName;
			return processScopeNodePredicate(scope, schemaId, out normalizedFieldName) ^ processAllButSpecifiedScopes;
		}

		private void ProcessScopeNode(ScopeNode node, string normalizedScope)
		{
			if (processScopeNodeNotScopeChildNode)
			{
				TreeNode newNode = callback((TreeNode)(object)node, normalizedScope);
				AddToParent(newNode, node);
			}
			else
			{
				TreeNode node2 = callback(((UnaryNode)node).Node, normalizedScope);
				((UnaryNode)node).Node = node2;
			}
		}

		private void AddToParent(TreeNode newNode, ScopeNode oldNode)
		{
			if (parents.Count == 0)
			{
				rootNode = newNode;
				return;
			}
			TreeNode val = parents.Peek();
			UnaryNode val2 = (UnaryNode)(object)((val is UnaryNode) ? val : null);
			if (val2 != null)
			{
				val2.Node = newNode;
				return;
			}
			TreeNode firstChild = val.FirstChild;
			TreeNode nextSibling = firstChild.NextSibling;
			if (((object)firstChild).Equals((object)oldNode))
			{
				newNode.NextSibling = nextSibling;
				val.FirstChild = newNode;
			}
			TreeNode val3 = firstChild;
			while (nextSibling != null)
			{
				if (((object)nextSibling).Equals((object)oldNode))
				{
					newNode.NextSibling = ((TreeNode)oldNode).NextSibling;
					val3.NextSibling = newNode;
					break;
				}
				val3 = nextSibling;
				nextSibling = nextSibling.NextSibling;
			}
		}

		public override void Exit(ScopeNode node)
		{
			parents.Pop();
		}

		public override void Visit(AlterationNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(AlterationNode node)
		{
			parents.Pop();
		}

		public override void Visit(AndNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(AndNode node)
		{
			parents.Pop();
		}

		public override void Visit(AndNotNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(AndNotNode node)
		{
			parents.Pop();
		}

		public override void Visit(CountNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(CountNode node)
		{
			parents.Pop();
		}

		public override void Visit(GeneralGroupNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(GeneralGroupNode node)
		{
			parents.Pop();
		}

		public override void Visit(GeneralOrderedGroupNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(GeneralOrderedGroupNode node)
		{
			parents.Pop();
		}

		public override void Visit(GeneralTreeNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(GeneralTreeNode node)
		{
			parents.Pop();
		}

		public override void Visit(NearNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(NearNode node)
		{
			parents.Pop();
		}

		public override void Visit(OnearNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(OnearNode node)
		{
			parents.Pop();
		}

		public override void Visit(OrNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(OrNode node)
		{
			parents.Pop();
		}

		public override void Visit<T1>(NumericNode<T1> node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit<T1>(NumericNode<T1> node)
		{
			parents.Pop();
		}

		public override void Visit<T1>(RangeNode<T1> node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit<T1>(RangeNode<T1> node)
		{
			parents.Pop();
		}

		public override void Visit(BoundaryNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(BoundaryNode node)
		{
			parents.Pop();
		}

		public override void Visit(FilterNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(FilterNode node)
		{
			parents.Pop();
		}

		public override void Visit(GeneralUnaryNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(GeneralUnaryNode node)
		{
			parents.Pop();
		}

		public override void Visit(NotNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(NotNode node)
		{
			parents.Pop();
		}

		public override void Visit(RankNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(RankNode node)
		{
			parents.Pop();
		}

		public override void Visit(StringNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(StringNode node)
		{
			parents.Pop();
		}

		public override void Visit(TokenNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(TokenNode node)
		{
			parents.Pop();
		}

		public override void Visit(WildcardNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(WildcardNode node)
		{
			parents.Pop();
		}

		public override void Visit(XRankNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(XRankNode node)
		{
			parents.Pop();
		}

		public override void Visit(WordsNode node)
		{
			parents.Push((TreeNode)(object)node);
		}

		public override void Exit(WordsNode node)
		{
			parents.Pop();
		}
	}

	private readonly string componentName;

	protected IUpdateableRecord holder;

	protected ISchemaCatalogLookup schemaCatalogLookup;

	protected readonly IEvaluationContext context;

	private readonly bool processScopesForFullTextIndexes;

	protected string scopeFilter;

	protected Func<IFieldTuple, IndexSystemField, bool?> filterPredicate;

	protected string tenantIdFieldName;

	protected string siteCollectionIdFieldName;

	protected string indexSystemFieldName;

	protected string scopeOutputFieldName;

	protected int queryTreeFieldPosition;

	protected int scopeInputFieldPosition;

	protected int scopeOutputFieldPosition;

	protected bool processScopeNodeNotScopeChildNode;

	protected bool processAllButSpecifiedScopes;

	private ProcessScopeNodePredicate processScopeNodePredicate;

	private readonly ScopesEvaluationWrapper scopesEvaluationWrapper = new ScopesEvaluationWrapper();

	private bool schema;

	protected ScopeIteratorProducerBase(IEvaluationContext context)
		: this(context, processScopesForFullTextIndexes: false)
	{
	}

	protected ScopeIteratorProducerBase(IEvaluationContext context, bool processScopesForFullTextIndexes)
	{
		this.context = context;
		this.processScopesForFullTextIndexes = processScopesForFullTextIndexes;
		componentName = ((object)this).GetType().FullName;
	}

	protected override void Initialize()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		((RecordProducerBase<T>)(object)this).Initialize();
		schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<T>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<T>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<T>)(object)this).OutputType, (IRecord)(object)holder, val);
		T val2 = ((RecordProducerBase<T>)(object)this).Operator;
		if (val2.QueryTreeFieldName != null)
		{
			IRecordTypeDescriptor recordType = ((RecordProducerBase<T>)(object)this).OutputType.RecordType;
			T val3 = ((RecordProducerBase<T>)(object)this).Operator;
			queryTreeFieldPosition = recordType.Position(val3.QueryTreeFieldName);
		}
		processScopeNodePredicate = scopesEvaluationWrapper.EvaluateReturnScopes;
		T val4 = ((RecordProducerBase<T>)(object)this).Operator;
		if (val4.ScopesProvider.Equals("Schema", StringComparison.OrdinalIgnoreCase))
		{
			schema = true;
			T val5 = ((RecordProducerBase<T>)(object)this).Operator;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(val5.SchemaProviderArguments, StringComparer.OrdinalIgnoreCase);
			if (dictionary.ContainsKey("ProcessAllButSpecifiedScopes"))
			{
				if (!bool.TryParse(dictionary["ProcessAllButSpecifiedScopes"], out processAllButSpecifiedScopes))
				{
					ULSCat msoulscat_SEARCH_Linguistics = ULSCat.msoulscat_SEARCH_Linguistics;
					object[] array = new object[3] { componentName, null, null };
					T val6 = ((RecordProducerBase<T>)(object)this).Operator;
					array[1] = val6.Name;
					array[2] = dictionary["ProcessAllButSpecifiedScopes"];
					ULS.SendTraceTag(5014468u, (ULSCatBase)(object)msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, "{0}: operator {1}'s schema provider argument 'ProcessAllButSpecifiedScopes' with value '{2}' cannot be parsed to a bool, defaulting to false.", array);
				}
				dictionary.Remove("ProcessAllButSpecifiedScopes");
			}
			if (dictionary.ContainsKey("ScopeFilter"))
			{
				scopeFilter = dictionary["ScopeFilter"];
				if (!string.IsNullOrEmpty(scopeFilter))
				{
					filterPredicate = CreateFilterPredicate();
					if (processScopesForFullTextIndexes && !processAllButSpecifiedScopes)
					{
						processScopeNodePredicate = EvaluateFilterPredicateWithFulltextEvaluation;
					}
					else
					{
						processScopeNodePredicate = EvaluateFilterPredicate;
					}
				}
				dictionary.Remove("ScopeFilter");
			}
			if (dictionary.ContainsKey("TenantIdFieldName"))
			{
				tenantIdFieldName = dictionary["TenantIdFieldName"];
				dictionary.Remove("TenantIdFieldName");
			}
			if (dictionary.ContainsKey("SiteCollectionIdFieldName"))
			{
				siteCollectionIdFieldName = dictionary["SiteCollectionIdFieldName"];
				dictionary.Remove("SiteCollectionIdFieldName");
			}
			if (dictionary.ContainsKey("IndexSystemFieldName"))
			{
				indexSystemFieldName = dictionary["IndexSystemFieldName"];
				dictionary.Remove("IndexSystemFieldName");
			}
			if (dictionary.Count > 0)
			{
				ULS.SendTraceTag(5285837u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Using incorrect schema arguments to ScopeIteratorProducerBase");
			}
		}
		else
		{
			T val7 = ((RecordProducerBase<T>)(object)this).Operator;
			if (val7.ScopesProvider.Equals("InputField", StringComparison.OrdinalIgnoreCase))
			{
				IRecordTypeDescriptor recordType2 = ((RecordProducerBase<T>)(object)this).OutputType.RecordType;
				T val8 = ((RecordProducerBase<T>)(object)this).Operator;
				scopeInputFieldPosition = recordType2.Position(val8.ScopeInputFieldName);
			}
		}
		T val9 = ((RecordProducerBase<T>)(object)this).Operator;
		processScopeNodeNotScopeChildNode = val9.ScopeNodeProcessMode.Equals("ScopeNode", StringComparison.OrdinalIgnoreCase);
		InitializeInSubProducers();
	}

	private bool EvaluateFilterPredicate(string fieldName, int schemaId, out string normalizedFieldName)
	{
		normalizedFieldName = fieldName;
		schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
		IndexSystemField indexField = schemaCatalogLookup.GetIndexField(schemaId, fieldName);
		bool? flag = null;
		if (indexField != null)
		{
			normalizedFieldName = indexField.Name;
			flag = filterPredicate(null, indexField);
		}
		if (flag.HasValue)
		{
			return flag.Value;
		}
		return false;
	}

	private bool EvaluateFilterPredicateWithFulltextEvaluation(string fieldName, int schemaId, out string normalizedFieldName)
	{
		normalizedFieldName = fieldName;
		schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
		IndexSystemField indexField = schemaCatalogLookup.GetIndexField(schemaId, fieldName);
		bool? flag = null;
		if (indexField != null)
		{
			normalizedFieldName = indexField.Name;
			flag = filterPredicate(null, indexField);
		}
		if (!flag.HasValue)
		{
			string text = schemaCatalogLookup.GetFullTextIndexes(schemaId).FirstOrDefault((string fullTextIndex) => string.Compare(fullTextIndex, fieldName, StringComparison.OrdinalIgnoreCase) == 0);
			if (text != null)
			{
				normalizedFieldName = text;
				return true;
			}
			return false;
		}
		return flag.Value;
	}

	protected bool ProcessScope(string scope)
	{
		return scopesEvaluationWrapper.EvaluateBasedOnScopesVisitor(scope);
	}

	protected virtual void InitializeInSubProducers()
	{
	}

	public sealed override void ProcessRecord(IRecord record)
	{
		holder.UpdateFrom(record, ((IFieldTuple)record).Count);
		Stopwatch stopwatch = null;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			stopwatch = new Stopwatch();
			stopwatch.Start();
		}
		T val = ((RecordProducerBase<T>)(object)this).Operator;
		if (val.OperatorMode.Equals("Standalone", StringComparison.OrdinalIgnoreCase))
		{
			ProcessRecordInStandaloneMode();
		}
		else
		{
			PreIteration();
			ProcessRecordInScopeIterationMode();
			PostIteration();
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100) && stopwatch != null)
		{
			stopwatch.Stop();
			ULS.SendTraceTag(5285838u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "Execution time for " + ((object)this).GetType().Name + ": " + stopwatch.ElapsedMilliseconds);
		}
		base.SetNextRecord((IRecord)(object)holder);
	}

	protected virtual void ProcessRecordInStandaloneMode()
	{
	}

	protected virtual void PreIteration()
	{
	}

	protected virtual void PostIteration()
	{
	}

	protected virtual void ProcessRecordInScopeIterationMode()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = null;
		Guid? guid = null;
		Guid guid2 = Guid.Empty;
		string text = null;
		if (!schema)
		{
			hashSet = GetScopesToProcess();
			scopesEvaluationWrapper.UpdateScopes(hashSet);
		}
		else
		{
			guid = GetGuidIdFromRecord(tenantIdFieldName);
			guid2 = GetGuidIdFromRecord(siteCollectionIdFieldName).GetValueOrDefault(Guid.Empty);
			if (!string.IsNullOrEmpty(indexSystemFieldName))
			{
				int num = ((IRecord)holder).Descriptor.Type.Position(indexSystemFieldName);
				if (num < 0)
				{
					throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Can't find field '{0}' specifying which index system to use for schema lookup", new object[1] { indexSystemFieldName }));
				}
				text = ((IStringField)holder[num]).StringValue;
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Field '{0}' didn't specify which index system to use for schema lookup", new object[1] { indexSystemFieldName }));
				}
			}
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
		{
			if (!schema)
			{
				ULSCat msoulscat_SEARCH_Linguistics = ULSCat.msoulscat_SEARCH_Linguistics;
				object[] array = new object[4] { componentName, null, null, null };
				T val = ((RecordProducerBase<T>)(object)this).Operator;
				array[1] = val.Name;
				array[2] = (processAllButSpecifiedScopes ? " scopes not to process: " : "scopesToProcess");
				array[3] = ((hashSet != null) ? string.Join(";", hashSet) : "<null>");
				ULS.SendTraceTag(2168288u, (ULSCatBase)(object)msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: operator: {1} {2}: {3}", array);
			}
			else
			{
				ULS.SendTraceTag(5285839u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Iterating query tree using predicate");
			}
		}
		IUpdateableField obj = holder[queryTreeFieldPosition];
		IUpdateableTreeNodeField val2 = (IUpdateableTreeNodeField)(object)((obj is IUpdateableTreeNodeField) ? obj : null);
		int schemaId = 0;
		if (guid.HasValue)
		{
			schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
			schemaId = schemaCatalogLookup.GetSchemaId(guid.Value, guid2, text);
		}
		if (val2 != null && val2.TreeNode != null)
		{
			TreeNode treeNode = val2.TreeNode;
			bool iterateAllScopeNodes = hashSet != null && hashSet.Count == 0;
			ScopeNodeVisitor scopeNodeVisitor = new ScopeNodeVisitor(iterateAllScopeNodes, ProcessNormalizedScopeSubQueryTree, processScopeNodeNotScopeChildNode, processAllButSpecifiedScopes, treeNode, processScopeNodePredicate, schemaId);
			scopesEvaluationWrapper.UpdateScopeVisitor(scopeNodeVisitor);
			treeNode.Accept((IQueryTreeNodeVisitor)(object)scopeNodeVisitor);
			val2.TreeNode = scopeNodeVisitor.Root;
			scopesEvaluationWrapper.UpdateScopeVisitor(null);
		}
	}

	protected virtual TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		return scopeSubQueryTree;
	}

	protected virtual TreeNode ProcessNormalizedScopeSubQueryTree(TreeNode scopeSubQueryTree, string normalizedScope)
	{
		return ProcessScopeSubQueryTree(scopeSubQueryTree);
	}

	private HashSet<string> GetScopesToProcess()
	{
		T val = ((RecordProducerBase<T>)(object)this).Operator;
		if (val.ScopesProvider.Equals("InputField", StringComparison.OrdinalIgnoreCase))
		{
			IListField<string> val2 = (IListField<string>)(object)holder[scopeInputFieldPosition];
			return new HashSet<string>(val2.List);
		}
		T val3 = ((RecordProducerBase<T>)(object)this).Operator;
		if (val3.ScopesProvider.Equals("Property", StringComparison.OrdinalIgnoreCase))
		{
			T val4 = ((RecordProducerBase<T>)(object)this).Operator;
			return new HashSet<string>(val4.Scopes);
		}
		return new HashSet<string>();
	}

	private Guid? GetGuidIdFromRecord(string idFieldName)
	{
		Guid? result = Guid.Empty;
		if (!string.IsNullOrEmpty(idFieldName))
		{
			int num = ((IRecord)holder).Descriptor.Type.Position(idFieldName);
			IUpdateableField obj = holder[num];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null)
			{
				return val.GuidValue;
			}
		}
		return result;
	}

	private Func<IFieldTuple, IndexSystemField, bool?> CreateFilterPredicate()
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(IndexSystemField), "x");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		AddPropertyMapping(parameterExpression, "Context", dictionary);
		AddPropertyMapping(parameterExpression, "Decimals", dictionary);
		AddPropertyMapping(parameterExpression, "ExtraProperties", dictionary);
		AddPropertyMapping(parameterExpression, "FullTextIndex", dictionary);
		AddPropertyMapping(parameterExpression, "HasMultipleValues", dictionary);
		AddPropertyMapping(parameterExpression, "Indexes", dictionary);
		AddPropertyMapping(parameterExpression, "MaxIndexSize", dictionary);
		AddPropertyMapping(parameterExpression, "MaxResultSize", dictionary);
		AddPropertyMapping(parameterExpression, "MaxNumberOfValues", dictionary);
		AddPropertyMapping(parameterExpression, "Name", dictionary);
		AddPropertyMapping(parameterExpression, "NameNormalized", dictionary);
		AddPropertyMapping(parameterExpression, "NickNameExpansion", dictionary);
		AddPropertyMapping(parameterExpression, "NoWordBreaker", dictionary);
		AddPropertyMapping(parameterExpression, "Pid", dictionary);
		AddPropertyMapping(parameterExpression, "Queryable", dictionary);
		AddPropertyMapping(parameterExpression, "RemoveDuplicates", dictionary);
		AddPropertyMapping(parameterExpression, "RespectPriority", dictionary);
		AddPropertyMapping(parameterExpression, "ResultFallback", dictionary);
		AddPropertyMapping(parameterExpression, "Retrievable", dictionary);
		AddPropertyMapping(parameterExpression, "SchemaId", dictionary);
		AddPropertyMapping(parameterExpression, "Searchable", dictionary);
		AddPropertyMapping(parameterExpression, "Sortable", dictionary);
		AddPropertyMapping(parameterExpression, "TokenNormalization", dictionary);
		AddPropertyMapping(parameterExpression, "Type", dictionary);
		AddPropertyMapping(parameterExpression, "UpdateGroup", dictionary);
		AddPropertyMapping(parameterExpression, "URLNormalization", dictionary);
		AddPropertyMapping(parameterExpression, "UsePronunciationString", dictionary);
		AddPropertyMapping(parameterExpression, "UseAAMapping", dictionary);
		return EvaluatorFunctionBinder.BindFunction<IndexSystemField, bool?>(scopeFilter, context, RecordTypeDescriptors.Create(), parameterExpression, dictionary);
	}

	private static void AddPropertyMapping(ParameterExpression instance, string propertyName, Dictionary<string, object> extraMappings)
	{
		MemberExpression value = Expression.Property(instance, typeof(IndexSystemField).GetProperty(propertyName));
		extraMappings.Add(propertyName, value);
	}
}
