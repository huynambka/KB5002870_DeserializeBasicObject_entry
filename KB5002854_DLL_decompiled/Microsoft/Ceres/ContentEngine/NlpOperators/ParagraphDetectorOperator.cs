using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("ParagraphDetector", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1)]
[Serializable]
public class ParagraphDetectorOperator : AbstractExtractingOperator<ParagraphDetectorOperator>
{
	[Property(Name = "sentenceAnnotationName", Description = "Sentence annotation name", DefaultValue = "\"sentence\"", DisplayName = "Sentence Annotation Name", Example = "sentenceAnnotationName = \"sentence\"")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string SentenceAnnotationName { get; set; }

	[Property(Name = "paragraphAnnotationName", Description = "Paragraph annotation name", DefaultValue = "\"paragraph\"", DisplayName = "Paragraph Annotation Name", Example = "paragraphAnnotationName = \"paragraph\"")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string ParagraphAnnotationName { get; set; }

	protected override string ProducedName => ParagraphAnnotationName;

	public ParagraphDetectorOperator()
	{
		base.TimeoutSeconds = 30;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		SetOutputType(status, inputEdges);
	}
}
