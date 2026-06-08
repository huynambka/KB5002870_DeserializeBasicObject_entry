using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldLookupWrapper : SPFieldWrapper, ISPFieldLookupWrapper, ISPFieldWrapper
{
	private readonly SPFieldLookup m_field;

	public bool AllowMultipleValues
	{
		get
		{
			return m_field.AllowMultipleValues;
		}
		set
		{
			m_field.AllowMultipleValues = value;
		}
	}

	public string LookupFieldName
	{
		get
		{
			return m_field.LookupField;
		}
		set
		{
			m_field.LookupField = value;
		}
	}

	public string LookupListId
	{
		get
		{
			return FileServiceHelper.EnsureConsistentGuidFormat(m_field.LookupList);
		}
		set
		{
			m_field.lookupList = value;
		}
	}

	public string PrimaryFieldId
	{
		get
		{
			return FileServiceHelper.EnsureConsistentGuidFormat(m_field.PrimaryFieldId);
		}
		set
		{
			m_field.PrimaryFieldId = value;
		}
	}

	public bool UnlimitedLengthInDocumentLibrary
	{
		get
		{
			return m_field.UnlimitedLengthInDocumentLibrary;
		}
		set
		{
			m_field.UnlimitedLengthInDocumentLibrary = value;
		}
	}

	public SPFieldLookupWrapper(SPFieldLookup field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
