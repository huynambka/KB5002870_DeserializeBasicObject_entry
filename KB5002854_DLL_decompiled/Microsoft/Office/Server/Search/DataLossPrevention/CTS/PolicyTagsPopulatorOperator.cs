using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

[Operator("PolicyTagsPopulator")]
[Serializable]
public class PolicyTagsPopulatorOperator : TypedOperatorBase<PolicyTagsPopulatorOperator>, ITransformationBasedOperator
{
	private const string ContentBucketFieldNameProp = "contentBucketField";

	private string policyTagsProperty = "PolicyTags";

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "policyTagsProperty")]
	public string PolicyTagsProperty
	{
		get
		{
			return policyTagsProperty;
		}
		set
		{
			policyTagsProperty = value;
		}
	}

	[Property(Name = "contentBucketField")]
	public string ContentBucketField { get; set; }

	[Property(Name = "uniqueIdField")]
	public string UniqueIdField { get; set; }

	[Property(Name = "policyPropertiesField")]
	public string PolicyPropertiesField { get; set; }

	[Property(Name = "managedPropertiesField")]
	public string ManagedPropertiesField { get; set; }

	[Property(Name = "tenantIdField")]
	public string TenantIdField { get; set; }

	[Property(Name = "idField")]
	public string IdField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		bool flag = ValidationUtils.ValidateInputExists(status, inputEdges);
		flag &= ValidationUtils.ValidatePropertySet(status, ContentBucketField, "contentBucketField");
		flag &= ValidationUtils.ValidatePropertySet(status, UniqueIdField, "uniqueIdField");
		flag &= ValidationUtils.ValidatePropertySet(status, PolicyPropertiesField, "policyPropertiesField");
		flag &= ValidationUtils.ValidatePropertySet(status, ManagedPropertiesField, "managedPropertiesField");
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, ContentBucketField, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		if (flag & ValidationUtils.ValidateTypedInputFieldExistence(status, ManagedPropertiesField, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
