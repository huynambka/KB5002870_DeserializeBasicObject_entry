using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class DelegatePermissionsType
{
	private DelegateFolderPermissionLevelType calendarFolderPermissionLevelField;

	private bool calendarFolderPermissionLevelFieldSpecified;

	private DelegateFolderPermissionLevelType tasksFolderPermissionLevelField;

	private bool tasksFolderPermissionLevelFieldSpecified;

	private DelegateFolderPermissionLevelType inboxFolderPermissionLevelField;

	private bool inboxFolderPermissionLevelFieldSpecified;

	private DelegateFolderPermissionLevelType contactsFolderPermissionLevelField;

	private bool contactsFolderPermissionLevelFieldSpecified;

	private DelegateFolderPermissionLevelType notesFolderPermissionLevelField;

	private bool notesFolderPermissionLevelFieldSpecified;

	private DelegateFolderPermissionLevelType journalFolderPermissionLevelField;

	private bool journalFolderPermissionLevelFieldSpecified;

	[XmlElement(Order = 0)]
	public DelegateFolderPermissionLevelType CalendarFolderPermissionLevel
	{
		get
		{
			return calendarFolderPermissionLevelField;
		}
		set
		{
			calendarFolderPermissionLevelField = value;
		}
	}

	[XmlIgnore]
	public bool CalendarFolderPermissionLevelSpecified
	{
		get
		{
			return calendarFolderPermissionLevelFieldSpecified;
		}
		set
		{
			calendarFolderPermissionLevelFieldSpecified = value;
		}
	}

	[XmlElement(Order = 1)]
	public DelegateFolderPermissionLevelType TasksFolderPermissionLevel
	{
		get
		{
			return tasksFolderPermissionLevelField;
		}
		set
		{
			tasksFolderPermissionLevelField = value;
		}
	}

	[XmlIgnore]
	public bool TasksFolderPermissionLevelSpecified
	{
		get
		{
			return tasksFolderPermissionLevelFieldSpecified;
		}
		set
		{
			tasksFolderPermissionLevelFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public DelegateFolderPermissionLevelType InboxFolderPermissionLevel
	{
		get
		{
			return inboxFolderPermissionLevelField;
		}
		set
		{
			inboxFolderPermissionLevelField = value;
		}
	}

	[XmlIgnore]
	public bool InboxFolderPermissionLevelSpecified
	{
		get
		{
			return inboxFolderPermissionLevelFieldSpecified;
		}
		set
		{
			inboxFolderPermissionLevelFieldSpecified = value;
		}
	}

	[XmlElement(Order = 3)]
	public DelegateFolderPermissionLevelType ContactsFolderPermissionLevel
	{
		get
		{
			return contactsFolderPermissionLevelField;
		}
		set
		{
			contactsFolderPermissionLevelField = value;
		}
	}

	[XmlIgnore]
	public bool ContactsFolderPermissionLevelSpecified
	{
		get
		{
			return contactsFolderPermissionLevelFieldSpecified;
		}
		set
		{
			contactsFolderPermissionLevelFieldSpecified = value;
		}
	}

	[XmlElement(Order = 4)]
	public DelegateFolderPermissionLevelType NotesFolderPermissionLevel
	{
		get
		{
			return notesFolderPermissionLevelField;
		}
		set
		{
			notesFolderPermissionLevelField = value;
		}
	}

	[XmlIgnore]
	public bool NotesFolderPermissionLevelSpecified
	{
		get
		{
			return notesFolderPermissionLevelFieldSpecified;
		}
		set
		{
			notesFolderPermissionLevelFieldSpecified = value;
		}
	}

	[XmlElement(Order = 5)]
	public DelegateFolderPermissionLevelType JournalFolderPermissionLevel
	{
		get
		{
			return journalFolderPermissionLevelField;
		}
		set
		{
			journalFolderPermissionLevelField = value;
		}
	}

	[XmlIgnore]
	public bool JournalFolderPermissionLevelSpecified
	{
		get
		{
			return journalFolderPermissionLevelFieldSpecified;
		}
		set
		{
			journalFolderPermissionLevelFieldSpecified = value;
		}
	}
}
