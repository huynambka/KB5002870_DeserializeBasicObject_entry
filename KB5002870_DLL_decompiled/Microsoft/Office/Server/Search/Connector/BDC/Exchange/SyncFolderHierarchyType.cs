using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SyncFolderHierarchyType : BaseRequestType
{
	private FolderResponseShapeType folderShapeField;

	private TargetFolderIdType syncFolderIdField;

	private string syncStateField;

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
