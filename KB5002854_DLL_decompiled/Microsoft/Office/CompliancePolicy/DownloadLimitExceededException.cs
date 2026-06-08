using System;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
public sealed class DownloadLimitExceededException : Exception
{
	public DownloadLimitExceededException(long size)
		: base($"The total download size limit ({size}) has been exceeded.")
	{
	}
}
