using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "lookupColumn", RequiredRight = ResourceRight.None, ServerTypeId = "adfe9579-bb83-4edb-b798-72109d746ecb", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class LookupColumnFacet : BaseColumnFacet
{
	private bool? m_allowMultipleValues;

	private bool? m_allowUnlimitedLength;

	[ClientCallableProperty(Name = "allowMultipleValues", RequiredRight = ResourceRight.None)]
	public bool AllowMultipleValues
	{
		get
		{
			return m_allowMultipleValues == true;
		}
		set
		{
			m_allowMultipleValues = value;
		}
	}

	[ClientCallableProperty(Name = "allowUnlimitedLength", RequiredRight = ResourceRight.None)]
	public bool AllowUnlimitedLength
	{
		get
		{
			return m_allowUnlimitedLength == true;
		}
		set
		{
			m_allowUnlimitedLength = value;
		}
	}

	[ClientCallableProperty(Name = "columnName", RequiredRight = ResourceRight.None)]
	public string ColumnName { get; set; }

	[ClientCallableProperty(Name = "listId", RequiredRight = ResourceRight.None)]
	public string ListId { get; set; }

	[ClientCallableProperty(Name = "primaryLookupColumnId", RequiredRight = ResourceRight.None)]
	public string PrimaryLookupColumnId { get; set; }

	internal override SPFieldType Type => (SPFieldType)7;

	public LookupColumnFacet()
	{
	}

	public LookupColumnFacet(ISPFieldLookupWrapper field)
	{
		AllowMultipleValues = field.AllowMultipleValues;
		AllowUnlimitedLength = field.UnlimitedLengthInDocumentLibrary;
		ColumnName = field.LookupFieldName;
		ListId = field.LookupListId;
		PrimaryLookupColumnId = field.PrimaryFieldId;
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (field is ISPFieldLookupWrapper iSPFieldLookupWrapper)
		{
			if (m_allowMultipleValues.HasValue)
			{
				iSPFieldLookupWrapper.AllowMultipleValues = m_allowMultipleValues == true;
			}
			if (ColumnName != null)
			{
				iSPFieldLookupWrapper.LookupFieldName = ColumnName;
			}
			if (ListId != null)
			{
				iSPFieldLookupWrapper.LookupListId = ListId;
			}
			if (PrimaryLookupColumnId != null)
			{
				iSPFieldLookupWrapper.PrimaryFieldId = PrimaryLookupColumnId;
			}
			if (m_allowUnlimitedLength.HasValue)
			{
				iSPFieldLookupWrapper.UnlimitedLengthInDocumentLibrary = m_allowUnlimitedLength == true;
			}
		}
	}
}
