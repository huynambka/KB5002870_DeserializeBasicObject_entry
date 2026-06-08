using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Upgrade;

internal sealed class SharedResourceProvider12Collection : SPPersistedChildCollection<SharedResourceProvider12>
{
	public SharedResourceProvider12Collection(SPFarm farm)
		: base((SPPersistedObject)(object)farm)
	{
	}
}
