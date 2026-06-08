using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSideDevCookie
{
	bool IsEmpty { get; }

	string BuildId { get; }

	IEnumerable<string> ComponentIds { get; }

	string ModuleLoaderPath { get; }

	string ListItemSerializationOption { get; }

	bool NoRedirectOnJSError { get; }

	bool UseDebugScripts { get; }

	string DebugManifestsFile { get; }

	CultureInfo CurrentCulture { get; }
}
