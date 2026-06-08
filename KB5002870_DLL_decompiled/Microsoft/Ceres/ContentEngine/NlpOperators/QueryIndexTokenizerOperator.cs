using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.NlpBase.IndexTokenizer;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("QueryIndexTokenizer", MinOutputCount = 1, MinInputCount = 1, MaxOutputCount = 1, MaxInputCount = 1)]
[Serializable]
public class QueryIndexTokenizerOperator : ScopeIteratorOperatorBase<QueryIndexTokenizerOperator>
{
	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"language\"", Description = "The field containing the query language.", Example = "languageField=\"lang\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "normalizationType", Description = "The type of normalization to apply.", DefaultValue = "\"LowerCaseDiacriticsRemoved\"", DisplayName = "Normalization type")]
	public TokenNormalization NormalizationType { get; set; }

	[Property(Name = "processScopes", Description = "Specifies whether scopes are to be processed (normalized).", DefaultValue = "false")]
	public bool ProcessScopes { get; set; }

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		CieValidationUtils.Validate((OperatorBase)this, status, inputEdges);
	}
}
