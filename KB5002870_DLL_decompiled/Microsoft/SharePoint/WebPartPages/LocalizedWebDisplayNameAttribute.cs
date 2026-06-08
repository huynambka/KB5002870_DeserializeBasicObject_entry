using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class LocalizedWebDisplayNameAttribute : WebDisplayNameAttribute
{
	public override string DisplayName => WebPartPageResource.GetString(base.DisplayNameValue);

	internal LocalizedWebDisplayNameAttribute()
	{
	}

	internal LocalizedWebDisplayNameAttribute(string resKey)
		: base(resKey)
	{
	}
}
