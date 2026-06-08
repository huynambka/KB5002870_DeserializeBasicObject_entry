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
public class CreateManagedFolderRequestType : BaseRequestType
{
	private string[] folderNamesField;

	private EmailAddressType mailboxField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("FolderName", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public string[] FolderNames
	{
		get
		{
			return folderNamesField;
		}
		set
		{
			folderNamesField = value;
		}
	}

	[XmlElement(Order = 1)]
	public EmailAddressType Mailbox
	{
		get
		{
			return mailboxField;
		}
		set
		{
			mailboxField = value;
		}
	}
}
