namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IStaticContentAdapter
{
	string Resolve(string relativePath, bool includeFixedRelativePath = true, string appPrefixOverrideSetting = null, string sharedHostNameOverrideSetting = null);
}
