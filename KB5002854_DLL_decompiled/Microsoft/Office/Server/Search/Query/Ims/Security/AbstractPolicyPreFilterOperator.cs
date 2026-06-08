using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Serializable]
public abstract class AbstractPolicyPreFilterOperator<T> : TypedOperatorBase<T>, ITransformationBasedOperator where T : OperatorBase
{
	protected const string PolicyFieldNameDefaultValue = "policyacl";

	protected const string Policy2FieldNameDefaultValue = "policyacl2";

	protected const string ClaimSetFieldNameDefaultValue = "ClaimsIdentities";

	protected const string TenantIdFieldNameDefaultValue = "TenantId";

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "queryTreeFieldName", DisplayName = "_Query tree field name")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "policyFieldName", DisplayName = "_Policy field name")]
	public string PolicyFieldName { get; set; }

	[Property(Name = "claimSetFieldName", DisplayName = "_Claim set field name", DefaultValue = "ClaimsIdentities")]
	public string ClaimSetFieldName { get; set; }

	[Property(Name = "tenantIdFieldName", DisplayName = "_Tenant ID field name", DefaultValue = "TenantId")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DisplayName = "_Property bag field name")]
	public string PropertyBagFieldName { get; set; }

	public AbstractPolicyPreFilterOperator(string policyFieldName)
	{
		PolicyFieldName = policyFieldName;
		ClaimSetFieldName = "ClaimsIdentities";
		TenantIdFieldName = "TenantId";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges) && ValidationUtils.ValidatePropertySet(status, QueryTreeFieldName, "queryTreeFieldName") && ValidationUtils.ValidatePropertySet(status, PolicyFieldName, "policyFieldName") && ValidationUtils.ValidatePropertySet(status, ClaimSetFieldName, "claimSetFieldName") && ValidationUtils.ValidatePropertySet(status, TenantIdFieldName, "tenantIdFieldName") && ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges))
		{
			Edge edge = inputEdges[0];
			if (Fields.IsFieldNameSet(ClaimSetFieldName) && edge.RecordSetType.RecordType.Contains(ClaimSetFieldName) && (object)edge.RecordSetType.RecordType[ClaimSetFieldName].Type != (AbstractTypeDescriptor)(object)BuiltInTypes.ClaimsIdentityType)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The field {0} must be of type {1}, not of type {2}.", new object[3]
				{
					ClaimSetFieldName,
					BuiltInTypes.ClaimsIdentityType,
					edge.RecordSetType.RecordType[ClaimSetFieldName].Type
				}), ClaimSetFieldName);
			}
			if (ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges))
			{
				Specification = new TransformationSpecification();
				Specification.AddAll(0, inputEdges[0].RecordSetType);
				Specification.AddOwn(QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, canBeNull: true, NameCollisionMode.ReplaceExisting);
				status.SetSingleOutput(Specification.MakeOutputType());
			}
		}
	}
}
