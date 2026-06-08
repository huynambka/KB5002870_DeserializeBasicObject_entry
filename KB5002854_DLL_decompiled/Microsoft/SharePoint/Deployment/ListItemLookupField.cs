using System;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemLookupField : ListItemField
{
	private Guid m_lookupListId;

	private bool m_isUserLookup;

	private bool m_isMultiValue;

	public Guid LookupListId
	{
		get
		{
			return m_lookupListId;
		}
		set
		{
			m_lookupListId = value;
		}
	}

	public bool IsUserLookup
	{
		get
		{
			return m_isUserLookup;
		}
		set
		{
			m_isUserLookup = value;
		}
	}

	public bool IsMultiValue
	{
		get
		{
			return m_isMultiValue;
		}
		set
		{
			m_isMultiValue = value;
		}
	}

	public ListItemLookupField(string name, string sqlColumnName, int row, string lookupList, bool isMultipleValue, Guid fieldId)
		: base(name, sqlColumnName, row)
	{
		if (lookupList == "UserInfo")
		{
			m_isUserLookup = true;
		}
		else if (ContentTypeSerializer.IsPossibleListGuidLookup(lookupList))
		{
			m_lookupListId = new Guid(lookupList);
		}
		m_isMultiValue = isMultipleValue;
		base.Id = fieldId;
	}
}
