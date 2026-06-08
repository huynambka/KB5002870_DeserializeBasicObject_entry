using System.Globalization;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal sealed class RotationHashCrossWorkload : RotationHash
{
	public RotationHashCrossWorkload(IFlight flight)
		: base(flight)
	{
	}

	protected override HashAlgorithm GetHashAlgorithm()
	{
		return SHA256.Create();
	}

	protected override string GetTenant(string siteSubscriptionId, string companyId)
	{
		return companyId;
	}

	protected override void GetBucketRange(int rangeSize, out int begin, out int end)
	{
		begin = 0;
		end = rangeSize - 1;
	}

	protected override string GetTenantHashInput(string tenant, string numberLine)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { numberLine, tenant });
	}
}
