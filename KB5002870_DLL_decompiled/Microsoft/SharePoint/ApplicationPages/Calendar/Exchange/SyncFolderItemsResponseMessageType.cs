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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SyncFolderItemsResponseMessageType : ResponseMessageType
{
	private string syncStateField;

	private bool includesLastItemInRangeField;

	private bool includesLastItemInRangeFieldSpecified;

	private SyncFolderItemsChangesType changesField;

	[XmlElement(Order = 0)]
	public string SyncState
	{
		get
		{
			return syncStateField;
		}
		set
		{
			syncStateField = value;
		}
	}

	[XmlElement(Order = 1)]
	public bool IncludesLastItemInRange
	{
		get
		{
			return includesLastItemInRangeField;
		}
		set
		{
			includesLastItemInRangeField = value;
		}
	}

	[XmlIgnore]
	public bool IncludesLastItemInRangeSpecified
	{
		get
		{
			return includesLastItemInRangeFieldSpecified;
		}
		set
		{
			includesLastItemInRangeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public SyncFolderItemsChangesType Changes
	{
		get
		{
			return changesField;
		}
		set
		{
			changesField = value;
		}
	}
}
