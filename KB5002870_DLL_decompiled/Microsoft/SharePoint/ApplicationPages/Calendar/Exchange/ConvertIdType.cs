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
public class ConvertIdType : BaseRequestType
{
	private AlternateIdBaseType[] sourceIdsField;

	private IdFormatType destinationFormatField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("AlternateId", typeof(AlternateIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("AlternatePublicFolderId", typeof(AlternatePublicFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("AlternatePublicFolderItemId", typeof(AlternatePublicFolderItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public AlternateIdBaseType[] SourceIds
	{
		get
		{
			return sourceIdsField;
		}
		set
		{
			sourceIdsField = value;
		}
	}

	[XmlAttribute]
	public IdFormatType DestinationFormat
	{
		get
		{
			return destinationFormatField;
		}
		set
		{
			destinationFormatField = value;
		}
	}
}
