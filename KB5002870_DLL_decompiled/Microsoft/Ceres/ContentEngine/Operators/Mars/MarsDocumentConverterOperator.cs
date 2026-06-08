using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[Operator("MarsDocumentConverter", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public class MarsDocumentConverterOperator : TypedOperatorBase<MarsDocumentConverterOperator>, ITransformationBasedOperator
{
	private const int DefaultMaxUniqueTokensPerField = 1000000;

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "idField", DisplayName = "Document ID field", Role = "InputFields")]
	public string IdField { get; set; }

	[Property(Name = "managedPropertyBuckets", DisplayName = "Bucket fields with managed properties", Role = "InputFields")]
	public IList<string> ManagedPropertyBuckets { get; set; }

	[Property(Name = "crawledPropertyBuckets", DisplayName = "Bucket fields with crawled properties", Role = "InputFields")]
	public IList<string> CrawledPropertyBuckets { get; set; }

	[Property(Name = "managedPropertiesListName", DisplayName = "Name of the managed property with a list of all managed properties in the document")]
	public string ManagedPropertiesListName { get; set; }

	[Property(Name = "defaultMaxIndexSize", DisplayName = "Max size of indexed fields")]
	public int DefaultMaxIndexSize { get; set; }

	[Property(Name = "defaultMaxResultSize", DisplayName = "Max size of docsum fields")]
	public int DefaultMaxResultSize { get; set; }

	[Property(Name = "indexSystem", DisplayName = "Index system")]
	public string IndexSystem { get; set; }

	[Property(Name = "indexSystemField", DisplayName = "Index System field")]
	public string IndexSystemField { get; set; }

	[Property(Name = "noIndexField", DisplayName = "Document noindex field", Role = "InputField")]
	public string NoIndexField { get; set; }

	[Property(Name = "tenantIdField", DisplayName = "Tenant ID field")]
	public string TenantIdField { get; set; }

	[Property(Name = "siteCollectionIdField", DisplayName = "Site collection ID field")]
	public string SiteCollectionIdField { get; set; }

	[Property(Name = "managedPropertiesInfoField", DisplayName = "Managed properties info field")]
	public string ManagedPropertiesInfoField { get; set; }

	[Property(Name = "truncatedFlagField", DisplayName = "Truncated flag field")]
	public string TruncatedFlagField { get; set; }

	[Property(Name = "errorCodeField", DisplayName = "Error code field")]
	public string ErrorCodeField { get; set; }

	[Property(Name = "truncatedErrorCode", DisplayName = "Error code value")]
	public int TruncatedErrorCode { get; set; }

	[Property(Name = "errorTagsField", DisplayName = "Error tags field")]
	public string ErrorTagsField { get; set; }

	[Property(Name = "errorPropertiesField", DisplayName = "Error properties field")]
	public string ErrorPropertiesField { get; set; }

	[Property(Name = "callbackWarningField", DisplayName = "Callback warning field")]
	public string CallbackWarningField { get; set; }

	[Property(Name = "documentDataField", DisplayName = "The field containing the index document data")]
	public string IndexDocumentField { get; set; }

	[Property(Name = "maxUniqueTokensPerField", DisplayName = "Max number of unique tokens per field before truncation")]
	public int MaxUniqueTokensPerField { get; set; }

	[Property(Name = "clearOnTruncationFields", DisplayName = "Clear the field completely on truncation")]
	public IList<string> ClearOnTruncationFields { get; set; }

	public MarsDocumentConverterOperator()
	{
		DefaultMaxIndexSize = 524288;
		DefaultMaxResultSize = 16384;
		MaxUniqueTokensPerField = 1000000;
		IndexDocumentField = "indexDocument";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!ValidationUtils.ValidateInputExists(status, inputEdges) || !ValidationUtils.ValidatePropertySet(status, IndexDocumentField, "IndexDocumentField"))
		{
			return;
		}
		if (ValidationUtils.ValidatePropertySet(status, IdField, "idField"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, IdField, (ITypeDescriptor[])(object)new ITypeDescriptor[2]
			{
				(ITypeDescriptor)BuiltInTypes.Int32Type,
				(ITypeDescriptor)BuiltInTypes.Int64Type
			}, inputEdges);
		}
		if (TenantIdField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdField, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		}
		if (IndexSystemField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, IndexSystemField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		}
		if (SiteCollectionIdField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, SiteCollectionIdField, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		}
		if (ManagedPropertiesInfoField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, ManagedPropertiesInfoField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)ManagedPropertyType.Singleton), inputEdges);
		}
		if (TruncatedFlagField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, TruncatedFlagField, (ITypeDescriptor)(object)BuiltInTypes.BooleanType, inputEdges);
		}
		if (ErrorCodeField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, ErrorCodeField, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		}
		if (ErrorTagsField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, ErrorTagsField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		}
		if (ErrorPropertiesField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, ErrorPropertiesField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		}
		if (CallbackWarningField != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, CallbackWarningField, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.ExceptionType), inputEdges);
		}
		if (ManagedPropertyBuckets != null)
		{
			foreach (string managedPropertyBucket in ManagedPropertyBuckets)
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, managedPropertyBucket, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			}
		}
		if (CrawledPropertyBuckets != null)
		{
			foreach (string crawledPropertyBucket in CrawledPropertyBuckets)
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, crawledPropertyBucket, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			}
		}
		Specification = new TransformationSpecification();
		Specification.AddAll(0, inputEdges[0].RecordSetType);
		Specification.AddOwn(IndexDocumentField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, canBeNull: true);
		status.SetSingleOutput(Specification.MakeOutputType());
	}
}
