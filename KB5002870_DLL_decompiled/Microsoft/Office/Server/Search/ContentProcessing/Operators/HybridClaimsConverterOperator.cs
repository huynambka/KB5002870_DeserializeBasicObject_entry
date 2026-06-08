using System;
using Microsoft.Ceres.ContentEngine.Operators.Security;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Office.Server.Search.ContentProcessing.Operators;

[Operator("HybridClaimsConverter", MaxOutputCount = 1, MinOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity)]
[Serializable]
public class HybridClaimsConverterOperator : AbstractClaimsConverterOperator<HybridClaimsConverterOperator>
{
	[Property(Name = "isExternalContentFieldName", Description = "Name of the record field that indicates if the content is external or not", DefaultValue = "IsExternalContent", Role = "InputField")]
	public string IsExternalContentFieldName { get; set; }

	public HybridClaimsConverterOperator()
	{
		IsExternalContentFieldName = "IsExternalContent";
	}
}
