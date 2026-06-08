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
public class GroupAttendeeConflictData : AttendeeConflictData
{
	private int numberOfMembersField;

	private int numberOfMembersAvailableField;

	private int numberOfMembersWithConflictField;

	private int numberOfMembersWithNoDataField;

	[XmlElement(Order = 0)]
	public int NumberOfMembers
	{
		get
		{
			return numberOfMembersField;
		}
		set
		{
			numberOfMembersField = value;
		}
	}

	[XmlElement(Order = 1)]
	public int NumberOfMembersAvailable
	{
		get
		{
			return numberOfMembersAvailableField;
		}
		set
		{
			numberOfMembersAvailableField = value;
		}
	}

	[XmlElement(Order = 2)]
	public int NumberOfMembersWithConflict
	{
		get
		{
			return numberOfMembersWithConflictField;
		}
		set
		{
			numberOfMembersWithConflictField = value;
		}
	}

	[XmlElement(Order = 3)]
	public int NumberOfMembersWithNoData
	{
		get
		{
			return numberOfMembersWithNoDataField;
		}
		set
		{
			numberOfMembersWithNoDataField = value;
		}
	}
}
