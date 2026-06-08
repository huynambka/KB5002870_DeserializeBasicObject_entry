using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Optimizer;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class FetchOperator : BaseOperator, IProvidesDataTable, IJoinOrderOptimization, IRowRequery, IRestrictionOptimizations
{
	internal struct SourceFieldDescription : TranslationContext.IFieldInfo, ICustomSerializable
	{
		private FieldDescription m_fieldDescription;

		public FieldDescription FieldDescription => m_fieldDescription;

		public SPFieldType SPFieldType { get; private set; }

		public string SPInternalName { get; private set; }

		public string FieldDisplayName { get; private set; }

		public void InitFromSchemaField(SchemaField schemaField, string qualifiedName, string entityName)
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Invalid comparison between Unknown and I4
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			m_fieldDescription.Name = qualifiedName;
			m_fieldDescription.Type = DataUtilities.GetTypeFromSchemaField(schemaField);
			m_fieldDescription.IsKey = schemaField.IsKey;
			m_fieldDescription.IsUpdatable = schemaField.Updatable;
			m_fieldDescription.IsMultiValuedString = (int)schemaField.Type == 15;
			m_fieldDescription.SchemaField = schemaField;
			m_fieldDescription.OriginatingEntityName = entityName;
			SPFieldType = DataUtilities.GetEvaluatedSPFieldTypeFromSchemaField(schemaField);
			SPInternalName = schemaField.SPInternalName;
			FieldDisplayName = schemaField.DisplayName;
		}

		public void Serialize(CustomBinaryWriter writer)
		{
			writer.Write(m_fieldDescription.Name);
			writer.Write(m_fieldDescription.OriginatingEntityName);
			writer.WriteObject(m_fieldDescription.PeekOriginalSchemaField());
		}

		public void Deserialize(CustomBinaryReader reader)
		{
			string qualifiedName = reader.ReadString();
			string entityName = reader.ReadString();
			SchemaField schemaField = (SchemaField)reader.ReadObject();
			InitFromSchemaField(schemaField, qualifiedName, entityName);
		}
	}

	internal struct UnprojectedSourceFieldDescription : TranslationContext.IFieldInfo, ICustomSerializable
	{
		public string DisplayName { get; set; }

		public SPFieldType SPFieldType { get; set; }

		public string SPInternalName { get; set; }

		public void InitFromSchemaField(SchemaField schemaField, string displayName)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			DisplayName = displayName;
			SPFieldType = DataUtilities.GetEvaluatedSPFieldTypeFromSchemaField(schemaField);
			SPInternalName = schemaField.SPInternalName;
		}

		public void Serialize(CustomBinaryWriter writer)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected I4, but got Unknown
			writer.Write(DisplayName);
			writer.Write((int)SPFieldType);
			writer.Write(SPInternalName);
		}

		public void Deserialize(CustomBinaryReader reader)
		{
			DisplayName = reader.ReadString();
			SPFieldType = (SPFieldType)reader.ReadInt32();
			SPInternalName = reader.ReadString();
		}
	}

	private class FieldTracer
	{
		private const int DefaultFieldListLength = 120;

		private SourceFieldDescription[] m_fields;

		public FieldTracer(SourceFieldDescription[] fields)
		{
			m_fields = fields;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(120);
			bool flag = true;
			stringBuilder.Append("{");
			SourceFieldDescription[] fields = m_fields;
			foreach (SourceFieldDescription sourceFieldDescription in fields)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				flag = false;
				stringBuilder.Append(sourceFieldDescription.SPInternalName);
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}

	private class CalcColExpressionResolver : QueryReferenceResolver
	{
		private IDictionary<string, string> m_fieldLookup;

		public CalcColExpressionResolver(MetaDataCache metadataCache, string listName, string aliasName)
		{
			SchemaFields fields = metadataCache[listName].Fields;
			m_fieldLookup = fields.ToDictionary((SchemaField field) => field.SPInternalName, (SchemaField field) => QueryUtilities.QualifyField(aliasName, field.DisplayName), QueryReferenceComparer.Default);
		}

		protected override string ResolveCore(string fieldName)
		{
			if (m_fieldLookup.TryGetValue(fieldName, out var value))
			{
				return value;
			}
			ULS.SendTraceTag(1719171123u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.High, "Could not resolve reference to field '{0}'.", fieldName);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
		}
	}

	private string m_entityName;

	private string m_alias;

	private Guid m_listGuid;

	private string m_camlRestriction;

	private SourceFieldDescription[] m_requestedFields;

	private ExpressionContainer m_restrictionExpression;

	private bool m_doNotSourceQualifyFields;

	private UnprojectedSourceFieldDescription[] m_unprojectedFieldDescriptions;

	public override IEnumerable<string> ProvidedSourceNames
	{
		get
		{
			yield return m_alias;
		}
	}

	public override IEnumerable<BaseOperator> ChildOperators
	{
		get
		{
			yield break;
		}
	}

	public override bool NeedsDynamicOptimizations
	{
		get
		{
			if (m_restrictionExpression != null)
			{
				return m_restrictionExpression.HasDynamicDependencies;
			}
			return false;
		}
	}

	public FetchOperator(string entityName, string alias, Guid listGuid)
	{
		m_entityName = entityName;
		m_alias = alias;
		m_listGuid = listGuid;
	}

	public override IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext)
	{
		DataTable dataTable2;
		DataTable dataTable = (dataTable2 = FetchData(executionContext, branchContext));
		using (dataTable2)
		{
			foreach (DataRow row in dataTable.Rows)
			{
				yield return row.ItemArray;
			}
		}
	}

	public override void PushRequestedFieldsToSource(MetaDataCache metaDataCache, IDictionary<string, QueryObjectParameter> parameters, HashSet<string> requestedFields)
	{
		SourceFieldDescription[] array = new SourceFieldDescription[requestedFields.Count];
		IObjectMetaData objectMetaData = metaDataCache[m_entityName];
		int num = 0;
		foreach (string requestedField in requestedFields)
		{
			if (!QueryUtilities.ParseField(requestedField, out var _, out var fieldName))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
			}
			SchemaField schemaField = objectMetaData.Fields.FindByDisplayName(fieldName);
			if (schemaField == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
			}
			if (schemaField.IsKey)
			{
				_ = schemaField.DisplayName;
			}
			array[num++].InitFromSchemaField(schemaField, CanonicalizeFieldName(schemaField.DisplayName), m_entityName);
		}
		m_requestedFields = array;
		InitUnprojectedRestrictionDependencies(metaDataCache, requestedFields);
	}

	public override StaticMetrics GetStaticMetrics()
	{
		StaticMetrics staticMetrics = new StaticMetrics();
		staticMetrics.TotalSources = 1;
		staticMetrics.MostOutputsPerSource = m_requestedFields.Length;
		return staticMetrics;
	}

	public DataTable GetDataTable(ExecutionContext executionContext, BranchContext branchContext)
	{
		DataTable dataTable = FetchData(executionContext, branchContext);
		if (!m_doNotSourceQualifyFields)
		{
			foreach (DataColumn column in dataTable.Columns)
			{
				column.ColumnName = CanonicalizeFieldName(column.ColumnName);
			}
		}
		string name = m_requestedFields.FirstOrDefault((SourceFieldDescription sourceField) => sourceField.FieldDescription.IsKey).FieldDescription.Name;
		if (name != null)
		{
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[name] };
		}
		return dataTable;
	}

	public override void Serialize(CustomBinaryWriter writer)
	{
		base.SerializeCore(writer);
		writer.Write(m_entityName);
		writer.Write(m_alias);
		writer.Write(m_listGuid);
		writer.Write(m_camlRestriction);
		writer.WriteObject(m_requestedFields);
		writer.WriteObject(m_restrictionExpression);
		writer.Write(m_doNotSourceQualifyFields);
		writer.WriteObject(m_unprojectedFieldDescriptions);
	}

	public override void Deserialize(CustomBinaryReader reader)
	{
		base.DeserializeCore(reader);
		m_entityName = reader.ReadString();
		m_alias = reader.ReadString();
		m_listGuid = reader.ReadGuid();
		m_camlRestriction = reader.ReadString();
		m_requestedFields = (SourceFieldDescription[])reader.ReadObject();
		m_restrictionExpression = (ExpressionContainer)reader.ReadObject();
		m_doNotSourceQualifyFields = reader.ReadBoolean();
		m_unprojectedFieldDescriptions = (UnprojectedSourceFieldDescription[])reader.ReadObject();
	}

	protected override FieldDescription[] BuildProvidedFields()
	{
		if (m_requestedFields == null)
		{
			ULS.SendTraceTag(1681422946u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "FetchOperator cannot provide output fields until PushRequestedFieldsToSource has been called.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		return m_requestedFields.Select((SourceFieldDescription sourceFieldDescription) => sourceFieldDescription.FieldDescription).ToArray();
	}

	private DataTable FetchData(ExecutionContext executionContext, BranchContext branchContext)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (RestrictionOptimizationHelper.IsExpressionAlwaysFalse(m_restrictionExpression))
		{
			ULS.SendTraceTag(1651193959u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Optimizing away data fetch because a restriction always evaluates to false.");
			return MakeEmptyDataTable(executionContext);
		}
		string text = m_camlRestriction;
		SourceFieldDescription[] requestedFields = m_requestedFields;
		for (int i = 0; i < requestedFields.Length; i++)
		{
			SourceFieldDescription sourceFieldDescription = requestedFields[i];
			string fieldName = QueryUtilities.QualifyField(m_alias, sourceFieldDescription.FieldDisplayName);
			if (branchContext.TryGetSemiJoinValueList(fieldName, out var semJoinValueList))
			{
				bool maxValuesExceeded;
				string camlString = semJoinValueList.GetCamlString(sourceFieldDescription.SPInternalName, sourceFieldDescription.SPFieldType, out maxValuesExceeded);
				if (camlString == null && !maxValuesExceeded)
				{
					return MakeEmptyDataTable(executionContext);
				}
				ULS.SendTraceTag(1681274979u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator.GetData: Generating dynamic join restriction on field '{0}': {1}", sourceFieldDescription.SPInternalName, camlString);
				text = Caml.AndClause(text, camlString);
			}
		}
		ULS.SendTraceTag(1684960563u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator.GetData: Executing data fetch on list '{0}' for fields '{1}' with restriction: {2}", m_entityName, new FieldTracer(m_requestedFields), text);
		DataTable data = executionContext.DataAccessLayer.GetData(m_listGuid, m_requestedFields.Select((SourceFieldDescription sourceField) => sourceField.FieldDisplayName), Caml.WhereClause(text));
		VerifyRuntimeThrottle(data, executionContext);
		return data;
	}

	private DataTable MakeEmptyDataTable(ExecutionContext context)
	{
		DataTable dataTable = new DataTable(m_alias);
		dataTable.Locale = context.DataAccessLayer.CollationLocale;
		SourceFieldDescription[] requestedFields = m_requestedFields;
		for (int i = 0; i < requestedFields.Length; i++)
		{
			SourceFieldDescription sourceFieldDescription = requestedFields[i];
			dataTable.Columns.Add(sourceFieldDescription.FieldDisplayName, sourceFieldDescription.FieldDescription.Type);
		}
		return dataTable;
	}

	private string CanonicalizeFieldName(string originalName)
	{
		return m_alias + "." + originalName;
	}

	private void VerifyRuntimeThrottle(DataTable dataTable, ExecutionContext context)
	{
		int maxRowsPerSource = context.MaxRowsPerSource;
		if (dataTable.Rows.Count > maxRowsPerSource)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleMaxRowsPerSourceExceeded, maxRowsPerSource, m_entityName);
		}
	}

	public override RestrictionQuality GetRestrictionQuality()
	{
		if (ExpressionContainer.IsNullOrEmpty(m_restrictionExpression))
		{
			return RestrictionQuality.Unrestricted;
		}
		return RestrictionQuality.GeneralRestriction;
	}

	public override void OptimizeJoinOrders()
	{
	}

	private void ExtractCalculatedColumns(out IList<SourceFieldDescription> calculatedSourceFields)
	{
		calculatedSourceFields = new List<SourceFieldDescription>();
		SourceFieldDescription[] requestedFields = m_requestedFields;
		for (int i = 0; i < requestedFields.Length; i++)
		{
			SourceFieldDescription item = requestedFields[i];
			if (item.FieldDescription.PeekOriginalSchemaField().CalculatedFormula != null)
			{
				calculatedSourceFields.Add(item);
			}
		}
	}

	private BaseOperator PromoteCalculatedColumns(MetaDataCache metadataCache)
	{
		IList<SourceFieldDescription> calculatedSourceFields = null;
		ExtractCalculatedColumns(out calculatedSourceFields);
		if (calculatedSourceFields == null || calculatedSourceFields.Count == 0)
		{
			return this;
		}
		CalcColExpressionResolver referenceResolver = new CalcColExpressionResolver(metadataCache, m_entityName, m_alias);
		FetchOperator childOperator = new FetchOperator(m_entityName, m_alias, m_listGuid);
		ExtendOperator extendOperator = new ExtendOperator(calculatedSourceFields.Count);
		foreach (SourceFieldDescription item in calculatedSourceFields)
		{
			string calculatedFormula = item.FieldDescription.PeekOriginalSchemaField().CalculatedFormula;
			QueryExpression queryExpression = new QueryExpression(calculatedFormula);
			AbstractSyntaxTreeNode astExpression = queryExpression.AstExpression;
			QueryUtilities.ResolveAstReferences(referenceResolver, astExpression);
			queryExpression.AstExpression = astExpression;
			extendOperator.Add(item.FieldDescription.Name, queryExpression);
		}
		ProjectOperator projectOperator = new ProjectOperator(null, m_requestedFields.Length);
		SourceFieldDescription[] requestedFields = m_requestedFields;
		for (int i = 0; i < requestedFields.Length; i++)
		{
			SourceFieldDescription sourceFieldDescription = requestedFields[i];
			projectOperator.AddOutput(sourceFieldDescription.FieldDescription.Name, sourceFieldDescription.FieldDescription.Name, hidden: false, isExplicitlyAliased: false);
		}
		extendOperator.ChildOperator = childOperator;
		projectOperator.ChildOperator = extendOperator;
		projectOperator.PushRequestedFieldsToSource(metadataCache, new Dictionary<string, QueryObjectParameter>(), null);
		return projectOperator;
	}

	public override BaseOperator PrepareForRequery(MetaDataCache metadataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns)
	{
		if (promoteCalculatedColumns)
		{
			BaseOperator baseOperator = PromoteCalculatedColumns(metadataCache);
			return baseOperator.PrepareForRequery(metadataCache, primaryKeyName, whatIfValues, promoteCalculatedColumns: false);
		}
		BaseOperator baseOperator2 = new FetchOperator(m_entityName, m_alias, m_listGuid);
		if (whatIfValues != null && whatIfValues.Count > 0)
		{
			ExtendOperator extendOperator = new ExtendOperator(whatIfValues.Count);
			ProjectOperator projectOperator = new ProjectOperator(null, base.ProvidedFields.Length - whatIfValues.Count);
			HashSet<string> hashSet = new HashSet<string>();
			int num = 0;
			FieldDescription[] providedFields = base.ProvidedFields;
			for (int i = 0; i < providedFields.Length; i++)
			{
				FieldDescription fieldDescription = providedFields[i];
				if (whatIfValues.TryGetValue(fieldDescription.Name, out var value))
				{
					extendOperator.Add(fieldDescription.Name, new QueryExpression(new AbstractSyntaxTreeNode(null, value)), fieldDescription.Type);
					num++;
				}
				else
				{
					projectOperator.AddOutput(fieldDescription.Name, fieldDescription.Name, hidden: false, isExplicitlyAliased: false);
				}
				hashSet.Add(fieldDescription.Name);
			}
			if (num == 0)
			{
				baseOperator2.PushRequestedFieldsToSource(metadataCache, new Dictionary<string, QueryObjectParameter>(), hashSet);
				return baseOperator2;
			}
			extendOperator.ChildOperator = projectOperator;
			projectOperator.ChildOperator = baseOperator2;
			baseOperator2 = extendOperator;
			extendOperator.PushRequestedFieldsToSource(metadataCache, new Dictionary<string, QueryObjectParameter>(), hashSet);
		}
		return baseOperator2;
	}

	public override IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field)
	{
		BaseOperator baseOperator = PromoteCalculatedColumns(metaDataCache);
		if (baseOperator == this)
		{
			return Enumerable.Repeat(field, 1);
		}
		return baseOperator.GetDependentFields(metaDataCache, field);
	}

	public override void PerformStaticOptimizations(PlanCompilationContext compliationContext)
	{
		if (!ExpressionContainer.IsNullOrEmpty(m_restrictionExpression))
		{
			ULS.SendTraceTag(1731557730u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator: Beginning compile-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_restrictionExpression));
			AbstractSyntaxTreeNode astExpression = m_restrictionExpression.AstExpression;
			RestrictionOptimizationHelper.PreExecuteStaticBranches(compliationContext, astExpression, out var _, out var hasDynamicDependencies);
			m_restrictionExpression = new ExpressionContainer(astExpression);
			m_restrictionExpression.HasDynamicDependencies = hasDynamicDependencies;
			ULS.SendTraceTag(1731557731u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator: Finished compile-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_restrictionExpression));
		}
	}

	public override void PerformDynamicOptimizations(ExecutionContext executionContext)
	{
		if (!ExpressionContainer.IsNullOrEmpty(m_restrictionExpression) && m_restrictionExpression.HasDynamicDependencies)
		{
			ULS.SendTraceTag(1731557732u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator: Beginning execution-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_restrictionExpression));
			AbstractSyntaxTreeNode astExpression = m_restrictionExpression.AstExpression;
			IEnumerable<string> fieldNames = base.ProvidedFields.Select((FieldDescription field) => field.Name);
			RestrictionOptimizationHelper.PreExecuteDynamicBranches(executionContext.QueryParameters, astExpression, fieldNames, executionContext.DataAccessLayer.CollationLocale.LCID, executionContext.WebCurrentUser, out var _);
			m_restrictionExpression = new ExpressionContainer(astExpression);
			ULS.SendTraceTag(1731557733u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator: Finished execution-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_restrictionExpression));
		}
	}

	public override BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		bool flag = false;
		if (m_restrictionExpression == null)
		{
			m_restrictionExpression = new ExpressionContainer();
		}
		LinkedList<AbstractSyntaxTreeNode> linkedList = new LinkedList<AbstractSyntaxTreeNode>();
		IDictionary<string, TranslationContext.IFieldInfo> fieldInfoMap = null;
		if (astNodes.Count > 0)
		{
			fieldInfoMap = CreateFieldInfoMap();
			if (!m_restrictionExpression.IsEmpty)
			{
				WalkAndPushTypeToNode(m_restrictionExpression.AstExpression, fieldInfoMap);
			}
			foreach (AbstractSyntaxTreeNode astNode in astNodes)
			{
				WalkAndPushTypeToNode(astNode, fieldInfoMap);
				if (astNode.IsCamlNode())
				{
					m_restrictionExpression.AppendAndSeparatedExpression(astNode);
					flag = true;
				}
				else
				{
					linkedList.AddLast(astNode);
				}
			}
		}
		if (flag)
		{
			if (m_restrictionExpression.AstExpression.IsCamlNode())
			{
				m_camlRestriction = null;
				if (!m_restrictionExpression.HasStaticValue)
				{
					ULS.SendTraceTag(1718579510u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator.PushRestrictionsToSource: Try to translate expression '{0}'.", m_restrictionExpression.Expression);
					m_camlRestriction = AstTranslation.TranslateToCaml(m_restrictionExpression.AstExpression, fieldInfoMap);
					ULS.SendTraceTag(1718579511u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator.PushRestrictionsToSource: Translated expression to CAML '{0}'.", m_camlRestriction);
				}
			}
			else
			{
				linkedList.AddLast(m_restrictionExpression.AstExpression);
			}
		}
		return CreateNewRestrictParentIfNeeded(linkedList);
	}

	private void WalkAndPushTypeToNode(AbstractSyntaxTreeNode astNode, IDictionary<string, TranslationContext.IFieldInfo> fieldInfoMap)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		switch (astNode.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Variable:
		case AbstractSyntaxTreeNode.AstOperation.Property:
			if (astNode.ValueTypeInformation == AstValueTypeInformation.Undefined)
			{
				string text = astNode.Value.ToString();
				if (m_doNotSourceQualifyFields)
				{
					string text2 = text;
				}
				else
				{
					QueryUtilities.ParseField(text, out var _, out var _);
				}
				if (fieldInfoMap.ContainsKey(text))
				{
					astNode.ValueTypeInformation = QueryUtilities.GetAstValueTypeFromSPFieldType(fieldInfoMap[text].SPFieldType);
					return;
				}
				ULS.SendTraceTag(1698066041u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "FetchOperator.WalkAndPushTypeToNode: Cannot find field reference '{0}'.", text);
			}
			return;
		case AbstractSyntaxTreeNode.AstOperation.Value:
			return;
		}
		foreach (AbstractSyntaxTreeNode item in QueryUtilities.AstNodeChildrenWrapper(astNode))
		{
			WalkAndPushTypeToNode(item, fieldInfoMap);
		}
	}

	private void InitUnprojectedRestrictionDependencies(MetaDataCache metaData, HashSet<string> projectedFields)
	{
		if (ExpressionContainer.IsNullOrEmpty(m_restrictionExpression))
		{
			return;
		}
		LinkedList<UnprojectedSourceFieldDescription> linkedList = new LinkedList<UnprojectedSourceFieldDescription>();
		IObjectMetaData objectMetaData = metaData[m_entityName];
		foreach (string key in m_restrictionExpression.AstExpression.VariableNames.Keys)
		{
			if (!projectedFields.Contains(key))
			{
				if (!QueryUtilities.ParseField(key, out var _, out var fieldName))
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
				}
				SchemaField schemaField = objectMetaData.Fields.FindByDisplayName(fieldName);
				UnprojectedSourceFieldDescription value = default(UnprojectedSourceFieldDescription);
				value.InitFromSchemaField(schemaField, CanonicalizeFieldName(fieldName));
				linkedList.AddLast(value);
			}
		}
		if (linkedList.Count > 0)
		{
			m_unprojectedFieldDescriptions = linkedList.ToArray();
		}
	}

	private IDictionary<string, TranslationContext.IFieldInfo> CreateFieldInfoMap()
	{
		int num = m_requestedFields.Length;
		if (m_unprojectedFieldDescriptions != null)
		{
			num += m_unprojectedFieldDescriptions.Length;
		}
		IDictionary<string, TranslationContext.IFieldInfo> dictionary = new Dictionary<string, TranslationContext.IFieldInfo>(num);
		SourceFieldDescription[] requestedFields = m_requestedFields;
		for (int i = 0; i < requestedFields.Length; i++)
		{
			SourceFieldDescription sourceFieldDescription = requestedFields[i];
			dictionary.Add(sourceFieldDescription.FieldDescription.Name, sourceFieldDescription);
		}
		if (m_unprojectedFieldDescriptions != null)
		{
			UnprojectedSourceFieldDescription[] unprojectedFieldDescriptions = m_unprojectedFieldDescriptions;
			for (int j = 0; j < unprojectedFieldDescriptions.Length; j++)
			{
				UnprojectedSourceFieldDescription unprojectedSourceFieldDescription = unprojectedFieldDescriptions[j];
				dictionary.Add(unprojectedSourceFieldDescription.DisplayName, unprojectedSourceFieldDescription);
			}
		}
		return dictionary;
	}
}
