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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SyncFolderItemsResponseMessageType : ResponseMessageType
{
	private string syncStateField;

	private bool includesLastItemInRangeField;

	private bool includesLastItemInRangeFieldSpecified;

	private SyncFolderItemsChangesType changesField;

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
