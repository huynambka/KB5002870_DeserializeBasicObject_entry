namespace Microsoft.SharePoint.Deployment;

internal class ListItemFieldValue : ListItemField
{
	private string m_Value;

	private string m_Value2;

	public string Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	public string Value2
	{
		get
		{
			return m_Value2;
		}
		set
		{
			m_Value2 = value;
		}
	}

	public ListItemFieldValue()
	{
	}

	public ListItemFieldValue(ListItemField field)
		: this(field, string.Empty)
	{
	}

	public ListItemFieldValue(ListItemField field, string value)
		: this(field, value, null)
	{
	}

	public ListItemFieldValue(ListItemField field, string value, string value2)
	{
		base.Row = field.Row;
		base.SqlColumnName = field.SqlColumnName;
		base.SqlColumnName2 = field.SqlColumnName2;
		base.Name = field.Name;
		base.Id = field.Id;
		if (field is ListItemFieldValue listItemFieldValue)
		{
			m_Value = listItemFieldValue.Value;
			m_Value2 = listItemFieldValue.Value2;
		}
		else
		{
			m_Value = value;
			m_Value2 = value2;
		}
	}
}
