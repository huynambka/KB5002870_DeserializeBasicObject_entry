using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public class EcmDocumentRouterRule
{
	internal static string RoutingRulePropertyName = "Name";

	internal static string RoutingRulePropertyValue = "Value";

	internal static string ContentTypeNameSeparator = "/";

	internal static string RoutingRuleClauseSeparator = "&";

	internal static char ContentTypeNameSeparatorChar = '/';

	internal static string DefaultPriority = "5";

	internal static string BottomPriority = "9";

	private string name;

	private string description;

	private string priority;

	private bool enabledVarReady;

	private bool enabled = true;

	private bool routeExternalReady;

	private bool routeExternal;

	private RoutableContentType rct;

	private string conditionsString;

	private string aliases;

	private string targetLibrary;

	private string targetFolder;

	private string targetPath;

	private string autoFolderProperty;

	private DocumentRouterAutoFolderSettings autoFolderSettingsProperty;

	private string customRouter;

	private string ruleXml;

	private bool conditionsReady;

	private int spListItemId;

	private SPWeb contextWeb;

	private SPContentType contentType;

	private Hashtable properties;

	private EcmDocumentRouterRuleConditionCollection conditions;

	internal int SPListItemID => spListItemId;

	public string Name
	{
		get
		{
			if (name == null)
			{
				name = GetReturnableStringForProperty(RouterFieldNames.RoutingRuleName);
			}
			return name;
		}
		set
		{
			name = value;
			properties[RouterFieldNames.RoutingRuleName] = value;
		}
	}

	public string Description
	{
		get
		{
			if (description == null)
			{
				description = GetReturnableStringForProperty(RouterFieldNames.RoutingRuleDescription);
			}
			return description;
		}
		set
		{
			description = value;
			properties[RouterFieldNames.RoutingRuleDescription] = value;
		}
	}

	private SPWeb ContextWeb => contextWeb;

	public string Priority
	{
		get
		{
			if (priority == null)
			{
				priority = GetReturnableStringForProperty(RouterFieldNames.RoutingRulePriority);
			}
			return priority;
		}
		set
		{
			priority = value;
			properties[RouterFieldNames.RoutingRulePriority] = value;
		}
	}

	public bool Enabled
	{
		get
		{
			if (!enabledVarReady)
			{
				string returnableStringForProperty = GetReturnableStringForProperty(RouterFieldNames.RoutingRuleEnabled);
				if (!string.IsNullOrEmpty(returnableStringForProperty) && !bool.TryParse(returnableStringForProperty, out enabled))
				{
					enabled = true;
				}
				enabledVarReady = true;
			}
			return enabled;
		}
		set
		{
			enabled = value;
			enabledVarReady = true;
			properties[RouterFieldNames.RoutingRuleEnabled] = value;
		}
	}

	public bool RouteToExternalLocation
	{
		get
		{
			if (!routeExternalReady)
			{
				try
				{
					routeExternal = bool.Parse(GetReturnableStringForProperty(RouterFieldNames.RoutingRuleExternal));
					routeExternalReady = true;
				}
				catch (FormatException)
				{
					routeExternalReady = true;
				}
				catch (ArgumentNullException)
				{
					routeExternalReady = true;
				}
			}
			return routeExternal;
		}
		set
		{
			routeExternal = value;
			routeExternalReady = true;
			properties[RouterFieldNames.RoutingRuleExternal] = value;
		}
	}

	public string ContentTypeString
	{
		get
		{
			if (rct == null)
			{
				string returnableStringForProperty = GetReturnableStringForProperty(RouterFieldNames.RoutingContentTypeInternal);
				if (string.IsNullOrEmpty(returnableStringForProperty))
				{
					returnableStringForProperty = GetReturnableStringForProperty(RouterFieldNames.RoutingContentType);
				}
				rct = RoutableContentType.GetFromString(returnableStringForProperty);
				if (rct != null)
				{
					rct.EnsureIDAndLocalizedName(contextWeb);
				}
			}
			if (rct == null)
			{
				return null;
			}
			return rct.ToString();
		}
		set
		{
			RoutableContentType fromString = RoutableContentType.GetFromString(value);
			if (fromString != null)
			{
				fromString.EnsureIDAndLocalizedName(contextWeb);
				RefreshContentTypeProperties(fromString);
				contentType = null;
				return;
			}
			throw new ArgumentException("value");
		}
	}

	internal RoutableContentType RoutableSubmittedContentType
	{
		get
		{
			if (!string.IsNullOrEmpty(ContentTypeString))
			{
				return rct;
			}
			return null;
		}
	}

	internal SPContentType SubmittedContentType
	{
		get
		{
			if (contentType == null)
			{
				if (contextWeb == null)
				{
					throw new InvalidOperationException();
				}
				if (!string.IsNullOrEmpty(ContentTypeString))
				{
					contentType = rct.GetMatchingContentTypeFromWeb(contextWeb);
				}
			}
			return contentType;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			contentType = value;
			RefreshContentTypeProperties(new RoutableContentType(contentType));
		}
	}

	public string ConditionsString
	{
		get
		{
			if (conditionsString == null)
			{
				conditionsString = GetReturnableStringForProperty(RouterFieldNames.RoutingConditions);
			}
			return conditionsString;
		}
		set
		{
			conditionsString = value;
			properties[RouterFieldNames.RoutingConditions] = value;
			conditionsReady = false;
			string text = string.Empty;
			foreach (EcmDocumentRouterRuleCondition condition in Conditions)
			{
				RoutableField fromString = RoutableField.GetFromString(condition.ColumnName);
				text = ((!string.IsNullOrEmpty(text)) ? (text + ", " + fromString.Title) : fromString.Title);
			}
			properties[RouterFieldNames.RoutingConditionProperties] = text;
		}
	}

	internal EcmDocumentRouterRuleConditionCollection Conditions
	{
		get
		{
			if (!conditionsReady)
			{
				PopulateConditionsFromString();
			}
			return conditions;
		}
	}

	public string Aliases
	{
		get
		{
			if (aliases == null)
			{
				aliases = GetReturnableStringForProperty(RouterFieldNames.RoutingAliases);
			}
			return aliases;
		}
		set
		{
			aliases = value;
			properties[RouterFieldNames.RoutingAliases] = value;
		}
	}

	internal string TargetLibrary
	{
		get
		{
			if (targetLibrary == null)
			{
				targetLibrary = GetReturnableStringForProperty(RouterFieldNames.RoutingTargetLibrary);
			}
			return targetLibrary;
		}
	}

	internal string TargetFolder
	{
		get
		{
			if (targetFolder == null)
			{
				targetFolder = GetReturnableStringForProperty(RouterFieldNames.RoutingTargetFolder);
			}
			return targetFolder;
		}
	}

	public string TargetPath
	{
		get
		{
			if (targetPath == null)
			{
				targetPath = GetReturnableStringForProperty(RouterFieldNames.RoutingTargetPath);
			}
			return targetPath;
		}
		set
		{
			SetTargetPathCore(value, out var _);
		}
	}

	public DocumentRouterAutoFolderSettings AutoFolderSettings
	{
		get
		{
			if (autoFolderSettingsProperty == null)
			{
				string returnableStringForProperty = GetReturnableStringForProperty(RouterFieldNames.RoutingAutoFolderSettings);
				if (string.IsNullOrEmpty(returnableStringForProperty))
				{
					autoFolderSettingsProperty = new DocumentRouterAutoFolderSettings();
				}
				else
				{
					autoFolderSettingsProperty = DocumentRouterAutoFolderSettings.CreateAutoFolderSettings(returnableStringForProperty);
				}
			}
			return autoFolderSettingsProperty;
		}
	}

	public string AutoFolderPropertyName
	{
		get
		{
			if (autoFolderProperty == null)
			{
				autoFolderProperty = GetReturnableStringForProperty(RouterFieldNames.RoutingAutoFolderProp);
			}
			return autoFolderProperty;
		}
	}

	public string CustomRouter
	{
		get
		{
			if (customRouter == null)
			{
				customRouter = GetReturnableStringForProperty(RouterFieldNames.RoutingCustomRouter);
			}
			return customRouter;
		}
		set
		{
			customRouter = value;
			properties[RouterFieldNames.RoutingCustomRouter] = value;
		}
	}

	internal string RuleXml => ruleXml;

	internal Hashtable Properties
	{
		get
		{
			if (properties == null)
			{
				properties = new Hashtable();
			}
			return properties;
		}
	}

	public EcmDocumentRouterRule(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		contextWeb = web;
		properties = new Hashtable();
		Priority = DefaultPriority;
	}

	internal EcmDocumentRouterRule(SPListItem item, bool forCaching)
	{
		contextWeb = item.ParentList.ParentWeb;
		spListItemId = ((SPItem)item).ID;
		GeneratePropertiesAndXmlFromListItem(item);
		PopulateConditionsFromString();
		if (forCaching)
		{
			contextWeb = null;
		}
	}

	private void PopulateConditionsFromString()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		conditions = new EcmDocumentRouterRuleConditionCollection();
		if (!string.IsNullOrEmpty(ConditionsString))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(MakeXmlDoc(ConditionsString))))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				if (childNode == null)
				{
					continue;
				}
				string text = null;
				string text2 = null;
				string text3 = null;
				text = GetValidatedAttributeString(childNode, "Column", requireNonNull: true);
				text2 = GetValidatedAttributeString(childNode, "Operator", requireNonNull: true);
				text3 = GetValidatedAttributeString(childNode, "Value", requireNonNull: false);
				SPField val = null;
				RoutableField fromString = RoutableField.GetFromString(text);
				try
				{
					if (SubmittedContentType != null && (val = SubmittedContentType.Fields[new Guid(fromString.Guid)]) != null)
					{
						SPFieldType type = val.Type;
						EcmDocumentRouterRuleCondition condition = new EcmDocumentRouterRuleCondition(text, text2, text3, type, val.TypeAsString);
						conditions.Add(condition);
					}
					else
					{
						ULS.SendTraceTag(1902537838u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' incorrectly specified: there is no content type", Name);
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1647539054u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Rule '{0}' incorrectly specified: column {1} used for this rule is not in associated content type {2}. exception: {3}", Name, fromString.InternalName, SubmittedContentType.Name, ex);
				}
			}
		}
		conditionsReady = true;
	}

	private string GetValidatedAttributeString(XmlNode node, string attributeName, bool requireNonNull)
	{
		XmlAttribute xmlAttribute = node.Attributes[attributeName];
		if (xmlAttribute != null)
		{
			return SPHttpUtility.HtmlDecode(xmlAttribute.Value);
		}
		if (requireNonNull)
		{
			ULS.SendTraceTag(1902538090u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' incorrectly specified: missing attribute {1}", Name, attributeName);
			throw new ArgumentException("attributeName");
		}
		return null;
	}

	internal static string MakeXmlDoc(string xmlFragment)
	{
		return "<?xml version=\"1.0\" encoding=\"utf-8\" ?>" + xmlFragment;
	}

	private void RefreshContentTypeProperties(RoutableContentType rctNew)
	{
		rct = rctNew;
		properties[RouterFieldNames.RoutingContentType] = rct.LocalizedName;
		properties[RouterFieldNames.RoutingContentTypeInternal] = rct.ToString();
	}

	internal void SetTargetPathCore(string fullTargetPath, out SPList selectedLibrary)
	{
		selectedLibrary = null;
		if (contextWeb == null)
		{
			throw new InvalidOperationException();
		}
		if (!string.IsNullOrEmpty(fullTargetPath))
		{
			if (fullTargetPath.EndsWith("/", StringComparison.Ordinal))
			{
				fullTargetPath = fullTargetPath.TrimEnd('/');
			}
			if (!RouteToExternalLocation)
			{
				SPFolder val = null;
				try
				{
					val = contextWeb.GetFolder(fullTargetPath);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1668118065u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "There is no folder {0} in site {1}: {2}", fullTargetPath, contextWeb.ServerRelativeUrl, ex.Message);
					val = null;
					selectedLibrary = null;
				}
				if (val != null)
				{
					if (!val.Exists)
					{
						throw new DirectoryNotFoundException(fullTargetPath);
					}
					fullTargetPath = SPResourcePath.GetDecodedUrlOrDefault(val.ServerRelativePath);
					selectedLibrary = contextWeb.Lists[val.ParentListId];
				}
			}
		}
		targetPath = fullTargetPath;
		properties[RouterFieldNames.RoutingTargetPath] = targetPath;
		if (selectedLibrary != null)
		{
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(selectedLibrary.RootFolder.ServerRelativePath);
			string text = ((string.Compare(targetPath, decodedUrlOrDefault, StringComparison.OrdinalIgnoreCase) != 0) ? targetPath.Substring(decodedUrlOrDefault.Length + 1) : string.Empty);
			targetLibrary = selectedLibrary.Title;
			targetFolder = text;
		}
		else
		{
			targetLibrary = string.Empty;
			targetFolder = string.Empty;
		}
		properties[RouterFieldNames.RoutingTargetLibrary] = targetLibrary;
		properties[RouterFieldNames.RoutingTargetFolder] = targetFolder;
	}

	internal void UpdateAutoFolderSettings()
	{
		if (autoFolderSettingsProperty != null)
		{
			autoFolderProperty = autoFolderSettingsProperty.AutoFolderPropertyName;
			properties[RouterFieldNames.RoutingAutoFolderProp] = autoFolderSettingsProperty.AutoFolderPropertyName;
			properties[RouterFieldNames.RoutingAutoFolderSettings] = autoFolderSettingsProperty.ToString();
		}
	}

	private string GetReturnableStringForProperty(string key)
	{
		return properties[key]?.ToString();
	}

	private void GeneratePropertiesAndXmlFromListItem(SPListItem item)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		SPContentType val = item.ContentType;
		properties = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Rule>");
		foreach (SPField item2 in (SPBaseCollection)val.Fields)
		{
			SPField val2 = item2;
			string internalName = val2.InternalName;
			object obj = ((SPItem)item)[val2.InternalName];
			string text = ((obj != null) ? obj.ToString() : string.Empty);
			stringBuilder.Append("<Property " + RoutingRulePropertyName + "=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(internalName));
			stringBuilder.Append("\" " + RoutingRulePropertyValue + "=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
			stringBuilder.Append("\" />");
			properties.Add(internalName, text);
		}
		stringBuilder.Append("</Rule>");
		ruleXml = stringBuilder.ToString();
		SPContentType submittedContentType = SubmittedContentType;
		if (submittedContentType != null)
		{
			SPContentType docSetContentTypeFromShadow = DocumentSet.GetDocSetContentTypeFromShadow(ContextWeb, submittedContentType);
			if (docSetContentTypeFromShadow != null)
			{
				SubmittedContentType = docSetContentTypeFromShadow;
			}
		}
	}

	public void Update()
	{
		if (contextWeb != null)
		{
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(contextWeb);
			if (ecmDocumentRoutingWeb.IsRoutingEnabled)
			{
				if (spListItemId != 0)
				{
					ecmDocumentRoutingWeb.UpdateRule(this, ecmDocumentRoutingWeb.RoutingRuleList.GetItemById(spListItemId));
					return;
				}
				int newItemId = 0;
				ecmDocumentRoutingWeb.AddRule(this, out newItemId);
				spListItemId = newItemId;
			}
			return;
		}
		throw new InvalidOperationException();
	}

	public EcmDocumentRouterRule Copy()
	{
		EcmDocumentRouterRule ecmDocumentRouterRule = null;
		if (contextWeb != null)
		{
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(contextWeb);
			if (ecmDocumentRoutingWeb.IsRoutingEnabled)
			{
				ecmDocumentRouterRule = MemberwiseClone() as EcmDocumentRouterRule;
				ecmDocumentRouterRule.spListItemId = 0;
				ecmDocumentRouterRule.Update();
			}
			return ecmDocumentRouterRule;
		}
		throw new InvalidOperationException();
	}

	public void Delete()
	{
		if (contextWeb != null)
		{
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(contextWeb);
			if (ecmDocumentRoutingWeb.IsRoutingEnabled && spListItemId != 0)
			{
				ecmDocumentRoutingWeb.RemoveRule(ecmDocumentRoutingWeb.RoutingRuleList.GetItemById(spListItemId));
			}
			return;
		}
		throw new InvalidOperationException();
	}
}
