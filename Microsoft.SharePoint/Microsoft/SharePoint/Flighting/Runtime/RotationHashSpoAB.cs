using System;
using System.Globalization;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AAF RID: 6831
	internal sealed class RotationHashSpoAB : RotationHashSpoInternal
	{
		// Token: 0x06011106 RID: 69894 RVA: 0x0069BD04 File Offset: 0x00699F04
		public RotationHashSpoAB(IFlight flight)
			: base(flight)
		{
			this.FlightAB = flight as IFlightAB;
			if (this.FlightAB == null)
			{
				string text = string.Format("Cannot initialize RotationHashSpoAB instance with flight {0} because it is not a AB testing flight", flight.Name);
				throw new ArgumentException(text);
			}
			if (string.IsNullOrWhiteSpace(this.FlightAB.RotationSeed))
			{
				string text2 = string.Format("Cannot initialize RotationHashSpoAB instance with flight {0} because its RotationSeed is not set", flight.Name);
				throw new ArgumentException(text2);
			}
		}

		// Token: 0x06011107 RID: 69895 RVA: 0x0069BD6E File Offset: 0x00699F6E
		public override bool ShouldRotate(string user, string siteSubscriptionId, string companyId)
		{
			return !(this.FlightAB.EndTimeUtc < DateTime.UtcNow) && base.ShouldRotate(user, siteSubscriptionId, companyId);
		}

		// Token: 0x06011108 RID: 69896 RVA: 0x0069BD94 File Offset: 0x00699F94
		protected override string GetTenantHashInput(string tenant, string numberLine)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[]
			{
				numberLine,
				tenant,
				this.FlightAB.RotationSeed
			});
		}

		// Token: 0x06011109 RID: 69897 RVA: 0x0069BDD0 File Offset: 0x00699FD0
		protected override string GetUserHashInput(string user, string numberLine)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[]
			{
				numberLine,
				user,
				this.FlightAB.RotationSeed
			});
		}

		// Token: 0x0400AEF6 RID: 44790
		private IFlightAB FlightAB;
	}
}
