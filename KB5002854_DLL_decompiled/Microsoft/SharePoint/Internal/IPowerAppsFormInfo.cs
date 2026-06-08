using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal;

internal interface IPowerAppsFormInfo
{
	string AppId { get; set; }

	AppRenderInfo AppRenderInfo { get; set; }

	string AdditionalData { get; set; }

	Dictionary<string, PowerAppsFormState> ContentTypeStates { get; set; }

	int Version { get; set; }
}
