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
[XmlInclude(typeof(CalendarViewType))]
[XmlInclude(typeof(ContactsViewType))]
[XmlInclude(typeof(FractionalPageViewType))]
[XmlInclude(typeof(IndexedPageViewType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BasePagingType
{
	private int maxEntriesReturnedField;

	private bool maxEntriesReturnedFieldSpecified;

	[XmlAttribute]
	public int MaxEntriesReturned
	{
		get
		{
			return maxEntriesReturnedField;
		}
		set
		{
			maxEntriesReturnedField = value;
		}
	}

	[XmlIgnore]
	public bool MaxEntriesReturnedSpecified
	{
		get
		{
			return maxEntriesReturnedFieldSpecified;
		}
		set
		{
			maxEntriesReturnedFieldSpecified = value;
		}
	}
}
