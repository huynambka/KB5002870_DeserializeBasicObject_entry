using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetSharingMetadataResponseMessageType : ResponseMessageType
{
	private EncryptedSharedFolderDataType[] encryptedSharedFolderDataCollectionField;

	private InvalidRecipientType[] invalidRecipientsField;

	[XmlArrayItem("EncryptedSharedFolderData", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public EncryptedSharedFolderDataType[] EncryptedSharedFolderDataCollection
	{
		get
		{
			return encryptedSharedFolderDataCollectionField;
		}
		set
		{
			encryptedSharedFolderDataCollectionField = value;
		}
	}

	[XmlArrayItem("InvalidRecipient", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public InvalidRecipientType[] InvalidRecipients
	{
		get
		{
			return invalidRecipientsField;
		}
		set
		{
			invalidRecipientsField = value;
		}
	}
}
