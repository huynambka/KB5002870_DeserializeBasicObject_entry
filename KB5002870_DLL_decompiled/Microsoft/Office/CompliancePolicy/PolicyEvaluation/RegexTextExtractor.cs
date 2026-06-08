using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class RegexTextExtractor : TextFeatureExtractor
{
	private const string TargetPropertyName = "target";

	private const string PatternPropertyName = "pattern";

	private const string CaptureMultipleMatchesPropertyName = "captureMultipleMatches";

	private readonly TextTargetProperty target;

	private readonly bool captureMultipleMatches;

	private readonly Regex regex;

	private RegexTextExtractor(TextFeatureExtractorData data, CreationContext context, TextTargetProperty target, string regexPattern, bool captureMultipleMatches)
		: base(data, context)
	{
		regex = CreateRegex(regexPattern, RegexOptions.None, TimeSpan.FromSeconds(60.0));
		this.target = target;
		this.captureMultipleMatches = captureMultipleMatches;
	}

	public static TextFeatureExtractor Create(TextFeatureExtractorData data, CreationContext context)
	{
		TextTargetProperty textTargetProperty = TextTargetProperty.Create(LoaderUtilities.GetStringProperty(data.Properties, "target", data.Name), data.Name);
		string stringProperty = LoaderUtilities.GetStringProperty(data.Properties, "pattern", data.Name);
		bool booleanProperty = LoaderUtilities.GetBooleanProperty(data.Properties, "captureMultipleMatches", data.Name);
		return new RegexTextExtractor(data, context, textTargetProperty, stringProperty, booleanProperty);
	}

	public override void Link(LinkingContext context)
	{
		target.Link(context);
	}

	protected override string OnEvaluate(PolicyEvaluationContext evaluationContext)
	{
		string input = target.Evaluate(evaluationContext);
		try
		{
			return captureMultipleMatches ? GetString(regex.Matches(input)) : GetString(regex.Match(input));
		}
		catch (RegexMatchTimeoutException innerException)
		{
			throw new PolicyEvaluationTransientException($"Regex timed out for extractor - {base.Id}", innerException);
		}
	}

	private string GetString(Match match)
	{
		if (!match.Success || match.Groups.Count <= 1)
		{
			return string.Empty;
		}
		return match.Groups[1].Value;
	}

	private string GetString(MatchCollection matches)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Match match in matches)
		{
			stringBuilder.AppendLine(GetString(match));
		}
		return stringBuilder.ToString();
	}

	private Regex CreateRegex(string pattern, RegexOptions options, TimeSpan timeout)
	{
		try
		{
			return new Regex(pattern, options, timeout);
		}
		catch (ArgumentException)
		{
			throw new CompliancePolicyValidationException("Invalid regex pattern - {0}", pattern);
		}
	}
}
