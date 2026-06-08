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
public class SyncFolderHierarchyType : BaseRequestType
{
	private FolderResponseShapeType folderShapeField;

	private TargetFolderIdType syncFolderIdField;

	private string syncStateField;

	[XmlElement(Order = 0)]
	public FolderResponseShapeType FolderShape
	{
		get
		{
			return folderShapeField;
		}
		set
		{
			folderShapeField = value;
		}
	}

	[XmlElement(Order = 1)]
	public TargetFolderIdType SyncFolderId
	{
		get
		{
			return syncFolderIdField;
		}
		set
		{
			syncFolderIdField = value;
		}
	}

	[XmlElement(Order = 2)]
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
}
