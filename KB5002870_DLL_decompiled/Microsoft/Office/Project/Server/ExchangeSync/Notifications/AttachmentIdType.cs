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
