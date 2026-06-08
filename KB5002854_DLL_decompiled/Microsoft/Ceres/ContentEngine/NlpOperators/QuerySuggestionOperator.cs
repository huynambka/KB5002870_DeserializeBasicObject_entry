using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.ContentEngine.Services.ResourceService;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("QuerySuggestionOperator", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity, Description = "Creates a query suggestion from the spellcheck annotations contained in the query tree")]
[Serializable]
public sealed class QuerySuggestionOperator : TypedOperatorBase<QuerySuggestionOperator>
{
	internal const string TreeFieldNotEmpty = "The suggestion output field must not be an empty string.";

	public static IResourceServiceClient ResourceClient { get; set; }

	[Property(Name = "inputField", DisplayName = "Input field", Description = "The field containing the query tree.", Example = "inputField=\"QueryTree\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string InputField { get; set; }

	[Property(Name = "languageField", DisplayName = "Language Field", Description = "The field containing the language/culture info.", Example = "languageField=\"language\"")]
	[Validate(FieldType = "String", Mandatory = true)]
	public string LanguageField { get; set; }

	[Property(Name = "queryTextField", DisplayName = "Query text field", Description = "The name of the field containing the original user query, as a string.", Example = "queryTextField=\"QueryText\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string QueryTextField { get; set; }

	[Property(Name = "outputField", DisplayName = "Output field", DefaultValue = "\"suggestion\"", Description = "The output field that will contain the query suggestion.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string OutputField { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		List<FieldOccurrence> list = new List<FieldOccurrence>(1);
		if (OutputField.Length > 0)
		{
			list.Add(new FieldOccurrence(OutputField, (ITypeDescriptor)(object)BuiltInTypes.StringType, -1));
		}
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges, list.ToArray());
	}
}
