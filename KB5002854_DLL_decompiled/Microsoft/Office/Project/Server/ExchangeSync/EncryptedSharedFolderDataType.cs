using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class EncryptedSharedFolderDataType
{
	private XmlElement tokenField;

	private XmlElement dataField;

	public XmlElement Token
	{
		get
		{
			return tokenField;
		}
		set
		{
			tokenField = value;
		}
	}

	public XmlElement Data
	{
		get
		{
			return dataField;
		}
		set
		{
			dataField = value;
		}
	}
}
