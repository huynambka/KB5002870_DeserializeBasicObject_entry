using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal static class ConsoleXmlUtilities
{
	private const string consoleXsdFilename = "ConsoleConfigurationSchema.xsd";

	internal const string ServerControlSuffix = "_CmsActionControl";

	internal const string BuiltInConsoleXmlPath = "Template\\Layouts\\EditingMenu\\";

	private const string LogicalOR = "||";

	public static string ConfigurationXml(string configProvider, bool isBuiltInConfigFile)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ThreadSafeCache<string, object> masterPageGalleryCache = managerForContextSite.MasterPageGalleryCache;
		string key = "CONSOLE_" + configProvider;
		CachedConsoleXml cachedConsoleXml = masterPageGalleryCache[key] as CachedConsoleXml;
		if (cachedConsoleXml == null)
		{
			SPFile val = null;
			SPFile val2 = null;
			DraftVisibilityType draftVisibilityType = (DraftVisibilityType)2;
			Guid scopeId = Guid.Empty;
			SPSite superUserSite = managerForContextSite.ObjectFactory.SuperUserSite;
			if (isBuiltInConfigFile)
			{
				SPWeb rootWeb = superUserSite.RootWeb;
				try
				{
					scopeId = ((SPSecurableObject)rootWeb).RoleAssignments.Id;
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			try
			{
				if (!isBuiltInConfigFile)
				{
					val = configFile(configProvider, (SPFileLevel)2);
					val2 = configFile(configProvider, (SPFileLevel)1);
					draftVisibilityType = val2.Item.ListItems.List.DraftVersionVisibility;
					scopeId = ((SPSecurableObject)val2.Item).RoleAssignments.Id;
				}
				string minorVersionXml = null;
				string text = null;
				if (val != null)
				{
					minorVersionXml = GetConfigurationXmlFromFile(configProvider, isBuiltInConfigFile, val);
				}
				text = GetConfigurationXmlFromFile(configProvider, isBuiltInConfigFile, val2);
				int checkoutUserId = 0;
				try
				{
					if (val2 != null && val2.CheckedOutByUser != null)
					{
						checkoutUserId = ((SPMember)val2.CheckedOutByUser).ID;
					}
				}
				catch (SPException)
				{
					checkoutUserId = -1;
				}
				cachedConsoleXml = new CachedConsoleXml(minorVersionXml, text, checkoutUserId, draftVisibilityType, scopeId);
			}
			finally
			{
				CloseApplicableWebAndSiteIfNotNull(val2);
				CloseApplicableWebAndSiteIfNotNull(val);
			}
			masterPageGalleryCache[key] = cachedConsoleXml;
		}
		string empty = string.Empty;
		if (ConsoleUtilities.ContextualUser != null && cachedConsoleXml.CheckoutUserId == ((SPMember)ConsoleUtilities.ContextualUser).ID)
		{
			SPFile file = configFile(configProvider, (SPFileLevel)255);
			return GetConfigurationXmlFromFile(configProvider, isBuiltInConfigFile, file);
		}
		Guid scopeId2 = cachedConsoleXml.ScopeId;
		IAclCache aclCache = CacheManagerFactory.GetManager(ConsoleUtilities.ContextualSite).AclCache;
		SPReusableAcl val3 = aclCache.GetAclForScope(scopeId2);
		if (val3 == null)
		{
			SPSite superUserSite2 = managerForContextSite.ObjectFactory.SuperUserSite;
			aclCache[scopeId2] = superUserSite2.GetReusableAclForScope(scopeId2);
			val3 = aclCache[scopeId2];
			CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superUserSite2);
		}
		SPBasePermissions rightsRequiredForDraftVisibility = CommonUtilities.GetRightsRequiredForDraftVisibility(cachedConsoleXml.DraftVersionVisibility);
		if (SPContext.Current.Site.DoesUserHavePermissions(val3, rightsRequiredForDraftVisibility, SPContext.Current.Web) && !string.IsNullOrEmpty(cachedConsoleXml.MinorVersionXml))
		{
			return cachedConsoleXml.MinorVersionXml;
		}
		return cachedConsoleXml.MajorVersionXml;
	}

	private static void CloseApplicableWebAndSiteIfNotNull(SPFile file)
	{
		if (file != null && file.Item != null)
		{
			SPWeb web = file.Item.ListItems.List.Lists.Web;
			SPSite site = web.Site;
			CachedObjectFactoryUtils.DisposeOfWebIfNecessary(web);
			CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(site);
		}
	}

	private static string GetConfigurationXmlFromFile(string configProvider, bool isBuiltInConfigFile, SPFile file)
	{
		XmlTextReader xmlTextReader = null;
		XmlReader xmlReader = null;
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			Encoding uTF = Encoding.UTF8;
			if (isBuiltInConfigFile)
			{
				string url = SPUtility.GetVersionedGenericSetupPath("Template\\Layouts\\EditingMenu\\", SPUtility.ContextCompatibilityLevel) + configProvider + ".xml";
				xmlTextReader = new XmlTextReader(url);
			}
			else
			{
				string xmlFragment = uTF.GetString(file.OpenBinary());
				xmlTextReader = new XmlTextReader(xmlFragment, XmlNodeType.Element, new XmlParserContext(null, null, null, XmlSpace.None));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			}
			ULS.SendTraceTag(913799014u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console XML config file found and loaded.");
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			string schemaUri = SPUtility.GetVersionedGenericSetupPath("Template\\Layouts\\EditingMenu\\", SPUtility.ContextCompatibilityLevel) + "ConsoleConfigurationSchema.xsd";
			xmlReaderSettings.Schemas.Add(null, schemaUri);
			ULS.SendTraceTag(913799015u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console XML schema file found and loaded.");
			xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
			xmlDocument.Load(xmlReader);
		}
		finally
		{
			xmlReader?.Close();
			xmlTextReader?.Close();
		}
		return xmlDocument.InnerXml;
	}

	private static SPFile configFile(string myUniqueId, SPFileLevel level)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		ICacheManager manager = CacheManagerFactory.GetManager(ConsoleUtilities.ContextualSite);
		ICachedObjectFactory objectFactory = manager.ObjectFactory;
		SPSite val = null;
		bool flag = true;
		if ((int)level == 2)
		{
			val = objectFactory.SuperUserSite;
		}
		else if ((int)level == 1)
		{
			val = objectFactory.SuperReaderSite;
		}
		else
		{
			val = ConsoleUtilities.ContextualSite;
			flag = false;
		}
		try
		{
			SPFile val2 = null;
			if (val != null)
			{
				val2 = val.RootWeb.GetFile("_catalogs/masterpage/Editing Menu/" + myUniqueId + ".xml");
				if (level != val2.Level && (int)level == 1)
				{
					foreach (SPFileVersion item in (SPBaseCollection)val2.Versions)
					{
						SPFileVersion val3 = item;
						if ((int)val3.Level == 1)
						{
							val2 = val3.File;
							break;
						}
					}
				}
				if (val2.Level != level)
				{
					return null;
				}
				if (val2 == null || !val2.Exists)
				{
					string @string = "_catalogs/masterpage/Editing Menu/" + myUniqueId + ".xml";
					ULSEvent.eventCmsSpecificXmlFileNotFound_s.Send(@string);
					throw new ConsoleXmlFileNotFoundException(myUniqueId + ".xml");
				}
			}
			return val2;
		}
		finally
		{
			if (flag)
			{
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val);
			}
		}
	}

	public static ConsoleNode GetConsoleNodeCollectionFromXmlFile(string configName, bool isBuiltInConfigFile)
	{
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ThreadSafeCache<string, object> masterPageGalleryCache = managerForContextSite.MasterPageGalleryCache;
		string key = "ConsoleNode_" + configName;
		ConsoleNode consoleNode = masterPageGalleryCache[key] as ConsoleNode;
		consoleNode = null;
		if (consoleNode == null)
		{
			string configXml = ConfigurationXml(configName, isBuiltInConfigFile);
			consoleNode = (ConsoleNode)(masterPageGalleryCache[key] = GetConsoleNodeCollection(configXml));
		}
		return consoleNode;
	}

	public static ConsoleNode GetConsoleNodeCollection(string configXml)
	{
		return GetConsoleNodeCollection(configXml, new ConsoleNode());
	}

	public static ConsoleNode GetConsoleNodeCollection(string configXml, ConsoleNode prePopulatedRootNode)
	{
		ConsoleNode consoleNode = prePopulatedRootNode;
		consoleNode.UserRights = (SPBasePermissions)0;
		ConsoleNodeCollection childConsoleNodes = consoleNode.ChildConsoleNodes;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(configXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = null;
		xmlNode = xmlDocument.SelectSingleNode("/Console/references[1]");
		ConsoleReferenceHashtable consoleReferenceHashtable = new ConsoleReferenceHashtable();
		if (xmlNode != null)
		{
			XmlNodeList childNodes = xmlNode.ChildNodes;
			foreach (XmlNode item in childNodes)
			{
				Assembly asm = Assembly.Load(item.Attributes["assembly"].Value);
				consoleReferenceHashtable.Add(item.Attributes["TagPrefix"].Value, new ConsoleReference(item.Attributes["namespace"].Value, asm));
			}
		}
		XmlNode xmlNode3 = null;
		xmlNode3 = xmlDocument.SelectSingleNode("/Console/structure[1]");
		if (xmlNode3 != null)
		{
			XmlNodeList childNodes2 = xmlNode3.ChildNodes;
			foreach (XmlNode item2 in childNodes2)
			{
				ConsoleNode consoleNodeFromXmlNode = getConsoleNodeFromXmlNode(item2, consoleReferenceHashtable);
				childConsoleNodes.Add(consoleNodeFromXmlNode);
			}
		}
		XmlNode xmlNode4 = null;
		xmlNode4 = xmlDocument.SelectSingleNode("/Console/customfile[1]");
		if (xmlNode4 != null && xmlNode4.Attributes["FileName"] != null)
		{
			string value = xmlNode4.Attributes["FileName"].Value;
			string configXml2 = ConfigurationXml(value, isBuiltInConfigFile: false);
			consoleNode = GetConsoleNodeCollection(configXml2, consoleNode);
		}
		ULS.SendTraceTag(913799016u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNodeCollection constructed from XML.");
		return consoleNode;
	}

	private static SPBasePermissions getRightsFromString(string userRights)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Type typeFromHandle = typeof(SPBasePermissions);
		return (SPBasePermissions)Enum.Parse(typeFromHandle, userRights, ignoreCase: true);
	}

	private static SPBasePermissions getMultipleRightsFromString(string userRights)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string[] array = userRights.Split('|');
		SPBasePermissions val = (SPBasePermissions)0;
		string[] array2 = array;
		foreach (string userRights2 in array2)
		{
			val |= getRightsFromString(userRights2);
		}
		return val;
	}

	private static AuthoringStates getStatesFromString(string states)
	{
		Type typeFromHandle = typeof(AuthoringStates);
		return (AuthoringStates)Enum.Parse(typeFromHandle, states, ignoreCase: true);
	}

	private static AuthoringStates getMultipleStatesFromString(string states)
	{
		string[] array = states.Split('|');
		AuthoringStates authoringStates = AuthoringStates.EmptyMask;
		string[] array2 = array;
		foreach (string states2 in array2)
		{
			authoringStates |= getStatesFromString(states2);
		}
		return authoringStates;
	}

	private static List<AuthoringStates> parseHideStates(string specifiedStates)
	{
		return (from t in specifiedStates.Split(new string[1] { "||" }, StringSplitOptions.None)
			select getMultipleStatesFromString(t.TrimStart('(').TrimEnd(')'))).ToList();
	}

	private static ConsoleNode getConsoleNodeFromXmlNode(XmlNode node, ConsoleReferenceHashtable hashtable)
	{
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		ConsoleNode consoleNode = null;
		if (node.Attributes["NodeClass"] != null)
		{
			string value = node.Attributes["NodeClass"].Value;
			string tagPrefixFromType = getTagPrefixFromType(value);
			string classFromType = getClassFromType(value);
			ConsoleReference consoleReference = hashtable[tagPrefixFromType];
			if (consoleReference != null)
			{
				consoleNode = getConsoleNodeFromReference(hashtable[tagPrefixFromType], classFromType);
			}
		}
		if (consoleNode == null)
		{
			consoleNode = new ConsoleNode();
		}
		ConstructorInfo constructorInfo = null;
		if (node.Attributes["Action"] != null)
		{
			string value2 = node.Attributes["Action"].Value;
			string tagPrefixFromType2 = getTagPrefixFromType(value2);
			string classFromType2 = getClassFromType(value2);
			ConsoleReference consoleReference2 = hashtable[tagPrefixFromType2];
			if (consoleReference2 == null)
			{
				throw new NullAssemblyReferenceException(tagPrefixFromType2);
			}
			constructorInfo = getConsoleActionConstructorFromReference(hashtable[tagPrefixFromType2], classFromType2);
		}
		if (constructorInfo != null)
		{
			if (node.Attributes["ID"] != null)
			{
				consoleNode.Id = getServerControlIDFromString(node.Attributes["ID"].Value);
			}
			consoleNode.ActionConstructor = constructorInfo;
		}
		if (node.Attributes["ID"] != null)
		{
			consoleNode.OriginalId = node.Attributes["ID"].Value;
		}
		if (node.Attributes["NavigateUrl"] != null)
		{
			consoleNode.NavigateUrl = node.Attributes["NavigateUrl"].Value;
			consoleNode.UseActionNavigateUrl = false;
		}
		if (node.Attributes["ImageUrl"] != null)
		{
			consoleNode.ImageUrl = node.Attributes["ImageUrl"].Value;
			consoleNode.UseActionImageUrl = false;
		}
		if (node.Attributes["AccessKey"] != null)
		{
			consoleNode.AccessKey = node.Attributes["AccessKey"].Value;
		}
		if (node.Attributes["Sequence"] != null)
		{
			consoleNode.Sequence = int.Parse(node.Attributes["Sequence"].Value, CultureInfo.InvariantCulture);
		}
		if (node.Attributes["UIVersion"] != null)
		{
			consoleNode.UIVersion = int.Parse(node.Attributes["UIVersion"].Value, CultureInfo.InvariantCulture);
		}
		if (node.Attributes["ConfigMenu"] != null)
		{
			consoleNode.ConfigMenu = (ConfigMenuOptions)Enum.Parse(typeof(ConfigMenuOptions), node.Attributes["ConfigMenu"].Value, ignoreCase: true);
		}
		if (node.Attributes["ChangedNodeID"] != null)
		{
			consoleNode.ChangedNodeId = node.Attributes["ChangedNodeID"].Value;
		}
		bool flag = true;
		if (node.Attributes["UseResourceFile"] != null)
		{
			flag = Convert.ToBoolean(node.Attributes["UseResourceFile"].Value, CultureInfo.InvariantCulture);
		}
		if (node.Attributes["RequiredRightsMode"] != null)
		{
			consoleNode.RightsMode = (PermissionMode)Enum.Parse(typeof(PermissionMode), node.Attributes["RequiredRightsMode"].Value, ignoreCase: true);
		}
		if (node.Attributes["DisplayText"] != null)
		{
			string value3 = node.Attributes["DisplayText"].Value;
			if (flag)
			{
				consoleNode.Text = HttpContext.GetGlobalResourceObject(getResourceFileFromString(value3), getResourceNameFromString(value3), CultureInfo.CurrentUICulture).ToString();
				consoleNode.UseActionText = false;
			}
			else
			{
				consoleNode.Text = value3;
				consoleNode.UseActionText = false;
			}
		}
		if (node.Attributes["Description"] != null)
		{
			string value4 = node.Attributes["Description"].Value;
			if (flag)
			{
				consoleNode.Description = HttpContext.GetGlobalResourceObject(getResourceFileFromString(value4), getResourceNameFromString(value4), CultureInfo.CurrentUICulture).ToString();
			}
			else
			{
				consoleNode.Description = value4;
			}
		}
		if (node.Attributes["Title"] != null)
		{
			string value5 = node.Attributes["Title"].Value;
			if (flag)
			{
				consoleNode.Title = HttpContext.GetGlobalResourceObject(getResourceFileFromString(value5), getResourceNameFromString(value5), CultureInfo.CurrentUICulture).ToString();
			}
			else
			{
				consoleNode.Title = value5;
			}
		}
		if (node.Attributes["UserRights"] != null)
		{
			string value6 = node.Attributes["UserRights"].Value;
			consoleNode.UserRights = getMultipleRightsFromString(value6);
			consoleNode.UseActionRightsMask = false;
		}
		if (node.Attributes["PermissionContext"] != null)
		{
			string value7 = node.Attributes["PermissionContext"].Value;
			Type typeFromHandle = typeof(PermissionContext);
			consoleNode.PermissionContext = (PermissionContext)Enum.Parse(typeFromHandle, value7, ignoreCase: true);
		}
		if (node.Attributes["RequiredStates"] != null)
		{
			string value8 = node.Attributes["RequiredStates"].Value;
			consoleNode.RequiredStates = getMultipleStatesFromString(value8);
			consoleNode.UseActionStatesMask = false;
		}
		if (node.Attributes["HideStates"] != null)
		{
			string value9 = node.Attributes["HideStates"].Value;
			if (value9.Contains("||"))
			{
				consoleNode.HideStates = parseHideStates(value9);
			}
			else
			{
				consoleNode.HideStates = new List<AuthoringStates> { getMultipleStatesFromString(value9) };
			}
		}
		if (node.Attributes["IsSeparatorImage"] != null)
		{
			string value10 = node.Attributes["IsSeparatorImage"].Value;
			bool isSeparatorImage = Convert.ToBoolean(value10, CultureInfo.InvariantCulture);
			consoleNode.IsSeparatorImage = isSeparatorImage;
		}
		if (node.Attributes["IsSiteRelative"] != null)
		{
			string value11 = node.Attributes["IsSiteRelative"].Value;
			bool isSiteRelative = Convert.ToBoolean(value11, CultureInfo.InvariantCulture);
			consoleNode.IsSiteRelative = isSiteRelative;
		}
		if (node.Attributes["HideIfDisabled"] != null)
		{
			string value12 = node.Attributes["HideIfDisabled"].Value;
			bool hideIfDisabled = Convert.ToBoolean(value12, CultureInfo.InvariantCulture);
			consoleNode.HideIfDisabled = hideIfDisabled;
		}
		if (node.HasChildNodes)
		{
			foreach (XmlNode childNode in node.ChildNodes)
			{
				consoleNode.ChildConsoleNodes.Add(getConsoleNodeFromXmlNode(childNode, hashtable));
			}
		}
		XmlAttributeCollection attributes = node.Attributes;
		for (int i = 0; i < attributes.Count; i = checked(i + 1))
		{
			consoleNode.Attributes.Add(attributes.Item(i).Name, attributes.Item(i).Value);
		}
		return consoleNode;
	}

	private static ConstructorInfo getConsoleActionConstructorFromReference(ConsoleReference reference, string actionType)
	{
		Type type = reference.Assembly.GetType(reference.Namespace + "." + actionType, throwOnError: true, ignoreCase: false);
		return type.GetConstructor(Type.EmptyTypes);
	}

	private static ConsoleNode getConsoleNodeFromReference(ConsoleReference reference, string nodeType)
	{
		ConsoleNode consoleNode = null;
		try
		{
			Type type = reference.Assembly.GetType(reference.Namespace + "." + nodeType, throwOnError: true, ignoreCase: false);
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			if (constructor != null)
			{
				object obj = constructor.Invoke(new object[0]);
				if (!(obj is ConsoleNode result))
				{
					ULS.SendTraceTag(913274672u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The constructed node was null after the cast: {0}", obj.ToString());
					throw new NotConsoleNodeException(obj.GetType().ToString());
				}
				return result;
			}
			return null;
		}
		catch (TypeLoadException ex)
		{
			ULS.SendTraceTag(913274673u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TypeLoadException thrown: {0}", ex.Message);
			throw new ConsoleNodeTypeNonexistentException(nodeType, ex);
		}
	}

	private static string getTagPrefixFromType(string type)
	{
		string[] array = type.Split(":".ToCharArray(), 2);
		return array[0];
	}

	private static string getClassFromType(string type)
	{
		string[] array = type.Split(":".ToCharArray(), 2);
		return array[1];
	}

	private static string getServerControlIDFromString(string name)
	{
		return name + "_CmsActionControl";
	}

	private static string getResourceFileFromString(string resource)
	{
		string[] array = resource.Split(",".ToCharArray(), 2);
		return array[0];
	}

	private static string getResourceNameFromString(string resource)
	{
		string[] array = resource.Split(",".ToCharArray(), 2);
		return array[1];
	}
}
