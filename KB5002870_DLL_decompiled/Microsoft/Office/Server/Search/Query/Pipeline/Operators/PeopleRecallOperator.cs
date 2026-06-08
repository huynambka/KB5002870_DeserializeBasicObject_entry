using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("PeopleRecall", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "People Recall Operator.")]
[Serializable]
public class PeopleRecallOperator : QueryPipelineOperatorBase<PeopleRecallOperator>
{
	[Property(Name = "inputField", Description = "The input query tree field to use.", DefaultValue = "\"QueryTree\"", DisplayName = "Input Query tree field", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string InputField { get; set; }

	[Property(Name = "sourceIdFieldName", DisplayName = "Source Id field", DefaultValue = "\"SourceId\"", Description = "The field containing the sourceId.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "annotationName", DisplayName = "Annotation to match on", DefaultValue = "\"token\"", Description = "Annotation name that is looked-up.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AnnotationName { get; set; }

	[Property(Name = "rankingModelField", DisplayName = "_Ranking Model field", DefaultValue = "\"RankingModelId\"", Description = "The field containing the ranking model.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string RankingModelField { get; set; }

	[Property(Name = "correlationIdField", DisplayName = "_CorrelationId Field", DefaultValue = "\"CorrelationId\"", Description = "The field containing the correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CorrelationIdField { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DisplayName = "ParentCorrelation field", DefaultValue = "\"ParentCorrelationId\"", Description = "The field containing the Parent Correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string ParentCorrelationIdField { get; set; }

	public PeopleRecallOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateInputExists(status, inputEdges);
		base.Specification = new TransformationSpecification();
		base.Specification.AddAll(0, inputEdges[0].RecordSetType);
		status.SetSingleOutput(base.Specification.MakeOutputType());
	}
}
