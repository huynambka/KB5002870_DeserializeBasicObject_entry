namespace Microsoft.SharePoint.WebPartPages;

internal class SortFieldSpec
{
	private string fieldName;

	private bool ascending;

	public string FieldName
	{
		get
		{
			return fieldName;
		}
		set
		{
			fieldName = value;
		}
	}

	public bool Ascending
	{
		get
		{
			return ascending;
		}
		set
		{
			ascending = value;
		}
	}
}
