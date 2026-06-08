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
public class AttachmentIdType : RequestAttachmentIdType
{
	private string rootItemIdField;

	private string rootItemChangeKeyField;

	[XmlAttribute]
	public string RootItemId
	{
		get
		{
			return rootItemIdField;
		}
		set
		{
			rootItemIdField = value;
		}
	}

	[XmlAttribute]
	public string RootItemChangeKey
	{
		get
		{
			return rootItemChangeKeyField;
		}
		set
		{
			rootItemChangeKeyField = value;
		}
	}
}
