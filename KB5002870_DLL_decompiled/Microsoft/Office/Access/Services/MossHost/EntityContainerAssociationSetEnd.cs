using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.MossHost;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class EntityContainerAssociationSetEnd
{
	private TDocumentation documentationField;

	private XmlElement[] anyField;

	private string roleField;

	private string entitySetField;

	public TDocumentation Documentation
	{
		get
		{
			return documentationField;
		}
		set
		{
			documentationField = value;
		}
	}

	[XmlAnyElement]
	public XmlElement[] Any
	{
		get
		{
			return anyField;
		}
		set
		{
			anyField = value;
		}
	}

	[XmlAttribute]
	public string Role
	{
		get
		{
			return roleField;
		}
		set
		{
			roleField = value;
		}
	}

	[XmlAttribute]
	public string EntitySet
	{
		get
		{
			return entitySetField;
		}
		set
		{
			entitySetField = value;
		}
	}
}
