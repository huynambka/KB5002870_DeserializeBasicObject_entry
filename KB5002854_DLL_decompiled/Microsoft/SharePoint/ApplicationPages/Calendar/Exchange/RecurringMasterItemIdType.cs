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
public class RecurringMasterItemIdType : BaseItemIdType
{
	private string occurrenceIdField;

	private string changeKeyField;

	[XmlAttribute]
	public string OccurrenceId
	{
		get
		{
			return occurrenceIdField;
		}
		set
		{
			occurrenceIdField = value;
		}
	}

	[XmlAttribute]
	public string ChangeKey
	{
		get
		{
			return changeKeyField;
		}
		set
		{
			changeKeyField = value;
		}
	}
}
