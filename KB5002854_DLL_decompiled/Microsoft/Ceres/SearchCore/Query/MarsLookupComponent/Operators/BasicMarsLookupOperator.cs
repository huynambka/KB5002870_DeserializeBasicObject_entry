using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Serializable]
public abstract class BasicMarsLookupOperator<T> : TypedOperatorBase<T> where T : BasicMarsLookupOperator<T>
{
	internal const string DefaultClaimSetFieldName = "docacl";

	private bool retainAllFields = true;

	protected int QueryOutputIndex;

	[Property(Name = "queryTreeFieldName", DefaultValue = "Query", Role = "InputField")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", Role = "InputField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "siteCollectionIdFieldName")]
	public string SiteCollectionIdFieldName { get; set; }

	[Property(Name = "indexSystemFieldName")]
	public string IndexSystemFieldName { get; set; }

	[Property(Name = "retainAllFields", DefaultValue = "true")]
	public bool RetainAllFields
	{
		get
		{
			return retainAllFields;
		}
		set
		{
			retainAllFields = value;
		}
	}

	[Property(Name = "retainFields", Role = "InputFields")]
	public IList<string> RetainFields { get; set; }

	[Property(Name = "metadataOutputFieldName", DefaultValue = "Meta")]
	public string MetadataOutputFieldName { get; set; }

	[Property(Name = "queryRecordOutputLabel", Role = "OutputOperatorLabel")]
	public string QueryRecordOutputLabel { get; set; }

	[Property(Name = "generationIdFieldName", Role = "InputField")]
	public string GenerationIdFieldName { get; set; }

	[Property(Name = "timeoutFieldname", Role = "InputField")]
	public string TimeoutFieldName { get; set; }

	[Property(Name = "indexSystemName")]
	public string IndexSystemName { get; set; }

	[Property(Name = "correlationIdFieldName", Role = "InputField")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "claimSetFieldName", Role = "InputField")]
	public string ClaimSetFieldName { get; set; }

	[Property(Name = "claimSetHashFieldName", Role = "InputField")]
	public string ClaimSetHashFieldName { get; set; }

	protected virtual Edge GetQueryInput(IList<Edge> inputEdges)
	{
		return base.SingleInput;
	}

	protected virtual IRecordSetTypeDescriptor ValidateAndTypeQueryOutput(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidateProperties(status, inputEdges);
		if (!RetainAllFields)
		{
			return RetainFieldsDescriptor(inputEdges);
		}
		return RetainAllDescriptor(inputEdges);
	}

	protected void SetQueryOutput(OperatorStatus status, IRecordSetTypeDescriptor descriptor)
	{
		status.SetOutput(QueryOutputIndex, descriptor);
	}

	private IRecordSetTypeDescriptor RetainAllDescriptor(IList<Edge> inputEdges)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		IRecordSetTypeDescriptor recordSetType = GetQueryInput(inputEdges).RecordSetType;
		if (!IsFieldNameSet(MetadataOutputFieldName) || recordSetType.RecordType.Contains(MetadataOutputFieldName))
		{
			return recordSetType;
		}
		return RecordSetTypeDescriptors.Append(recordSetType, (FieldOccurrence[])(object)new FieldOccurrence[1]
		{
			new FieldOccurrence(MetadataOutputFieldName, MarsLookupUtils.MetadataFieldType, recordSetType.RecordType.Count)
		});
	}

	private IRecordSetTypeDescriptor RetainFieldsDescriptor(IList<Edge> inputEdges)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		if (RetainFields == null)
		{
			return GetQueryInput(inputEdges).RecordSetType;
		}
		IRecordTypeDescriptor input = GetQueryInput(inputEdges).RecordSetType.RecordType;
		IEnumerable<FieldOccurrence> enumerable = from field in ((IEnumerable<string>)RetainFields).Where((Func<string, bool>)input.Contains)
			select input[field];
		if (Fields.IsValidFieldName(MetadataOutputFieldName) && !RetainFields.Contains(MetadataOutputFieldName))
		{
			enumerable = enumerable.Concat((IEnumerable<FieldOccurrence>)(object)new FieldOccurrence[1]
			{
				new FieldOccurrence(MetadataOutputFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, -1)
			});
		}
		return RecordSetTypeDescriptors.Create(0, (IEnumerable<FieldOccurrence>)null, enumerable.ToArray());
	}

	protected int GetDefaultSchemaId(ISchemaCatalogLookup schemaLookup)
	{
		if (string.IsNullOrWhiteSpace(IndexSystemName))
		{
			return schemaLookup.GetSchemaId(Guid.Empty, (string)null);
		}
		return schemaLookup.GetSchemaId(IndexSystemName);
	}

	internal string GetIndexSystemName(IRecord record)
	{
		string result = IndexSystemName;
		if (!string.IsNullOrWhiteSpace(IndexSystemFieldName))
		{
			IField obj = record[IndexSystemFieldName];
			IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
			if (val != null && !((IField)val).IsNull())
			{
				result = val.StringValue;
			}
		}
		return result;
	}

	internal Guid GetTenantId(IRecord record)
	{
		if (!string.IsNullOrWhiteSpace(TenantIdFieldName))
		{
			IField obj = record[TenantIdFieldName];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null)
			{
				return val.GuidValue ?? Guid.Empty;
			}
			ULS.SendTraceTag(4030983u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Mars lookup performed with integer tenantId, change to Guid.");
		}
		return Guid.Empty;
	}

	protected virtual void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		Edge queryInput = GetQueryInput(inputEdges);
		ValidateSufficientRoutingConfiguration(TenantIdFieldName, IndexSystemFieldName, IndexSystemName, status);
		ValidateQueryTreeField(QueryTreeFieldName, status, queryInput);
		ValidateIndexSystemName(IndexSystemName, status, queryInput);
		ValidateIndexSystemFieldName(IndexSystemFieldName, status, queryInput);
		ValidateGenerationIdField(GenerationIdFieldName, status, queryInput);
		ValidateRetainFields(status, queryInput);
		ValidatQueryOutput(status, queryInput);
		ValidateTenantIdField(TenantIdFieldName, status, queryInput);
		ValidateSiteCollectionIdField(SiteCollectionIdFieldName, status, queryInput);
		ValidateTimeoutField(TimeoutFieldName, status, queryInput);
		ValidateMetadataField(status, queryInput);
		ValidateCorrelationIdField(CorrelationIdFieldName, status, queryInput);
	}

	internal static void ValidateTimeoutField(string timeoutFieldName, OperatorStatus status, Edge queryInput)
	{
		if (IsFieldNameSet(timeoutFieldName))
		{
			FieldOccurrence val = queryInput.RecordSetType.RecordType[timeoutFieldName];
			if (val == null || val.Position < 0)
			{
				status.AddWarning("Timeout field specified but not present in the input record.", timeoutFieldName);
			}
			else if ((object)val.Type != (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type && (object)val.Type != (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type)
			{
				status.AddError("Timeout field should be of an integer datatype.", timeoutFieldName);
			}
		}
	}

	protected static bool IsFieldNameSet(string fieldName)
	{
		return Fields.IsFieldNameSet(fieldName);
	}

	internal static void ValidateIndexSystemName(string indexSystemName, OperatorStatus status, Edge queryInput)
	{
		if (indexSystemName != null && !MarsLookupOperatorSource.GetSchemaLookup().GetIndexSystems().Contains(indexSystemName))
		{
			status.AddError("The index system specified does not exist.", "IndexSystemName");
		}
	}

	internal static void ValidateGenerationIdField(string generationIdFieldName, OperatorStatus status, Edge queryInput)
	{
		if (IsFieldNameSet(generationIdFieldName))
		{
			ValidateInputField(status, generationIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type, "The specified GenerationIdFieldName must exist in the input", string.Format(CultureInfo.InvariantCulture, "The GenerationId field must be of type {0}", new object[1] { BuiltInTypes.Int64Type }));
		}
	}

	internal static void ValidateQueryTreeField(string queryTreeFieldName, OperatorStatus status, Edge queryInput)
	{
		if (!IsFieldNameSet(queryTreeFieldName))
		{
			status.AddError("No field name for the query tree given.");
			return;
		}
		ValidateInputField(status, queryTreeFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => x == MarsLookupUtils.QueryTreeFieldType, "The query tree field must exist in the input.", $"The query tree field must be of the type: {MarsLookupUtils.QueryTreeFieldType}");
	}

	private void ValidateRetainFields(OperatorStatus status, Edge queryInput)
	{
		if (RetainAllFields)
		{
			return;
		}
		if (RetainFields == null)
		{
			status.AddError("If retainAllFields is null, retainFields need to be set.", "RetainFields");
		}
		if (RetainFields == null)
		{
			return;
		}
		foreach (string item in RetainFields.Where((string f) => !queryInput.RecordSetType.RecordType.Contains(f)))
		{
			status.AddError("All fields in the RetainFields property must exist in the input " + item + " does not exist.", "RetainFields", queryInput.Source);
		}
	}

	private void ValidatQueryOutput(OperatorStatus status, Edge queryInput)
	{
		if (QueryRecordOutputLabel == null)
		{
			status.AddError("A query output label must be specified.", "QueryRecordOutputLabel");
			QueryOutputIndex = 0;
			return;
		}
		QueryOutputIndex = MarsLookupUtils.GetOutput(QueryRecordOutputLabel, out var found, base.Outputs);
		if (!found)
		{
			status.AddError("Unable to locate query output.", "QueryRecordOutputLabel");
		}
	}

	internal static void ValidateInputField(OperatorStatus status, string fieldName, IRecordSetTypeDescriptor input, Predicate<ITypeDescriptor> preds, string errorFieldDoesNotExist, string errorFieldOfWrongType)
	{
		if (!input.RecordType.Contains(fieldName))
		{
			status.AddError(errorFieldDoesNotExist, fieldName);
		}
		else if (!preds(input.RecordType[fieldName].Type))
		{
			status.AddError(errorFieldOfWrongType, fieldName);
		}
	}

	internal static void ValidateInputField(OperatorStatus status, string fieldName, IRecordSetTypeDescriptor input, string bucketFieldName, Predicate<ITypeDescriptor> preds, string errorFieldDoesNotExist, string errorFieldOfWrongType)
	{
		if (!input.RecordType.Contains(fieldName))
		{
			if (MarsLookupUtils.ResolvePropertyBagField(bucketFieldName, fieldName, out var typeDescriptor, out var fieldName2))
			{
				if (!preds(typeDescriptor))
				{
					status.AddError(errorFieldOfWrongType, fieldName2);
				}
			}
			else
			{
				status.AddError(errorFieldDoesNotExist, fieldName);
			}
		}
		else if (!preds(input.RecordType[fieldName].Type))
		{
			status.AddError(errorFieldOfWrongType, fieldName);
		}
	}

	internal static void ValidateSufficientRoutingConfiguration(string tenantIdFieldName, string indexSystemFieldName, string indexSystemName, OperatorStatus status)
	{
		if (!IsFieldNameSet(tenantIdFieldName) && !IsFieldNameSet(indexSystemFieldName) && string.IsNullOrWhiteSpace(indexSystemName))
		{
			status.AddError("A tenant Id field name or a index system name must be specified.", "TenantIdFieldName");
		}
	}

	internal static void ValidateTenantIdField(string tenantIdFieldName, OperatorStatus status, Edge queryInput)
	{
		if (IsFieldNameSet(tenantIdFieldName))
		{
			ValidateInputField(status, tenantIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => x == MarsLookupUtils.TenantIdFieldType || (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type, "The tenant id field must exist in the input.", $"The tenant id field must be of the type: {MarsLookupUtils.TenantIdFieldType}");
		}
	}

	internal static void ValidateIndexSystemFieldName(string indexSystemFieldName, OperatorStatus status, Edge queryinput)
	{
		if (IsFieldNameSet(indexSystemFieldName))
		{
			ValidateInputField(status, indexSystemFieldName, queryinput.RecordSetType, (ITypeDescriptor x) => x == MarsLookupUtils.IndexSystemNameFieldType, "The specified index system field name does not exist.", $"The index system field must be of the type: {MarsLookupUtils.IndexSystemNameFieldType}");
		}
	}

	internal static void ValidateSiteCollectionIdField(string siteColletionIdFieldName, OperatorStatus status, Edge queryInput)
	{
		if (siteColletionIdFieldName != null)
		{
			ValidateInputField(status, siteColletionIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => x == MarsLookupUtils.SiteCollectionIdFieldType, "The site collection id field must exist in the input.", "The site collection id field must be of the type: " + MarsLookupUtils.SiteCollectionIdFieldType);
		}
	}

	private void ValidateMetadataField(OperatorStatus status, Edge queryInput)
	{
		if (MetadataOutputFieldName != null)
		{
			IRecordTypeDescriptor recordType = queryInput.RecordSetType.RecordType;
			if ((RetainAllFields || (RetainFields != null && RetainFields.Contains(MetadataOutputFieldName) && recordType.Contains(MetadataOutputFieldName))) && recordType.Contains(MetadataOutputFieldName) && recordType[MetadataOutputFieldName].Type != MarsLookupUtils.MetadataFieldType)
			{
				string message = $"Metadata field {MetadataOutputFieldName} exists in the input record, but it's not of the type: {MarsLookupUtils.MetadataFieldType}";
				status.AddError(message, "MetadataOutputFieldName", queryInput.Source);
			}
		}
	}

	internal static void ValidateCorrelationIdField(string correlationIdFieldName, OperatorStatus status, Edge queryInput)
	{
		if (IsFieldNameSet(correlationIdFieldName))
		{
			ValidateInputField(status, correlationIdFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.GuidType, $"CorrelationId field with name {correlationIdFieldName} does not exist in input", $"CorrelationId field with name {correlationIdFieldName} has the wrong field type. Expected {BuiltInTypes.GuidType}");
		}
	}

	internal static void ValidateClaimSetField(string claimSetFieldName, OperatorStatus status, Edge queryInput)
	{
		if (IsFieldNameSet(claimSetFieldName))
		{
			ValidateInputField(status, claimSetFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType, string.Format(CultureInfo.InvariantCulture, "Security field with name {0} does not exist in input", new object[1] { claimSetFieldName }), string.Format(CultureInfo.InvariantCulture, "Security field with name {0} has the wrong field type. Expected {1}", new object[2]
			{
				claimSetFieldName,
				BuiltInTypes.StringType
			}));
		}
	}
}
