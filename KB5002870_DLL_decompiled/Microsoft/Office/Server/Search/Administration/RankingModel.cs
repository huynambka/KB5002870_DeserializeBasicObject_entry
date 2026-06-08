using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Utilities;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RankingModel
{
	internal delegate bool OnProperty(XmlAttribute xmlPropertyAttribute, XmlNode xmlPropertyNode, ManagedDataType[] allowedTypes, bool fMustBeSortable, bool allowDocidAsManagedProperty);

	internal const string DefaultRankingModel = "8F6FD0BC-06F9-43cf-BBAB-08C377E083F4";

	internal const string DefaultRankingModelWithoutProximity = "DF3C3C51-B41F-4cbc-9B1A-C3B0ED40D4F0";

	internal const string DefaultRankingModelWithBoostedMinspan = "97CBCEBD-037C-4346-9BC4-582D8C560204";

	internal const string PeopleRankingModel = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";

	internal const string PeopleSocialDistanceRankingModel = "4790B250-E2AF-4E4A-8136-600739EE3163";

	internal const string PeopleNameRankingModel = "0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53";

	internal const string PeopleNameSocialDistanceRankingModel = "5DF7BA10-55D6-4da1-B55F-896F7BCB486B";

	internal const string PeopleExpertiseRankingModel = "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6";

	internal const string PeopleExpertiseSocialDistanceRankingModel = "02B657FE-924F-4b2b-BB91-4A12BAF9929A";

	internal const string PopularityRankingModel = "D4AC6500-D1D0-48AA-86D4-8FE9A57A74AF";

	internal const string RecommendationRankingModel = "B63AD0FD-3AB4-490D-B556-379DC4A52422";

	internal const string CatalogRankingModel = "CA2A10FF-6F63-4913-A125-34B5894495F4";

	internal const string SiteSuggestionRankingModel = "9E09F192-E036-422F-AD3B-534574E8F894";

	internal const string SecondLevelColleaguesRankingModel = "68C8C3E6-B1C8-4D7C-AB16-CED900EECD59";

	internal const string O14DefaultModelNewGuid = "9399DF62-F089-4033-BDC5-A7EA22936E8E";

	internal const string O15DefaultModelNewGuid = "9B911C3E-78E1-4B99-9B1F-A69D3691BDD1";

	internal const string TwoLinearStagesModelGuid = "5E9EE87D-4A68-420A-9D58-8913BEEAA6F2";

	internal const string HighlightsRankingModel = "4ED8C052-425B-43BB-B0A3-4E25FAFEF0E5";

	internal const string GraphOnlyModel = "0C77DED8-C3EF-466D-929D-905670EA1D72";

	internal const string O16DefaultModelGuid = "96C7B3D6-FBA4-4C94-807B-3923DA891351";

	internal const string PersonalizedModelGuid = "BBBBAAAA-FFFF-EEEE-CCCC-000000000004";

	internal const string PersonalizedPeopleModelGuid = "BBBBAAAA-FFFF-EEEE-DDDD-000000000004";

	private const string DocIdPropertyName = "DocId";

	private const string DocIdPidValue = "[docid]";

	private static string rankingModelNamespace = "urn:Microsoft.Search.Ranking.Model.2NN";

	private static XmlSchemaSet rankingModelSchemas = null;

	private static XmlNamespaceManager namespaceManager = null;

	private static object lockSchemas = new object();

	private static int cacheSize = 100;

	private static long cacheLifetime = 7200000L;

	private static Cache<string, Dictionary<int, ManagedPropertyInfo>> pidToManagedPropertiesCache = new Cache<string, Dictionary<int, ManagedPropertyInfo>>(cacheSize, cacheLifetime);

	private static Cache<string, Dictionary<string, ManagedPropertyInfo>> nameToManagedPropertiesCache = new Cache<string, Dictionary<string, ManagedPropertyInfo>>(cacheSize, cacheLifetime);

	internal RankingManager rankingManager;

	[DataMember]
	private Guid id;

	[DataMember]
	private Guid internalId;

	[DataMember]
	private Guid sourceId;

	[DataMember]
	private bool isDefault;

	[DataMember]
	private bool isBuiltIn;

	[DataMember]
	private string name;

	[DataMember]
	private string description;

	[DataMember]
	private string rankingModelXml;

	[DataMember]
	private DateTime lastModified;

	[DataMember]
	private bool isInternal;

	private XmlDocument rankingModelXmlDoc;

	private XmlNode xml2Stage;

	private bool isDeleted;

	private bool isChanged;

	private static XmlSchemaSet RankingModelSchemas
	{
		get
		{
			if (rankingModelSchemas != null)
			{
				return rankingModelSchemas;
			}
			lock (lockSchemas)
			{
				if (rankingModelSchemas == null)
				{
					XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
					xmlSchemaSet.Add(rankingModelNamespace, XmlReader.Create(Assembly.GetExecutingAssembly().GetManifestResourceStream("InternalRankingModel.xsd")));
					rankingModelSchemas = xmlSchemaSet;
				}
				return rankingModelSchemas;
			}
		}
	}

	private static XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (namespaceManager != null)
			{
				return namespaceManager;
			}
			lock (lockSchemas)
			{
				if (namespaceManager == null)
				{
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
					xmlNamespaceManager.AddNamespace("rm", rankingModelNamespace);
					namespaceManager = xmlNamespaceManager;
				}
				return namespaceManager;
			}
		}
	}

	internal RankingManager Parent => rankingManager;

	public Guid ID
	{
		get
		{
			ThrowIfDeleted();
			return id;
		}
	}

	public Guid InternalId
	{
		get
		{
			ThrowIfDeleted();
			return internalId;
		}
	}

	public bool IsDefault
	{
		get
		{
			ThrowIfDeleted();
			return isDefault;
		}
	}

	public bool IsBuiltIn
	{
		get
		{
			ThrowIfDeleted();
			return isBuiltIn;
		}
	}

	public bool IsInternal
	{
		get
		{
			ThrowIfDeleted();
			return isInternal;
		}
	}

	public string Name
	{
		get
		{
			ThrowIfDeleted();
			return name;
		}
		set
		{
			ThrowIfDeleted();
			name = value;
			isChanged = true;
		}
	}

	public string Description
	{
		get
		{
			ThrowIfDeleted();
			return description;
		}
		set
		{
			ThrowIfDeleted();
			description = value;
			isChanged = true;
		}
	}

	public Guid ResultSourceId
	{
		get
		{
			ThrowIfDeleted();
			return sourceId;
		}
		set
		{
			ThrowIfDeleted();
			sourceId = value;
			isChanged = true;
		}
	}

	public bool IsCustomizable
	{
		get
		{
			ThrowIfDeleted();
			return !isBuiltIn;
		}
	}

	public string RankingModelXML
	{
		get
		{
			ThrowIfDeleted();
			return RankingModelXmlWithId(id);
		}
		set
		{
			ThrowIfDeleted();
			if (!IsCustomizable)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.CannotBeCustomizedException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.RankingModel_Name),
					id
				}));
			}
			if (rankingModelXml == value)
			{
				return;
			}
			LoadModelXmlWithValidation(value, out var xmlDoc, out var xmlNode2Stage, out var rankingModelId, out var text, out var text2);
			if (!ValidateSearchSchema(xmlDoc, xmlNode2Stage, out var invalidProperty, out var fMustBeSortable, out var fDisallowedType))
			{
				if (!fMustBeSortable && !fDisallowedType)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_InvalidManagedProperty_Message), new object[1] { invalidProperty }));
				}
				if (fMustBeSortable)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_ManagedPropertyMustBeSortable_Message), new object[1] { invalidProperty }));
				}
				if (fDisallowedType)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_ManagedPropertyTypeMismatch_Message), new object[1] { invalidProperty }));
				}
			}
			if (rankingModelId == id)
			{
				xml2Stage = xmlNode2Stage;
				rankingModelXmlDoc = xmlDoc;
				rankingModelXml = InternalRankingModelXmlWithId(internalId);
				name = text;
				description = text2;
				isChanged = true;
				lastModified = DateTime.UtcNow;
				return;
			}
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.RankingModel_CannotChangeIdException_Message));
		}
	}

	internal string InternalModelXml
	{
		get
		{
			ThrowIfDeleted();
			return InternalRankingModelXmlWithId(internalId);
		}
	}

	public DateTime LastModified
	{
		get
		{
			ThrowIfDeleted();
			return lastModified;
		}
	}

	private RankingManager RankingManager => rankingManager;

	internal string RankingModelXml
	{
		get
		{
			ThrowIfDeleted();
			return rankingModelXml;
		}
	}

	private string LogPrefix => $"'{RankingManager.GetSearchApplicationName()}', ranking model '{id}' tenant {RankingManager.Owner.SPSiteSubscriptionId}: ";

	internal RankingModel(RankingManager rankingManager, Guid id, Guid internalId, bool isDefault, bool isBuiltIn, string rankingModelXml, DateTime lastModified, Guid sourceId, string name, string description, bool isInternal = false)
	{
		this.rankingManager = rankingManager;
		this.id = id;
		this.internalId = internalId;
		this.isDefault = isDefault;
		this.isBuiltIn = isBuiltIn;
		this.rankingModelXml = rankingModelXml;
		this.lastModified = lastModified;
		isDeleted = false;
		isChanged = false;
		this.name = name;
		this.description = description;
		this.sourceId = sourceId;
		this.isInternal = isInternal;
		LoadModelXml();
	}

	private void LoadModelXml()
	{
		rankingModelXmlDoc = new XmlDocument
		{
			PreserveWhitespace = true
		};
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ProhibitDtd = true;
		XmlReaderSettings settings = xmlReaderSettings;
		using (XmlReader reader = XmlReader.Create(new StringReader(rankingModelXml), settings))
		{
			rankingModelXmlDoc.Load(reader);
		}
		xml2Stage = rankingModelXmlDoc.SelectNodes("//rm:RankingModel2Stage", NamespaceManager)[0];
		if (string.IsNullOrEmpty(name))
		{
			name = xml2Stage.Attributes["name"].Value;
		}
		if (string.IsNullOrEmpty(description))
		{
			description = xml2Stage.Attributes["description"].Value;
		}
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		LoadModelXml();
	}

	private bool IsTWSGetNonImplicitManagedPropertiesFlighted()
	{
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.TWSGetNonImplicitManagedProperties, new KeyValuePair<string, string>[0]);
		return expFeature.Enabled;
	}

	internal RankingModel(RankingManager rankingManager, string rankingModelXml)
	{
		this.rankingManager = rankingManager;
		isDefault = false;
		isBuiltIn = false;
		isInternal = false;
		internalId = Guid.NewGuid();
		LoadModelXmlWithValidation(rankingModelXml, out rankingModelXmlDoc, out xml2Stage, out id, out name, out description);
		if (!ValidateSearchSchema(rankingModelXmlDoc, xml2Stage, out var invalidProperty, out var fMustBeSortable, out var fDisallowedType))
		{
			if (!fMustBeSortable && !fDisallowedType)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_InvalidManagedProperty_Message), new object[1] { invalidProperty }));
			}
			if (fMustBeSortable)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_ManagedPropertyMustBeSortable_Message), new object[1] { invalidProperty }));
			}
			if (fDisallowedType)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_ManagedPropertyTypeMismatch_Message), new object[1] { invalidProperty }));
			}
		}
		isDeleted = false;
		isChanged = true;
		this.rankingModelXml = rankingModelXml;
		lastModified = DateTime.UtcNow;
		sourceId = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		xml2Stage.Attributes["id"].Value = internalId.ToString();
		this.rankingModelXml = InternalRankingModelXmlWithId(internalId);
	}

	internal void ForEachProperty(XmlNode xmlNode2Stage, string propertyAttributeName, OnProperty onPropertyFunc)
	{
		foreach (XmlNode item in xmlNode2Stage.SelectNodes("rm:RankingModel2NN/rm:RankingFeatures", NamespaceManager))
		{
			foreach (XmlNode childNode in item.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "BM25Main":
					foreach (XmlNode item2 in childNode.SelectNodes("rm:Properties/rm:Property", NamespaceManager))
					{
						if (onPropertyFunc(item2.Attributes[propertyAttributeName], item2, new ManagedDataType[1] { ManagedDataType.Text }, fMustBeSortable: false, allowDocidAsManagedProperty: false))
						{
							return;
						}
					}
					break;
				case "DynamicContextSet":
					foreach (XmlNode item3 in childNode.SelectNodes("rm:DynamicContext/rm:Properties/rm:Property", NamespaceManager))
					{
						if (onPropertyFunc(item3.Attributes[propertyAttributeName], item3, new ManagedDataType[2]
						{
							ManagedDataType.Text,
							ManagedDataType.Integer
						}, fMustBeSortable: false, allowDocidAsManagedProperty: true))
						{
							return;
						}
					}
					break;
				case "BucketedStatic":
				case "Static":
				{
					bool flag = false;
					if (childNode.Attributes["convertPropertyToDatetime"] != null)
					{
						flag = int.Parse(childNode.Attributes["convertPropertyToDatetime"].Value) == 1;
					}
					ManagedDataType[] array = null;
					if (onPropertyFunc(allowedTypes: flag ? new ManagedDataType[1] { ManagedDataType.DateTime } : ((!(childNode.Name == "BucketedStatic")) ? new ManagedDataType[2]
					{
						ManagedDataType.Integer,
						ManagedDataType.Double
					} : new ManagedDataType[1] { ManagedDataType.Integer }), xmlPropertyAttribute: childNode.Attributes[propertyAttributeName], xmlPropertyNode: childNode, fMustBeSortable: true, allowDocidAsManagedProperty: false))
					{
						return;
					}
					break;
				}
				case "Dynamic":
				case "MinSpan":
					if (onPropertyFunc(childNode.Attributes[propertyAttributeName], childNode, new ManagedDataType[1] { ManagedDataType.Text }, fMustBeSortable: false, allowDocidAsManagedProperty: false))
					{
						return;
					}
					break;
				}
			}
		}
	}

	internal bool ValidateSearchSchema(XmlDocument xmlDoc, XmlNode xmlNode2Stage, out string invalidProperty, out bool fMustBeSortable, out bool fDisallowedType)
	{
		ULS.SendTraceTag(9265309u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "RankingModel.ValidateSearchSchema");
		SchemaManager searchSchema = new SchemaManager(Parent.Ssa, new SearchObjectAccessChecker(), Parent.Owner);
		string cacheKey = string.Concat(Parent.Owner.SPSiteSubscriptionId, "@", Parent.Owner.SPSiteId);
		Dictionary<string, ManagedPropertyInfo> managedProperties = GetNameToManagedPropertiesWithCache(cacheKey, searchSchema);
		string propertyNotFound = string.Empty;
		bool fPropertyDisallowedType = false;
		bool fPropertyMustBeSortable = false;
		ForEachProperty(xmlNode2Stage, "propertyName", delegate(XmlAttribute attribute, XmlNode node, ManagedDataType[] allowedTypes, bool fSortableRequired, bool allowDocidAsManagedProperty)
		{
			if (allowDocidAsManagedProperty && attribute.Value.Equals("DocId", StringComparison.OrdinalIgnoreCase))
			{
				node.Attributes.Remove(attribute);
				XmlAttribute xmlAttribute = xmlDoc.CreateAttribute("pid");
				xmlAttribute.Value = "[docid]";
				node.Attributes.Append(xmlAttribute);
				return false;
			}
			if (!managedProperties.TryGetValue(attribute.Value, out var value))
			{
				propertyNotFound = attribute.Value;
				return true;
			}
			bool flag = false;
			for (int i = 0; i < allowedTypes.Length; i++)
			{
				if (value.ManagedType == allowedTypes[i])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				propertyNotFound = attribute.Value;
				fPropertyDisallowedType = true;
				return true;
			}
			if (fSortableRequired && !value.Sortable && !value.Refinable)
			{
				propertyNotFound = attribute.Value;
				fPropertyMustBeSortable = true;
				return true;
			}
			node.Attributes.Remove(attribute);
			XmlAttribute xmlAttribute2 = xmlDoc.CreateAttribute("pid");
			xmlAttribute2.Value = value.Pid.ToString();
			node.Attributes.Append(xmlAttribute2);
			return false;
		});
		invalidProperty = propertyNotFound;
		fMustBeSortable = fPropertyMustBeSortable;
		fDisallowedType = fPropertyDisallowedType;
		ULS.SendTraceTag(9265310u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "RankingModel.ValidateSearchSchema");
		return propertyNotFound.Length == 0;
	}

	internal bool IsPropertyReferencedByModel(int pid)
	{
		bool fPidFound = false;
		ForEachProperty(xml2Stage, "pid", delegate(XmlAttribute attribute, XmlNode node, ManagedDataType[] allowedTypes, bool fSortableRequired, bool allowDocidAsManagedProperty)
		{
			if (allowDocidAsManagedProperty && attribute.Value.Equals("[docid]", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			int num = int.Parse(attribute.Value);
			if (num == pid)
			{
				fPidFound = true;
				return true;
			}
			return false;
		});
		return fPidFound;
	}

	internal static void LoadModelXmlWithValidation(string rankingModelXml, out XmlDocument rankingModelXmlDoc, out XmlNode xml2Stage, out Guid rankingModelId, out string name, out string description)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ProhibitDtd = true;
		xmlReaderSettings.MaxCharactersFromEntities = 1048576L;
		xmlReaderSettings.MaxCharactersInDocument = 1048576L;
		xmlReaderSettings.Schemas = RankingModelSchemas;
		xmlReaderSettings.ValidationEventHandler += delegate(object sender, ValidationEventArgs args)
		{
			throw args.Exception;
		};
		rankingModelXmlDoc = new XmlDocument();
		rankingModelXmlDoc.PreserveWhitespace = true;
		using (XmlReader reader = XmlReader.Create(new StringReader(rankingModelXml), xmlReaderSettings))
		{
			rankingModelXmlDoc.Load(reader);
		}
		xml2Stage = rankingModelXmlDoc.SelectSingleNode("//rm:RankingModel2Stage", NamespaceManager);
		name = xml2Stage.Attributes["name"].Value;
		description = xml2Stage.Attributes["description"].Value;
		rankingModelId = Guid.Parse(xml2Stage.Attributes["id"].Value);
	}

	internal string InternalRankingModelXmlWithId(Guid id)
	{
		xml2Stage.Attributes["id"].Value = id.ToString();
		xml2Stage.Attributes["name"].Value = name;
		xml2Stage.Attributes["description"].Value = description;
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter writer = new StringWriter(stringBuilder);
		rankingModelXmlDoc.Save(writer);
		return stringBuilder.ToString();
	}

	internal Dictionary<string, ManagedPropertyInfo> GetNameToManagedPropertiesWithCache(string cacheKey, SchemaManager searchSchema)
	{
		CacheEntry<string, Dictionary<string, ManagedPropertyInfo>> cacheEntry = nameToManagedPropertiesCache.Get(cacheKey, DateTime.Now.Ticks / 10000);
		if (cacheEntry != null)
		{
			ULS.SendTraceTag(9265311u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit cached entry.", "RankingModel.GetNameToManagedPropertiesWithCache");
			return cacheEntry.Value;
		}
		Dictionary<int, ManagedPropertyInfo> dictionary = new Dictionary<int, ManagedPropertyInfo>();
		Dictionary<string, ManagedPropertyInfo> dictionary2 = new Dictionary<string, ManagedPropertyInfo>();
		ManagedPropertyInfoCollection managedPropertyInfoCollection = ((!IsTWSGetNonImplicitManagedPropertiesFlighted()) ? searchSchema.GetManagedPropertiesInternal() : searchSchema.GetManagedProperties(refinableManagedProperties: false));
		foreach (ManagedPropertyInfo item in managedPropertyInfoCollection)
		{
			if (!dictionary.ContainsKey(item.Pid))
			{
				dictionary.Add(item.Pid, item);
			}
			else
			{
				ULS.SendTraceTag(18637974u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit conflict on Pid={1} in dictionary.", "RankingModel.GetNameToManagedPropertiesWithCache", item.Pid);
			}
			if (!dictionary2.ContainsKey(item.Name))
			{
				dictionary2.Add(item.Name, item);
				continue;
			}
			ULS.SendTraceTag(18637975u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit conflict on managed property Pid={1} in dictionary.", "RankingModel.GetNameToManagedPropertiesWithCache", item.Pid);
		}
		ULS.SendTraceTag(9265312u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} retrieved managed properties for [managedPropertiesKey={1}] and cached in the entry.", "RankingModel.GetNameToManagedPropertiesWithCache", cacheKey);
		pidToManagedPropertiesCache.Update(cacheKey, dictionary, DateTime.Now.Ticks / 10000);
		nameToManagedPropertiesCache.Update(cacheKey, dictionary2, DateTime.Now.Ticks / 10000);
		return dictionary2;
	}

	internal Dictionary<int, ManagedPropertyInfo> GetPidToManagedPropertiesWithCache(string cacheKey, SchemaManager searchSchema)
	{
		CacheEntry<string, Dictionary<int, ManagedPropertyInfo>> cacheEntry = pidToManagedPropertiesCache.Get(cacheKey, DateTime.Now.Ticks / 10000);
		if (cacheEntry != null)
		{
			ULS.SendTraceTag(9265313u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit cached entry.", "RankingModel.GetPidToManagedPropertiesCached");
			return cacheEntry.Value;
		}
		Dictionary<int, ManagedPropertyInfo> dictionary = new Dictionary<int, ManagedPropertyInfo>();
		Dictionary<string, ManagedPropertyInfo> dictionary2 = new Dictionary<string, ManagedPropertyInfo>();
		ManagedPropertyInfoCollection managedPropertyInfoCollection = ((!IsTWSGetNonImplicitManagedPropertiesFlighted()) ? searchSchema.GetManagedPropertiesInternal() : searchSchema.GetManagedProperties(refinableManagedProperties: false));
		foreach (ManagedPropertyInfo item in managedPropertyInfoCollection)
		{
			if (!dictionary.ContainsKey(item.Pid))
			{
				dictionary.Add(item.Pid, item);
			}
			else
			{
				ULS.SendTraceTag(18637976u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit conflict on Pid={1} in dictionary.", "RankingModel.GetPidToManagedPropertiesWithCache", item.Pid);
			}
			if (!dictionary2.ContainsKey(item.Name))
			{
				dictionary2.Add(item.Name, item);
				continue;
			}
			ULS.SendTraceTag(18637977u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit conflict on managed property Pid={1} in dictionary.", "RankingModel.GetPidToManagedPropertiesWithCache", item.Pid);
		}
		ULS.SendTraceTag(9265314u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} retrieved managed properties for [managedPropertiesKey={1}] and cached in the entry.", "RankingModel.GetPidToManagedPropertiesCached", cacheKey);
		pidToManagedPropertiesCache.Update(cacheKey, dictionary, DateTime.Now.Ticks / 10000);
		nameToManagedPropertiesCache.Update(cacheKey, dictionary2, DateTime.Now.Ticks / 10000);
		return dictionary;
	}

	internal string RankingModelXmlWithId(Guid id)
	{
		ULS.SendTraceTag(9265315u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "RankingModel.RankingModelXmlWithId");
		XmlDocument rankingModelExternalDoc = (XmlDocument)rankingModelXmlDoc.Clone();
		XmlNode xmlNode = rankingModelExternalDoc.SelectSingleNode("//rm:RankingModel2Stage", NamespaceManager);
		xmlNode.Attributes["id"].Value = id.ToString();
		xmlNode.Attributes["name"].Value = name;
		xmlNode.Attributes["description"].Value = description;
		SchemaManager searchSchema = new SchemaManager(Parent.Ssa, new SearchObjectAccessChecker(), Parent.Owner);
		string cacheKey = string.Concat(Parent.Owner.SPSiteSubscriptionId, "@", Parent.Owner.SPSiteId);
		Dictionary<int, ManagedPropertyInfo> managedProperties = GetPidToManagedPropertiesWithCache(cacheKey, searchSchema);
		ForEachProperty(xmlNode, "pid", delegate(XmlAttribute attribute, XmlNode node, ManagedDataType[] allowedTypes, bool fSortableRequired, bool allowDocidAsManagedProperty)
		{
			string text = null;
			ManagedPropertyInfo value;
			if (allowDocidAsManagedProperty && attribute.Value.Equals("[docid]", StringComparison.OrdinalIgnoreCase))
			{
				text = "DocId";
			}
			else if (managedProperties.TryGetValue(int.Parse(attribute.Value), out value))
			{
				text = value.Name;
			}
			if (text != null)
			{
				node.Attributes.Remove(attribute);
				XmlAttribute xmlAttribute = rankingModelExternalDoc.CreateAttribute("propertyName");
				xmlAttribute.Value = text;
				node.Attributes.Append(xmlAttribute);
			}
			return false;
		});
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter writer = new StringWriter(stringBuilder);
		rankingModelExternalDoc.Save(writer);
		ULS.SendTraceTag(9265344u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "RankingModel.RankingModelXmlWithId");
		return stringBuilder.ToString();
	}

	public void MakeDefault()
	{
		ThrowIfDeleted();
		if (!isDefault)
		{
			RankingManager.MakeDefault(this);
			isDefault = true;
		}
	}

	public void Delete()
	{
		if (!IsCustomizable || isDefault)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.CannotBeDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.RankingModel_Name),
				id
			}));
		}
		ULS.SendTraceTag(1684878178u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "deleting");
		RankingManager.RankingModels.Remove(this);
		isDeleted = true;
	}

	public void Update()
	{
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878179u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "updating");
		if (isChanged)
		{
			RankingManager.UpdateRankingModel(this);
			isChanged = false;
		}
	}

	private void ThrowIfDeleted()
	{
		if (isDeleted)
		{
			ULS.SendTraceTag(1684878180u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Using deleted object");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.RankingModel_Name),
				id
			}));
		}
	}
}
