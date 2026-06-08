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
using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("Stemmer", MinOutputCount = 1, MinInputCount = 1, MaxOutputCount = 1, MaxInputCount = 1)]
[Serializable]
public class StemmerOperator : AbstractExtractingOperator<StemmerOperator>
{
	internal const string ErrorWrongMatchOutputMode = "Output mode must be either Annotate or Extract.";

	internal const string StemWeightError = "The value of the stemWeight property must be larger than 0.";

	[Property(Name = "languageField", DisplayName = "_Language field", DefaultValue = "\"language\"", Description = "The field containing the text's language.", Example = "languageField=\"lang\"", Role = "InputField")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string LanguageField { get; set; }

	[Property(Name = "outputMode", DefaultValue = "\"Annotate\"", Description = "If the input field type is a textual field and the mode is \"Annotate\", extracts of this operator are written back to the field in the form of annotations. ", DisplayName = "Output _mode", Example = "OutputMode=\"Extract\"")]
	[PropertySuggestedValue(Value = "Annotate")]
	[PropertySuggestedValue(Value = "Extract")]
	public override MatchOutputMode OutputMode { get; set; }

	[Property(Name = "annotationName", DefaultValue = "\"token\"", Description = "The token annotation name in the input field to perform stemming on.", DisplayName = "Annotation _name", Example = "AnnotationName=\"token\"")]
	[Validate(Mandatory = true)]
	public string AnnotationName { get; set; }

	[Property(Name = "queryModificationMode", DefaultValue = "\"Expand\"", Description = "", DisplayName = "QueryModification _mode", Example = "QueryModificationMode=\"Expand\"")]
	public override QueryModificationMode QueryModificationMode { get; set; }

	[Property(Name = "stemmingMode", DefaultValue = "\"Optimized\"", Description = "Stemming mode specifies what type of inflections to produce (if available). Valid modes are, Optimized, Standard, and SpellingVariants. ", DisplayName = "Stemming _mode", Example = "StemmingMode=\"Standard\"")]
	public StemmerType StemmingMode { get; set; }

	[Property(Name = "stemWeight", Description = "Weight of stems produced by the stemmer. The value should be larger than 0; 1 is the default weight.", DisplayName = "Weight of stems produced by the stemmer.")]
	public double StemWeight { get; set; }

	[Property(Name = "maxStemCount", DisplayName = "Maximum number of stems to create", DefaultValue = "0", Description = "The maximum number of stems to create; if set to 0, the number is unlimited.", Example = "MaxStemCount=\"10\"")]
	[Validate(Mandatory = false)]
	public int MaxStemCount { get; set; }

	public override string AttributeName => "altword";

	protected override string ProducedName => "lemma";

	public StemmerOperator()
	{
		StemWeight = 1.0;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		CieValidationUtils.Validate((OperatorBase)this, status, inputEdges);
		if (StemWeight < 0.0)
		{
			status.AddError("The value of the stemWeight property must be larger than 0.");
		}
		if (OutputMode != MatchOutputMode.Extract && OutputMode != MatchOutputMode.Annotate)
		{
			status.AddError("Output mode must be either Annotate or Extract.");
		}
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
}
