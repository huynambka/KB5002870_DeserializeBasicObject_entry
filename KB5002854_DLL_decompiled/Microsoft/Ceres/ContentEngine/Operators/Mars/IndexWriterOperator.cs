using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.SearchCore.Services.Indexes;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[Operator("IndexWriter", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 0, MaxOutputCount = 0)]
[Serializable]
public class IndexWriterOperator : AbstractWriterOperator<IndexWriterOperator>
{
	[Property(Name = "idField", DisplayName = "Document ID field", Role = "InputFields")]
	public string IdField { get; set; }

	[Property(Name = "noIndexField", DisplayName = "Document noindex field", Role = "InputField")]
	public string NoIndexField { get; set; }

	[Property(Name = "commitInterval", DisplayName = "Commit interval", DefaultValue = "1")]
	public int CommitInterval { get; set; }

	[Property(Name = "indexSystem", DisplayName = "Index system")]
	public string IndexSystem { get; set; }

	[Property(Name = "indexSystemField", DisplayName = "Index System field")]
	public string IndexSystemField { get; set; }

	[Property(Name = "callbackWarningField", DisplayName = "Callback warning field")]
	public string CallbackWarningField { get; set; }

	[Property(Name = "lowLatencyFlagField", DisplayName = "Low Latency flag field")]
	public string LowLatencyFlagField { get; set; }

	[Property(Name = "tenantIdField", DisplayName = "Tenant ID field")]
	public string TenantIdField { get; set; }

	[Property(Name = "siteCollectionIdField", DisplayName = "Site collection ID field")]
	public string SiteCollectionIdField { get; set; }

	[Property(Name = "marsCallbackInfoProperty", DisplayName = "Mars Callback Information Property", Description = "Name of evaluation context properties containing ICallbackInfo objects")]
	public IList<string> MarsCallbackInfoProperties { get; set; }

	[Property(Name = "documentDataField", DisplayName = "The field containing the index document data")]
	public string IndexDocumentField { get; set; }

	[Property(Name = "strictFeedingAffinityIdField", DisplayName = "The field containing the strict feeding affinity id")]
	public string StrictFeedingAffinityIdField { get; set; }

	[Property(Name = "indexType", DisplayName = "The type of the document that is sent to the index.")]
	public OperationIndexType? IndexType { get; set; }

	[Property(Name = "isTraceOperator", DisplayName = "Is Trace Operator Flag")]
	public bool IsTraceOperator { get; set; }

	[Property(Name = "documentSubmittedTracingPointID", DisplayName = "Document Submitted Tracing Point ID")]
	public int DocumentSubmittedTracingPointID { get; set; }

	[Property(Name = "callbackReceievedTracingPointID", DisplayName = "Callback Received Tracing Point ID")]
	public int CallbackReceievedTracingPointID { get; set; }

	[Property(Name = "verboseLoggingTenant", DisplayName = "Tenant marked for verbose logging")]
	public string VerboseLoggingTenant { get; set; }

	public IndexWriterOperator()
	{
		IndexType = (OperationIndexType)0;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (!ValidationUtils.ValidatePropertySet(status, IndexType, "indexType"))
		{
			return;
		}
		OperationIndexType? indexType = IndexType;
		if (((int)indexType.GetValueOrDefault() != 0 || !indexType.HasValue) && (int?)IndexType != 1)
		{
			status.AddError("documentType must be either FastServer or GraphServer");
			return;
		}
		ValidationUtils.ValidatePropertyInRange(status, CommitInterval, 0, int.MaxValue, "commitInterval");
		if (ValidationUtils.ValidatePropertySet(status, IdField, "idField"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, IdField, (ITypeDescriptor[])(object)new ITypeDescriptor[2]
			{
				(ITypeDescriptor)BuiltInTypes.Int32Type,
				(ITypeDescriptor)BuiltInTypes.Int64Type
			}, inputEdges);
		}
		if (!string.IsNullOrEmpty(NoIndexField))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, NoIndexField, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, inputEdges);
		}
		if (IndexSystemField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, IndexSystemField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		}
		if (CallbackWarningField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, CallbackWarningField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.ExceptionType), inputEdges);
		}
		if (LowLatencyFlagField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, LowLatencyFlagField, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, inputEdges);
		}
		if (!string.IsNullOrEmpty(IndexDocumentField))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, IndexDocumentField, (ITypeDescriptor[])(object)new ITypeDescriptor[2]
			{
				(ITypeDescriptor)BuiltInTypes.BlobType,
				(ITypeDescriptor)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BlobType)
			}, inputEdges);
		}
		if (!string.IsNullOrEmpty(StrictFeedingAffinityIdField))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, StrictFeedingAffinityIdField, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		}
		if (IsTraceOperator)
		{
			ValidationUtils.ValidatePropertySet(status, DocumentSubmittedTracingPointID, "documentSubmittedTracingPointID");
			ValidationUtils.ValidatePropertySet(status, CallbackReceievedTracingPointID, "callbackReceievedTracingPointID");
			if (!Enum.IsDefined(typeof(TracePointNames), (short)DocumentSubmittedTracingPointID) || DocumentSubmittedTracingPointID == 0)
			{
				string arg = ((DocumentSubmittedTracingPointID == 0) ? "0 (Default Value)" : string.Concat(DocumentSubmittedTracingPointID));
				status.AddError($"The PointID {arg} is not mapped to a tracing point.");
				DocumentSubmittedTracingPointID = 0;
			}
			if (!Enum.IsDefined(typeof(TracePointNames), (short)CallbackReceievedTracingPointID) || CallbackReceievedTracingPointID == 0)
			{
				string arg2 = ((CallbackReceievedTracingPointID == 0) ? "0 (Default Value)" : string.Concat(CallbackReceievedTracingPointID));
				status.AddError($"The PointID {arg2} is not mapped to a tracing point.");
				CallbackReceievedTracingPointID = 0;
			}
		}
		if (VerboseLoggingTenant != null && !Guid.TryParse(VerboseLoggingTenant, out var _))
		{
			status.AddError($"VerboseLoggingTenant '{VerboseLoggingTenant}' is not a valid GUID");
		}
	}
}
