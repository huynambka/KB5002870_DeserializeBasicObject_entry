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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ContactsViewType : BasePagingType
{
	private string initialNameField;

	private string finalNameField;

	[XmlAttribute]
	public string InitialName
	{
		get
		{
			return initialNameField;
		}
		set
		{
			initialNameField = value;
		}
	}

	[XmlAttribute]
	public string FinalName
	{
		get
		{
			return finalNameField;
		}
		set
		{
			finalNameField = value;
		}
	}
}
