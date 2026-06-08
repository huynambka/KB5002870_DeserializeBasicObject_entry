using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

[ClientCallableType(ServerTypeId = "{85827E8A-D57D-445C-8AC4-1BE62BF8A987}", IsBeta = true)]
public class MetadataNavigationSettings
{
	public const string HierarchyNodeIdListRoot = "__MetadataNav_ListRoot__";

	public const string HierarchyNodeIdFieldRoot = "__MetadataNav_FieldLabelRoot__";

	internal const string MetadataNavigationSettingsPropName = "client_MOSS_MetadataNavigationSettings";

	internal const string XmlElementNameRootElement = "MetadataNavigationSettings";

	internal const string XmlElementNameNavHierarchies = "NavigationHierarchies";

	internal const string XmlElementNameKeyFilters = "KeyFilters";

	internal const string XmlElementNameManagedIndices = "ManagedIndices";

	internal const string XmlElementNameManagedIndex = "ManagedIndex";

	internal const string XmlAttributeNameSchemaVersion = "SchemaVersion";

	internal const string XmlAttributeNameIsEnabled = "IsEnabled";

	internal const string XmlAttributeNameAutomaticIndexManagement = "AutoIndex";

	internal const string XmlAttributeNameIndexID = "IndexID";

	internal const string XmlAttributeNameIndexFieldName = "IndexFieldName";

	internal const string XmlAttributeNameIndexFieldNameSecondary = "IndexFieldNameSecondary";

	internal const string XmlAttributeNameIndexFieldID = "IndexFieldID";

	internal const string XmlAttributeNameIndexFieldIDSecondary = "IndexFieldIDSecondary";

	private const string DefaultListSettingsXmlString = "<MetadataNavigationSettings SchemaVersion=\"1\" IsEnabled=\"true\">\r\n  <NavigationHierarchies>\r\n    <FolderHierarchy />\r\n  </NavigationHierarchies>\r\n  <KeyFilters>\r\n  </KeyFilters>\r\n</MetadataNavigationSettings>";

	private const int SerializationSchemaVersion = 1;

	internal static Guid s_guidMetadataNavFeatureGuid = new Guid("7201d6a4-a5d3-49a1-8c19-19c4bac6e668");

	private XmlDocument listNavSettingsXmlDoc;

	internal ViewSettingsCollection configuredViews;

	private FieldIndexDictionary managedFieldIndices = new FieldIndexDictionary();

	private static readonly Guid s_guidGetConfiguredMetadataNavigationSettings = new Guid("{620B910E-DAF9-4C31-AB4A-BAD9186DD429}");

	private bool automaticallyManageListIndexing = true;

	private MetadataNavigationCollection<MetadataNavigationHierarchy> configuredHierarchies = new MetadataNavigationCollection<MetadataNavigationHierarchy>();

	private MetadataNavigationCollection<MetadataNavigationKeyFilter> configuredKeyFilters = new MetadataNavigationCollection<MetadataNavigationKeyFilter>();

	internal ViewSettingsCollection ConfiguredViews => configuredViews;

	internal FieldIndexDictionary ManagedFieldIndices
	{
		get
		{
			return managedFieldIndices;
		}
		set
		{
			managedFieldIndices = value;
		}
	}

	public static MetadataNavigationSettings Current => MetadataNavigationContext.Current.NavigationSettings;

	internal MetadataNavigationHints NavigationHints
	{
		get
		{
			MetadataNavigationHints metadataNavigationHints = MetadataNavigationHints.NoSettings;
			if (HideFoldersNode)
			{
				metadataNavigationHints |= MetadataNavigationHints.HidesFoldersHierarchy;
			}
			if (ConfiguredHierarchies.Count >= 2)
			{
				metadataNavigationHints |= MetadataNavigationHints.HasMetadataHierarchies;
			}
			if (ConfiguredViews != null && ConfiguredViews.Count != 0)
			{
				metadataNavigationHints |= MetadataNavigationHints.HasPlvSettings;
			}
			else
			{
				foreach (MetadataNavigationHierarchy configuredHierarchy in ConfiguredHierarchies)
				{
					if (configuredHierarchy.ConfiguredViews != null && configuredHierarchy.ConfiguredViews.Count != 0)
					{
						metadataNavigationHints |= MetadataNavigationHints.HasPlvSettings;
						break;
					}
				}
			}
			if (ConfiguredKeyFilters.Count > 0)
			{
				metadataNavigationHints |= MetadataNavigationHints.HasKeyFilters;
			}
			return metadataNavigationHints;
		}
	}

	internal bool AutomaticallyManageListIndexing
	{
		get
		{
			return automaticallyManageListIndexing;
		}
		set
		{
			automaticallyManageListIndexing = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			MetadataNavigationHints navigationHints = NavigationHints;
			if ((MetadataNavigationHints.HasMetadataHierarchies & navigationHints) == 0)
			{
				return 0 != (MetadataNavigationHints.HasKeyFilters & navigationHints);
			}
			return true;
		}
	}

	internal MetadataNavigationCollection<MetadataNavigationHierarchy> ConfiguredHierarchies => configuredHierarchies;

	internal MetadataNavigationCollection<MetadataNavigationKeyFilter> ConfiguredKeyFilters => configuredKeyFilters;

