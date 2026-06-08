using Microsoft.Ceres.Flighting;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreBlockMisbehavingUsersFlighted : IFlighted
{
	public bool IsFlighted()
	{
		return VariantConfiguration.IsFeatureEnabled((ExpFeatureId)24);
	}
}
