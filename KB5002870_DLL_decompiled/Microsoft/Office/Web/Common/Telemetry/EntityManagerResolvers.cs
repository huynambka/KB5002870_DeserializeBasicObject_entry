using Microsoft.Office.Web.Common.IoC;

namespace Microsoft.Office.Web.Common.Telemetry;

internal class EntityManagerResolvers
{
	public static IEntityDataFactory ResolveEntityDataFactory(IContainer container, bool onlyResolve)
	{
		if (!onlyResolve)
		{
			return new EntityData.Factory();
		}
		return null;
	}
}
