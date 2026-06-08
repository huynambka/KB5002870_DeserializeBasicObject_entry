using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

[Operator("DLPExpressLaneClient")]
[Serializable]
public class DLPExpressLaneClientOperator : TypedOperatorBase<DLPExpressLaneClientOperator>
{
	internal const string ContentClassFieldNameProp = "contentClassField";

	internal const string DebugModeFieldName = "debugMode";

	internal const string LastModifiedTimeFieldNameProp = "lastModifiedTimeField";

	internal const string ManagedPropertiesFieldNameProp = "managedPropertiesField";

	internal const string PathFieldNameProp = "pathField";

	internal const string SiteIdFieldNameProp = "siteIDField";

	internal const string TenantIdFieldNameProp = "tenantIdField";

	internal const string WebIdFieldNameProp = "webIdField";

	internal const string IsDocumentFieldNameProp = "isDocumentField";

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "contentClassField")]
	public string ContentClassFieldName { get; set; }

	[Property(Name = "debugMode")]
	public bool DebugMode { get; set; }

	[Property(Name = "isDocumentField")]
	public string IsDocumentFieldName { get; set; }

	[Property(Name = "lastModifiedTimeField")]
	public string LastModifiedTimeFieldName { get; set; }

	[Property(Name = "managedPropertiesField")]
	public string ManagedPropertiesFieldName { get; set; }

	[Property(Name = "pathField")]
	public string PathFieldName { get; set; }

	[Property(Name = "siteIDField")]
	public string SiteIdFieldName { get; set; }

	[Property(Name = "tenantIdField")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "webIdField")]
	public string WebIdFieldName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		bool flag = ValidationUtils.ValidateInputExists(status, inputEdges);
		flag &= ValidateField(status, ContentClassFieldName, "contentClassField", (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		flag &= ValidateField(status, ManagedPropertiesFieldName, "managedPropertiesField", (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		flag &= ValidateField(status, PathFieldName, "pathField", (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		if (flag & ValidateField(status, TenantIdFieldName, "tenantIdField", (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}

	private static bool ValidateField(OperatorStatus status, string fieldName, string propertyName, ITypeDescriptor type, IList<Edge> inputEdges)
	{
		if (!ValidationUtils.ValidatePropertySet(status, fieldName, propertyName))
		{
			ULS.SendTraceTag(17897544u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPExpressLaneClientOperator::ValidatePropertySet failed. [PropertyName:{0}, FieldName:{1}]", new object[2] { propertyName, fieldName });
			return false;
		}
		if (!ValidationUtils.ValidateTypedInputFieldExistence(status, fieldName, type, inputEdges))
		{
			ULS.SendTraceTag(17897545u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPExpressLaneClientOperator::ValidateTypedInputFieldExistence failed. [FieldName:{0}, Type:{1}]", new object[2] { fieldName, type });
			return false;
		}
		return true;
	}
}
