using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldCreationInformation", ServerTypeId = "{46C21C03-8E93-4e5a-BF90-228366397C9A}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
internal class SPFieldCreationInformation
{
	private string m_title;

	private int m_type;

	private bool m_required;

	private bool m_isCompactName;

	private Guid m_lookupListId;

	private Guid m_lookupWebId;

	private StringCollection m_choices;

	private string m_lookupFieldName;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[ClientCallable(Name = "FieldTypeKind")]
	public int Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	[ClientCallable]
	public bool Required
	{
		get
		{
			return m_required;
		}
		set
		{
			m_required = value;
		}
	}

	[ClientCallable]
	public bool IsCompactName
	{
		get
		{
			return m_isCompactName;
		}
		set
		{
			m_isCompactName = value;
		}
	}

	[ClientCallable]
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

	[ClientCallable]
	public Guid LookupWebId
	{
		get
		{
			return m_lookupWebId;
		}
		set
		{
			m_lookupWebId = value;
		}
	}

	[ClientCallable]
	public StringCollection Choices
	{
		get
		{
			return m_choices;
		}
		set
		{
			m_choices = value;
		}
	}

	[ClientCallable]
	public string LookupFieldName
	{
		get
		{
			return m_lookupFieldName;
		}
		set
		{
			m_lookupFieldName = value;
		}
	}
}