	public string SettingsXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.Indent = false;
			xmlWriterSettings.NewLineHandling = NewLineHandling.None;
			XmlWriter xmlWriter = null;
			try
			{
				xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
				xmlWriter.WriteStartElement("MetadataNavigationSettings");
				xmlWriter.WriteAttributeString("SchemaVersion", 1.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("IsEnabled", IsEnabled.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("AutoIndex", AutomaticallyManageListIndexing.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteStartElement("NavigationHierarchies");
				WriteStorageXml(ConfiguredHierarchies, xmlWriter);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("KeyFilters");
				WriteStorageXml(ConfiguredKeyFilters, xmlWriter);
				xmlWriter.WriteEndElement();
				if (ManagedFieldIndices.Count > 0)
				{
					xmlWriter.WriteStartElement("ManagedIndices");
					foreach (FieldIndexRef managedFieldIndex in ManagedFieldIndices)
					{
						xmlWriter.WriteStartElement("ManagedIndex");
						xmlWriter.WriteAttributeString("IndexID", managedFieldIndex.IndexID.ToString());
						xmlWriter.WriteAttributeString("IndexFieldName", managedFieldIndex.FieldName);
						xmlWriter.WriteAttributeString("IndexFieldID", managedFieldIndex.FieldID.ToString());
						if (managedFieldIndex.IsCompoundIndex)
						{
							xmlWriter.WriteAttributeString("IndexFieldNameSecondary", managedFieldIndex.FieldNameSecondary);
							xmlWriter.WriteAttributeString("IndexFieldIDSecondary", managedFieldIndex.FieldIDSecondary.ToString());
						}
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
				}
				MetadataNavigationItem.WriteViewsXmlStatic(ConfiguredViews, xmlWriter);
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
			}
			finally
			{
				xmlWriter?.Close();
			}
			return stringBuilder.ToString();
		}
	}

	internal bool HideFoldersNode
	{
		get
		{
			foreach (MetadataNavigationHierarchy configuredHierarchy in ConfiguredHierarchies)
			{
				if (configuredHierarchy.IsFolderHierarchy)
				{
					return configuredHierarchy.IsHiddenFoldersNode;
				}
			}
			return false;
		}
		set
		{
			foreach (MetadataNavigationHierarchy configuredHierarchy in ConfiguredHierarchies)
			{
				if (configuredHierarchy.IsFolderHierarchy)
				{
					configuredHierarchy.IsHiddenFoldersNode = value;
					break;
				}
			}
		}
	}

	public MetadataNavigationSettings()
	{
		InitializeDataFromXmlString("<MetadataNavigationSettings SchemaVersion=\"1\" IsEnabled=\"true\">\r\n  <NavigationHierarchies>\r\n    <FolderHierarchy />\r\n  </NavigationHierarchies>\r\n  <KeyFilters>\r\n  </KeyFilters>\r\n</MetadataNavigationSettings>");
	}

	public MetadataNavigationSettings(string xmlMetadataNavigationSettings)
	{
		InitializeDataFromXmlString(xmlMetadataNavigationSettings);
	}

	private void InitializeDataFromXmlString(string newXmlString)
	{
		if (string.IsNullOrEmpty(newXmlString))
		{
			newXmlString = "<MetadataNavigationSettings SchemaVersion=\"1\" IsEnabled=\"true\">\r\n  <NavigationHierarchies>\r\n    <FolderHierarchy />\r\n  </NavigationHierarchies>\r\n  <KeyFilters>\r\n  </KeyFilters>\r\n</MetadataNavigationSettings>";
		}
		listNavSettingsXmlDoc = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newXmlString)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			listNavSettingsXmlDoc.Load(xmlTextReader);
		}
		automaticallyManageListIndexing = true;
		XmlAttribute xmlAttribute = listNavSettingsXmlDoc.DocumentElement.Attributes["AutoIndex"];
		if (xmlAttribute == null || !bool.TryParse(xmlAttribute.Value, out automaticallyManageListIndexing))
		{
			automaticallyManageListIndexing = true;
		}
		string xpath = "NavigationHierarchies";
		XmlNode xmlNode = listNavSettingsXmlDoc.DocumentElement.SelectSingleNode(xpath);
		configuredHierarchies = new MetadataNavigationCollection<MetadataNavigationHierarchy>();
		if (xmlNode != null)
		{
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				MetadataNavigationHierarchy item = new MetadataNavigationHierarchy(childNode);
				configuredHierarchies.AddIfKeyNotContained(item);
			}
		}
		xpath = "KeyFilters";
		XmlNode xmlNode3 = listNavSettingsXmlDoc.DocumentElement.SelectSingleNode(xpath);
		configuredKeyFilters = new MetadataNavigationCollection<MetadataNavigationKeyFilter>();
		if (xmlNode3 != null)
		{
			foreach (XmlNode childNode2 in xmlNode3.ChildNodes)
			{
				MetadataNavigationKeyFilter item2 = new MetadataNavigationKeyFilter(childNode2);
				configuredKeyFilters.AddIfKeyNotContained(item2);
			}
		}
		xpath = "ManagedIndices";
		XmlNode xmlNode5 = listNavSettingsXmlDoc.DocumentElement.SelectSingleNode(xpath);
		managedFieldIndices = new FieldIndexDictionary();
		if (xmlNode5 != null)
		{
			foreach (XmlNode childNode3 in xmlNode5.ChildNodes)
			{
				FieldIndexRef fieldIndexRef = ManagedIndexRefFromXmlNode(childNode3);
				if (fieldIndexRef != null)
				{
					managedFieldIndices.AddIfKeyNotContained(fieldIndexRef);
				}
			}
		}
		configuredViews = MetadataNavigationItem.ReadViewsXmlStatic(null, listNavSettingsXmlDoc.DocumentElement);
	}

	private FieldIndexRef ManagedIndexRefFromXmlNode(XmlNode eachManagedIndexNode)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		XmlAttribute xmlAttribute = eachManagedIndexNode.Attributes["IndexID"];
		XmlAttribute xmlAttribute2 = eachManagedIndexNode.Attributes["IndexFieldName"];
		XmlAttribute xmlAttribute3 = eachManagedIndexNode.Attributes["IndexFieldNameSecondary"];
		XmlAttribute xmlAttribute4 = eachManagedIndexNode.Attributes["IndexFieldID"];
		XmlAttribute xmlAttribute5 = eachManagedIndexNode.Attributes["IndexFieldIDSecondary"];
		bool flag = xmlAttribute4 != null && xmlAttribute2 != null && null != xmlAttribute;
		bool flag2 = xmlAttribute3 != null && null != xmlAttribute5;
		Guid indexId = CommonUtility.GuidFromString(xmlAttribute.Value);
		Guid guid = CommonUtility.GuidFromString(xmlAttribute4.Value);
		FieldIndexRef result = null;
		if (flag)
		{
			MetadataNavigationHierarchy metadataNavigationHierarchy = FindConfiguredHierarchy(guid);
			SPFieldType indexFieldType = (SPFieldType)((metadataNavigationHierarchy != null) ? ((int)metadataNavigationHierarchy.FieldType) : 0);
			if (flag2)
			{
				Guid guid2 = CommonUtility.GuidFromString(xmlAttribute5.Value);
				MetadataNavigationKeyFilter metadataNavigationKeyFilter = FindConfiguredKeyFilter(guid2);
				SPFieldType compoundIndexSecondaryFieldType = (SPFieldType)((metadataNavigationKeyFilter != null) ? ((int)metadataNavigationKeyFilter.FieldType) : 0);
				result = new FieldIndexRef(indexId, xmlAttribute2.Value, guid, indexFieldType, xmlAttribute3.Value, guid2, compoundIndexSecondaryFieldType);
			}
			else
			{
				result = new FieldIndexRef(indexId, xmlAttribute2.Value, guid, indexFieldType, indexedMVLField: false);
			}
		}
		return result;
	}

	[ClientCallable]
	public static ConfiguredMetadataNavigationItemCollection GetConfiguredSettings([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath listPath)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(s_guidGetConfiguredMetadataNavigationSettings, "3/7/2017", "GetConfiguredMetadataNavigationSettings") || HttpContext.Current == null)
		{
			return null;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor("MetadataNavigationSettings.GetConfiguredSettings", TaggingUtilities.ReserveTag(22067202u), TaggingUtilities.ReserveTag(22067203u), TaggingUtilities.ReserveTag(22067204u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			ConfiguredMetadataNavigationItemCollection configuredMetadataNavigationItemCollection = new ConfiguredMetadataNavigationItemCollection();
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.Web.Features[s_guidMetadataNavFeatureGuid] != null)
			{
				SPList list = context.Web.GetList(listPath);
				MetadataNavigationSettings metadataNavigationSettings = GetMetadataNavigationSettings(list);
				if (metadataNavigationSettings != null && metadataNavigationSettings.IsEnabled)
				{
					foreach (MetadataNavigationHierarchy configuredHierarchy in metadataNavigationSettings.ConfiguredHierarchies)
					{
						if (!configuredHierarchy.IsFolderHierarchy || !metadataNavigationSettings.HideFoldersNode)
						{
							configuredMetadataNavigationItemCollection.Add(new ConfiguredMetadataNavigationItem(configuredHierarchy));
						}
					}
					foreach (MetadataNavigationKeyFilter configuredKeyFilter in metadataNavigationSettings.ConfiguredKeyFilters)
					{
						configuredMetadataNavigationItemCollection.Add(new ConfiguredMetadataNavigationItem(configuredKeyFilter));
					}
				}
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return configuredMetadataNavigationItemCollection;
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
			ULS.SendTraceTag(22067205u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Exception GetConfiguredMetadataNavigationSettings: {0}", ex);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static MetadataNavigationSettings GetMetadataNavigationSettings(SPWeb web, Guid sourceListId)
	{
		return GetMetadataNavigationSettings(web, sourceListId, checkWebPropHint: true);
	}

	internal static MetadataNavigationSettings GetMetadataNavigationSettings(SPWeb web, Guid sourceListId, bool checkWebPropHint)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)sourceListId, "sourceListId");
		if (checkWebPropHint)
		{
			MetadataNavigationHints? metadataNavigationHintsForList = MetadataNavigationContext.Current.GetMetadataNavigationHintsForList(web, sourceListId);
			if (metadataNavigationHintsForList.HasValue)
			{
				MetadataNavigationHints? metadataNavigationHints = metadataNavigationHintsForList;
				if (metadataNavigationHints.GetValueOrDefault() == MetadataNavigationHints.NoSettings && metadataNavigationHints.HasValue)
				{
					ULS.SendTraceTag(1702191668u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.VerboseEx, "[{0}][{1}] Skipping load of MDN settings due to MetadataNavigationHints.NoSettings web prop hint", web.ID.ToString(), sourceListId.ToString());
					return new MetadataNavigationSettings();
				}
			}
		}
		bool listExists = false;
		string metadataNavSettingsXml = GetMetadataNavSettingsXml(web, sourceListId, out listExists);
		if (!listExists)
		{
			return null;
		}
		return TryCreateFromXml(metadataNavSettingsXml);
	}

	private static MetadataNavigationSettings TryCreateFromXml(string propertiesXml)
	{
		MetadataNavigationSettings metadataNavigationSettings = null;
		try
		{
			return new MetadataNavigationSettings(propertiesXml);
		}
		catch (XmlException)
		{
			return new MetadataNavigationSettings();
		}
	}

	public static MetadataNavigationSettings GetMetadataNavigationSettings(SPList sourceList)
	{
		CommonUtilities.ConfirmNotNull((object)sourceList, "sourceList");
		string metadataNavSettingsXmlNoCache = GetMetadataNavSettingsXmlNoCache(sourceList);
		MetadataNavigationSettings metadataNavigationSettings = TryCreateFromXml(metadataNavSettingsXmlNoCache);
		metadataNavigationSettings.TryUpdateValuesFromFields(sourceList.Fields);
		return metadataNavigationSettings;
	}

	internal void TryUpdateValuesFromFields(SPFieldCollection fields)
	{
		foreach (MetadataNavigationHierarchy configuredHierarchy in ConfiguredHierarchies)
		{
			configuredHierarchy.TryUpdateToMatchFieldObject(fields);
		}
		foreach (MetadataNavigationKeyFilter configuredKeyFilter in ConfiguredKeyFilters)
		{
			configuredKeyFilter.TryUpdateToMatchFieldObject(fields);
		}
	}

	internal static string GetMetadataNavSettingsXml(SPWeb web, Guid sourceListId, out bool listExists)
	{
		listExists = false;
		ICachedList cachedList = GetCachedList(web, sourceListId);
		if (cachedList == null)
		{
			SPList list = GetList(web, sourceListId);
			if (list == null)
			{
				listExists = false;
				return string.Empty;
			}
			listExists = true;
			return GetMetadataNavSettingsXmlNoCache(list);
		}
		listExists = true;
		return cachedList.GetMetadataNavSettingsXml();
	}

	private static SPList GetList(SPWeb web, Guid sourceListId)
	{
		SPList result = null;
		if (SPContext.Current.ListId == sourceListId)
		{
			result = SPContext.Current.List;
		}
		else
		{
			CommonUtilities.TryGetListByID(web, sourceListId, false, ref result);
		}
		return result;
	}

	internal static ICachedArea GetCachedArea(SPWeb web)
	{
		if (web == null)
		{
			return null;
		}
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		return objectFactory.CreateObject(publishingWeb);
	}

	internal static ICachedList GetCachedList(SPWeb web, Guid listId)
	{
		ICachedArea cachedArea = GetCachedArea(web);
		if (cachedArea == null || Guid.Empty == listId)
		{
			return null;
		}
		return cachedArea.GetChildListByGuid(listId);
	}

	internal static string GetMetadataNavSettingsXmlNoCache(SPList sourceList)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Get MetadataNavigationSettings XML (Uncached) - " + sourceList.Title, 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			return CachedListUtils.GetMetadataNavSettingsXmlNoCache(sourceList);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void SetMetadataNavigationSettings(SPList sourceList, MetadataNavigationSettings listNavSettings)
	{
		SetMetadataNavigationSettings(sourceList, listNavSettings, updateListIndexing: false, requiresListUpdate: true);
	}

	public static void SetMetadataNavigationSettings(SPList sourceList, MetadataNavigationSettings listNavSettings, bool updateListIndexing)
	{
		SetMetadataNavigationSettings(sourceList, listNavSettings, updateListIndexing, requiresListUpdate: true);
	}

	internal static void SetMetadataNavigationSettings(SPList sourceList, MetadataNavigationSettings listNavSettings, bool updateListIndexing, bool requiresListUpdate)
	{
		CommonUtilities.ConfirmNotNull((object)sourceList, "sourceList");
		CommonUtilities.ConfirmNotNull((object)listNavSettings, "listNavSettings");
		SPFolder rootFolder = sourceList.RootFolder;
		rootFolder.Properties["client_MOSS_MetadataNavigationSettings"] = listNavSettings.SettingsXml;
		rootFolder.Update();
		if (requiresListUpdate)
		{
			sourceList.Update();
			MetadataNavigationContext.AddEntryAndUpdateWebCache(sourceList.ParentWeb, sourceList, listNavSettings.NavigationHints);
		}
		if (updateListIndexing)
		{
			listNavSettings.UpdateMetadataNavigationIndexes(sourceList);
			rootFolder.Properties["client_MOSS_MetadataNavigationSettings"] = listNavSettings.SettingsXml;
			rootFolder.Update();
		}
	}

	public static bool IsMetadataNavConfigured(SPWeb web, Guid listId)
	{
		MetadataNavigationHints? metadataNavigationHintsForList = MetadataNavigationContext.Current.GetMetadataNavigationHintsForList(web, listId);
		if (!metadataNavigationHintsForList.HasValue)
		{
			return false;
		}
		MetadataNavigationHints? metadataNavigationHints = (MetadataNavigationHints?)((uint?)metadataNavigationHintsForList & 1u);
		if (metadataNavigationHints.GetValueOrDefault() == MetadataNavigationHints.NoSettings && metadataNavigationHints.HasValue)
		{
			MetadataNavigationHints? metadataNavigationHints2 = (MetadataNavigationHints?)((uint?)metadataNavigationHintsForList & 4u);
			if (metadataNavigationHints2.GetValueOrDefault() == MetadataNavigationHints.NoSettings && metadataNavigationHints2.HasValue)
			{
				return false;
			}
		}
		return true;
	}

	public void ClearConfiguredHierarchies()
	{
		configuredHierarchies = new MetadataNavigationCollection<MetadataNavigationHierarchy>();
	}

	public void AddConfiguredHierarchy(MetadataNavigationHierarchy hierarchyToAdd)
	{
		configuredHierarchies.AddIfKeyNotContained(hierarchyToAdd);
	}

	public void ClearConfiguredKeyFilters()
	{
		configuredKeyFilters = new MetadataNavigationCollection<MetadataNavigationKeyFilter>();
	}

	public void AddConfiguredKeyFilter(MetadataNavigationKeyFilter keyFilterToAdd)
	{
		configuredKeyFilters.AddIfKeyNotContained(keyFilterToAdd);
	}

	internal static MetadataNavigationCollection<TItemType> FilterUnsupportedTypes<TItemType>(SPFieldCollection fieldCollectionToFilter, out MetadataNavigationCollection<TItemType> invalidTypeNodes) where TItemType : MetadataNavigationItem, new()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		MetadataNavigationCollection<TItemType> metadataNavigationCollection = new MetadataNavigationCollection<TItemType>();
		invalidTypeNodes = new MetadataNavigationCollection<TItemType>();
		foreach (SPField item2 in (SPBaseCollection)fieldCollectionToFilter)
		{
			SPField val = item2;
			TItemType item = new TItemType();
			if (val.Id == SPBuiltInFieldId.ContentType)
			{
				string title = val.Title;
				item.InitializeForContentType(title);
			}
			else if (SPBuiltInFieldId.ContentTypeId == val.Id)
			{
				SPField val2 = fieldCollectionToFilter[SPBuiltInFieldId.ContentType];
				string title2 = val2.Title;
				item.InitializeForContentType(title2);
			}
			else if (MetadataNavigationItem.SpecialFieldIdFolder == val.Id)
			{
				item.InitializeForFolder();
			}
			else
			{
				item.InitializeFromSPField(val);
			}
			if (item.SupportedFields.IsSupported(val))
			{
				metadataNavigationCollection.AddIfKeyNotContained(item);
			}
			else
			{
				invalidTypeNodes.AddIfKeyNotContained(item);
			}
		}
		return metadataNavigationCollection;
	}

	internal static MetadataNavigationCollection<TItemType> FilterUnsupportedTypes<TItemType>(MetadataNavigationCollection<TItemType> navigationItemsToFilter, out MetadataNavigationCollection<TItemType> invalidTypeNodes) where TItemType : MetadataNavigationItem
	{
		MetadataNavigationCollection<TItemType> metadataNavigationCollection = new MetadataNavigationCollection<TItemType>();
		invalidTypeNodes = new MetadataNavigationCollection<TItemType>();
		foreach (TItemType item in navigationItemsToFilter)
		{
			TItemType current = item;
			if (!current.IsSupportedType)
			{
				invalidTypeNodes.AddIfKeyNotContained(current);
			}
			else
			{
				metadataNavigationCollection.AddIfKeyNotContained(current);
			}
		}
		return metadataNavigationCollection;
	}

	internal static MetadataNavigationCollection<TItemType> ReconcileAgainstFieldCollection<TItemType>(MetadataNavigationCollection<TItemType> navigationItemsToFilter, SPFieldCollection fields, out MetadataNavigationCollection<TItemType> nodesWithNoField, out MetadataNavigationCollection<TItemType> invalidTypeNodes) where TItemType : MetadataNavigationItem
	{
		MetadataNavigationCollection<TItemType> metadataNavigationCollection = new MetadataNavigationCollection<TItemType>();
		nodesWithNoField = new MetadataNavigationCollection<TItemType>();
		invalidTypeNodes = new MetadataNavigationCollection<TItemType>();
		foreach (TItemType item in navigationItemsToFilter)
		{
			TItemType current = item;
			if (!current.IsSupportedType)
			{
				invalidTypeNodes.AddIfKeyNotContained(current);
				continue;
			}
			MetadataNavigationHierarchy metadataNavigationHierarchy = current as MetadataNavigationHierarchy;
			if (metadataNavigationHierarchy != null && metadataNavigationHierarchy.IsFolderHierarchy)
			{
				metadataNavigationCollection.AddIfKeyNotContained(current);
				continue;
			}
			if (current.IsContentTypeField)
			{
				metadataNavigationCollection.AddIfKeyNotContained(current);
				continue;
			}
			SPField val = CommonUtilities.TryGetField(fields, current.FieldId);
			if (val != null)
			{
				TaxonomyField taxonomyField = val as TaxonomyField;
				if (val.Hidden)
				{
					nodesWithNoField.AddIfKeyNotContained(current);
					continue;
				}
				if (metadataNavigationHierarchy != null && taxonomyField != null && taxonomyField.IsKeyword && !current.SupportedFields.SupportsKeywordFields)
				{
					invalidTypeNodes.AddIfKeyNotContained(current);
					continue;
				}
				if (string.CompareOrdinal(val.TypeAsString, current.FieldTypeAsString) != 0)
				{
					invalidTypeNodes.AddIfKeyNotContained(current);
					continue;
				}
				current.UpdateToMatchSPField(val);
				metadataNavigationCollection.AddIfKeyNotContained(current);
			}
			else
			{
				nodesWithNoField.AddIfKeyNotContained(current);
			}
		}
		return metadataNavigationCollection;
	}

	internal static MetadataNavigationCollection<MetadataNavigationItem> GetReorderedListWithNewItems(MetadataNavigationCollection<MetadataNavigationItem> existingList, MetadataNavigationCollection<MetadataNavigationItem> newList)
	{
		MetadataNavigationCollection<MetadataNavigationItem> metadataNavigationCollection = new MetadataNavigationCollection<MetadataNavigationItem>();
		foreach (MetadataNavigationItem @new in newList)
		{
			MetadataNavigationItem metadataNavigationItem = FindMetadataFieldById(@new.FieldId, existingList);
			if (metadataNavigationItem == null)
			{
				metadataNavigationCollection.Add(@new);
			}
			else
			{
				metadataNavigationCollection.Add(metadataNavigationItem);
			}
		}
		return metadataNavigationCollection;
	}

	public MetadataNavigationKeyFilter FindConfiguredKeyFilter(Guid fieldId)
	{
		return FindMetadataFieldById(fieldId, ConfiguredKeyFilters);
	}

	public MetadataNavigationHierarchy FindConfiguredHierarchy(Guid fieldId)
	{
		return FindMetadataFieldById(fieldId, ConfiguredHierarchies);
	}

	internal static T FindMetadataFieldById<T>(Guid guidToFind, MetadataNavigationCollection<T> listToSearch) where T : MetadataNavigationItem
	{
		if (!listToSearch.Contains(guidToFind))
		{
			return null;
		}
		return listToSearch[guidToFind];
	}

	internal static void WriteStorageXml<T>(MetadataNavigationCollection<T> listToSeralize, XmlWriter xmlWriter) where T : MetadataNavigationItem
	{
		foreach (T item in listToSeralize)
		{
			T current = item;
			if (current.IsSupportedType)
			{
				current.WriteStorageXml(xmlWriter);
			}
		}
	}

	internal static void WriteStorageXml<T>(KeyedCollection<Guid, T> listToSeralize, XmlWriter xmlWriter) where T : ICustomXmlSerializable
	{
		foreach (T item in listToSeralize)
		{
			if (item.IsSupportedType)
			{
				item.WriteStorageXml(xmlWriter);
			}
		}
	}

	internal NodeViewSettings LookupNodeSettings(Guid fieldId, string uniqueNodeId)
	{
		return LookupNodeSettings(fieldId, uniqueNodeId, Guid.Empty);
	}

	internal ViewSettingsCollection LookupNodeSettingsCollection(Guid fieldId)
	{
		if (Guid.Empty.Equals(fieldId))
		{
			return ConfiguredViews;
		}
		return FindConfiguredHierarchy(fieldId)?.ConfiguredViews;
	}

	internal NodeViewSettings LookupNodeSettings(Guid fieldId, string uniqueNodeId, Guid settingsNodeId)
	{
		return LookupNodeSettingsInternal(fieldId, uniqueNodeId, settingsNodeId, fRecurse: false, null, null);
	}

	internal NodeViewSettings LookupNodeSettingsRecursiveFolderHint(SPList list, Guid fieldId, string uniqueNodeId, string folderUrl)
	{
		return LookupNodeSettingsInternal(fieldId, uniqueNodeId, Guid.Empty, fRecurse: true, list, folderUrl);
	}

	internal NodeViewSettings LookupNodeSettingsRecursiveSlow(SPList list, Guid fieldId, string uniqueNodeId)
	{
		return LookupNodeSettingsInternal(fieldId, uniqueNodeId, Guid.Empty, fRecurse: true, list, null);
	}

	internal NodeViewSettings LookupNodeSettingsRecursive(Guid fieldId, string uniqueNodeId, Guid settingsNodeId)
	{
		return LookupNodeSettingsInternal(fieldId, uniqueNodeId, settingsNodeId, fRecurse: true, null, null);
	}

	private NodeViewSettings LookupNodeSettingsInternal(Guid fieldId, string uniqueNodeId, Guid settingsNodeId, bool fRecurse, SPList list, string folderUrl)
	{
		ViewSettingsCollection viewSettingsCollection = LookupNodeSettingsCollection(fieldId);
		if (viewSettingsCollection == null)
		{
			return null;
		}
		if (settingsNodeId != Guid.Empty)
		{
			return viewSettingsCollection.LookupNodeSettings(settingsNodeId.ToString());
		}
		NodeViewSettings nodeViewSettings = viewSettingsCollection.LookupNodeSettings(uniqueNodeId);
		if (fRecurse && !viewSettingsCollection.IsRootLocation && (nodeViewSettings == null || nodeViewSettings.Count == 0))
		{
			if (list != null && viewSettingsCollection.Count != 0)
			{
				if (viewSettingsCollection.IsFolderHierarchy && !string.IsNullOrEmpty(folderUrl))
				{
					nodeViewSettings = viewSettingsCollection.LookupFolderNodeSettings(list, folderUrl);
				}
				else
				{
					string parentPath;
					while (PerLocationViewManager.GetParentPath(list, viewSettingsCollection.Hierarchy, uniqueNodeId, out parentPath))
					{
						uniqueNodeId = parentPath;
						nodeViewSettings = viewSettingsCollection.LookupNodeSettings(uniqueNodeId);
						if (nodeViewSettings != null && nodeViewSettings.Count != 0)
						{
							break;
						}
					}
				}
			}
			if (nodeViewSettings == null || nodeViewSettings.Count == 0)
			{
				nodeViewSettings = viewSettingsCollection.LookupNodeSettings(string.Empty);
				if (nodeViewSettings == null || nodeViewSettings.Count == 0)
				{
					viewSettingsCollection = LookupNodeSettingsCollection(Guid.Empty);
					if (viewSettingsCollection == null)
					{
						return null;
					}
					nodeViewSettings = viewSettingsCollection.LookupNodeSettings(string.Empty);
				}
			}
		}
		return nodeViewSettings;
	}

	internal void AddViewToAllNodes(ConfiguredView cv)
	{
		foreach (NodeViewSettings configuredView in ConfiguredViews)
		{
			configuredView.EnsureViewSelected(cv);
		}
		foreach (MetadataNavigationHierarchy configuredHierarchy in ConfiguredHierarchies)
		{
			foreach (NodeViewSettings configuredView2 in configuredHierarchy.ConfiguredViews)
			{
				if (configuredView2.Count != 0)
				{
					configuredView2.EnsureViewSelected(cv);
				}
			}
		}
	}

	internal void ExecuteIndexingChanges(SPList currentList, FieldIndexDictionary availableIndices, FieldIndexDictionary indicesToDelete)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string value = "Existing:" + availableIndices.ToString() + "\nNew:" + ManagedFieldIndices.ToString() + "\nDeleting:" + indicesToDelete.ToString();
		SPMonitoredScope val = new SPMonitoredScope("Execute Automatic Index Management", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			new StaticScopeValue("Index operations", value, "The existing, new and deleted indices.")
		});
		try
		{
			foreach (FieldIndexRef item in indicesToDelete)
			{
				if (item.IsCompoundIndex)
				{
					ULS.SendTraceTag(1701131122u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "[{0}] Removing unused compound index [{1}]", item.FieldIndexKey, item.IndexID.ToString());
					currentList.FieldIndexes.Delete(item.IndexID);
				}
				else if (!item.IsMultiValueLookup)
				{
					SPField val2 = CommonUtilities.TryGetField(currentList.Fields, item.FieldID);
					if (val2 != null && val2.Indexed)
					{
						ULS.SendTraceTag(1701131123u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "[{0}] Removing unused single index [{1}]", item.FieldIndexKey, item.IndexID.ToString());
						val2.Indexed = false;
						val2.Update();
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		foreach (FieldIndexRef managedFieldIndex in ManagedFieldIndices)
		{
			if (availableIndices.Contains(managedFieldIndex.FieldIndexKey))
			{
				managedFieldIndex.IndexID = availableIndices[managedFieldIndex.FieldIndexKey].IndexID;
				ULS.SendTraceTag(1701131124u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "[{0}] Index already exists. No need to add index [{1}]", managedFieldIndex.FieldIndexKey, managedFieldIndex.IndexID.ToString());
			}
			else if (managedFieldIndex.IsCompoundIndex)
			{
				ULS.SendTraceTag(1701131125u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "[{0}] Creating a new compound index for these field ID[{1}+{2}]", managedFieldIndex.FieldIndexKey, managedFieldIndex.FieldID.ToString(), managedFieldIndex.FieldIDSecondary.ToString());
				SPField val3 = CommonUtilities.TryGetField(currentList.Fields, managedFieldIndex.FieldID);
				SPField val4 = CommonUtilities.TryGetField(currentList.Fields, managedFieldIndex.FieldIDSecondary);
				if (val3 != null && val4 != null)
				{
					Guid guid = (managedFieldIndex.IndexID = currentList.FieldIndexes.Add(val3, val4));
					ULS.SendTraceTag(1701131126u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "[{0}] Created new compound index with ID [{1}]", managedFieldIndex.FieldIndexKey, guid.ToString());
				}
			}
			else if (!managedFieldIndex.IsMultiValueLookup)
			{
				SPField val5 = CommonUtilities.TryGetField(currentList.Fields, managedFieldIndex.FieldID);
				if (val5 != null && !val5.Indexed)
				{
					ULS.SendTraceTag(1701131127u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "[{0}] Adding new single index [{1}]", managedFieldIndex.FieldIndexKey, managedFieldIndex.IndexID.ToString());
					val5.Indexed = true;
					val5.Update();
				}
			}
		}
	}

	internal void UpdateMetadataNavigationIndexes(SPList sourceList)
	{
		CommonUtilities.ConfirmNotNull((object)sourceList, "sourceList");
		FieldIndexDictionary fieldIndexDictionary = new FieldIndexDictionary();
		FieldIndexDictionary indicesToDelete = new FieldIndexDictionary();
		fieldIndexDictionary = FieldIndexDictionary.GetAvailableIndicesForList(sourceList, includeMultiValueLookup: false);
		DetermineIndexingChanges(fieldIndexDictionary, out indicesToDelete);
		ExecuteIndexingChanges(sourceList, fieldIndexDictionary, indicesToDelete);
	}

	internal void DetermineIndexingChanges(FieldIndexDictionary availableIndices, out FieldIndexDictionary indicesToDelete)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("Determine Automatic Index Management Changes", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			FieldIndexDictionary fieldIndexDictionary = ManagedFieldIndices;
			indicesToDelete = new FieldIndexDictionary();
			ManagedFieldIndices = new FieldIndexDictionary();
			SupportedFieldsLookup supportedSingleIndexFieldsLookup = GetSupportedSingleIndexFieldsLookup();
			SupportedFieldsLookup supportedCompoundIndexPrimaryFieldsLookup = GetSupportedCompoundIndexPrimaryFieldsLookup();
			DetermineSupportedSingleIndices(ConfiguredHierarchies, supportedSingleIndexFieldsLookup, fieldIndexDictionary, ManagedFieldIndices, availableIndices);
			foreach (MetadataNavigationHierarchy configuredHierarchy in ConfiguredHierarchies)
			{
				if (!supportedCompoundIndexPrimaryFieldsLookup.IsSupported((MetadataNavigationItem)configuredHierarchy))
				{
					continue;
				}
				SupportedFieldsLookup supportedCompoundIndexSecondaryFieldsLookup = GetSupportedCompoundIndexSecondaryFieldsLookup();
				foreach (MetadataNavigationKeyFilter configuredKeyFilter in ConfiguredKeyFilters)
				{
					if (configuredHierarchy.FieldId != configuredKeyFilter.FieldId && supportedCompoundIndexSecondaryFieldsLookup.IsSupported((MetadataNavigationItem)configuredKeyFilter) && !configuredKeyFilter.IsMultiValueLookup)
					{
						FieldIndexRef fieldIndexRef = new FieldIndexRef(Guid.Empty, configuredHierarchy.FieldTitle, configuredHierarchy.FieldId, configuredHierarchy.FieldType, configuredKeyFilter.FieldTitle, configuredKeyFilter.FieldId, configuredKeyFilter.FieldType);
						if (fieldIndexDictionary.Contains(fieldIndexRef.FieldIndexKey) || !availableIndices.Contains(fieldIndexRef.FieldIndexKey))
						{
							ManagedFieldIndices.Add(fieldIndexRef);
							continue;
						}
						FieldIndexRef fieldIndexRef2 = availableIndices[fieldIndexRef.FieldIndexKey];
						ULS.SendTraceTag(1701131129u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "[{0}] Compound index [{1}] already existed on the list, so we will not manage this index.", fieldIndexRef2.FieldIndexKey, fieldIndexRef2.IndexID.ToString());
					}
				}
			}
			SupportedFieldsLookup singleIndexedFieldsLookup = MetadataNavigationKeyFilter.GetSingleIndexedFieldsLookup();
			DetermineSupportedSingleIndices(ConfiguredKeyFilters, singleIndexedFieldsLookup, fieldIndexDictionary, ManagedFieldIndices, availableIndices);
			foreach (FieldIndexRef item in fieldIndexDictionary)
			{
				if (!item.IsMultiValueLookup && !ManagedFieldIndices.Contains(item.FieldIndexKey) && availableIndices.Contains(item.FieldIndexKey))
				{
					indicesToDelete.Add(availableIndices[item.FieldIndexKey]);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void DetermineSupportedSingleIndices<TItemType>(MetadataNavigationCollection<TItemType> itemsToCheck, SupportedFieldsLookup supportedFields, FieldIndexDictionary originalManagedIndices, FieldIndexDictionary newManagedIndices, FieldIndexDictionary availableIndices) where TItemType : MetadataNavigationItem
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		foreach (TItemType item in itemsToCheck)
		{
			if (supportedFields.IsSupported((MetadataNavigationItem)item))
			{
				FieldIndexRef fieldIndexRef = new FieldIndexRef(item.FieldId, item.FieldTitle, item.FieldId, item.FieldType, item.IsMultiValueLookup);
				if (!item.IsMultiValueLookup && (originalManagedIndices.Contains(fieldIndexRef.FieldIndexKey) || !availableIndices.Contains(fieldIndexRef.FieldIndexKey)))
				{
					newManagedIndices.AddIfKeyNotContained(fieldIndexRef);
					continue;
				}
				ULS.SendTraceTag(1701131128u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "[{0}] Single index [{1}] already existed on the list, so we will not manage this index.", fieldIndexRef.FieldIndexKey, fieldIndexRef.IndexID.ToString());
			}
		}
	}

	internal static SupportedFieldsLookup GetSupportedCompoundIndexSecondaryFieldsLookup()
	{
		SupportedFieldsLookup supportedFieldsLookup = new SupportedFieldsLookup();
		supportedFieldsLookup.Add(MetadataNavigationItem.SpecialFieldIdContentType);
		supportedFieldsLookup.Add((object)(SPFieldType)20);
		supportedFieldsLookup.Add((object)(SPFieldType)10);
		supportedFieldsLookup.Add((object)(SPFieldType)9);
		supportedFieldsLookup.Add((object)(SPFieldType)1);
		supportedFieldsLookup.Add((object)(SPFieldType)4);
		supportedFieldsLookup.Add((object)(SPFieldType)8);
		supportedFieldsLookup.Add("TaxonomyFieldType");
		supportedFieldsLookup.Add("TaxonomyFieldTypeMulti");
		return supportedFieldsLookup;
	}

	internal static SupportedFieldsLookup GetSupportedCompoundIndexPrimaryFieldsLookup()
	{
		SupportedFieldsLookup supportedFieldsLookup = new SupportedFieldsLookup();
		supportedFieldsLookup.Add(MetadataNavigationItem.SpecialFieldIdContentType);
		supportedFieldsLookup.Add((object)(SPFieldType)20);
		supportedFieldsLookup.Add((object)(SPFieldType)10);
		supportedFieldsLookup.Add((object)(SPFieldType)9);
		supportedFieldsLookup.Add((object)(SPFieldType)8);
		supportedFieldsLookup.Add("TaxonomyFieldType");
		return supportedFieldsLookup;
	}

	internal static SupportedFieldsLookup GetSupportedSingleIndexFieldsLookup()
	{
		SupportedFieldsLookup supportedFieldsLookup = new SupportedFieldsLookup();
		supportedFieldsLookup.Add(MetadataNavigationItem.SpecialFieldIdContentType);
		supportedFieldsLookup.Add((object)(SPFieldType)20);
		supportedFieldsLookup.Add((object)(SPFieldType)6);
		supportedFieldsLookup.Add((object)(SPFieldType)10);
		supportedFieldsLookup.Add((object)(SPFieldType)9);
		supportedFieldsLookup.Add((object)(SPFieldType)8);
		supportedFieldsLookup.Add("TaxonomyFieldType");
		return supportedFieldsLookup;
	}
}
