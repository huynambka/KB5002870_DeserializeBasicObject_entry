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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class MovedCopiedEventType : BaseObjectChangedEventType
{
	private object item1Field;

	private FolderIdType oldParentFolderIdField;

	[XmlElement("OldFolderId", typeof(FolderIdType))]
	[XmlElement("OldItemId", typeof(ItemIdType))]
	public object Item1
	{
		get
		{
			return item1Field;
		}
		set
		{
			item1Field = value;
		}
	}

	public FolderIdType OldParentFolderId
	{
		get
		{
			return oldParentFolderIdField;
		}
		set
		{
			oldParentFolderIdField = value;
		}
	}
}
