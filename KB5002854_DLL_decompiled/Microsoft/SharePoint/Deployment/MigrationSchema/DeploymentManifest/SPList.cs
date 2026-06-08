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
[XmlInclude(typeof(SPDocumentLibrary))]
[XmlInclude(typeof(SPPictureLibrary))]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPList
{
	private object[] itemsField;

	private string idField;

	private string titleField;

	private string rootFolderIdField;

	private string rootFolderUrlField;

	private string parentWebIdField;

	private string parentWebUrlField;

	private SPBaseType baseTypeField;

	private bool baseTypeFieldSpecified;

	private string baseTemplateField;

	private string templateFeatureIdField;

	private string descriptionField;

	private string directionField;

	private string documentTemplateIdField;

	private string eventSinkAssemblyField;

	private string sendToLocationNameField;

	private string sendToLocationUrlField;

	private string eventSinkClassField;

	private string eventSinkDataField;

	private string imageUrlField;

	private bool allowDeletionField;

	private bool allowDeletionFieldSpecified;

	private bool allowMultiResponsesField;

	private bool allowMultiResponsesFieldSpecified;

	private bool enableAttachmentsField;

	private bool enableAttachmentsFieldSpecified;

	private bool enableModerationField;

	private bool enableModerationFieldSpecified;

	private bool enableVersioningField;

	private bool enableVersioningFieldSpecified;

	private bool enableMinorVersionsField;

	private bool enableMinorVersionsFieldSpecified;

	private bool requestAccessEnabledField;

	private bool requestAccessEnabledFieldSpecified;

	private DraftVisibilityType draftVersionVisibilityField;

	private bool draftVersionVisibilityFieldSpecified;

	private bool forceCheckoutField;

	private bool forceCheckoutFieldSpecified;

	private bool excludeFromTemplateField;

	private bool excludeFromTemplateFieldSpecified;

	private bool hiddenField;

	private bool hiddenFieldSpecified;

	private bool multipleDataListField;

	private bool multipleDataListFieldSpecified;

	private bool orderedField;

	private bool orderedFieldSpecified;

	private bool showUserField;

	private bool showUserFieldSpecified;

	private bool enablePeopleSelectorField;

	private bool enablePeopleSelectorFieldSpecified;

	private bool enableResourceSelectorField;

	private bool enableResourceSelectorFieldSpecified;

	private bool noThrottleListOperationsField;

	private bool noThrottleListOperationsFieldSpecified;

	private string authorField;

	private DateTime createdField;

	private bool createdFieldSpecified;

	private bool onQuickLaunchField;

	private bool onQuickLaunchFieldSpecified;

	private int readSecurityField;

	private bool readSecurityFieldSpecified;

	private int writeSecurityField;

	private bool writeSecurityFieldSpecified;

	private int versionField;

	private bool versionFieldSpecified;

	private int majorVersionLimitField;

	private bool majorVersionLimitFieldSpecified;

	private int majorWithMinorVersionsLimitField;

	private bool majorWithMinorVersionsLimitFieldSpecified;

	private string emailAliasField;

	private bool enableContentTypesField;

	private bool enableContentTypesFieldSpecified;

	private bool navigateForFormsPagesField;

	private bool navigateForFormsPagesFieldSpecified;

	private bool needUpdateSiteClientTagField;

	private bool needUpdateSiteClientTagFieldSpecified;

	private bool enableDeployWithDependentListField;

	private bool enableDeployWithDependentListFieldSpecified;

	private bool enableFolderCreationField;

	private bool enableFolderCreationFieldSpecified;

	private DefaultItemOpen defaultItemOpenField;

	private bool defaultItemOpenFieldSpecified;

	private string defaultContentApprovalWorkflowIdField;

	private bool enableAssignToEmailField;

	private bool enableAssignToEmailFieldSpecified;

	private bool enableSyndicationField;

	private bool enableSyndicationFieldSpecified;

	private bool irmEnabledField;

	private bool irmEnabledFieldSpecified;

	private bool irmExpireField;

	private bool irmExpireFieldSpecified;

	private bool irmRejectField;

	private bool irmRejectFieldSpecified;

	private bool noCrawlField;

	private bool noCrawlFieldSpecified;

	private bool enforceDataValidationField;

	private bool enforceDataValidationFieldSpecified;

	private bool preserveEmptyValuesField;

	private bool preserveEmptyValuesFieldSpecified;

	private bool strictTypeCoercionField;

	private bool strictTypeCoercionFieldSpecified;

	private string titleResourceField;

	private string descriptionResourceField;

	private string dataSourceField;

	private string validationFormulaField;

	private string validationMessageField;

	private bool disableGridEditingField;

	private bool disableGridEditingFieldSpecified;

	private SPBrowserFileHandling browserFileHandlingField;

	private bool browserFileHandlingFieldSpecified;

	private bool hasUniqueRoleAssignmentsField;

	private bool hasUniqueRoleAssignmentsFieldSpecified;

	private bool readOnlyUIField;

	private bool readOnlyUIFieldSpecified;

	private bool includedInMyFilesScopeField;

	private bool includedInMyFilesScopeFieldSpecified;

	private bool enableManagedIndexesField;

	private bool enableManagedIndexesFieldSpecified;

	private DateTime modifiedField;

	private bool modifiedFieldSpecified;

	private XmlAttribute[] anyAttrField;

	[XmlElement("ContentTypes", typeof(SPContentTypeCollection))]
	[XmlElement("DeletedContentTypes", typeof(ListDeletedContentTypes))]
	[XmlElement("DeletedFields", typeof(ListDeletedFields))]
	[XmlElement("DeletedViews", typeof(ListDeletedViews))]
	[XmlElement("EventReceivers", typeof(SPEventReceiverDefinitionCollection))]
	[XmlElement("FieldIndexes", typeof(SPFieldIndexCollection))]
	[XmlElement("Fields", typeof(SPFieldCollection))]
	[XmlElement("Forms", typeof(SPFormCollection))]
	[XmlElement("Resources", typeof(SPUserResourceCollection))]
	[XmlElement("UserCustomActions", typeof(SPUserCustomActionCollection))]
	[XmlElement("Validation", typeof(ValidationDefinition))]
	[XmlElement("Views", typeof(SPViewCollection1))]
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
	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	[XmlAttribute]
	public string RootFolderId
	{
		get
		{
			return rootFolderIdField;
		}
		set
		{
			rootFolderIdField = value;
		}
	}

	[XmlAttribute]
	public string RootFolderUrl
	{
		get
		{
			return rootFolderUrlField;
		}
		set
		{
			rootFolderUrlField = value;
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
	public SPBaseType BaseType
	{
		get
		{
			return baseTypeField;
		}
		set
		{
			baseTypeField = value;
		}
	}

	[XmlIgnore]
	public bool BaseTypeSpecified
	{
		get
		{
			return baseTypeFieldSpecified;
		}
		set
		{
			baseTypeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string BaseTemplate
	{
		get
		{
			return baseTemplateField;
		}
		set
		{
			baseTemplateField = value;
		}
	}

	[XmlAttribute]
	public string TemplateFeatureId
	{
		get
		{
			return templateFeatureIdField;
		}
		set
		{
			templateFeatureIdField = value;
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
	public string Direction
	{
		get
		{
			return directionField;
		}
		set
		{
			directionField = value;
		}
	}

	[XmlAttribute]
	public string DocumentTemplateId
	{
		get
		{
			return documentTemplateIdField;
		}
		set
		{
			documentTemplateIdField = value;
		}
	}

	[XmlAttribute]
	public string EventSinkAssembly
	{
		get
		{
			return eventSinkAssemblyField;
		}
		set
		{
			eventSinkAssemblyField = value;
		}
	}

	[XmlAttribute]
	public string SendToLocationName
	{
		get
		{
			return sendToLocationNameField;
		}
		set
		{
			sendToLocationNameField = value;
		}
	}

	[XmlAttribute]
	public string SendToLocationUrl
	{
		get
		{
			return sendToLocationUrlField;
		}
		set
		{
			sendToLocationUrlField = value;
		}
	}

	[XmlAttribute]
	public string EventSinkClass
	{
		get
		{
			return eventSinkClassField;
		}
		set
		{
			eventSinkClassField = value;
		}
	}

	[XmlAttribute]
	public string EventSinkData
	{
		get
		{
			return eventSinkDataField;
		}
		set
		{
			eventSinkDataField = value;
		}
	}

	[XmlAttribute]
	public string ImageUrl
	{
		get
		{
			return imageUrlField;
		}
		set
		{
			imageUrlField = value;
		}
	}

	[XmlAttribute]
	public bool AllowDeletion
	{
		get
		{
			return allowDeletionField;
		}
		set
		{
			allowDeletionField = value;
		}
	}

	[XmlIgnore]
	public bool AllowDeletionSpecified
	{
		get
		{
			return allowDeletionFieldSpecified;
		}
		set
		{
			allowDeletionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool AllowMultiResponses
	{
		get
		{
			return allowMultiResponsesField;
		}
		set
		{
			allowMultiResponsesField = value;
		}
	}

	[XmlIgnore]
	public bool AllowMultiResponsesSpecified
	{
		get
		{
			return allowMultiResponsesFieldSpecified;
		}
		set
		{
			allowMultiResponsesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableAttachments
	{
		get
		{
			return enableAttachmentsField;
		}
		set
		{
			enableAttachmentsField = value;
		}
	}

	[XmlIgnore]
	public bool EnableAttachmentsSpecified
	{
		get
		{
			return enableAttachmentsFieldSpecified;
		}
		set
		{
			enableAttachmentsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableModeration
	{
		get
		{
			return enableModerationField;
		}
		set
		{
			enableModerationField = value;
		}
	}

	[XmlIgnore]
	public bool EnableModerationSpecified
	{
		get
		{
			return enableModerationFieldSpecified;
		}
		set
		{
			enableModerationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableVersioning
	{
		get
		{
			return enableVersioningField;
		}
		set
		{
			enableVersioningField = value;
		}
	}

	[XmlIgnore]
	public bool EnableVersioningSpecified
	{
		get
		{
			return enableVersioningFieldSpecified;
		}
		set
		{
			enableVersioningFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableMinorVersions
	{
		get
		{
			return enableMinorVersionsField;
		}
		set
		{
			enableMinorVersionsField = value;
		}
	}

	[XmlIgnore]
	public bool EnableMinorVersionsSpecified
	{
		get
		{
			return enableMinorVersionsFieldSpecified;
		}
		set
		{
			enableMinorVersionsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool RequestAccessEnabled
	{
		get
		{
			return requestAccessEnabledField;
		}
		set
		{
			requestAccessEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool RequestAccessEnabledSpecified
	{
		get
		{
			return requestAccessEnabledFieldSpecified;
		}
		set
		{
			requestAccessEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public DraftVisibilityType DraftVersionVisibility
	{
		get
		{
			return draftVersionVisibilityField;
		}
		set
		{
			draftVersionVisibilityField = value;
		}
	}

	[XmlIgnore]
	public bool DraftVersionVisibilitySpecified
	{
		get
		{
			return draftVersionVisibilityFieldSpecified;
		}
		set
		{
			draftVersionVisibilityFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ForceCheckout
	{
		get
		{
			return forceCheckoutField;
		}
		set
		{
			forceCheckoutField = value;
		}
	}

	[XmlIgnore]
	public bool ForceCheckoutSpecified
	{
		get
		{
			return forceCheckoutFieldSpecified;
		}
		set
		{
			forceCheckoutFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ExcludeFromTemplate
	{
		get
		{
			return excludeFromTemplateField;
		}
		set
		{
			excludeFromTemplateField = value;
		}
	}

	[XmlIgnore]
	public bool ExcludeFromTemplateSpecified
	{
		get
		{
			return excludeFromTemplateFieldSpecified;
		}
		set
		{
			excludeFromTemplateFieldSpecified = value;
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
	public bool MultipleDataList
	{
		get
		{
			return multipleDataListField;
		}
		set
		{
			multipleDataListField = value;
		}
	}

	[XmlIgnore]
	public bool MultipleDataListSpecified
	{
		get
		{
			return multipleDataListFieldSpecified;
		}
		set
		{
			multipleDataListFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool Ordered
	{
		get
		{
			return orderedField;
		}
		set
		{
			orderedField = value;
		}
	}

	[XmlIgnore]
	public bool OrderedSpecified
	{
		get
		{
			return orderedFieldSpecified;
		}
		set
		{
			orderedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ShowUser
	{
		get
		{
			return showUserField;
		}
		set
		{
			showUserField = value;
		}
	}

	[XmlIgnore]
	public bool ShowUserSpecified
	{
		get
		{
			return showUserFieldSpecified;
		}
		set
		{
			showUserFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnablePeopleSelector
	{
		get
		{
			return enablePeopleSelectorField;
		}
		set
		{
			enablePeopleSelectorField = value;
		}
	}

	[XmlIgnore]
	public bool EnablePeopleSelectorSpecified
	{
		get
		{
			return enablePeopleSelectorFieldSpecified;
		}
		set
		{
			enablePeopleSelectorFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableResourceSelector
	{
		get
		{
			return enableResourceSelectorField;
		}
		set
		{
			enableResourceSelectorField = value;
		}
	}

	[XmlIgnore]
	public bool EnableResourceSelectorSpecified
	{
		get
		{
			return enableResourceSelectorFieldSpecified;
		}
		set
		{
			enableResourceSelectorFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool NoThrottleListOperations
	{
		get
		{
			return noThrottleListOperationsField;
		}
		set
		{
			noThrottleListOperationsField = value;
		}
	}

	[XmlIgnore]
	public bool NoThrottleListOperationsSpecified
	{
		get
		{
			return noThrottleListOperationsFieldSpecified;
		}
		set
		{
			noThrottleListOperationsFieldSpecified = value;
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
	public DateTime Created
	{
		get
		{
			return createdField;
		}
		set
		{
			createdField = value;
		}
	}

	[XmlIgnore]
	public bool CreatedSpecified
	{
		get
		{
			return createdFieldSpecified;
		}
		set
		{
			createdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool OnQuickLaunch
	{
		get
		{
			return onQuickLaunchField;
		}
		set
		{
			onQuickLaunchField = value;
		}
	}

	[XmlIgnore]
	public bool OnQuickLaunchSpecified
	{
		get
		{
			return onQuickLaunchFieldSpecified;
		}
		set
		{
			onQuickLaunchFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int ReadSecurity
	{
		get
		{
			return readSecurityField;
		}
		set
		{
			readSecurityField = value;
		}
	}

	[XmlIgnore]
	public bool ReadSecuritySpecified
	{
		get
		{
			return readSecurityFieldSpecified;
		}
		set
		{
			readSecurityFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int WriteSecurity
	{
		get
		{
			return writeSecurityField;
		}
		set
		{
			writeSecurityField = value;
		}
	}

	[XmlIgnore]
	public bool WriteSecuritySpecified
	{
		get
		{
			return writeSecurityFieldSpecified;
		}
		set
		{
			writeSecurityFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int Version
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

	[XmlIgnore]
	public bool VersionSpecified
	{
		get
		{
			return versionFieldSpecified;
		}
		set
		{
			versionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int MajorVersionLimit
	{
		get
		{
			return majorVersionLimitField;
		}
		set
		{
			majorVersionLimitField = value;
		}
	}

	[XmlIgnore]
	public bool MajorVersionLimitSpecified
	{
		get
		{
			return majorVersionLimitFieldSpecified;
		}
		set
		{
			majorVersionLimitFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int MajorWithMinorVersionsLimit
	{
		get
		{
			return majorWithMinorVersionsLimitField;
		}
		set
		{
			majorWithMinorVersionsLimitField = value;
		}
	}

	[XmlIgnore]
	public bool MajorWithMinorVersionsLimitSpecified
	{
		get
		{
			return majorWithMinorVersionsLimitFieldSpecified;
		}
		set
		{
			majorWithMinorVersionsLimitFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string EmailAlias
	{
		get
		{
			return emailAliasField;
		}
		set
		{
			emailAliasField = value;
		}
	}

	[XmlAttribute]
	public bool EnableContentTypes
	{
		get
		{
			return enableContentTypesField;
		}
		set
		{
			enableContentTypesField = value;
		}
	}

	[XmlIgnore]
	public bool EnableContentTypesSpecified
	{
		get
		{
			return enableContentTypesFieldSpecified;
		}
		set
		{
			enableContentTypesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool NavigateForFormsPages
	{
		get
		{
			return navigateForFormsPagesField;
		}
		set
		{
			navigateForFormsPagesField = value;
		}
	}

	[XmlIgnore]
	public bool NavigateForFormsPagesSpecified
	{
		get
		{
			return navigateForFormsPagesFieldSpecified;
		}
		set
		{
			navigateForFormsPagesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool NeedUpdateSiteClientTag
	{
		get
		{
			return needUpdateSiteClientTagField;
		}
		set
		{
			needUpdateSiteClientTagField = value;
		}
	}

	[XmlIgnore]
	public bool NeedUpdateSiteClientTagSpecified
	{
		get
		{
			return needUpdateSiteClientTagFieldSpecified;
		}
		set
		{
			needUpdateSiteClientTagFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableDeployWithDependentList
	{
		get
		{
			return enableDeployWithDependentListField;
		}
		set
		{
			enableDeployWithDependentListField = value;
		}
	}

	[XmlIgnore]
	public bool EnableDeployWithDependentListSpecified
	{
		get
		{
			return enableDeployWithDependentListFieldSpecified;
		}
		set
		{
			enableDeployWithDependentListFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableFolderCreation
	{
		get
		{
			return enableFolderCreationField;
		}
		set
		{
			enableFolderCreationField = value;
		}
	}

	[XmlIgnore]
	public bool EnableFolderCreationSpecified
	{
		get
		{
			return enableFolderCreationFieldSpecified;
		}
		set
		{
			enableFolderCreationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public DefaultItemOpen DefaultItemOpen
	{
		get
		{
			return defaultItemOpenField;
		}
		set
		{
			defaultItemOpenField = value;
		}
	}

	[XmlIgnore]
	public bool DefaultItemOpenSpecified
	{
		get
		{
			return defaultItemOpenFieldSpecified;
		}
		set
		{
			defaultItemOpenFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string DefaultContentApprovalWorkflowId
	{
		get
		{
			return defaultContentApprovalWorkflowIdField;
		}
		set
		{
			defaultContentApprovalWorkflowIdField = value;
		}
	}

	[XmlAttribute]
	public bool EnableAssignToEmail
	{
		get
		{
			return enableAssignToEmailField;
		}
		set
		{
			enableAssignToEmailField = value;
		}
	}

	[XmlIgnore]
	public bool EnableAssignToEmailSpecified
	{
		get
		{
			return enableAssignToEmailFieldSpecified;
		}
		set
		{
			enableAssignToEmailFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableSyndication
	{
		get
		{
			return enableSyndicationField;
		}
		set
		{
			enableSyndicationField = value;
		}
	}

	[XmlIgnore]
	public bool EnableSyndicationSpecified
	{
		get
		{
			return enableSyndicationFieldSpecified;
		}
		set
		{
			enableSyndicationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IrmEnabled
	{
		get
		{
			return irmEnabledField;
		}
		set
		{
			irmEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool IrmEnabledSpecified
	{
		get
		{
			return irmEnabledFieldSpecified;
		}
		set
		{
			irmEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IrmExpire
	{
		get
		{
			return irmExpireField;
		}
		set
		{
			irmExpireField = value;
		}
	}

	[XmlIgnore]
	public bool IrmExpireSpecified
	{
		get
		{
			return irmExpireFieldSpecified;
		}
		set
		{
			irmExpireFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IrmReject
	{
		get
		{
			return irmRejectField;
		}
		set
		{
			irmRejectField = value;
		}
	}

	[XmlIgnore]
	public bool IrmRejectSpecified
	{
		get
		{
			return irmRejectFieldSpecified;
		}
		set
		{
			irmRejectFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool NoCrawl
	{
		get
		{
			return noCrawlField;
		}
		set
		{
			noCrawlField = value;
		}
	}

	[XmlIgnore]
	public bool NoCrawlSpecified
	{
		get
		{
			return noCrawlFieldSpecified;
		}
		set
		{
			noCrawlFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnforceDataValidation
	{
		get
		{
			return enforceDataValidationField;
		}
		set
		{
			enforceDataValidationField = value;
		}
	}

	[XmlIgnore]
	public bool EnforceDataValidationSpecified
	{
		get
		{
			return enforceDataValidationFieldSpecified;
		}
		set
		{
			enforceDataValidationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool PreserveEmptyValues
	{
		get
		{
			return preserveEmptyValuesField;
		}
		set
		{
			preserveEmptyValuesField = value;
		}
	}

	[XmlIgnore]
	public bool PreserveEmptyValuesSpecified
	{
		get
		{
			return preserveEmptyValuesFieldSpecified;
		}
		set
		{
			preserveEmptyValuesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool StrictTypeCoercion
	{
		get
		{
			return strictTypeCoercionField;
		}
		set
		{
			strictTypeCoercionField = value;
		}
	}

	[XmlIgnore]
	public bool StrictTypeCoercionSpecified
	{
		get
		{
			return strictTypeCoercionFieldSpecified;
		}
		set
		{
			strictTypeCoercionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string TitleResource
	{
		get
		{
			return titleResourceField;
		}
		set
		{
			titleResourceField = value;
		}
	}

	[XmlAttribute]
	public string DescriptionResource
	{
		get
		{
			return descriptionResourceField;
		}
		set
		{
			descriptionResourceField = value;
		}
	}

	[XmlAttribute]
	public string DataSource
	{
		get
		{
			return dataSourceField;
		}
		set
		{
			dataSourceField = value;
		}
	}

	[XmlAttribute]
	public string ValidationFormula
	{
		get
		{
			return validationFormulaField;
		}
		set
		{
			validationFormulaField = value;
		}
	}

	[XmlAttribute]
	public string ValidationMessage
	{
		get
		{
			return validationMessageField;
		}
		set
		{
			validationMessageField = value;
		}
	}

	[XmlAttribute]
	public bool DisableGridEditing
	{
		get
		{
			return disableGridEditingField;
		}
		set
		{
			disableGridEditingField = value;
		}
	}

	[XmlIgnore]
	public bool DisableGridEditingSpecified
	{
		get
		{
			return disableGridEditingFieldSpecified;
		}
		set
		{
			disableGridEditingFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPBrowserFileHandling BrowserFileHandling
	{
		get
		{
			return browserFileHandlingField;
		}
		set
		{
			browserFileHandlingField = value;
		}
	}

	[XmlIgnore]
	public bool BrowserFileHandlingSpecified
	{
		get
		{
			return browserFileHandlingFieldSpecified;
		}
		set
		{
			browserFileHandlingFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool HasUniqueRoleAssignments
	{
		get
		{
			return hasUniqueRoleAssignmentsField;
		}
		set
		{
			hasUniqueRoleAssignmentsField = value;
		}
	}

	[XmlIgnore]
	public bool HasUniqueRoleAssignmentsSpecified
	{
		get
		{
			return hasUniqueRoleAssignmentsFieldSpecified;
		}
		set
		{
			hasUniqueRoleAssignmentsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ReadOnlyUI
	{
		get
		{
			return readOnlyUIField;
		}
		set
		{
			readOnlyUIField = value;
		}
	}

	[XmlIgnore]
	public bool ReadOnlyUISpecified
	{
		get
		{
			return readOnlyUIFieldSpecified;
		}
		set
		{
			readOnlyUIFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IncludedInMyFilesScope
	{
		get
		{
			return includedInMyFilesScopeField;
		}
		set
		{
			includedInMyFilesScopeField = value;
		}
	}

	[XmlIgnore]
	public bool IncludedInMyFilesScopeSpecified
	{
		get
		{
			return includedInMyFilesScopeFieldSpecified;
		}
		set
		{
			includedInMyFilesScopeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableManagedIndexes
	{
		get
		{
			return enableManagedIndexesField;
		}
		set
		{
			enableManagedIndexesField = value;
		}
	}

	[XmlIgnore]
	public bool EnableManagedIndexesSpecified
	{
		get
		{
			return enableManagedIndexesFieldSpecified;
		}
		set
		{
			enableManagedIndexesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public DateTime Modified
	{
		get
		{
			return modifiedField;
		}
		set
		{
			modifiedField = value;
		}
	}

	[XmlIgnore]
	public bool ModifiedSpecified
	{
		get
		{
			return modifiedFieldSpecified;
		}
		set
		{
			modifiedFieldSpecified = value;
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
