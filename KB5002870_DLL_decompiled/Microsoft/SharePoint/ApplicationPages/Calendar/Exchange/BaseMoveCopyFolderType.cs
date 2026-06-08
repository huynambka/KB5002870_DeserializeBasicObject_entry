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
[XmlInclude(typeof(CopyFolderType))]
[XmlInclude(typeof(MoveFolderType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class BaseMoveCopyFolderType : BaseRequestType
{
	private TargetFolderIdType toFolderIdField;

	private BaseFolderIdType[] folderIdsField;

	[XmlElement(Order = 0)]
	public TargetFolderIdType ToFolderId
	{
		get
		{
			return toFolderIdField;
		}
		set
		{
			toFolderIdField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public BaseFolderIdType[] FolderIds
	{
		get
		{
			return folderIdsField;
		}
		set
		{
			folderIdsField = value;
		}
	}
}
