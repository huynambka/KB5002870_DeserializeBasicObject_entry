using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

[Operator("DLPQuerySecurity")]
[Serializable]
public class DLPQuerySecurityOperator : ScopeIteratorOperatorBase<DLPQuerySecurityOperator>
{
	[Property(Name = "propertyBagFieldName")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "selectPropertiesFieldName")]
	public string SelectPropertiesFieldName { get; set; }

	[Property(Name = "tenantIdFieldName")]
	public string TenantIdFieldName { get; set; }

	public DLPQuerySecurityOperator()
	{
		base.QueryTreeFieldName = "QueryTree";
		base.OperatorMode = "ScopeIteration";
		base.ScopeNodeProcessMode = "ScopeNode";
		base.ScopesProvider = "Property";
		base.Scopes = FASTClassificationStoreBase.SecurityScopes();
		PropertyBagFieldName = "PropertyBag";
		SelectPropertiesFieldName = "SelectProperties";
		TenantIdFieldName = "TenantId";
	}

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, SelectPropertiesFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
	}
}
