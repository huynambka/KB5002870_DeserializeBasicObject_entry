using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPContentType
{
	private XmlElement[] anyField;

	private string idField;

	private string nameField;

	private string scopeField;

	private short nextChildByteField;

	private bool nextChildByteFieldSpecified;

	private string parentWebIdField;

	private string listIdField;

	private string descriptionField;

	private TRUEFALSE hiddenField;

	private bool hiddenFieldSpecified;

	private TRUEFALSE readOnlyField;

	private bool readOnlyFieldSpecified;

	private string groupField;

	private bool pushDownChangesField;

	private bool pushDownChangesFieldSpecified;

	private string requireClientRenderingOnNewField;

	private XmlAttribute[] anyAttrField;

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
	public string ID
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
	public string Scope
	{
		get
		{
			return scopeField;
		}
		set
		{
			scopeField = value;
		}
	}

	[XmlAttribute]
	public short NextChildByte
	{
		get
		{
			return nextChildByteField;
		}
		set
		{
			nextChildByteField = value;
		}
	}

	[XmlIgnore]
	public bool NextChildByteSpecified
	{
		get
		{
			return nextChildByteFieldSpecified;
		}
		set
		{
			nextChildByteFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ParentWebId
	{
		get
		{
			return parentWebIdField;
		}
		set
		{
			parentWebIdField = value;
		}
	}

	[XmlAttribute]
	public string ListId
	{
		get
		{
			return listIdField;
		}
		set
		{
			listIdField = value;
		}
	}

	[XmlAttribute]
	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	[XmlAttribute]
	public TRUEFALSE Hidden
	{
		get
		{
			return hiddenField;
		}
		set
		{
			hiddenField = value;
		}
	}

	[XmlIgnore]
	public bool HiddenSpecified
	{
		get
		{
			return hiddenFieldSpecified;
		}
		set
		{
			hiddenFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public TRUEFALSE ReadOnly
	{
		get
		{
			return readOnlyField;
		}
		set
		{
			readOnlyField = value;
		}
	}

	[XmlIgnore]
	public bool ReadOnlySpecified
	{
		get
		{
			return readOnlyFieldSpecified;
		}
		set
		{
			readOnlyFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Group
	{
		get
		{
			return groupField;
		}
		set
		{
			groupField = value;
		}
	}

	[XmlAttribute]
	public bool PushDownChanges
	{
		get
		{
			return pushDownChangesField;
		}
		set
		{
			pushDownChangesField = value;
		}
	}

	[XmlIgnore]
	public bool PushDownChangesSpecified
	{
		get
		{
			return pushDownChangesFieldSpecified;
		}
		set
		{
			pushDownChangesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string RequireClientRenderingOnNew
	{
		get
		{
			return requireClientRenderingOnNewField;
		}
		set
		{
			requireClientRenderingOnNewField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
