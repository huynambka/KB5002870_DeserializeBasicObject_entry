using System;
using System.Globalization;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AAD RID: 6829
	internal sealed class RotationHashCrossWorkload : RotationHash
	{
		// Token: 0x060110FC RID: 69884 RVA: 0x0069BC55 File Offset: 0x00699E55
		public RotationHashCrossWorkload(IFlight flight)
			: base(flight)
		{
		}

		// Token: 0x060110FD RID: 69885 RVA: 0x0069BC5E File Offset: 0x00699E5E
		protected override HashAlgorithm GetHashAlgorithm()
		{
			return SHA256.Create();
		}

		// Token: 0x060110FE RID: 69886 RVA: 0x0069BC65 File Offset: 0x00699E65
		protected override string GetTenant(string siteSubscriptionId, string companyId)
		{
			return companyId;
		}

		// Token: 0x060110FF RID: 69887 RVA: 0x0069BC68 File Offset: 0x00699E68
		protected override void GetBucketRange(int rangeSize, out int begin, out int end)
		{
			begin = 0;
			end = rangeSize - 1;
		}

		// Token: 0x06011100 RID: 69888 RVA: 0x0069BC74 File Offset: 0x00699E74
		protected override string GetTenantHashInput(string tenant, string numberLine)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { numberLine, tenant });
		}
	}
}
