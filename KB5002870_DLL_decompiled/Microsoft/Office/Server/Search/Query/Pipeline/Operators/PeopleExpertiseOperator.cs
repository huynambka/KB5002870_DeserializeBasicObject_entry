using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("PeopleExpertise", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "People Expertise Search Operator.")]
[Serializable]
public class PeopleExpertiseOperator : QueryPipelineOperatorBase<PeopleExpertiseOperator>, ITransformationBasedOperator
{
	[Property(Name = "languageField", Description = "The query language.", DefaultValue = "\"language\"", DisplayName = "Language field", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "inputField", Description = "The input query tree field to use.", DefaultValue = "\"QueryTree\"", DisplayName = "Input Query tree field", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string InputField { get; set; }

	[Property(Name = "tenantField", DisplayName = "_Tenant field", DefaultValue = "\"TenantId\"", Description = "The field containing the tenant Id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TenantIdField { get; set; }

	[Property(Name = "indexSystemField", DisplayName = "Index system field", DefaultValue = "\"IndexSystem\"", Description = "The field containing the name of the index system.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string IndexSystemField { get; set; }

	[Property(Name = "searchApplicationIdFieldName", DisplayName = "Search Service Application field", DefaultValue = "\"SearchApplicationId\"", Description = "The field containing the Search Service Application.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DisplayName = "Source Id field", DefaultValue = "\"SourceId\"", Description = "The field containing the sourceId.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "annotationName", DisplayName = "Annotation to match on", DefaultValue = "\"token\"", Description = "Annotation name that is looked-up.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AnnotationName { get; set; }

	[Property(Name = "rankingModelField", DisplayName = "_Ranking Model field", DefaultValue = "\"RankingModelId\"", Description = "The field containing the ranking model.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string RankingModelField { get; set; }

	[Property(Name = "refinementFiltersField", DisplayName = "Refinement Filters field", Description = "The field containing the refinement filters.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string RefinementFiltersField { get; set; }

	[Property(Name = "entityName", DisplayName = "Output annotation name", DefaultValue = "\"PeopleExpertise\"", Description = "The name of the entity type.", Example = "person")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityName { get; set; }

	[Property(Name = "entityType", DisplayName = "Output annotation type", DefaultValue = "\"semantic\"", Description = "The type of the entity.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; set; }

	[Property(Name = "attributeName", DisplayName = "Annotation attribute name", DefaultValue = "\"PreferredName\"", Description = "The name of the Annotation attribute.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AttributeName { get; set; }

	[Property(Name = "maximumAnnotations", DisplayName = "Limit number of mined candidates", Description = "The maximum number of mined candidates to retrieve.")]
	public int? MaximumAnnotations { get; set; }

	[Property(Name = "correlationIdField", DisplayName = "_CorrelationId Field", DefaultValue = "\"CorrelationId\"", Description = "The field containing the correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CorrelationIdField { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DisplayName = "ParentCorrelation field", DefaultValue = "\"ParentCorrelationId\"", Description = "The field containing the Parent Correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string ParentCorrelationIdField { get; set; }

	private void ValidatePropertyInputs(OperatorStatus status)
	{
		if (string.Equals(AttributeName, "confidence", StringComparison.OrdinalIgnoreCase))
		{
			status.AddError($"AttributeName '{AttributeName}' is not a valid name.");
		}
	}

	public PeopleExpertiseOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateInputExists(status, inputEdges);
		ValidatePropertyInputs(status);
		base.Specification = new TransformationSpecification();
		base.Specification.AddAll(0, inputEdges[0].RecordSetType);
		status.SetSingleOutput(base.Specification.MakeOutputType());
	}
}
