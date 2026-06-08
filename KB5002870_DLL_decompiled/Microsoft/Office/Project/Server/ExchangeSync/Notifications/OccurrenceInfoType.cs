using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class OccurrenceInfoType
{
	private ItemIdType itemIdField;

	private DateTime startField;

	private DateTime endField;

	private DateTime originalStartField;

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
