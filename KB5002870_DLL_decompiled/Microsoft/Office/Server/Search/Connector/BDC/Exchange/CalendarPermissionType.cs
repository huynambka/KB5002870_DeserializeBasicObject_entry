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
public class CalendarPermissionType : BasePermissionType
{
	private CalendarPermissionReadAccessType readItemsField;

	private bool readItemsFieldSpecified;

	private CalendarPermissionLevelType calendarPermissionLevelField;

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
