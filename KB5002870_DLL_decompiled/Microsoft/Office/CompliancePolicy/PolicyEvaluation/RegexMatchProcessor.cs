using System;
using System.Text.RegularExpressions;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class RegexMatchProcessor : TextScanProcessor
{
	private const string PatternPropertyName = "pattern";

	private Regex regex;

	public RegexMatchProcessor(TextScanProcessorData processorData, CreationContext creationContext)
		: base(processorData, creationContext)
	{
		string stringProperty = LoaderUtilities.GetStringProperty(processorData.Properties, "pattern", processorData.Name);
		try
		{
			regex = new Regex(stringProperty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60.0));
		}
		catch (ArgumentException innerException)
		{
			throw new CompliancePolicyValidationException($"Regex match processor '{base.Id}' contains an invalid regex pattern '{stringProperty}'", innerException);
		}
	}

	public static RegexMatchProcessor Create(TextScanProcessorData processorData, CreationContext creationContext)
	{
		return new RegexMatchProcessor(processorData, creationContext);
	}

	protected override bool OnEvaluate(string scanString)
	{
		if (scanString == null)
		{
			throw new CompliancePolicyValidationException($"Regex match processor evaluation for '{base.Id}' resulted in an error. Error: scan string cannot be null");
		}
		try
		{
			return regex.IsMatch(scanString);
		}
		catch (RegexMatchTimeoutException innerException)
		{
			throw new CompliancePolicyValidationException($"Failed to perform regex match for '{base.Id}' due to timeout", innerException);
		}
	}
}
