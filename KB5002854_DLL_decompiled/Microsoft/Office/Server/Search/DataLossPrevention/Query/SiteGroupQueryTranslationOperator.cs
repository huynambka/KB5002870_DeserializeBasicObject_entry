using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

[Operator("SiteGroupQueryTranslation")]
[Serializable]
public class SiteGroupQueryTranslationOperator : ScopeIteratorOperatorBase<SiteGroupQueryTranslationOperator>
{
	private static SiteGroupTranslator translator = new SiteGroupTranslator();

	internal static SiteGroupTranslator Translator => translator;

	[Property(Name = "selectPropertiesFieldName")]
	public string SelectPropertiesFieldName { get; set; }

	[Property(Name = "tenantIdFieldName")]
	public string TenantIdFieldName { get; set; }

	public SiteGroupQueryTranslationOperator()
	{
		base.QueryTreeFieldName = "QueryTree";
		base.OperatorMode = "ScopeIteration";
		base.ScopeNodeProcessMode = "ScopeNode";
		base.ScopesProvider = "Property";
		SelectPropertiesFieldName = "SelectProperties";
		TenantIdFieldName = "TenantId";
		base.Scopes = new string[1] { "SiteGroup" };
	}

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateTypedInputFieldExistence(status, SelectPropertiesFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
	}
}
