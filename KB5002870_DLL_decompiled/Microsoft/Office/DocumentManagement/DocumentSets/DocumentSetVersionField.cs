using System;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

public struct DocumentSetVersionField
{
	private Guid m_Id;

	private object m_Value;

	private string m_Title;

	private string m_FormattedValue;

	private bool m_IsFieldFound;

	private string m_validatedString;

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public object Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
			ValidatedString = null;
		}
	}

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public string FormattedValue
	{
		get
		{
			return m_FormattedValue;
		}
		set
		{
			m_FormattedValue = value;
		}
	}

	public bool IsFieldFound
	{
		get
		{
			return m_IsFieldFound;
		}
		set
		{
			m_IsFieldFound = value;
		}
	}

	internal string ValidatedString
	{
		get
		{
			return m_validatedString;
		}
		set
		{
			m_validatedString = value;
		}
	}
}
