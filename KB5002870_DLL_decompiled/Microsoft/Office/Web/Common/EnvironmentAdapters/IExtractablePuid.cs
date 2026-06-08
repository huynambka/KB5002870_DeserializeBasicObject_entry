namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IExtractablePuid
{
	ulong GetPuid();

	bool TryGetPuid(out ulong puid);
}
