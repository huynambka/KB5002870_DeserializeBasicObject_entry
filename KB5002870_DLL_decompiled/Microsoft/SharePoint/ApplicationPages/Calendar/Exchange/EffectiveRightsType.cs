using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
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
