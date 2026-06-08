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
public class GetFolderType : BaseRequestType
{
	private FolderResponseShapeType folderShapeField;

	private BaseFolderIdType[] folderIdsField;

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
