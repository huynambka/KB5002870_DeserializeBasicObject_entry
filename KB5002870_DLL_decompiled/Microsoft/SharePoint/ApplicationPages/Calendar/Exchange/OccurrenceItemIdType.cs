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
public class OccurrenceItemIdType : BaseItemIdType
{
	private string recurringMasterIdField;

	private string changeKeyField;

	private int instanceIndexField;

	[XmlAttribute]
	public string RecurringMasterId
	{
		get
		{
			return recurringMasterIdField;
		}
		set
		{
			recurringMasterIdField = value;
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

	[XmlAttribute]
	public int InstanceIndex
	{
		get
		{
			return instanceIndexField;
		}
		set
		{
			instanceIndexField = value;
		}
	}
}
