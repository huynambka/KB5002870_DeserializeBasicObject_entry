using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class GroupAttendeeConflictData : AttendeeConflictData
{
	private int numberOfMembersField;

	private int numberOfMembersAvailableField;

	private int numberOfMembersWithConflictField;

	private int numberOfMembersWithNoDataField;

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
