using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class LocalizedWebDescriptionAttribute : WebDescriptionAttribute
{
	public override string Description => WebPartPageResource.GetString(base.DescriptionValue);

	internal LocalizedWebDescriptionAttribute()
	{
	}

	internal LocalizedWebDescriptionAttribute(string resKey)
		: base(resKey)
	{
	}
}
