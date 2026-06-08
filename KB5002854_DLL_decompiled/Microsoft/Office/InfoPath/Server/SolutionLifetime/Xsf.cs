namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Xsf
{
	internal const string FilesNames = "/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file/@name";

	internal const string FilesXpath = "xsf:package/xsf:files/xsf:file";

	internal const string FileProperties = "xsf:fileProperties/xsf:property";

	internal const string SolutionVersion = "@solutionVersion";

	internal const string SolutionName = "@name";

	internal const string RequireFullTrust = "@requireFullTrust";

	internal const string SolutionFormatVersion = "@solutionFormatVersion";

	internal const string Name = "name";

	internal const string Type = "type";

	internal const string Value = "value";

	internal const string ViewsXpath = "xsf:views";

	internal const string Default = "default";

	internal const string ViewXpath = "xsf:view";

	internal const string ViewExtensionXPath = "//xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension";

	internal const string SpecifivViewExtensionXPath = "//xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension[@ref={0}]";

	internal const string SpecificXmlToEditXsf3XPath = "//xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:viewsExtension/xsf3:viewExtension[@ref={0}]/xsf3:xmlToEditExtension[@ref={1}]";

	internal const string Caption = "caption";

	internal const string ViewFileNameXpath = "xsf:mainpane/@transform";

	internal const string MenuAreaXpath = "xsf:menuArea";

	internal const string NamedMenuAreaXpathFormat = "xsf:menuArea[@name='{0}']";

	internal const string FromXmlToEditContextMenuButtonXpathFormat = "../../xsf:menuArea[@name='msoStructuralEditingContextMenu']/xsf:button[@xmlToEdit='{0}']";

	internal const string Button = "xsf:button";

	internal const string Action = "action";

	internal const string ShowIf = "showIf";

	internal const string XmlToEdit = "xmlToEdit";

	internal const string EditingXpath = "xsf:editing";

	internal const string XmlToEditXpath = "xsf:xmlToEdit";

	internal const string XmlToEditNameAttribute = "name";

	internal const string XmlToEditContainerAttribute = "container";

	internal const string XmlToEditItemAttribute = "item";

	internal const string ChooseFragmentParentAttribute = "parent";

	internal const string XmlToEditViewContextAttribute = "viewContext";

	internal const string EditWithXPath = "xsf:editWith";

	internal const string Xsf3EditWithCannotBeBlankAttribute = "cannotBeBlank";

	internal const string EditWithCaptionAttribute = "caption";

	internal const string EditWithComponentAttribute = "component";

	internal const string EditWithMaxLengthAttribute = "maxLength";

	internal const string EditWithAllowedFileTypesAttribute = "allowedFileTypes";

	internal const string EditWithAutoCompleteAttribute = "autoComplete";

	internal const string FragmentXPath = "xsf:fragmentToInsert/xsf:chooseFragment";

	internal const string ChooseFragmentInnerFragmentAttribute = "innerFragment";

	internal const string InitialDocumentXPath = "xsf:fileNew/xsf:initialXmlDocument/@href";

	internal const string InitialDocumentCaptionXPath = "xsf:fileNew/xsf:initialXmlDocument/@caption";

	internal const string InitialDocumentCategoryXPath = "xsf:fileNew/xsf:initialXmlDocument/xsf:customCategory/@name";

	internal const string DescriptionXPath = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/@description";

	internal const string TrustSettingXPath = "@trustSetting";

	internal const string TrustLevelXPath = "@trustLevel";

	internal const string ServerExtensionXPath = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server";

	internal const string IsNotBrowserEnabled = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:solutionPropertiesExtension/*[@browserEnable='no']";

	internal const string FormLocaleXPath = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server/@formLocale";

	internal const string IsMobileEnabledXPath = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server/@isMobileEnabled";

	internal const string Yes = "yes";

	internal const string No = "no";

	internal const string PrintViewAttribute = "printView";

	internal const string Toolbar = "xsf:toolbar";

	internal const string ShowMenuItem = "showMenuItem";

	internal const string ClrBusinessLogic = "xsf:package/xsf:files/xsf:file/xsf:fileProperties/xsf:property[@name='fileType'][@type='string'][@value='rootAssembly']";

	internal const string ClrBusinessLogicFileNames = "/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file[xsf:fileProperties/xsf:property[@name='fileType'][@type='string'][@value='rootAssembly' or @value='refAssembly']]/@name";

	internal const string ClrBusinessLogicVersion = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:managedCode/@version";

	internal const string RuntimeCompatibility = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/@runtimeCompatibility";

	internal const string AllowClientOnlyCode = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition[@allowClientOnlyCode='yes']";

	internal const string PublishUrl = "/xsf:xDocumentClass/@publishUrl";

	internal const string RichTextXmlToEdits = "xsf:editing/xsf:xmlToEdit/xsf:editWith[@type='rich']";

	internal const string RichTextExtensionNode2 = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension[@ref={0}]/xsf2:xmlToEditExtension[@ref={1}]";

	internal const string RichTextExtensionNode3 = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:viewsExtension/xsf3:viewExtension[@ref={0}]/xsf3:xmlToEditExtension[@ref={1}]";

	internal const string BaseUrl = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:baseUrl/@relativeUrlBase";

	internal const string SolutionModeListEditForm = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionPropertiesExtension2009/xsf3:solutionMode/@isListEditForm";

	internal const string SolutionModeNode = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionPropertiesExtension2009/xsf3:solutionMode/@mode";

	internal const string SolutionModeNameWorkflowInitAssoc = "workflowInitAssoc";

	internal const string SelfNode = ".";

	internal const string DesignMode = "designMode";

	internal const string DocumentVersionUpgrade = "/xsf:xDocumentClass/xsf:documentVersionUpgrade";

	internal const string DocumentVersionUpgradeXsl = "/xsf:xDocumentClass/xsf:documentVersionUpgrade/xsf:useTransform";

	internal const string DocumentVersionUseScriptHandler = "/xsf:xDocumentClass/xsf:documentVersionUpgrade/xsf:useScriptHandler";

	internal const string Transform = "transform";

	internal const string MinVersionToUpgrade = "minVersionToUpgrade";

	internal const string MaxVersionToUpgrade = "maxVersionToUpgrade";

	internal const string ReadOnly = "readOnly";

	internal const string ClientOnly = "clientOnly";

	internal const string ClientOnlyViews = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension/@ref[../@clientOnly='yes' and .=/xsf:xDocumentClass/xsf:views/xsf:view/@name]";

	internal const string AllViewNames = "/xsf:xDocumentClass/xsf:views/xsf:view/@name";

	internal const string ChooseFragment = "chooseFragment";

	internal const string AttributeDataLocalName = "attributeData";

	internal const string AttributeAttribute = "attribute";

	internal const string ListPropFields = "xsf:listProperties/xsf:fields/xsf:field";

	internal const string ListPropAttrName = "name";

	internal const string ListPropAttrColumnName = "columnName";

	internal const string ListPropAttrNode = "node";

	internal const string ListPropAttrType = "type";

	internal const string ListPropAttrAggregation = "aggregation";

	internal const string ListPropsExtField = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:listPropertiesExtension/xsf2:fieldsExtension/xsf2:fieldExtension[@columnName='{0}']";

	internal const string ListPropExtAttrReadWrite = "readWrite";

	internal const string ListPropExtAttrColumnID = "columnId";

	internal const string SolutionHasMergeEnabled = "xsf:importParameters/@enabled";

	internal const string WebPartPropFields = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:webPartProperties/xsf3:webPartFields/xsf3:webPartField";

	internal const string WebPartPropAttrName = "name";

	internal const string WebPartPropAttrNode = "node";

	internal const string WebPartPropAttrParamType = "parameterType";

	internal const string WebPartPropAttrParamTypeInput = "input";

	internal const string WebPartPropAttrParamTypeOutput = "output";

	internal const string WebPartPropAttrParamTypeInputOutput = "inputOutput";

	internal const string DocumentSchemaNode = "/xsf:xDocumentClass/xsf:documentSchemas/xsf:documentSchema";

	internal const string DocumentSchemaLocationAttribute = "location";

	internal const string FilePropertyRootElement = "rootElement";

	internal const string FilePropertyNamespace = "namespace";

	internal const string SubmitElement = "xsf:submit";

	internal const string Submit = "submit";

	internal const string QueryElement = "xsf:query";

	internal const string Query = "query";

	internal const string AdaptersFilter = "local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter'";

	internal const string DefaultAdapterSelector = "xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']";

	internal const string NonDefaultDataAdaptersXpath1 = "xsf:dataObjects/xsf:dataObject/xsf:*[local-name(.) = 'query' or local-name(.) = 'submit']/xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']";

	internal const string NonDefaultDataAdaptersXpath2 = "xsf:dataAdapters/xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']";

	internal const string DataObjectsXpath = "xsf:dataObjects/xsf:dataObject/xsf:*[local-name(.) = 'query' or local-name(.) = 'submit']/xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']";

	internal const string DataObjectsInputSourceXpath = "xsf:dataObjects/xsf:dataObject/xsf:query//xsf:input/@source";

	internal const string QueryAllowed = "queryAllowed";

	internal const string SubmitAllowed = "submitAllowed";

	internal const string WsdlUrl = "wsdlUrl";

	internal const string WebServiceOperationSubnode = "xsf:operation";

	internal const string WebServiceSubmitInputNode = "xsf:input";

	internal const string SoapAction = "soapAction";

	internal const string ServiceUrl = "serviceUrl";

	internal const string FileUrl = "fileUrl";

	internal const string Source = "source";

	internal const string DisableMenuItem = "disableMenuItem";

	internal const string OnAfterSubmit = "onAfterSubmit";

	internal const string ShowStatusDialog = "showStatusDialog";

	internal const string UseScriptHandler = "xsf:useScriptHandler";

	internal const string ShowSignatureReminder = "showSignatureReminder";

	internal const string ErrorMessage = "xsf:errorMessage";

	internal const string SuccessMessage = "xsf:successMessage";

	internal const string UseHttpHandler = "xsf:useHttpHandler";

	internal const string Method = "method";

	internal const string Href = "href";

	internal const string UseQueryAdapter = "xsf:useQueryAdapter";

	internal const string RuleSetAction = "xsf:ruleSetAction";

	internal const string DavAdapter = "xsf:davAdapter";

	internal const string EmailAdapter = "emailAdapter";

	internal const string DataObject = "dataObject";

	internal const string PartFragment = "partFragment";

	internal const string Match = "match";

	internal const string ReplaceWith = "replaceWith";

	internal const string Filter = "filter";

	internal const string SendAsString = "sendAsString";

	internal const string UseDataSet = "useDataSet";

	internal const string InitOnLoad = "initOnLoad";

	internal const string ServerConfigExtensionSelector = "xsf:extensions/xsf:extension[@name = 'SolutionDefinitionExtensions']/*[local-name(.)='solutionDefinition']/*[local-name(.)='dataConnections']";

	internal const string WSServerConfigNodes = "*[local-name(.) = 'webServiceAdapterExtension'][@ref={0}]";

	internal const string EmailServerConfigNodes = "*[local-name(.) = 'emailAdapterExtension'][@ref={0}]";

	internal const string XmlServerConfigNodes = "*[local-name(.) = 'xmlFileAdapterExtension'][@ref={0}]";

	internal const string WSServerConfigServiceUrl = "serviceUrl";

	internal const string WSServerConfigTrackDataSetChanges = "trackDataSetChanges";

	internal const string EmailServerConfigAttachmentType = "emailAttachmentType";

	internal const string EmailAttachmentTypeNone = "none";

	internal const string EmailAttachmentTypeXml = "xml";

	internal const string EmailAttachmentTypeXmlXsn = "xmlXsn";

	internal const string XmlServerConfigIsRest = "isRest";

	internal const string DisableEmailFormsXPath = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:sendByMail[@disableEmailForms='yes']";

	internal const string MSDataNamespaceURI = "urn:schemas-microsoft-com:xml-msdata";

	internal const string HasChangesAttributeName = "hasChanges";

	internal const string DiffGrNamespaceURI = "urn:schemas-microsoft-com:xml-diffgram-v1";

	internal const string AllDiffgramAttributeNodes = "//*[@diffgr:hasChanges]";

	internal const string AllDiffgramElements = "descendant-or-self::*[local-name(.) = 'diffgram' and namespace-uri(.) = 'urn:schemas-microsoft-com:xml-diffgram-v1']";

	internal const string DataFieldsXPath = "//*[local-name() = 'dataFields']";

	internal const string QueryFieldsXPath = "//*[local-name() = 'queryFields']";

	internal const string DataObjectFromAdapterXPath = "../parent::*[local-name(.) = 'dataObject']";

	internal const string RefreshViewBeforeSubmit = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server[@isPreSubmitPostBackEnabled='yes']";

	internal const string ProxyUrlAttributeName = "proxyURL";

	internal const string BdcAdapter = "xsf:bdcAdapter";

	internal const string FormatLocalName = "./*[local-name(.) ='{0}']";

	internal const string EntityInstanceEir = "./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'EIR']";

	internal const string EntityInstanceLobSystemInstance = "./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'lobSystemInstance']";

	internal const string EntityInstanceHash = "./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'entityInstanceHash']";

	internal const string LobSystemInstance = "lobSystemInstance";

	internal const string SpecificFinder = "specificFinder";

	internal const string EntityNamespace = "entityNamespace";

	internal const string EntityName = "entityName";

	internal const string SubmitAdapterName = "submitAdapterName";

	internal const string EntitySchemaVersion = "entitySchemaVersion";

	internal const string DclConnectoidXPath = "{0}[@ref={1}]/xsf2:connectoid";

	internal const string DclConnectoidXPathNoRef = "{0}/xsf2:connectoid";

	internal const string DclConnectionLinkType = "connectionLinkType";

	internal const string DclConnectionLinkTypeRelative = "relative";

	internal const string DclConnectionLinkTypeStore = "store";

	internal const string DclSourceLibrary = "source";

	internal const string DclServer = "siteCollection";

	internal const string WebServiceExtNodeName = "xsf2:webServiceAdapterExtension";

	internal const string XmlFileExtNodeName = "xsf2:xmlFileAdapterExtension";

	internal const string SPListExtNodeName = "xsf2:sharepointListAdapterExtension";

	internal const string SPListV2ExtNodeName = "xsf2:sharepointListAdapterRWExtension";

	internal const string SPDavExtNodeName = "xsf2:davAdapterExtension";

	internal const string DatabaseExtNodeName = "xsf2:adoAdapterExtension";

	internal const string UseHttpHandlerExt = "xsf2:useHttpHandlerExtension";

	internal const string AllConnectoidsFromRoot = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections//xsf2:connectoid";

	internal const string RelativeQueryExtNodeName = "xsf2:relativeQuery";

	internal const string ReplaceAttributeName = "replace";

	internal const string ManifestNodeTo = "xsf:to";

	internal const string ManifestNodeCc = "xsf:cc";

	internal const string ManifestNodeBcc = "xsf:bcc";

	internal const string ManifestNodeSubject = "xsf:subject";

	internal const string ManifestNodeIntro = "xsf:intro";

	internal const string ManifestNodeAttachmentFileName = "xsf:attachmentFileName";

	internal const string FieldValue = "value";

	internal const string FieldValueType = "valueType";

	internal const string ConnectionString = "connectionString";

	internal const string CommandText = "commandText";

	internal const string SiteUrlAttribute = "siteUrl";

	internal const string SharepointGuidAttribute = "sharepointGuid";

	internal const string InfopathGroupAttribute = "infopathGroup";

	internal const string SharepointFieldXPath = "xsf:field";

	internal const string SharepointNameAttribute = "sharepointName";

	internal const string InfopathNameAttribute = "infopathName";

	internal const string IsLookupAttribute = "isLookup";

	internal const string QueryThisNodeOnlyAttribute = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterExtension[@ref = '{0}']/@queryThisFormOnly";

	internal const string FieldInternalNameAttribute = "internalName";

	internal const string FieldHiddenNameAttribute = "hiddenFieldName";

	internal const string FieldTypeAttribute = "type";

	internal const string FieldRequiredAttribute = "required";

	internal const string FieldAuxDomNameAttribute = "auxDomName";

	internal const string FieldShowFieldNameAttribute = "showFieldName";

	internal const string FieldAppendOnlyAttribute = "appendOnly";

	internal const string ContentTypeId = "contentTypeID";

	internal const string NewAdapterSiteUrlAttribute = "siteURL";

	internal const string SharepointListIdAttribute = "sharePointListID";

	internal const string SharepointListRelativeUrlAttribute = "relativeListUrl";

	internal const string SharepointListChoicesDataConnectionAttribute = "sharePointListChoices";

	internal const string SharepointListContentTypeVersion = "version";

	internal const string SharePointListQueryOneItemOnly = "queryOneItemOnly";

	internal const string SharePointListQueryQueryThisNodeOnlyAttribute = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterRWExtension[@ref = {0}]/@queryThisFormOnly";

	internal const string SharePointListSortBy = "sortBy";

	internal const string SharePointListSortAscending = "sortAscending";

	internal const string FolderURL = "xsf:folderURL";

	internal const string FileName = "xsf:fileName";

	internal const string ValueType = "valueType";

	internal const string OverwriteAllowed = "overwriteAllowed";

	internal const string Literal = "literal";

	internal const string CustomValidationSelector = "xsf:customValidation";

	internal const string ErrorConditionSelector = "xsf:errorCondition";

	internal const string ExpressionContext = "expressionContext";

	internal const string Expression = "expression";

	internal const string ErrorMessageSelector = "xsf:errorMessage";

	internal const string Modeless = "modeless";

	internal const string ShortMessage = "shortMessage";

	internal const string XSF3CustomValidationSelector = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:customValidation";

	internal const string ErrorBlankSelector = "xsf3:errorBlank";

	internal const string CalculationsSelector = "xsf:calculations";

	internal const string TreatBlankValueAsZero = "treatBlankValueAsZero";

	internal const string CalculatedFieldSelector = "xsf:calculatedField";

	internal const string CalculationTarget = "target";

	internal const string CalculationExpression = "expression";

	internal const string CalculationRefresh = "refresh";

	internal const string BlankValueAsZeroNo = "no";

	internal const string CalculationRefreshOnInit = "onInit";

	internal const string CalculationRefreshOnChange = "onChange";

	internal const string RulesSetsSelector = "xsf:ruleSets";

	internal const string RulesSetSelector = "xsf:ruleSet";

	internal const string RuleSelector = "xsf:rule";

	internal const string RulesCondition = "condition";

	internal const string RulesCaption = "caption";

	internal const string RulesExpression = "expression";

	internal const string RulesAssignmentAction = "xsf:assignmentAction";

	internal const string RulesTargetField = "targetField";

	internal const string RulesIsAdapterEnabled = "isEnabled";

	internal const string RulesQueryAction = "xsf:queryAction";

	internal const string RulesSubmitAction = "xsf:submitAction";

	internal const string RulesAdapter = "adapter";

	internal const string RulesSolutionURI = "solutionURI";

	internal const string RulesCloseDocAction = "xsf:closeDocumentAction";

	internal const string RulesSignSignatureLineAction = "xsf:signSignatureLineAction";

	internal const string RulesSwitchViewAction = "xsf:switchViewAction";

	internal const string RulesView = "view";

	internal const string RulesExitRuleSet = "xsf:exitRuleSet";

	internal const string RulesSetName = "name";

	internal const string RulesOnButtonSelector = "xsf:views/xsf:view/xsf:unboundControls/xsf:button";

	internal const string RulesRuleSetAction = "xsf:ruleSetAction";

	internal const string RulesDomEventHandlerSelector = "xsf:domEventHandlers/xsf:domEventHandler";

	internal const string RulesSetAttribute = "ruleSet";

	internal const string RulesMatchAttribute = "match";

	internal const string RulesOnLoad = "xsf:onLoad";

	internal const string RulesOnSubmit = "xsf:onSubmit";

	internal const string RulesDialogBoxMessageAction = "xsf:dialogBoxMessageAction";

	internal const string RulesDialogExpressionAction = "xsf:dialogBoxExpressionAction";

	internal const string RulesWebPartConnectionAction = "xsf:webPartConnectionAction";

	internal const string RulesChangeAdapterProperty = "xsf:changeAdapterProperty";

	internal const string ToolbarXPath = "xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server/xsf2:toolbar";

	internal const string ToolbarButtonsElement = "xsf2:commands";

	internal const string ToolbarButtonElement = "xsf2:command";

	internal const string SolutionSaveFeatureXPath = "xsf:featureRestrictions/xsf:save/@ui";

	internal const string SolutionPrintFeatureXPath = "xsf:featureRestrictions/xsf:print/@ui";

	internal const string FeatureDisabled = "disabled";

	private Xsf()
	{
	}
}
