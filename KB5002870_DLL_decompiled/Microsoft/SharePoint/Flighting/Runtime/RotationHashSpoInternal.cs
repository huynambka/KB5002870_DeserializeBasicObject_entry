using System.Globalization;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class RotationHashSpoInternal : RotationHash
{
	public RotationHashSpoInternal(IFlight flight)
		: base(flight)
	{
	}

	protected override HashAlgorithm GetHashAlgorithm()
	{
		return MD5.Create();
	}

	protected override string GetTenant(string siteSubscriptionId, string companyId)
	{
		return siteSubscriptionId;
	}

	protected override void GetBucketRange(int rangeSize, out int begin, out int end)
	{
		begin = ComputeHash(Flight.Name);
		end = (begin + rangeSize - 1) % 1000;
	}

	protected override string GetTenantHashInput(string tenant, string numberLine)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { numberLine, tenant });
	}
}
