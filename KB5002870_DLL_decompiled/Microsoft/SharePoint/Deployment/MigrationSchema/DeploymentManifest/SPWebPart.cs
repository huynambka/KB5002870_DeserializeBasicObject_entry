using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPWebPart
{
	private object[] itemsField;

	private ItemsChoiceType[] itemsElementNameField;

	private string nameField;

	private string listIdField;

	private string listRootFolderUrlField;

	private string typeField;

	private int userIdField;

	private bool userIdFieldSpecified;

	private string displayNameField;

	private string webPartTypeIdField;

	private string assemblyField;

	private string classField;

	private string solutionIdField;

	private string versionField;

	private string baseViewIDField;

	private string webPartZoneIDField;

	private string isIncludedField;

	private string webPartOrderField;

	private string frameStateField;

	private string sourceField;

	private string allUsersPropertiesField;

	private string perUserPropertiesField;

	private string webPartIdPropertyField;

	private string contentTypeIdField;

	private string levelField;

	private string flagsField;

	private string scopeField;

	private bool hiddenField;

	private bool hiddenFieldSpecified;

	private bool threadedField;

	private bool threadedFieldSpecified;

	private bool readOnlyField;

	private bool readOnlyFieldSpecified;

	private bool recurrenceRowsetField;

	private bool recurrenceRowsetFieldSpecified;

	private bool fPModifiedField;

	private bool fPModifiedFieldSpecified;

	private string moderationTypeField;

	private bool personalField;

	private bool personalFieldSpecified;

	private bool orderedViewField;

	private bool orderedViewFieldSpecified;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("Aggregations", typeof(object))]
	[XmlElement("CalendarSettings", typeof(object))]
	[XmlElement("CalendarViewStyles", typeof(object))]
	[XmlElement("Formats", typeof(object))]
	[XmlElement("GroupByFooter", typeof(object))]
	[XmlElement("GroupByHeader", typeof(object))]
	[XmlElement("InlineEdit", typeof(object))]
	[XmlElement("JS", typeof(object))]
	[XmlElement("JSLink", typeof(object))]
	[XmlElement("Joins", typeof(object))]
	[XmlElement("List", typeof(object))]
	[XmlElement("ListFormBody", typeof(object))]
	[XmlElement("MetaData", typeof(object))]
	[XmlElement("Method", typeof(object))]
	[XmlElement("Mobile", typeof(object))]
	[XmlElement("MobileItemLimit", typeof(object))]
	[XmlElement("OpenApplicationExtension", typeof(object))]
	[XmlElement("PagedClientCallbackRowset", typeof(object))]
	[XmlElement("PagedRecurrenceRowset", typeof(object))]
	[XmlElement("PagedRowset", typeof(object))]
	[XmlElement("ParameterBindings", typeof(object))]
	[XmlElement("ProjectedFields", typeof(object))]
	[XmlElement("Query", typeof(object))]
	[XmlElement("RowLimit", typeof(object))]
	[XmlElement("RowLimitExceeded", typeof(object))]
	[XmlElement("Script", typeof(object))]
	[XmlElement("Toolbar", typeof(object))]
	[XmlElement("View", typeof(object))]
	[XmlElement("ViewBidiHeader", typeof(object))]
	[XmlElement("ViewBody", typeof(object))]
	[XmlElement("ViewData", typeof(object))]
	[XmlElement("ViewEmpty", typeof(object))]
	[XmlElement("ViewFields", typeof(SPFieldLinkCollection))]
	[XmlElement("ViewFooter", typeof(object))]
	[XmlElement("ViewHeader", typeof(object))]
	[XmlElement("ViewStyle", typeof(object))]
	[XmlElement("WebParts", typeof(object))]
	[XmlElement("Xsl", typeof(object))]
	[XmlElement("XslLink", typeof(object))]
	public object[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}

	[XmlElement("ItemsElementName")]
	[XmlIgnore]
	public ItemsChoiceType[] ItemsElementName
	{
		get
		{
			return itemsElementNameField;
		}
		set
		{
			itemsElementNameField = value;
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
	public string ListRootFolderUrl
	{
		get
		{
			return listRootFolderUrlField;
		}
		set
		{
			listRootFolderUrlField = value;
		}
	}

	[XmlAttribute]
	public string Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}

	[XmlAttribute]
	public int UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlIgnore]
	public bool UserIdSpecified
	{
		get
		{
			return userIdFieldSpecified;
		}
		set
		{
			userIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	[XmlAttribute]
	public string WebPartTypeId
	{
		get
		{
			return webPartTypeIdField;
		}
		set
		{
			webPartTypeIdField = value;
		}
	}

	[XmlAttribute]
	public string Assembly
	{
		get
		{
			return assemblyField;
		}
		set
		{
			assemblyField = value;
		}
	}

	[XmlAttribute]
	public string Class
	{
		get
		{
			return classField;
		}
		set
		{
			classField = value;
		}
	}

	[XmlAttribute]
	public string SolutionId
	{
		get
		{
			return solutionIdField;
		}
		set
		{
			solutionIdField = value;
		}
	}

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
	public string BaseViewID
	{
		get
		{
			return baseViewIDField;
		}
		set
		{
			baseViewIDField = value;
		}
	}

	[XmlAttribute]
	public string WebPartZoneID
	{
		get
		{
			return webPartZoneIDField;
		}
		set
		{
			webPartZoneIDField = value;
		}
	}

	[XmlAttribute]
	public string IsIncluded
	{
		get
		{
			return isIncludedField;
		}
		set
		{
			isIncludedField = value;
		}
	}

	[XmlAttribute]
	public string WebPartOrder
	{
		get
		{
			return webPartOrderField;
		}
		set
		{
			webPartOrderField = value;
		}
	}

	[XmlAttribute]
	public string FrameState
	{
		get
		{
			return frameStateField;
		}
		set
		{
			frameStateField = value;
		}
	}

	[XmlAttribute]
	public string Source
	{
		get
		{
			return sourceField;
		}
		set
		{
			sourceField = value;
		}
	}

	[XmlAttribute]
	public string AllUsersProperties
	{
		get
		{
			return allUsersPropertiesField;
		}
		set
		{
			allUsersPropertiesField = value;
		}
	}

	[XmlAttribute]
	public string PerUserProperties
	{
		get
		{
			return perUserPropertiesField;
		}
		set
		{
			perUserPropertiesField = value;
		}
	}

	[XmlAttribute]
	public string WebPartIdProperty
	{
		get
		{
			return webPartIdPropertyField;
		}
		set
		{
			webPartIdPropertyField = value;
		}
	}

	[XmlAttribute]
	public string ContentTypeId
	{
		get
		{
			return contentTypeIdField;
		}
		set
		{
			contentTypeIdField = value;
		}
	}

	[XmlAttribute]
	public string Level
	{
		get
		{
			return levelField;
		}
		set
		{
			levelField = value;
		}
	}

	[XmlAttribute]
	public string Flags
	{
		get
		{
			return flagsField;
		}
		set
		{
			flagsField = value;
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
	public bool Hidden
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
	public bool Threaded
	{
		get
		{
			return threadedField;
		}
		set
		{
			threadedField = value;
		}
	}

	[XmlIgnore]
	public bool ThreadedSpecified
	{
		get
		{
			return threadedFieldSpecified;
		}
		set
		{
			threadedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ReadOnly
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
	public bool RecurrenceRowset
	{
		get
		{
			return recurrenceRowsetField;
		}
		set
		{
			recurrenceRowsetField = value;
		}
	}

	[XmlIgnore]
	public bool RecurrenceRowsetSpecified
	{
		get
		{
			return recurrenceRowsetFieldSpecified;
		}
		set
		{
			recurrenceRowsetFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool FPModified
	{
		get
		{
			return fPModifiedField;
		}
		set
		{
			fPModifiedField = value;
		}
	}

	[XmlIgnore]
	public bool FPModifiedSpecified
	{
		get
		{
			return fPModifiedFieldSpecified;
		}
		set
		{
			fPModifiedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ModerationType
	{
		get
		{
			return moderationTypeField;
		}
		set
		{
			moderationTypeField = value;
		}
	}

	[XmlAttribute]
	public bool Personal
	{
		get
		{
			return personalField;
		}
		set
		{
			personalField = value;
		}
	}

	[XmlIgnore]
	public bool PersonalSpecified
	{
		get
		{
			return personalFieldSpecified;
		}
		set
		{
			personalFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool OrderedView
	{
		get
		{
			return orderedViewField;
		}
		set
		{
			orderedViewField = value;
		}
	}

	[XmlIgnore]
	public bool OrderedViewSpecified
	{
		get
		{
			return orderedViewFieldSpecified;
		}
		set
		{
			orderedViewFieldSpecified = value;
		}
	}
}
