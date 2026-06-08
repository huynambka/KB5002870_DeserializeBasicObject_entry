using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class ConcatTextExtractor : TextFeatureExtractor
{
	private const string TargetsPropertyName = "targets";

	private const char ConcatTextTargetProcessorTargetSeperator = ';';

	private readonly List<TextTargetProperty> targets;

	private ConcatTextExtractor(TextFeatureExtractorData data, CreationContext context, List<TextTargetProperty> targets)
		: base(data, context)
	{
		this.targets = targets;
	}

	public static TextFeatureExtractor Create(TextFeatureExtractorData data, CreationContext context)
	{
		string stringProperty = LoaderUtilities.GetStringProperty(data.Properties, "targets", data.Name);
		List<TextTargetProperty> list = (from item in stringProperty.Split(';')
			select TextTargetProperty.Create(item, data.Name)).ToList();
		return new ConcatTextExtractor(data, context, list);
	}

	public override void Link(LinkingContext context)
	{
		foreach (TextTargetProperty target in targets)
		{
			target.Link(context);
		}
	}

	protected override string OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		return string.Concat(targets.Select((TextTargetProperty entry) => entry.Evaluate(evaluationContext)));
	}
}
