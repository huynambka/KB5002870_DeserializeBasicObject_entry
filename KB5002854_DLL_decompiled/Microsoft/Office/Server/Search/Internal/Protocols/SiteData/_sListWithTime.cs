using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class _sListWithTime
{
	private string internalNameField;

	private DateTime lastModifiedField;

	private bool isEmptyField;

	public string InternalName
	{
		get
		{
			return internalNameField;
		}
		set
		{
			internalNameField = value;
		}
	}

	public DateTime LastModified
	{
		get
		{
			return lastModifiedField;
		}
		set
		{
			lastModifiedField = value;
		}
	}

	public bool IsEmpty
	{
		get
		{
			return isEmptyField;
		}
		set
		{
			isEmptyField = value;
		}
	}
}
