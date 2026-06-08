using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Classification;

public sealed class RuleDefinitionDetails
{
	private int recommendedConfidence;

	public int RecommendedConfidence
	{
		get
		{
			return recommendedConfidence;
		}
		set
		{
			ArgumentValidator.ThrowIfZeroOrNegative("RecommendedConfidence", value);
			recommendedConfidence = value;
		}
	}

	public Guid RuleId { get; set; }

	public IDictionary<string, CLASSIFICATION_DEFINITION_DETAILS> LocalizableDetails { get; set; }

	internal RuleDefinitionDetails Clone()
	{
		return (RuleDefinitionDetails)MemberwiseClone();
	}
}
