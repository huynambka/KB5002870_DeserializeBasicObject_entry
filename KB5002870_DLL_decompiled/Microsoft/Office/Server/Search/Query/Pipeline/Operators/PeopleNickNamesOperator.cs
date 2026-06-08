using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("PeopleNickNames", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "Nick-Names Operator for People Search.")]
[Serializable]
public class PeopleNickNamesOperator : QueryPipelineOperatorBase<PeopleNickNamesOperator>
{
	[Property(Name = "searchApplicationIdFieldName", DisplayName = "Search Service Application field", DefaultValue = "\"SearchApplicationId\"", Description = "The field containing the Search Service Application.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string SearchApplicationIdField { get; set; }

	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"Culture\"", Description = "The field containing the query language.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "tenantField", DisplayName = "_Tenant field", DefaultValue = "\"TenantId\"", Description = "The field containing the tenant Id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TenantIdField { get; set; }

	[Property(Name = "rankingModelIdField", DisplayName = "Ranking Model Id field", DefaultValue = "\"RankingModelId\"", Description = "The field containing the ranking model id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string RankingModelIdField { get; set; }

	[Property(Name = "inputField", Description = "The input query tree field to use.", DefaultValue = "\"QueryTree\"", DisplayName = "Input Query tree field", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string InputField { get; set; }

	[Property(Name = "enableNickNamesField", DisplayName = "Enable NickNames field", DefaultValue = "\"EnableNicknames\"", Description = "Is Nickname expansion enabled.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EnableNicknamesField { get; set; }

	[Property(Name = "correlationIdFieldName", DisplayName = "Correlation field", DefaultValue = "\"CorrelationId\"", Description = "The field containing the Correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CorrelationIdField { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DisplayName = "ParentCorrelation field", DefaultValue = "\"ParentCorrelationId\"", Description = "The field containing the Parent Correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string ParentCorrelationIdField { get; set; }

	[Property(Name = "annotationName", DisplayName = "Annotation to match on", DefaultValue = "\"token\"", Description = "Annotation name that is looked-up.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AnnotationName { get; set; }

	[Property(Name = "entityName", DisplayName = "Output annotation name", DefaultValue = "\"PeopleNickNames\"", Description = "The name of the entity type.", Example = "person")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityName { get; set; }

	[Property(Name = "entityType", DisplayName = "Output annotation type", DefaultValue = "\"semantic\"", Description = "The type of the entity.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; set; }

	[Property(Name = "attributeName", DisplayName = "Annotation attribute name", DefaultValue = "\"Pronunciations\"", Description = "The name of the Annotation attribute.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AttributeName { get; set; }

	[Property(Name = "maximumAnnotations", DisplayName = "Limit number of mined candidates", Description = "The maximum number of mined candidates to retrieve.")]
	public int? MaximumAnnotations { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			base.Specification = new TransformationSpecification();
			base.Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(base.Specification.MakeOutputType());
		}
	}
}
