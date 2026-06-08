using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("Chatter", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 0, MaxOutputCount = 1, Description = "Chats about what is going on in the flow.")]
[Serializable]
public class ChatterOperator : AbstractCcrOperator<ChatterOperator>
{
	[Property(Name = "outputFile", DisplayName = "Output file", Description = "Output File to write to.", Example = "outputFile=\"c:\\output.txt\"", DefaultValue = "\"CON\"")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string OutputFile { get; set; }

	[Property(Name = "verbosity", DisplayName = "Verbosity", Description = "Set verbosity level. 0 = timings only, 1 = summary per record, 2 = output each record. Adding 256 outputs the flow in GraphViz format.", DefaultValue = "0")]
	public int? Verbosity { get; set; }

	[Property(Name = "printHeader", DisplayName = "Print header", Description = "Print a header when the flow is starting.", DefaultValue = "true")]
	public bool? PrintHeader { get; set; }

	[Property(Name = "printFooter", DisplayName = "Print footer", Description = "Print a footer when the flow has ended.", DefaultValue = "true")]
	public bool? PrintFooter { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)(object)this, true);
		CieValidationUtils.ValidateAndType((OperatorBase)(object)this, status, inputEdges);
	}
}
