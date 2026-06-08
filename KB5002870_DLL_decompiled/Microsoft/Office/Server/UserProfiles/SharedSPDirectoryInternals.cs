using System.Collections.Generic;
using Microsoft.Office.Server.Directory;

namespace Microsoft.Office.Server.UserProfiles;

internal static class SharedSPDirectoryInternals
{
	public static volatile AdapterManager CurrentAdapterManager;

	public static readonly Dictionary<string, long> SharePointProviderPropertyNameToUpaPropertyIdMap;

	public static readonly Dictionary<long, string> UpaPropertyIdToSharePointProviderPropertyNameMap;
}
