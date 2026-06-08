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
[XmlInclude(typeof(RoomType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class DirectoryEntryType
{
	private EmailAddressType idField;

	public EmailAddressType Id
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
}
