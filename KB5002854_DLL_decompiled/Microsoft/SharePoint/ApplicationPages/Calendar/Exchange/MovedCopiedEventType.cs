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
public class MovedCopiedEventType : BaseObjectChangedEventType
{
	private object item1Field;

	private FolderIdType oldParentFolderIdField;

	[XmlElement("OldFolderId", typeof(FolderIdType), Order = 0)]
	[XmlElement("OldItemId", typeof(ItemIdType), Order = 0)]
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

	[XmlElement(Order = 1)]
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
