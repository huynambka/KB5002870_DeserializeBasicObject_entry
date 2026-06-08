using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("TreeModifierOperator", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Identity, Description = "Update query trees from annotations contained in the textual representation of the query")]
[Serializable]
public class QueryTreeModifierOperator : TypedOperatorBase<QueryTreeModifierOperator>
{
	internal const string TreeFieldNotEmpty = "The output tree field must not be an empty string.";

	[Property(Name = "inputField", DisplayName = "Input _field", Description = "The field containing the query tree.", Example = "inputField=\"QueryTree\"", Role = "InputField")]
	public string InputField { get; set; }

	[Property(Name = "queryModificationMode", DefaultValue = "\"Expand\"", Description = "Indicates how the query tree should be updated", DisplayName = "Query modification _mode", Example = "QueryModificationMode=\"Expand\"")]
	public UpdateMode QueryModificationMode { get; set; }

	[Property(Name = "annotationName", DisplayName = "Annotation _name", Description = "Name of annotation from which the query tree should be updated")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AnnotationName { get; set; }

	[Property(Name = "attributeName", Description = "The name of the attribute from which query updates (such as expansions or replacements) are taken.", DisplayName = "_Attribute name", Example = "AttributeName=\"Value\"")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string AttributeName { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		ValidationUtils.ValidateTypedInputFieldExistence(status, InputField, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges);
		ValidationUtils.ValidatePropertySet(status, QueryModificationMode, "queryModificationMode");
		CieValidationUtils.ValidateAndType((OperatorBase)this, status, inputEdges, (FieldOccurrence[])null);
	}
}
