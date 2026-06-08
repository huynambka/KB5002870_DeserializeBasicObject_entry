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
public class AlternatePublicFolderItemIdType : AlternatePublicFolderIdType
{
	private string itemIdField;

	[XmlAttribute]
	public string ItemId
	{
		get
		{
			return itemIdField;
		}
		set
		{
			itemIdField = value;
		}
	}
}
