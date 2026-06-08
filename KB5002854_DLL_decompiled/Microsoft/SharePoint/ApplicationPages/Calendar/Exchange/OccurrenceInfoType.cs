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
public class OccurrenceInfoType
{
	private ItemIdType itemIdField;

	private DateTime startField;

	private DateTime endField;

	private DateTime originalStartField;

	[XmlElement(Order = 0)]
	public ItemIdType ItemId
	{
		get
		{
			return itemIdField;
		}
		set
		{
			itemIdField = value;
		}
	}

	[XmlElement(Order = 1)]
	public DateTime Start
	{
		get
		{
			return startField;
		}
		set
		{
			startField = value;
		}
	}

	[XmlElement(Order = 2)]
	public DateTime End
	{
		get
		{
			return endField;
		}
		set
		{
			endField = value;
		}
	}

	[XmlElement(Order = 3)]
	public DateTime OriginalStart
	{
		get
		{
			return originalStartField;
		}
		set
		{
			originalStartField = value;
		}
	}
}
