using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal sealed class LocalizedWebDisplayNameAttribute : WebDisplayNameAttribute
{
	private bool isLocalized;

	public override string DisplayName
	{
		get
		{
			if (!isLocalized)
			{
				base.DisplayNameValue = Resources.GetString(ResourceFileType.Satellite, base.DisplayName, useUICulture: true);
				isLocalized = true;
			}
			return base.DisplayName;
		}
	}

	public LocalizedWebDisplayNameAttribute(string displayName)
		: base(displayName)
	{
	}
}
