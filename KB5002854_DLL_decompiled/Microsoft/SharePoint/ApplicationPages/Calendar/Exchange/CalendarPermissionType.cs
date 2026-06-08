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
public class CalendarPermissionType : BasePermissionType
{
	private CalendarPermissionReadAccessType readItemsField;

	private bool readItemsFieldSpecified;

	private CalendarPermissionLevelType calendarPermissionLevelField;

	[XmlElement(Order = 0)]
	public CalendarPermissionReadAccessType ReadItems
	{
		get
		{
			return readItemsField;
		}
		set
		{
			readItemsField = value;
		}
	}

	[XmlIgnore]
	public bool ReadItemsSpecified
	{
		get
		{
			return readItemsFieldSpecified;
		}
		set
		{
			readItemsFieldSpecified = value;
		}
	}

	[XmlElement(Order = 1)]
	public CalendarPermissionLevelType CalendarPermissionLevel
	{
		get
		{
			return calendarPermissionLevelField;
		}
		set
		{
			calendarPermissionLevelField = value;
		}
	}
}
