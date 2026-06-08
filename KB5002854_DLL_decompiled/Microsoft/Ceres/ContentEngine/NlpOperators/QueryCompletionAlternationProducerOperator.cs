using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("QueryCompletionProducerOperator", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.FilterOrExpand, Description = "Processes data from query logs and produces dictionary data for compilation.")]
[Serializable]
public sealed class QueryCompletionAlternationProducerOperator : TypedOperatorBase<QueryCompletionAlternationProducerOperator>
{
	[Property(Name = "inputField", DisplayName = "Input field", Description = "The field containing the full query suggestion.", Example = "inputField=\"QueryTree\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string InputField { get; set; }

	[Property(Name = "languageField", DisplayName = "Language Field", Description = "The field containing the language/culture info.", Example = "languageField=\"language\"")]
	[Validate(FieldType = "String", Mandatory = true)]
	public string LanguageField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges);
	}
}
