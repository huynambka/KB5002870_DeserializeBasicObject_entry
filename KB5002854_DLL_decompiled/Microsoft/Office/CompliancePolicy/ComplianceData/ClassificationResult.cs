using System;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public sealed class ClassificationResult
{
	public Guid ClassificationId { get; private set; }

	public int Count { get; private set; }

	public int Confidence { get; private set; }

	public ClassificationResult(Guid classificationId, int count, int confidence)
	{
		if (classificationId == Guid.Empty)
		{
			throw new ArgumentException($"classificationId is empty");
		}
		ClassificationId = classificationId;
		Count = count;
		Confidence = confidence;
	}
}
