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
public class GetSharingFolderType : BaseRequestType
{
	private string smtpAddressField;

	private SharingDataType dataTypeField;

	private bool dataTypeFieldSpecified;

	private string sharedFolderIdField;

	public string SmtpAddress
	{
		get
		{
			return smtpAddressField;
		}
		set
		{
			smtpAddressField = value;
		}
	}

	public SharingDataType DataType
	{
		get
		{
			return dataTypeField;
		}
		set
		{
			dataTypeField = value;
		}
	}

	[XmlIgnore]
	public bool DataTypeSpecified
	{
		get
		{
			return dataTypeFieldSpecified;
		}
		set
		{
			dataTypeFieldSpecified = value;
		}
	}

	public string SharedFolderId
	{
		get
		{
			return sharedFolderIdField;
		}
		set
		{
			sharedFolderIdField = value;
		}
	}
}
