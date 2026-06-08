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
public class SyncFolderHierarchyResponseMessageType : ResponseMessageType
{
	private string syncStateField;

	private bool includesLastFolderInRangeField;

	private bool includesLastFolderInRangeFieldSpecified;

	private SyncFolderHierarchyChangesType changesField;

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

	[XmlElement(Order = 2)]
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
