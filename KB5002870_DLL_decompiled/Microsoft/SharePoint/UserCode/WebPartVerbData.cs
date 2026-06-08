using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class WebPartVerbData
{
	internal string ID;

	internal string Text;

	internal string Description;

	internal string ClientClickHandler;

	internal bool Enabled;

	internal bool Checked;

	internal string ImageUrl;
}
