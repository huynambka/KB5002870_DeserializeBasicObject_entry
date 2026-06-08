using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("CCAGenerateMetadata", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, Description = "Generates metadata required for Canonical Analysis.")]
[Serializable]
public class CCAGenerateMetadataOperator : TypedOperatorBase<CCAGenerateMetadataOperator>, ITransformationBasedOperator
{
	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"language\"", Description = "The field containing the text's language.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "PronunciationsField", DisplayName = "Pronunciations Field", DefaultValue = "\"Pronunciations\"", Description = "Name of the record field for which we should generate pronunciations.", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string PronunciationsField { get; set; }

	[Property(Name = "CCAMetadataField", DisplayName = "_ccaMetadataField", DefaultValue = "\"CCAMetadata\"", Description = "CCA Metadata of the name in the input record field.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string CCAMetadataField { get; set; }

	[Property(Name = "annotationName", DisplayName = "Annotation to match on", DefaultValue = "\"token\"", Description = "Annotation name that is looked-up.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AnnotationName { get; set; }

	[Property(Name = "projectionModel", DisplayName = "_Projection Model", DefaultValue = "", Description = "Absolute path to the projection model.", Example = "C:\\Temp\\ENG.mdl")]
	public string ProjectionModel { get; set; }

	[Property(Name = "entityName", DisplayName = "Output annotation name", DefaultValue = "\"altname\"", Description = "The name of the entity type.", Example = "person")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityName { get; set; }

	[Property(Name = "entityType", DisplayName = "Output annotation type", DefaultValue = "\"semantic\"", Description = "The type of the entity.")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string EntityType { get; set; }

	public TransformationSpecification Specification { get; private set; }

	public CCAGenerateMetadataOperator()
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateInputExists(status, inputEdges);
		Specification = new TransformationSpecification();
		Specification.AddAll(0, inputEdges[0].RecordSetType);
		Specification.AddOwn(CCAMetadataField, (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		status.SetSingleOutput(Specification.MakeOutputType());
	}
}
