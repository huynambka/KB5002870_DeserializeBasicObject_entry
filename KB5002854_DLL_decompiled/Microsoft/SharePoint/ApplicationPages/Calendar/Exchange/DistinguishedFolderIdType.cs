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
public class DistinguishedFolderIdType : BaseFolderIdType
{
	private EmailAddressType mailboxField;

	private DistinguishedFolderIdNameType idField;

	private string changeKeyField;

	[XmlElement(Order = 0)]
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

	[XmlAttribute]
	public DistinguishedFolderIdNameType Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string ChangeKey
	{
		get
		{
			return changeKeyField;
		}
		set
		{
			changeKeyField = value;
		}
	}
}
