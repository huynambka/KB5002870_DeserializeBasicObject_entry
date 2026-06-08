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
public class SmtpDomain
{
	private string nameField;

	private bool includeSubdomainsField;

	private bool includeSubdomainsFieldSpecified;

	[XmlAttribute]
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

	[XmlAttribute]
	public bool IncludeSubdomains
	{
		get
		{
			return includeSubdomainsField;
		}
		set
		{
			includeSubdomainsField = value;
		}
	}

	[XmlIgnore]
	public bool IncludeSubdomainsSpecified
	{
		get
		{
			return includeSubdomainsFieldSpecified;
		}
		set
		{
			includeSubdomainsFieldSpecified = value;
		}
	}
}
