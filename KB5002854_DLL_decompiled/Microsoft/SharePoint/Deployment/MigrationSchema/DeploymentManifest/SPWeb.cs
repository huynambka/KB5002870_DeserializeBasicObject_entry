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
public class SPWeb
{
	private DictionaryEntry[] propertiesField;

	private SPEventReceiverDefinition[] siteEventReceiversField;

	private SPEventReceiverDefinition[] eventReceiversField;

	private SPUserCustomActionDefinition[] userCustomActionsField;

	private SPUserResourceDefinition[] resourcesField;

	private SPUserSolution[] userSolutionsField;

	private string idField;

	private string parentIdField;

	private string nameField;

	private string titleField;

	private string localeField;

	private long languageField;

	private bool languageFieldSpecified;

	private bool isRootWebField;

	private string serverRelativeUrlField;

	private int currencyLocaleIdField;

	private bool currencyLocaleIdFieldSpecified;

	private long regionalSettingsLocaleIdField;

	private bool regionalSettingsLocaleIdFieldSpecified;

	private string requestAccessEmailField;

	private int timeZoneIdField;

	private bool timeZoneIdFieldSpecified;

	private bool time24Field;

	private bool time24FieldSpecified;

	private int calendarTypeField;

	private bool calendarTypeFieldSpecified;

	private int adjustHijriDaysField;

	private bool adjustHijriDaysFieldSpecified;

	private int collationField;

	private bool collationFieldSpecified;

	private short alternateCalendarTypeField;

	private bool alternateCalendarTypeFieldSpecified;

	private bool showWeeksField;

	private bool showWeeksFieldSpecified;

	private short firstWeekOfYearField;

	private bool firstWeekOfYearFieldSpecified;

	private short workDaysField;

	private bool workDaysFieldSpecified;

	private short workDayStartHourField;

	private bool workDayStartHourFieldSpecified;

	private short workDayEndHourField;

	private bool workDayEndHourFieldSpecified;

	private long firstDayOfWeekField;

	private bool firstDayOfWeekFieldSpecified;

	private string descriptionField;

	private string alternateHeaderField;

	private string authorField;

	private int configurationField;

	private bool configurationFieldSpecified;

	private bool hasUniqueRoleAssignmentsField;

	private bool hasUniqueRoleAssignmentsFieldSpecified;

	private bool hasUniqueRoleDefinitionsField;

	private bool hasUniqueRoleDefinitionsFieldSpecified;

	private DateTime createdField;

	private bool createdFieldSpecified;

	private string themeCompositeField;

	private string themedCssFolderUrlField;

	private string webTemplateField;

	private AnonymousState anonymousStateField;

	private bool anonymousStateFieldSpecified;

	private string rootFolderIdField;

	private bool systemCatalogsIncludedField;

	private bool systemCatalogsIncludedFieldSpecified;

	private string welcomePageUrlField;

	private string alternateCssUrlField;

	private string customizedCssFilesField;

	private string customJSUrlField;

	private bool includeSupportingFoldersField;

	private bool includeSupportingFoldersFieldSpecified;

	private string securityProviderField;

	private string masterUrlField;

	private string customMasterUrlField;

	private string siteLogoUrlField;

	private string siteLogoDescriptionField;

	private bool useSharedNavigationField;

	private bool useSharedNavigationFieldSpecified;

	private int uIVersionField;

	private bool uIVersionFieldSpecified;

	private short clientTagField;

	private bool clientTagFieldSpecified;

	private bool isMultilingualField;

	private bool isMultilingualFieldSpecified;

	private string alternateUICulturesField;

	private bool overwriteTranslationsOnChangeField;

	private bool overwriteTranslationsOnChangeFieldSpecified;

	private string appInstanceIdField;

	private string appWebDomainIdField;

	private bool noCrawlField;

	private bool noCrawlFieldSpecified;

	private bool allowAutomaticASPXPageIndexingField;

