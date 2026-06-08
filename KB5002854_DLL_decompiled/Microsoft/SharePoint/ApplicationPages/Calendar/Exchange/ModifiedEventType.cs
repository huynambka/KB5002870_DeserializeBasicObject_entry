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
public class ModifiedEventType : BaseObjectChangedEventType
{
	private int unreadCountField;

	private bool unreadCountFieldSpecified;

	[XmlElement(Order = 0)]
	public int UnreadCount
	{
		get
		{
			return unreadCountField;
		}
		set
		{
			unreadCountField = value;
		}
	}

	[XmlIgnore]
	public bool UnreadCountSpecified
	{
		get
		{
			return unreadCountFieldSpecified;
		}
		set
		{
			unreadCountFieldSpecified = value;
		}
	}
}
