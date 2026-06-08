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
public class SPFile
{
	private DictionaryEntry[] propertiesField;

	private SPFile[] versionsField;

	private SPWebPart[] webPartsField;

	private SPPersonalization[] personalizationsField;

	private SPLink[] linksField;

	private SPEventReceiverDefinition[] eventReceiversField;

	private SPFileVersionEvent[] versionEventsField;

	private string nameField;

	private string idField;

	private string urlField;

	private int listItemIntIdField;

	private bool listItemIntIdFieldSpecified;

	private bool inDocumentLibraryField;

	private bool inDocumentLibraryFieldSpecified;

	private string parentWebIdField;

	private string parentWebUrlField;

	private string parentIdField;

	private string listIdField;

	private string fileValueField;

	private string checkinCommentField;

	private string versionField;

	private string authorField;

	private string modifiedByField;

	private DateTime timeCreatedField;

	private bool timeCreatedFieldSpecified;

	private DateTime timeLastModifiedField;

	private bool timeLastModifiedFieldSpecified;

	private string failureMessageField;

	private bool isGhostedField;

	private bool isGhostedFieldSpecified;

	private string setupPathField;

	private string setupPathUserField;

	private sbyte setupPathVersionField;

	private string mD5HashField;

	private string initializationVectorField;

	private bool noExecuteField;

	private bool noExecuteFieldSpecified;

	private XmlAttribute[] anyAttrField;

	[XmlArrayItem("Property", IsNullable = false)]
	public DictionaryEntry[] Properties
	{
		get
		{
			return propertiesField;
		}
		set
		{
			propertiesField = value;
		}
	}

	[XmlArrayItem("File", IsNullable = false)]
	public SPFile[] Versions
	{
		get
		{
			return versionsField;
		}
		set
		{
			versionsField = value;
		}
	}

	[XmlArrayItem("WebPart", IsNullable = false)]
	public SPWebPart[] WebParts
	{
		get
		{
			return webPartsField;
		}
		set
		{
			webPartsField = value;
		}
	}

	[XmlArrayItem("Personalization", IsNullable = false)]
	public SPPersonalization[] Personalizations
	{
		get
		{
			return personalizationsField;
		}
		set
		{
			personalizationsField = value;
		}
	}

	[XmlArrayItem("Link", IsNullable = false)]
	public SPLink[] Links
	{
		get
		{
			return linksField;
		}
		set
		{
			linksField = value;
		}
	}

	[XmlArrayItem("EventReceiver", IsNullable = false)]
	public SPEventReceiverDefinition[] EventReceivers
	{
		get
		{
			return eventReceiversField;
		}
		set
		{
			eventReceiversField = value;
		}
	}

	[XmlArrayItem("VersionEvent", IsNullable = false)]
	public SPFileVersionEvent[] VersionEvents
	{
		get
		{
			return versionEventsField;
		}
		set
		{
			versionEventsField = value;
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
	public string Id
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
	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	[XmlAttribute]
	public int ListItemIntId
	{
		get
		{
			return listItemIntIdField;
		}
		set
		{
			listItemIntIdField = value;
		}
	}

	[XmlIgnore]
	public bool ListItemIntIdSpecified
	{
		get
		{
			return listItemIntIdFieldSpecified;
		}
		set
		{
			listItemIntIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool InDocumentLibrary
	{
		get
		{
			return inDocumentLibraryField;
		}
		set
		{
			inDocumentLibraryField = value;
		}
	}

	[XmlIgnore]
	public bool InDocumentLibrarySpecified
	{
		get
		{
			return inDocumentLibraryFieldSpecified;
		}
		set
		{
			inDocumentLibraryFieldSpecified = value;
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
	public string ParentWebUrl
	{
		get
		{
			return parentWebUrlField;
		}
		set
		{
			parentWebUrlField = value;
		}
	}

	[XmlAttribute]
	public string ParentId
	{
		get
		{
			return parentIdField;
		}
		set
		{
			parentIdField = value;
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
	public string FileValue
	{
		get
		{
			return fileValueField;
		}
		set
		{
			fileValueField = value;
		}
	}

	[XmlAttribute]
	public string CheckinComment
	{
		get
		{
			return checkinCommentField;
		}
		set
		{
			checkinCommentField = value;
		}
	}

	[DefaultValue("1.0")]
	[XmlAttribute]
	public string Version
	{
		get
		{
			return versionField;
		}
		set
		{
			versionField = value;
		}
	}

	[XmlAttribute]
	public string Author
	{
		get
		{
			return authorField;
		}
		set
		{
			authorField = value;
		}
	}

	[XmlAttribute]
	public string ModifiedBy
	{
		get
		{
			return modifiedByField;
		}
		set
		{
			modifiedByField = value;
		}
	}

	[XmlAttribute]
	public DateTime TimeCreated
	{
		get
		{
			return timeCreatedField;
		}
		set
		{
			timeCreatedField = value;
		}
	}

	[XmlIgnore]
	public bool TimeCreatedSpecified
	{
		get
		{
			return timeCreatedFieldSpecified;
		}
		set
		{
			timeCreatedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public DateTime TimeLastModified
	{
		get
		{
			return timeLastModifiedField;
		}
		set
		{
			timeLastModifiedField = value;
		}
	}

	[XmlIgnore]
	public bool TimeLastModifiedSpecified
	{
		get
		{
			return timeLastModifiedFieldSpecified;
		}
		set
		{
			timeLastModifiedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string FailureMessage
	{
		get
		{
			return failureMessageField;
		}
		set
		{
			failureMessageField = value;
		}
	}

	[XmlAttribute]
	public bool IsGhosted
	{
		get
		{
			return isGhostedField;
		}
		set
		{
			isGhostedField = value;
		}
	}

	[XmlIgnore]
	public bool IsGhostedSpecified
	{
		get
		{
			return isGhostedFieldSpecified;
		}
		set
		{
			isGhostedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string SetupPath
	{
		get
		{
			return setupPathField;
		}
		set
		{
			setupPathField = value;
		}
	}

	[XmlAttribute]
	public string SetupPathUser
	{
		get
		{
			return setupPathUserField;
		}
		set
		{
			setupPathUserField = value;
		}
	}

	[DefaultValue(typeof(sbyte), "15")]
	[XmlAttribute]
	public sbyte SetupPathVersion
	{
		get
		{
			return setupPathVersionField;
		}
		set
		{
			setupPathVersionField = value;
		}
	}

	[XmlAttribute]
	public string MD5Hash
	{
		get
		{
			return mD5HashField;
		}
		set
		{
			mD5HashField = value;
		}
	}

	[XmlAttribute]
	public string InitializationVector
	{
		get
		{
			return initializationVectorField;
		}
		set
		{
			initializationVectorField = value;
		}
	}

	[XmlAttribute]
	public bool NoExecute
	{
		get
		{
			return noExecuteField;
		}
		set
		{
			noExecuteField = value;
		}
	}

	[XmlIgnore]
	public bool NoExecuteSpecified
	{
		get
		{
			return noExecuteFieldSpecified;
		}
		set
		{
			noExecuteFieldSpecified = value;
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

	public SPFile()
	{
		versionField = "1.0";
		setupPathVersionField = 15;
	}

	public static explicit operator SPFile(SPGenericObject v)
	{
		throw new NotImplementedException();
	}
}
