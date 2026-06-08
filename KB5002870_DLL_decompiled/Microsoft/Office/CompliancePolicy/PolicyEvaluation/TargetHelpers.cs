namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal static class TargetHelpers
{
	private static readonly char[] ParameterSeparator = new char[1] { ':' };

	public static string ParseParameterizedTarget(string targetString, out string parameter)
	{
		if (string.IsNullOrWhiteSpace(targetString))
		{
			throw new CompliancePolicyParserException("Target string cannot be empty");
		}
		string[] array = targetString.Split(ParameterSeparator, 2);
		parameter = ((array.Length > 1) ? array[1] : string.Empty);
		return array[0];
	}
}
