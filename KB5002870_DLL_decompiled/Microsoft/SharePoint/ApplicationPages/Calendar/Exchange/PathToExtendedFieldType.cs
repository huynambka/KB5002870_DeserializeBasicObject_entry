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
public class PathToExtendedFieldType : BasePathToElementType
{
	private DistinguishedPropertySetType distinguishedPropertySetIdField;

	private bool distinguishedPropertySetIdFieldSpecified;

	private string propertySetIdField;

	private string propertyTagField;

	private string propertyNameField;

	private int propertyIdField;

	private bool propertyIdFieldSpecified;

	private MapiPropertyTypeType propertyTypeField;

	[XmlAttribute]
	public DistinguishedPropertySetType DistinguishedPropertySetId
	{
		get
		{
			return distinguishedPropertySetIdField;
		}
		set
		{
			distinguishedPropertySetIdField = value;
		}
	}

	[XmlIgnore]
	public bool DistinguishedPropertySetIdSpecified
	{
		get
		{
			return distinguishedPropertySetIdFieldSpecified;
		}
		set
		{
			distinguishedPropertySetIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string PropertySetId
	{
		get
		{
			return propertySetIdField;
		}
		set
		{
			propertySetIdField = value;
		}
	}

	[XmlAttribute]
	public string PropertyTag
	{
		get
		{
			return propertyTagField;
		}
		set
		{
			propertyTagField = value;
		}
	}

	[XmlAttribute]
	public string PropertyName
	{
		get
		{
			return propertyNameField;
		}
		set
		{
			propertyNameField = value;
		}
	}

	[XmlAttribute]
	public int PropertyId
	{
		get
		{
			return propertyIdField;
		}
		set
		{
			propertyIdField = value;
		}
	}

	[XmlIgnore]
	public bool PropertyIdSpecified
	{
		get
		{
			return propertyIdFieldSpecified;
		}
		set
		{
			propertyIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public MapiPropertyTypeType PropertyType
	{
		get
		{
			return propertyTypeField;
		}
		set
		{
			propertyTypeField = value;
		}
	}
}