	private bool allowAutomaticASPXPageIndexingFieldSpecified;

	private bool presenceEnabledField;

	private bool presenceEnabledFieldSpecified;

	private bool syndicationEnabledField;

	private bool syndicationEnabledFieldSpecified;

	private bool quickLaunchEnabledField;

	private bool quickLaunchEnabledFieldSpecified;

	private bool treeViewEnabledField;

	private bool treeViewEnabledFieldSpecified;

	private bool parserEnabledField;

	private bool parserEnabledFieldSpecified;

	private bool provisionedField;

	private bool provisionedFieldSpecified;

	private bool cacheAllSchemaField;

	private bool cacheAllSchemaFieldSpecified;

	private WebASPXPageIndexMode aSPXPageIndexModeField;

	private bool aSPXPageIndexModeFieldSpecified;

	private bool uIVersionConfigurationEnabledField;

	private bool uIVersionConfigurationEnabledFieldSpecified;

	private bool excludeFromOfflineClientField;

	private bool excludeFromOfflineClientFieldSpecified;

	private bool enableMinimalDownloadField;

	private bool enableMinimalDownloadFieldSpecified;

	private bool hideSiteContentsLinkField;

	private bool hideSiteContentsLinkFieldSpecified;

	private bool disableAppViewsField;

	private bool disableAppViewsFieldSpecified;

	private bool disableFlowsField;

	private bool disableFlowsFieldSpecified;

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

