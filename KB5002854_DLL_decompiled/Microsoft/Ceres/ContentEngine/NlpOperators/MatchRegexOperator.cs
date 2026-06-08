using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("MatchRegex", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1, InputOutputRelation = InputOutputRelation.Build, Description = "The MatchRegex operator searches a text for matches against a regular expression, potentially in connection with a replacement string. It can output the matches, annotate them, replace the matches, or perform any combination of these operations.", Example = "XmlFileWriter(filename=\"CON\",indent=true; MatchRegex(pattern = \"([A-Z])([a-z]+)\", replacement = \"$2$1\"; Make(names=[\"text\"], records=[(\"This Is a Test Text\")])))")]
[Serializable]
public class MatchRegexOperator : AbstractExtractingOperator<MatchRegexOperator>
{
	[Property(Name = "annotationName", Description = "The annotation name nnotation which will hold the matches in the Annotation Store.", DefaultValue = "\"match\"", DisplayName = "Output a_nnotation name")]
	public string AnnotationName { get; set; }

	[Property(Name = "attributes", DisplayName = "Ou_tput annotation attibutes", Description = "A delimited list of attributes for adding annotations, mapping regular expression matches to key-value pairs. It can also contain referenced to capturing groups in the regular expression.", Example = "'Output annotation attibutes=\"base/$1/Normalised/$2\"'")]
	public string Attributes { get; set; }

	[Property(Name = "separator", Description = "When annotating, this character will be used to delimit keys and values specified in the 'Output annotation attributes'. Keys will become 'Attribute' names in annotations.", DefaultValue = "'/'", DisplayName = "_Separator", Example = "separator='#' will split an output string \"x#1#y#2\" into {\"x\"=\"1\", \"y\"=\"2\"}.")]
	public char? Separator { get; set; }

	[Property(Name = "replacement", DisplayName = "Rep_lacement string", Description = "A replacement string for the matches found. Instances of the matches will be replaced by the text specified in this property. This enables user to replace all instances of 'ESG' in a text with 'Enterprise Search Group'.", Example = "'Replacement string=\"Enterprise Search Group\"'")]
	public string Replacement { get; set; }

	[Property(Name = "regexOptions", DisplayName = "Rege_x options", Description = "Options for the regular expression parser.", DefaultValue = "[\"Compiled\", \"CultureInvariant\", \"Multiline\"]")]
	public IEnumerable<RegexOptions> RegexOptions { get; set; }

	[Property(Name = "pattern", DisplayName = "_Regex pattern", Description = "A regular expression pattern.", Example = "pattern=\"[A-Z][a-z]+\"")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string Pattern { get; set; }

	[Property(Name = "outputAnnotationName", DisplayName = "Ou_tput annotation Name", Description = "The name of the output annotation")]
	public string OutputAnnotationName { get; set; }

	protected override string ProducedName => AnnotationName;

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		if (string.IsNullOrEmpty(Pattern))
		{
			status.AddError("Specify a Regex pattern.");
		}
		if (OutputMode == MatchOutputMode.Annotate && !string.IsNullOrEmpty(Replacement))
		{
			status.AddError("Replacement cannot be performed in annotation mode.");
		}
		else if (OutputMode == MatchOutputMode.Rewrite && string.IsNullOrEmpty(Replacement))
		{
			status.AddError("'Replacement string' must be specified in Rewrite mode.");
		}
		if (OutputMode == MatchOutputMode.Annotate || OutputMode == MatchOutputMode.Extract)
		{
			if (string.IsNullOrEmpty(AnnotationName))
			{
				status.AddWarning("'Output annotation name' is not specified. The default value 'match' will be used.");
			}
			if (string.IsNullOrEmpty(Separator.ToString()) && !string.IsNullOrEmpty(Attributes))
			{
				status.AddWarning("'Separator' is not specified. The default delimiter '/' will be used.");
			}
			if (!string.IsNullOrEmpty(Attributes) && !Attributes.Contains(Separator.ToString()))
			{
				status.AddWarning("The 'Output annotation attributes' does not contain the delimiter specified in 'Separator'. No attributes will be added to the annotations.");
			}
		}
		base.AnnotationDetail = (AnnotationDetail)3;
		SetOutputType(status, inputEdges);
	}

	protected override void SetInputTypeSpecificProperties(ITypeDescriptor type)
	{
		base.SetInputTypeSpecificProperties(type);
		if (type is TreeNodeType)
		{
			base.InternalProcessingScope = "querysegment";
		}
	}
}
