using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IClientSideAssemblyUrlGenerator
{
	string GetAssemblyUrl(SPClientSideApplicationManifest appManifest, CultureInfo culture, bool useDebugScript);
}
