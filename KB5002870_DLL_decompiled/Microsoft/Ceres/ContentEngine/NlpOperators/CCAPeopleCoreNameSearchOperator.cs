using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("CCAPeopleCoreNameSearch", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "People Core Fuzzy Name Search Operator.")]
[Serializable]
public class CCAPeopleCoreNameSearchOperator : AbstractExtractingOperator<CCAPeopleCoreNameSearchOperator>
{
	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"Culture\"", Description = "The field containing the text's language.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "queryField", DisplayName = "_Query field", DefaultValue = "\"Query\"", Description = "The field containing the input query.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string QueryField { get; set; }

	[Property(Name = "rankingModelIdField", DisplayName = "Ranking Model Id field", DefaultValue = "\"RankingModelId\"", Description = "The field containing the ranking model id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string RankingModelIdField { get; set; }

	[Property(Name = "tenantField", DisplayName = "_Tenant field", DefaultValue = "\"TenantId\"", Description = "The field containing the tenant Id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string TenantIdField { get; set; }

	[Property(Name = "enablePhoneticsField", DisplayName = "Enable Phonetics field", DefaultValue = "\"EnablePhonetic\"", Description = "Is Phonetic Search enabled.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EnablePhoneticsField { get; set; }

	[Property(Name = "correlationIdFieldName", DisplayName = "Correlation field", DefaultValue = "\"CorrelationId\"", Description = "The field containing the Correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CorrelationIdField { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DisplayName = "ParentCorrelation field", DefaultValue = "\"ParentCorrelationId\"", Description = "The field containing the Parent Correlation id.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string ParentCorrelationIdField { get; set; }

	[Property(Name = "annotationName", DisplayName = "Annotation to match on", DefaultValue = "\"token\"", Description = "Annotation name that is looked-up.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AnnotationName { get; set; }

	[Property(Name = "projectionModel", DisplayName = "_Projection Model", DefaultValue = "", Description = "Absolute path to the projection model.", Example = "C:\\Temp\\ENG.mdl")]
	public string ProjectionModel { get; set; }

	[Property(Name = "entityName", DisplayName = "Output annotation name", DefaultValue = "\"PeopleAltNames\"", Description = "The name of the entity type.", Example = "person")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityName { get; set; }

	[Property(Name = "entityType", DisplayName = "Output annotation type", DefaultValue = "\"semantic\"", Description = "The type of the entity.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; set; }

	[Property(Name = "attributeName", DisplayName = "Annotation attribute name", DefaultValue = "\"Pronunciations\"", Description = "The name of the Annotation attribute.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public override string AttributeName { get; set; }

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

	protected override void SetInputTypeSpecificProperties(ITypeDescriptor type)
	{
		base.SetInputTypeSpecificProperties(type);
		if (type is TreeNodeType)
		{
			base.InternalProcessingScope = string.Format(CultureInfo.InvariantCulture, "Name == \"{0}\" && GetAttribute(\"isPhrase\") != \"true\"", new object[1] { "querysegment" });
		}
	}

	private void ValidatePropertyInputs(OperatorStatus status)
	{
		if (string.Equals(AttributeName, "confidence", StringComparison.OrdinalIgnoreCase))
		{
			status.AddError($"AttributeName '{AttributeName}' is not a valid name.");
		}
	}
}
