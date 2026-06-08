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
public class EmailAddress
{
	private string nameField;

	private string addressField;

	private string routingTypeField;

	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	public string Address
	{
		get
		{
			return addressField;
		}
		set
		{
			addressField = value;
		}
	}

	public string RoutingType
	{
		get
		{
			return routingTypeField;
		}
		set
		{
			routingTypeField = value;
		}
	}
}
