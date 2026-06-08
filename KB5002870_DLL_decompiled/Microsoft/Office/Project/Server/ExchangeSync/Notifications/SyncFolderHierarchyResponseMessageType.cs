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
public class SyncFolderHierarchyResponseMessageType : ResponseMessageType
{
	private string syncStateField;

	private bool includesLastFolderInRangeField;

	private bool includesLastFolderInRangeFieldSpecified;

	private SyncFolderHierarchyChangesType changesField;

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

	public bool IncludesLastFolderInRange
	{
		get
		{
			return includesLastFolderInRangeField;
		}
		set
		{
			includesLastFolderInRangeField = value;
		}
	}

	[XmlIgnore]
	public bool IncludesLastFolderInRangeSpecified
	{
		get
		{
			return includesLastFolderInRangeFieldSpecified;
		}
		set
		{
			includesLastFolderInRangeFieldSpecified = value;
		}
	}

	public SyncFolderHierarchyChangesType Changes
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
