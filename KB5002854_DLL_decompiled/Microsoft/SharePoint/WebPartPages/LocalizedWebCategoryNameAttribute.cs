namespace Microsoft.SharePoint.WebPartPages;

internal sealed class LocalizedWebCategoryNameAttribute : SPWebCategoryNameAttribute
{
	public override string CategoryName => WebPartPageResource.GetString(base.CategoryNameValue);

	internal LocalizedWebCategoryNameAttribute()
	{
	}

	internal LocalizedWebCategoryNameAttribute(string resKey)
		: base(resKey)
	{
	}
}
