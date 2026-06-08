using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("CCAPeopleIntentNameSearch", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "People Intent Framework Operator.")]
[Serializable]
public class CCAPeopleIntentNameSearchOperator : AbstractExtractingOperator<CCAPeopleIntentNameSearchOperator>
{
	private static readonly string DefaultConfidenceAttributeName = "confidence";

	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"Culture\"", Description = "The field containing the text's language.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "tenantField", DisplayName = "_Tenant field", DefaultValue = "\"TenantId\"", Description = "The field containing the tenant Id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TenantIdField { get; set; }

	[Property(Name = "rankingModelIdField", DisplayName = "Ranking Model Id field", DefaultValue = "\"RankingModelId\"", Description = "The field containing the ranking model id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string RankingModelIdField { get; set; }

	[Property(Name = "projectionModel", DisplayName = "_Projection Model", DefaultValue = "", Description = "Absolute path to the projection model.", Example = "C:\\Temp\\ENG.mdl")]
	public string ProjectionModel { get; set; }

	[Property(Name = "entityName", DisplayName = "Output Annotation Name", DefaultValue = "\"Pronunciations\"", Description = "The name of the entity type.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityName { get; set; }

	[Property(Name = "entityType", DisplayName = "Output annotation type", DefaultValue = "\"semantic\"", Description = "The type of the entity.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; set; }

	[Property(Name = "attributeName", DisplayName = "Annotation Attribute name", DefaultValue = "\"altname\"", Description = "The name of the Annotation attribute.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public override string AttributeName { get; set; }

	[Property(Name = "attributeRuleName", DisplayName = "Attribute Rule Name", DefaultValue = "\"MN\"", Description = "The name of the intent rule.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AttributeRuleName { get; set; }

	[Property(Name = "attributeRuleValue", DisplayName = "Attribute Rule Value", DefaultValue = "\"PeopleName\"", Description = "The value of the intent rule.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AttributeRuleValue { get; set; }

	[Property(Name = "maximumAnnotations", DisplayName = "Limit number of mined candidates", Description = "The maximum number of mined candidates to retrieve.")]
	public int? MaximumAnnotations { get; set; }

	public override MatchOutputMode OutputMode => MatchOutputMode.Annotate;

	protected override string ProducedName => EntityName;

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		CieValidationUtils.Validate((OperatorBase)this, status, inputEdges);
		ValidatePropertyInputs(status);
		SetOutputType(status, inputEdges);
	}

	private void ValidatePropertyInputs(OperatorStatus status)
	{
		if (string.Equals(AttributeName, DefaultConfidenceAttributeName, StringComparison.OrdinalIgnoreCase))
		{
			status.AddError($"AttributeName '{AttributeName}' is not a valid name.");
		}
		if (string.Equals(AttributeRuleName, DefaultConfidenceAttributeName, StringComparison.OrdinalIgnoreCase))
		{
			status.AddError($"AttributeRuleName '{AttributeRuleName}' is not a valid name.");
		}
		if (string.Equals(AttributeRuleValue, DefaultConfidenceAttributeName, StringComparison.OrdinalIgnoreCase))
		{
			status.AddError($"AttributeRuleValue '{AttributeRuleValue}' is not a valid name.");
		}
	}
}
