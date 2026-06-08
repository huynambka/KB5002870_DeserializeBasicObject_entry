using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public class SubstitutionPair
{
	public string Token { get; set; }

	public string Value { get; set; }

	public SubstitutionPair()
	{
	}

	public SubstitutionPair(string token, string value)
	{
		Token = token;
		Value = value;
	}
}
