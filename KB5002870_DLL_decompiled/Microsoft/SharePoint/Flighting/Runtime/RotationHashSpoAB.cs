using System;
using System.Globalization;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal sealed class RotationHashSpoAB : RotationHashSpoInternal
{
	private IFlightAB FlightAB;

	public RotationHashSpoAB(IFlight flight)
		: base(flight)
	{
		FlightAB = flight as IFlightAB;
		if (FlightAB == null)
		{
			string message = $"Cannot initialize RotationHashSpoAB instance with flight {flight.Name} because it is not a AB testing flight";
			throw new ArgumentException(message);
		}
		if (string.IsNullOrWhiteSpace(FlightAB.RotationSeed))
		{
			string message2 = $"Cannot initialize RotationHashSpoAB instance with flight {flight.Name} because its RotationSeed is not set";
			throw new ArgumentException(message2);
		}
	}

	public override bool ShouldRotate(string user, string siteSubscriptionId, string companyId)
	{
		if (FlightAB.EndTimeUtc < DateTime.UtcNow)
		{
			return false;
		}
		return base.ShouldRotate(user, siteSubscriptionId, companyId);
	}

	protected override string GetTenantHashInput(string tenant, string numberLine)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[3] { numberLine, tenant, FlightAB.RotationSeed });
	}

	protected override string GetUserHashInput(string user, string numberLine)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[3] { numberLine, user, FlightAB.RotationSeed });
	}
}