	[XmlArrayItem("EventReceiver", IsNullable = false)]
	public SPEventReceiverDefinition[] SiteEventReceivers
	{
		get
		{
			return siteEventReceiversField;
		}
		set
		{
			siteEventReceiversField = value;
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

	[XmlArrayItem("UserCustomAction", IsNullable = false)]
	public SPUserCustomActionDefinition[] UserCustomActions
	{
		get
		{
			return userCustomActionsField;
		}
		set
		{
			userCustomActionsField = value;
		}
	}

	[XmlArrayItem("Resource", IsNullable = false)]
	public SPUserResourceDefinition[] Resources
	{
		get
		{
			return resourcesField;
		}
		set
		{
			resourcesField = value;
		}
	}

	[XmlArrayItem("UserSolution", IsNullable = false)]
	public SPUserSolution[] UserSolutions
	{
		get
		{
			return userSolutionsField;
		}
		set
		{
			userSolutionsField = value;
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
	public string Locale
	{
		get
		{
			return localeField;
		}
		set
		{
			localeField = value;
		}
	}

	[XmlAttribute]
	public long Language
	{
		get
		{
			return languageField;
		}
		set
		{
			languageField = value;
		}
	}

	[XmlIgnore]
	public bool LanguageSpecified
	{
		get
		{
			return languageFieldSpecified;
		}
		set
		{
			languageFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IsRootWeb
	{
		get
		{
			return isRootWebField;
		}
		set
		{
			isRootWebField = value;
		}
	}

	[XmlAttribute]
	public string ServerRelativeUrl
	{
		get
		{
			return serverRelativeUrlField;
		}
		set
		{
			serverRelativeUrlField = value;
		}
	}

	[XmlAttribute]
	public int CurrencyLocaleId
	{
		get
		{
			return currencyLocaleIdField;
		}
		set
		{
			currencyLocaleIdField = value;
		}
	}

	[XmlIgnore]
	public bool CurrencyLocaleIdSpecified
	{
		get
		{
			return currencyLocaleIdFieldSpecified;
		}
		set
		{
			currencyLocaleIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public long RegionalSettingsLocaleId
	{
		get
		{
			return regionalSettingsLocaleIdField;
		}
		set
		{
			regionalSettingsLocaleIdField = value;
		}
	}

	[XmlIgnore]
	public bool RegionalSettingsLocaleIdSpecified
	{
		get
		{
			return regionalSettingsLocaleIdFieldSpecified;
		}
		set
		{
			regionalSettingsLocaleIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string RequestAccessEmail
	{
		get
		{
			return requestAccessEmailField;
		}
		set
		{
			requestAccessEmailField = value;
		}
	}

	[XmlAttribute]
	public int TimeZoneId
	{
		get
		{
			return timeZoneIdField;
		}
		set
		{
			timeZoneIdField = value;
		}
	}

	[XmlIgnore]
	public bool TimeZoneIdSpecified
	{
		get
		{
			return timeZoneIdFieldSpecified;
		}
		set
		{
			timeZoneIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool Time24
	{
		get
		{
			return time24Field;
		}
		set
		{
			time24Field = value;
		}
	}

	[XmlIgnore]
	public bool Time24Specified
	{
		get
		{
			return time24FieldSpecified;
		}
		set
		{
			time24FieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int CalendarType
	{
		get
		{
			return calendarTypeField;
		}
		set
		{
			calendarTypeField = value;
		}
	}

	[XmlIgnore]
	public bool CalendarTypeSpecified
	{
		get
		{
			return calendarTypeFieldSpecified;
		}
		set
		{
			calendarTypeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int AdjustHijriDays
	{
		get
		{
			return adjustHijriDaysField;
		}
		set
		{
			adjustHijriDaysField = value;
		}
	}

	[XmlIgnore]
	public bool AdjustHijriDaysSpecified
	{
		get
		{
			return adjustHijriDaysFieldSpecified;
		}
		set
		{
			adjustHijriDaysFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int Collation
	{
		get
		{
			return collationField;
		}
		set
		{
			collationField = value;
		}
	}

	[XmlIgnore]
	public bool CollationSpecified
	{
		get
		{
			return collationFieldSpecified;
		}
		set
		{
			collationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public short AlternateCalendarType
	{
		get
		{
			return alternateCalendarTypeField;
		}
		set
		{
			alternateCalendarTypeField = value;
		}
	}

	[XmlIgnore]
	public bool AlternateCalendarTypeSpecified
	{
		get
		{
			return alternateCalendarTypeFieldSpecified;
		}
		set
		{
			alternateCalendarTypeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ShowWeeks
	{
		get
		{
			return showWeeksField;
		}
		set
		{
			showWeeksField = value;
		}
	}

	[XmlIgnore]
	public bool ShowWeeksSpecified
	{
		get
		{
			return showWeeksFieldSpecified;
		}
		set
		{
			showWeeksFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public short FirstWeekOfYear
	{
		get
		{
			return firstWeekOfYearField;
		}
		set
		{
			firstWeekOfYearField = value;
		}
	}

	[XmlIgnore]
	public bool FirstWeekOfYearSpecified
	{
		get
		{
			return firstWeekOfYearFieldSpecified;
		}
		set
		{
			firstWeekOfYearFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public short WorkDays
	{
		get
		{
			return workDaysField;
		}
		set
		{
			workDaysField = value;
		}
	}

	[XmlIgnore]
	public bool WorkDaysSpecified
	{
		get
		{
			return workDaysFieldSpecified;
		}
		set
		{
			workDaysFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public short WorkDayStartHour
	{
		get
		{
			return workDayStartHourField;
		}
		set
		{
			workDayStartHourField = value;
		}
	}

	[XmlIgnore]
	public bool WorkDayStartHourSpecified
	{
		get
		{
			return workDayStartHourFieldSpecified;
		}
		set
		{
			workDayStartHourFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public short WorkDayEndHour
	{
		get
		{
			return workDayEndHourField;
		}
		set
		{
			workDayEndHourField = value;
		}
	}

	[XmlIgnore]
	public bool WorkDayEndHourSpecified
	{
		get
		{
			return workDayEndHourFieldSpecified;
		}
		set
		{
			workDayEndHourFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public long FirstDayOfWeek
	{
		get
		{
			return firstDayOfWeekField;
		}
		set
		{
			firstDayOfWeekField = value;
		}
	}

	[XmlIgnore]
	public bool FirstDayOfWeekSpecified
	{
		get
		{
			return firstDayOfWeekFieldSpecified;
		}
		set
		{
			firstDayOfWeekFieldSpecified = value;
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
	public string AlternateHeader
	{
		get
		{
			return alternateHeaderField;
		}
		set
		{
			alternateHeaderField = value;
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
	public int Configuration
	{
		get
		{
			return configurationField;
		}
		set
		{
			configurationField = value;
		}
	}

	[XmlIgnore]
	public bool ConfigurationSpecified
	{
		get
		{
			return configurationFieldSpecified;
		}
		set
		{
			configurationFieldSpecified = value;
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
	public bool HasUniqueRoleDefinitions
	{
		get
		{
			return hasUniqueRoleDefinitionsField;
		}
		set
		{
			hasUniqueRoleDefinitionsField = value;
		}
	}

	[XmlIgnore]
	public bool HasUniqueRoleDefinitionsSpecified
	{
		get
		{
			return hasUniqueRoleDefinitionsFieldSpecified;
		}
		set
		{
			hasUniqueRoleDefinitionsFieldSpecified = value;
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
	public string ThemeComposite
	{
		get
		{
			return themeCompositeField;
		}
		set
		{
			themeCompositeField = value;
		}
	}

	[XmlAttribute]
	public string ThemedCssFolderUrl
	{
		get
		{
			return themedCssFolderUrlField;
		}
		set
		{
			themedCssFolderUrlField = value;
		}
	}

	[XmlAttribute]
	public string WebTemplate
	{
		get
		{
			return webTemplateField;
		}
		set
		{
			webTemplateField = value;
		}
	}

	[XmlAttribute]
	public AnonymousState AnonymousState
	{
		get
		{
			return anonymousStateField;
		}
		set
		{
			anonymousStateField = value;
		}
	}

	[XmlIgnore]
	public bool AnonymousStateSpecified
	{
		get
		{
			return anonymousStateFieldSpecified;
		}
		set
		{
			anonymousStateFieldSpecified = value;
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
	public bool SystemCatalogsIncluded
	{
		get
		{
			return systemCatalogsIncludedField;
		}
		set
		{
			systemCatalogsIncludedField = value;
		}
	}

	[XmlIgnore]
	public bool SystemCatalogsIncludedSpecified
	{
		get
		{
			return systemCatalogsIncludedFieldSpecified;
		}
		set
		{
			systemCatalogsIncludedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string WelcomePageUrl
	{
		get
		{
			return welcomePageUrlField;
		}
		set
		{
			welcomePageUrlField = value;
		}
	}

	[XmlAttribute]
	public string AlternateCssUrl
	{
		get
		{
			return alternateCssUrlField;
		}
		set
		{
			alternateCssUrlField = value;
		}
	}

	[XmlAttribute]
	public string CustomizedCssFiles
	{
		get
		{
			return customizedCssFilesField;
		}
		set
		{
			customizedCssFilesField = value;
		}
	}

	[XmlAttribute]
	public string CustomJSUrl
	{
		get
		{
			return customJSUrlField;
		}
		set
		{
			customJSUrlField = value;
		}
	}

	[XmlAttribute]
	public bool IncludeSupportingFolders
	{
		get
		{
			return includeSupportingFoldersField;
		}
		set
		{
			includeSupportingFoldersField = value;
		}
	}

	[XmlIgnore]
	public bool IncludeSupportingFoldersSpecified
	{
		get
		{
			return includeSupportingFoldersFieldSpecified;
		}
		set
		{
			includeSupportingFoldersFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string SecurityProvider
	{
		get
		{
			return securityProviderField;
		}
		set
		{
			securityProviderField = value;
		}
	}

	[XmlAttribute]
	public string MasterUrl
	{
		get
		{
			return masterUrlField;
		}
		set
		{
			masterUrlField = value;
		}
	}

	[XmlAttribute]
	public string CustomMasterUrl
	{
		get
		{
			return customMasterUrlField;
		}
		set
		{
			customMasterUrlField = value;
		}
	}

	[XmlAttribute]
	public string SiteLogoUrl
	{
		get
		{
			return siteLogoUrlField;
		}
		set
		{
			siteLogoUrlField = value;
		}
	}

	[XmlAttribute]
	public string SiteLogoDescription
	{
		get
		{
			return siteLogoDescriptionField;
		}
		set
		{
			siteLogoDescriptionField = value;
		}
	}

	[XmlAttribute]
	public bool UseSharedNavigation
	{
		get
		{
			return useSharedNavigationField;
		}
		set
		{
			useSharedNavigationField = value;
		}
	}

	[XmlIgnore]
	public bool UseSharedNavigationSpecified
	{
		get
		{
			return useSharedNavigationFieldSpecified;
		}
		set
		{
			useSharedNavigationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int UIVersion
	{
		get
		{
			return uIVersionField;
		}
		set
		{
			uIVersionField = value;
		}
	}

	[XmlIgnore]
	public bool UIVersionSpecified
	{
		get
		{
			return uIVersionFieldSpecified;
		}
		set
		{
			uIVersionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public short ClientTag
	{
		get
		{
			return clientTagField;
		}
		set
		{
			clientTagField = value;
		}
	}

	[XmlIgnore]
	public bool ClientTagSpecified
	{
		get
		{
			return clientTagFieldSpecified;
		}
		set
		{
			clientTagFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool IsMultilingual
	{
		get
		{
			return isMultilingualField;
		}
		set
		{
			isMultilingualField = value;
		}
	}

	[XmlIgnore]
	public bool IsMultilingualSpecified
	{
		get
		{
			return isMultilingualFieldSpecified;
		}
		set
		{
			isMultilingualFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string AlternateUICultures
	{
		get
		{
			return alternateUICulturesField;
		}
		set
		{
			alternateUICulturesField = value;
		}
	}

	[XmlAttribute]
	public bool OverwriteTranslationsOnChange
	{
		get
		{
			return overwriteTranslationsOnChangeField;
		}
		set
		{
			overwriteTranslationsOnChangeField = value;
		}
	}

	[XmlIgnore]
	public bool OverwriteTranslationsOnChangeSpecified
	{
		get
		{
			return overwriteTranslationsOnChangeFieldSpecified;
		}
		set
		{
			overwriteTranslationsOnChangeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string AppInstanceId
	{
		get
		{
			return appInstanceIdField;
		}
		set
		{
			appInstanceIdField = value;
		}
	}

	[XmlAttribute]
	public string AppWebDomainId
	{
		get
		{
			return appWebDomainIdField;
		}
		set
		{
			appWebDomainIdField = value;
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
	public bool AllowAutomaticASPXPageIndexing
	{
		get
		{
			return allowAutomaticASPXPageIndexingField;
		}
		set
		{
			allowAutomaticASPXPageIndexingField = value;
		}
	}

	[XmlIgnore]
	public bool AllowAutomaticASPXPageIndexingSpecified
	{
		get
		{
			return allowAutomaticASPXPageIndexingFieldSpecified;
		}
		set
		{
			allowAutomaticASPXPageIndexingFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool PresenceEnabled
	{
		get
		{
			return presenceEnabledField;
		}
		set
		{
			presenceEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool PresenceEnabledSpecified
	{
		get
		{
			return presenceEnabledFieldSpecified;
		}
		set
		{
			presenceEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool SyndicationEnabled
	{
		get
		{
			return syndicationEnabledField;
		}
		set
		{
			syndicationEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool SyndicationEnabledSpecified
	{
		get
		{
			return syndicationEnabledFieldSpecified;
		}
		set
		{
			syndicationEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool QuickLaunchEnabled
	{
		get
		{
			return quickLaunchEnabledField;
		}
		set
		{
			quickLaunchEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool QuickLaunchEnabledSpecified
	{
		get
		{
			return quickLaunchEnabledFieldSpecified;
		}
		set
		{
			quickLaunchEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool TreeViewEnabled
	{
		get
		{
			return treeViewEnabledField;
		}
		set
		{
			treeViewEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool TreeViewEnabledSpecified
	{
		get
		{
			return treeViewEnabledFieldSpecified;
		}
		set
		{
			treeViewEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ParserEnabled
	{
		get
		{
			return parserEnabledField;
		}
		set
		{
			parserEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool ParserEnabledSpecified
	{
		get
		{
			return parserEnabledFieldSpecified;
		}
		set
		{
			parserEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool Provisioned
	{
		get
		{
			return provisionedField;
		}
		set
		{
			provisionedField = value;
		}
	}

	[XmlIgnore]
	public bool ProvisionedSpecified
	{
		get
		{
			return provisionedFieldSpecified;
		}
		set
		{
			provisionedFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool CacheAllSchema
	{
		get
		{
			return cacheAllSchemaField;
		}
		set
		{
			cacheAllSchemaField = value;
		}
	}

	[XmlIgnore]
	public bool CacheAllSchemaSpecified
	{
		get
		{
			return cacheAllSchemaFieldSpecified;
		}
		set
		{
			cacheAllSchemaFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public WebASPXPageIndexMode ASPXPageIndexMode
	{
		get
		{
			return aSPXPageIndexModeField;
		}
		set
		{
			aSPXPageIndexModeField = value;
		}
	}

	[XmlIgnore]
	public bool ASPXPageIndexModeSpecified
	{
		get
		{
			return aSPXPageIndexModeFieldSpecified;
		}
		set
		{
			aSPXPageIndexModeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool UIVersionConfigurationEnabled
	{
		get
		{
			return uIVersionConfigurationEnabledField;
		}
		set
		{
			uIVersionConfigurationEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool UIVersionConfigurationEnabledSpecified
	{
		get
		{
			return uIVersionConfigurationEnabledFieldSpecified;
		}
		set
		{
			uIVersionConfigurationEnabledFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool ExcludeFromOfflineClient
	{
		get
		{
			return excludeFromOfflineClientField;
		}
		set
		{
			excludeFromOfflineClientField = value;
		}
	}

	[XmlIgnore]
	public bool ExcludeFromOfflineClientSpecified
	{
		get
		{
			return excludeFromOfflineClientFieldSpecified;
		}
		set
		{
			excludeFromOfflineClientFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool EnableMinimalDownload
	{
		get
		{
			return enableMinimalDownloadField;
		}
		set
		{
			enableMinimalDownloadField = value;
		}
	}

	[XmlIgnore]
	public bool EnableMinimalDownloadSpecified
	{
		get
		{
			return enableMinimalDownloadFieldSpecified;
		}
		set
		{
			enableMinimalDownloadFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool HideSiteContentsLink
	{
		get
		{
			return hideSiteContentsLinkField;
		}
		set
		{
			hideSiteContentsLinkField = value;
		}
	}

	[XmlIgnore]
	public bool HideSiteContentsLinkSpecified
	{
		get
		{
			return hideSiteContentsLinkFieldSpecified;
		}
		set
		{
			hideSiteContentsLinkFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool DisableAppViews
	{
		get
		{
			return disableAppViewsField;
		}
		set
		{
			disableAppViewsField = value;
		}
	}

	[XmlIgnore]
	public bool DisableAppViewsSpecified
	{
		get
		{
			return disableAppViewsFieldSpecified;
		}
		set
		{
			disableAppViewsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool DisableFlows
	{
		get
		{
			return disableFlowsField;
		}
		set
		{
			disableFlowsField = value;
		}
	}

	[XmlIgnore]
	public bool DisableFlowsSpecified
	{
		get
		{
			return disableFlowsFieldSpecified;
		}
		set
		{
			disableFlowsFieldSpecified = value;
		}
	}
}
