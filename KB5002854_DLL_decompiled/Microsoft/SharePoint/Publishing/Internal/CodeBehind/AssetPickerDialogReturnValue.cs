namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

internal class AssetPickerDialogReturnValue
{
	private string assetUrl;

	private string assetText;

	private string listItemFields;

	public string AssetUrl
	{
		get
		{
			return EnsureReturnValue(assetUrl);
		}
		set
		{
			assetUrl = value;
		}
	}

	public string AssetText
	{
		get
		{
			return EnsureReturnValue(assetText);
		}
		set
		{
			assetText = value;
		}
	}

	public string ListItemFields
	{
		get
		{
			return EnsureReturnValue(listItemFields);
		}
		set
		{
			listItemFields = value;
		}
	}

	public AssetPickerDialogReturnValue(string assetUrl, string assetText, string listItemFields)
	{
		this.assetUrl = assetUrl;
		this.assetText = assetText;
		this.listItemFields = listItemFields;
	}

	private static string EnsureReturnValue(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return value;
		}
		return string.Empty;
	}
}
