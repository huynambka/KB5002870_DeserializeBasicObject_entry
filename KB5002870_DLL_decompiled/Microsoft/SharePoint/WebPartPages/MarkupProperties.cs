namespace Microsoft.SharePoint.WebPartPages;

internal class MarkupProperties
{
	private string _properties = string.Empty;

	private string _preview = string.Empty;

	private string _error = string.Empty;

	public string Properties
	{
		get
		{
			return _properties;
		}
		set
		{
			_properties = value;
		}
	}

	public string Preview
	{
		get
		{
			return _preview;
		}
		set
		{
			_preview = value;
		}
	}

	public string Error
	{
		get
		{
			return _error;
		}
		set
		{
			_error = value;
		}
	}
}
