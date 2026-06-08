using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal static class PackagingContextData
{
	internal static readonly List<string> LibrariesToExportList = new List<string> { "_catalogs/masterpage", "_catalogs/theme", "Style Library", "_themes", "SiteAssets" };
}
