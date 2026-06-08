using System;
using System.Globalization;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AAE RID: 6830
	internal class RotationHashSpoInternal : RotationHash
	{
		// Token: 0x06011101 RID: 69889 RVA: 0x0069BCA0 File Offset: 0x00699EA0
		public RotationHashSpoInternal(IFlight flight)
			: base(flight)
		{
		}

		// Token: 0x06011102 RID: 69890 RVA: 0x0069BCA9 File Offset: 0x00699EA9
		protected override HashAlgorithm GetHashAlgorithm()
		{
			return MD5.Create();
		}

		// Token: 0x06011103 RID: 69891 RVA: 0x0069BCB0 File Offset: 0x00699EB0
		protected override string GetTenant(string siteSubscriptionId, string companyId)
		{
			return siteSubscriptionId;
		}

		// Token: 0x06011104 RID: 69892 RVA: 0x0069BCB3 File Offset: 0x00699EB3
		protected override void GetBucketRange(int rangeSize, out int begin, out int end)
		{
			begin = base.ComputeHash(this.Flight.Name);
			end = (begin + rangeSize - 1) % 1000;
		}

		// Token: 0x06011105 RID: 69893 RVA: 0x0069BCD8 File Offset: 0x00699ED8
		protected override string GetTenantHashInput(string tenant, string numberLine)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { numberLine, tenant });
		}
	}
}
