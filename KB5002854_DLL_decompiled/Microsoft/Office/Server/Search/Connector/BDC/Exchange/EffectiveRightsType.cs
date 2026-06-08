using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class EffectiveRightsType
{
	private bool createAssociatedField;

	private bool createContentsField;

	private bool createHierarchyField;

	private bool deleteField;

	private bool modifyField;

	private bool readField;

	public bool CreateAssociated
	{
		get
		{
			return createAssociatedField;
		}
		set
		{
			createAssociatedField = value;
		}
	}

	public bool CreateContents
	{
		get
		{
			return createContentsField;
		}
		set
		{
			createContentsField = value;
		}
	}

	public bool CreateHierarchy
	{
		get
		{
			return createHierarchyField;
		}
		set
		{
			createHierarchyField = value;
		}
	}

	public bool Delete
	{
		get
		{
			return deleteField;
		}
		set
		{
			deleteField = value;
		}
	}

	public bool Modify
	{
		get
		{
			return modifyField;
		}
		set
		{
			modifyField = value;
		}
	}

	public bool Read
	{
		get
		{
			return readField;
		}
		set
		{
			readField = value;
		}
	}
}
