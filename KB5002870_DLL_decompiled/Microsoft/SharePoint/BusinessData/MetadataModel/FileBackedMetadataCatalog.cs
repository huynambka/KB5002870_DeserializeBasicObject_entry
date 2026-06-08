using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FileBackedMetadataCatalog : MarshalByRefObject, IMetadataCatalog, IDisposable
{
	private const string RegKeyValueOfficeClientPath = "Path";

	private const string BdcMetadataSchemaFile = "BDCMetadata.xsd";

	private const string BdcMetadataResourceSchemaFile = "BDCMetadataResource.xsd";

	private static XmlSchemaSet metadataPackageSchemaSet;

	private static XmlSchemaSet metadataResourcePackageSchemaSet;

	private bool disposed;

	private IDictionary<string, IDictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>>> entities = new Dictionary<string, IDictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>>>();

	private NamedLobSystemDictionary lobSystems = new NamedLobSystemDictionary();

	private IDictionary<string, Model> models = new Dictionary<string, Model>(5);

	private ILoadController loadController;

	internal SPAppInstance AppInstance { get; private set; }

	internal Guid AppWebId { get; private set; }

	internal int AppBdcModelVersion { get; set; }

	public IRuntimeHelper Helper => (IRuntimeHelper)(object)RuntimeHelper.Instance;

	public IExecutionContext CurrentExecutionContext => (IExecutionContext)(object)Microsoft.SharePoint.BusinessData.Runtime.ExecutionContext.Current;

	public FileBackedMetadataCatalog()
	{
		Initialize();
	}

	public FileBackedMetadataCatalog(SPWeb parentWeb)
		: this()
	{
		if (parentWeb.IsAppWeb)
		{
			AppInstance = SprocWrappers.GetAppInstanceById(parentWeb.Site.SqlSession, parentWeb.Site.ID, parentWeb.ParentWebId, parentWeb.AppInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
			AppWebId = parentWeb.ID;
		}
	}

	~FileBackedMetadataCatalog()
	{
		Dispose(disposing: false);
	}

	public void SubscribeOnPreGenerateProxyAssemblyBytes(OnPreGenerateProxyAssemblyBytes onPreGenerateProxyAssemblyBytesDelegate)
	{
		BdcEventBroker.Instance.SubscribeOnPreGenerateProxyAssembly(onPreGenerateProxyAssemblyBytesDelegate, this);
	}

	public void SubscribeOnPostGenerateProxyAssemblyBytes(OnPostGenerateProxyAssemblyBytes onPostGenerateProxyAssemblyBytesDelegate)
	{
		BdcEventBroker.Instance.SubscribeOnPostGenerateProxyAssembly(onPostGenerateProxyAssemblyBytesDelegate, this);
	}

	public IEntity GetEntity(string @namespace, string name)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (@namespace == null)
		{
			throw new ArgumentNullException("namespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		IDictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>> value = null;
		entities.TryGetValue(@namespace, out value);
		if (value == null)
		{
			ULS.SendTraceTag(2471646u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Entity Namespace '{0}' was not found.", new object[1] { @namespace }));
			throw new MetadataObjectNotFoundException(typeof(IEntity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNamespaceNotFound"), new object[1] { @namespace }), ExceptionHelper.Instance);
		}
		if (!value.ContainsKey(name))
		{
			ULS.SendTraceTag(2471647u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The requested Entity '{1}' under Namespace '{0}' was not found.", new object[2] { @namespace, name }));
			throw new MetadataObjectNotFoundException(typeof(IEntity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNameSpaceAndNameNotFound"), new object[2] { @namespace, name }), ExceptionHelper.Instance);
		}
		return (IEntity)(object)GetEntity(value[name]);
	}

	public ILobSystem GetLobSystem(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		return lobSystems[name];
	}

	public INamedEntityDictionary GetEntities(string @namespace, string wildcardedName)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (@namespace == null)
		{
			throw new ArgumentNullException("namespace");
		}
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		Regex regex = new Regex(CreateWildcardedStringRegex(wildcardedName));
		NamedEntityDictionary namedEntityDictionary = new NamedEntityDictionary();
		IDictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>> value = null;
		entities.TryGetValue(@namespace, out value);
		if (value != null)
		{
			foreach (KeyValuePair<string, Pair<Entity, SortedDictionary<Version, Entity>>> item in value)
			{
				if (regex.IsMatch(item.Key))
				{
					namedEntityDictionary.Set(item.Key, (IEntity)(object)GetEntity(item.Value));
				}
			}
		}
		return (INamedEntityDictionary)(object)namedEntityDictionary;
	}

	public INamespacedEntityDictionaryDictionary GetEntities(string wildcardedName)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		Regex regex = new Regex(CreateWildcardedStringRegex(wildcardedName));
		NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
		foreach (KeyValuePair<string, IDictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>>> entity in entities)
		{
			foreach (KeyValuePair<string, Pair<Entity, SortedDictionary<Version, Entity>>> item in entity.Value)
			{
				if (regex.Match(item.Key).Success)
				{
					INamedEntityDictionary value = null;
					namespacedEntityDictionaryDictionary.TryGetValue(entity.Key, out value);
					if (value == null)
					{
						value = (INamedEntityDictionary)(object)new NamedEntityDictionary();
						namespacedEntityDictionaryDictionary.Set(entity.Key, value);
					}
					((NamedEntityDictionary)(object)value).Set(item.Key, (IEntity)(object)GetEntity(item.Value));
				}
			}
		}
		return (INamespacedEntityDictionaryDictionary)(object)namespacedEntityDictionaryDictionary;
	}

	public INamedLobSystemDictionary GetLobSystems(string wildcardedName)
	{
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		Regex regex = new Regex(CreateWildcardedStringRegex(wildcardedName));
		NamedLobSystemDictionary namedLobSystemDictionary = new NamedLobSystemDictionary();
		foreach (KeyValuePair<string, ILobSystem> lobSystem in lobSystems)
		{
			if (regex.Match(lobSystem.Key).Success)
			{
				namedLobSystemDictionary.Set(lobSystem.Key, lobSystem.Value);
			}
		}
		return (INamedLobSystemDictionary)(object)namedLobSystemDictionary;
	}

	public string[] ImportPackage(string xml, bool loadModel, bool loadLocalizedNames, bool loadPermissions, bool loadProperties, bool loadInlineProxy)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (!loadModel && !loadLocalizedNames && !loadPermissions && !loadProperties && !loadInlineProxy)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_NoPackageContentFlags"));
		}
		PackageContents packageContents = PackageContents.None;
		if (loadModel)
		{
			packageContents |= PackageContents.Model;
		}
		if (loadLocalizedNames)
		{
			packageContents |= PackageContents.LocalizedNames;
		}
		if (loadPermissions)
		{
			packageContents |= PackageContents.Permissions;
		}
		if (loadProperties)
		{
			packageContents |= PackageContents.Properties;
		}
		if (loadInlineProxy)
		{
			packageContents |= PackageContents.InlineProxies;
		}
		ParseContext parseContext = new ParseContext();
		ImportPackage(xml, parseContext, packageContents);
		return parseContext.Errors;
	}

	public string[] ImportPackage(string xml)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		ParseContext parseContext = new ParseContext();
		ImportPackage(xml, parseContext, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
		return parseContext.Errors;
	}

	public void ImportPackage(string xml, ParseContext context, PackageContents packageContents)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		MemoryStream memoryStream = new MemoryStream(Encoding.Unicode.GetBytes(xml));
		try
		{
			ImportPackage(memoryStream, context, packageContents);
		}
		finally
		{
			memoryStream.Close();
		}
	}

	public void ImportPackage(Stream stream, ParseContext context, PackageContents packageContents)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.IsDirty)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_ContextDirty"));
		}
		XmlTextReader xmlTextReader = null;
		try
		{
			xmlTextReader = new XmlTextReader(stream);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			ImportPackage(xmlTextReader, context, packageContents);
		}
		finally
		{
			xmlTextReader?.Close();
		}
	}

	public void ImportPackage(XmlReader reader, ParseContext context, PackageContents packageContents)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.IsDirty)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_ContextDirty"));
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlReaderSettings.Schemas = metadataPackageSchemaSet;
		}
		else
		{
			xmlReaderSettings.Schemas = metadataResourcePackageSchemaSet;
		}
		XmlReader xmlReader = XmlReader.Create(reader, xmlReaderSettings);
		IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
		try
		{
			Model model = null;
			context.IsDirty = true;
			ULS.SendTraceTag(1987077477u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Import of package. ");
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				model = ReadXml(xmlReader, context, packageContents);
				AddModel(model, context);
				ULS.SendTraceTag(1987077478u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Import of package {0}. ", model.Name);
			}
			else
			{
				MergeXml(xmlReader, context, packageContents);
				ULS.SendTraceTag(1987077495u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Merge of Resource file.");
			}
		}
		catch (XmlException ex)
		{
			models.Clear();
			entities.Clear();
			lobSystems.Clear();
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex.Message, ex.LineNumber, ex.LinePosition }), ex, context);
		}
		catch (XmlSchemaValidationException ex2)
		{
			models.Clear();
			entities.Clear();
			lobSystems.Clear();
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex2.Message, ex2.LineNumber, ex2.LinePosition }), ex2, context);
		}
		catch (PackageFormatException ex3)
		{
			models.Clear();
			entities.Clear();
			lobSystems.Clear();
			if (xmlLineInfo != null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex3.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }), ex3.InnerException ?? ex3, context);
			}
			throw;
		}
		catch (Exception ex4)
		{
			models.Clear();
			entities.Clear();
			lobSystems.Clear();
			if (xmlLineInfo != null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex4.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }), ex4, context);
			}
			throw new PackageFormatException(ex4.Message, ex4);
		}
		finally
		{
			xmlReader.Close();
		}
	}

	private void CheckRevertToSelfAuth(LobSystem lobSystem)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		INamedLobSystemInstanceDictionary lobSystemInstances = lobSystem.GetLobSystemInstances();
		foreach (ILobSystemInstance value in ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).Values)
		{
			INamedPropertyDictionary properties = ((IMetadataObject)value).GetProperties();
			if (properties != null && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("AuthenticationMode"))
			{
				string text = ((IReadOnlyDictionary<string, object>)(object)properties)["AuthenticationMode"] as string;
				if (DbAuthenticationMode.RevertToSelf == (DbAuthenticationMode)Enum.Parse(typeof(DbAuthenticationMode), text.Trim()))
				{
					ULS.SendTraceTag(537780511u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
					throw new InvalidMetadataPropertyException("RevertToSelf is not allowed.");
				}
			}
		}
	}

	internal Model ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return ModelParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, bool isCached)
		{
			Model model = new Model(name);
			BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(model.GetType(), model, parseContext, this);
			return model;
		}, delegate(Model model)
		{
			MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, parseContext, commit: false, new HybridDictionary());
			MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, commit: false, new HybridDictionary(), model.Name, typeof(Model));
			AccessControlListParser.ReadXml(xmlReader, parseContext, (packageContents & PackageContents.Permissions) != PackageContents.Permissions);
		}, delegate
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				LobSystem lobSystem = LobSystem.ReadXml(xmlReader, parseContext, packageContents, (IMetadataCatalog)(object)this);
				CheckRevertToSelfAuth(lobSystem);
				AddLobSystem(lobSystem, parseContext);
				BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(lobSystem.GetType(), lobSystem, parseContext, this);
				return lobSystem;
			}
			throw new InvalidProgramException();
		});
	}

	internal void MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		ModelParser.MergeXml(xmlReader, parseContext, packageContents, (string name) => new Model(""), delegate(Model model)
		{
			MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, parseContext, commit: false, new HybridDictionary());
			MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, commit: false, new HybridDictionary(), model.Name, typeof(Model));
			AccessControlListParser.ReadXml(xmlReader, parseContext, (packageContents & PackageContents.Permissions) != PackageContents.Permissions);
		}, delegate
		{
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				LobSystem lobSystem = LobSystem.MergeXml(xmlReader, parseContext, packageContents, (IMetadataCatalog)(object)this);
				CheckRevertToSelfAuth(lobSystem);
				return lobSystem;
			}
			throw new InvalidProgramException();
		});
	}

	private void AddModel(Model model, ParseContext parseContext)
	{
		if (models.ContainsKey(model.Name))
		{
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_ModelLoaded"), new object[1] { model.Name }), parseContext);
		}
		models[model.Name] = model;
	}

	private void AddLobSystem(LobSystem lobSystem, ParseContext parseContext)
	{
		ILobSystem value = null;
		lobSystems.TryGetValue(lobSystem.Name, out value);
		if (value == null)
		{
			lobSystems.Set(lobSystem.Name, (ILobSystem)(object)lobSystem);
		}
		else
		{
			bool flag = false;
			if (((IReadOnlyCollection<KeyValuePair<string, object>>)(object)lobSystem.GetProperties()).Count == ((IReadOnlyCollection<KeyValuePair<string, object>>)(object)((IMetadataObject)value).GetProperties()).Count)
			{
				flag = true;
				foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)lobSystem.GetProperties())
				{
					object obj = null;
					((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)value).GetProperties()).TryGetValue(item.Key, ref obj);
					if (obj != null && !obj.Equals(item.Value))
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag || !((ILobSystemStruct)value).ConnectionManagerType.TypeHandle.Equals(lobSystem.ConnectionManagerType.TypeHandle) || !((ILobSystemStruct)value).SystemUtilityType.TypeHandle.Equals(lobSystem.SystemUtilityType.TypeHandle))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_Collision"), new object[1] { lobSystem.Name }), parseContext);
			}
			parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_AlreadyLoaded"), new object[1] { lobSystem.Name }));
		}
		MergeEntities(value, lobSystem, parseContext);
	}

	private void MergeEntities(ILobSystem old, LobSystem newLobSystem, ParseContext parseContext)
	{
		LobSystem lobSystem = old as LobSystem;
		if (old != null && lobSystem == null)
		{
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_CannotMerge2"), new object[3]
			{
				newLobSystem.Name,
				newLobSystem.GetType().FullName,
				lobSystem.GetType().FullName
			}), parseContext);
		}
		foreach (Entity item in (IEnumerable<IEntity>)newLobSystem.GetEntities())
		{
			if (item != null)
			{
				if (lobSystem != null)
				{
					lobSystem.AddDataClass(item);
					if (!lobSystem.AddEntity(item))
					{
						parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_SkipEntity"), item.Namespace, item.Name, item.Version, ((IMetadataStruct)item.GetLobSystem()).Name));
					}
					item.SetLobSystem(lobSystem);
				}
				AddEntity(item, parseContext);
			}
			else
			{
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_IgnoreEntity"), item.Namespace, item.Name, item.Version, ((IMetadataStruct)item.GetLobSystem()).Name, typeof(Entity).FullName));
			}
		}
	}

	private void AddEntity(Entity entity, ParseContext parseContext)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>> value = null;
		entities.TryGetValue(entity.Namespace, out value);
		if (value == null)
		{
			value = new Dictionary<string, Pair<Entity, SortedDictionary<Version, Entity>>>(1);
			value[entity.Name] = new Pair<Entity, SortedDictionary<Version, Entity>>(entity, (SortedDictionary<Version, Entity>)null);
			entities[entity.Namespace] = value;
			return;
		}
		if (!value.ContainsKey(entity.Name))
		{
			value[entity.Name] = new Pair<Entity, SortedDictionary<Version, Entity>>(entity, (SortedDictionary<Version, Entity>)null);
			return;
		}
		Entity entity2 = null;
		Pair<Entity, SortedDictionary<Version, Entity>> val = value[entity.Name];
		if (val.First != null)
		{
			if (!(val.First.Version == entity.Version))
			{
				SortedDictionary<Version, Entity> sortedDictionary = new SortedDictionary<Version, Entity>(VersionComparer.Instance);
				sortedDictionary[entity.Version] = entity;
				sortedDictionary[val.First.Version] = val.First;
				value[entity.Name] = new Pair<Entity, SortedDictionary<Version, Entity>>((Entity)null, sortedDictionary);
				return;
			}
			entity2 = val.First;
		}
		else
		{
			if (!val.Second.ContainsKey(entity.Version))
			{
				val.Second[entity.Version] = entity;
				return;
			}
			entity2 = val.Second[entity.Version];
		}
		HandleEntityCollision(entity, entity2, parseContext);
	}

	private void HandleEntityCollision(Entity entity, Entity collidingEntity, ParseContext parseContext)
	{
		if (((IMetadataStruct)collidingEntity.GetLobSystem()).Name.Equals(((IMetadataStruct)entity.GetLobSystem()).Name))
		{
			parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_EntityCollision"), new object[3] { entity.Namespace, entity.Name, entity.Version }));
			return;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_EntityCollision2"), ((IMetadataStruct)collidingEntity.GetLobSystem()).Name, entity.Namespace, entity.Name, entity.Version, ((IMetadataStruct)entity.GetLobSystem()).Name), parseContext);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			disposed = true;
			if (disposing)
			{
				BdcEventBroker.Instance.ReleaseEventsForScope(this);
				GC.SuppressFinalize(this);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	private void Initialize()
	{
		metadataPackageSchemaSet = new XmlSchemaSet();
		metadataResourcePackageSchemaSet = new XmlSchemaSet();
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
			metadataPackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog", Path.Combine(versionedGenericSetupPath, "BDCMetadata.xsd"));
			metadataResourcePackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources", Path.Combine(versionedGenericSetupPath, "BDCMetadataResource.xsd"));
		});
		loadController = (ILoadController)(object)new LoadController(PersistedLoadControllerThrottleData.Instance);
	}

	private Entity GetEntity(Pair<Entity, SortedDictionary<Version, Entity>> entitySortedDictionaryUnion)
	{
		Entity first = entitySortedDictionaryUnion.First;
		if (first != null)
		{
			return first;
		}
		SortedDictionary<Version, Entity> second = entitySortedDictionaryUnion.Second;
		if (second != null)
		{
			IEnumerator<Version> enumerator = second.Keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return second[enumerator.Current];
			}
			throw new InvalidProgramException();
		}
		throw new InvalidProgramException();
	}

	private string CreateWildcardedStringRegex(string clientString)
	{
		StringBuilder stringBuilder = new StringBuilder(clientString.Length + 2);
		stringBuilder.Append('^');
		for (int i = 0; i < clientString.Length; i++)
		{
			if (clientString[i] == '\\')
			{
				if (i + 1 >= clientString.Length)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_WildcardStringEndsWithEscape"), new object[1] { clientString }), "clientString");
				}
				if (clientString[i + 1] == '\\')
				{
					stringBuilder.Append('\\');
					stringBuilder.Append('\\');
					i++;
					continue;
				}
				if (clientString[i + 1] != '*')
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_WildcardStringBadEscape"), new object[1] { clientString }), "clientString");
				}
				stringBuilder.Append("\\*");
				i++;
			}
			else if (clientString[i] == '*')
			{
				stringBuilder.Append('.');
				stringBuilder.Append('*');
				stringBuilder.Append('?');
				if (i + 1 < clientString.Length && clientString[i + 1] == '*')
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_SequentialWildcards"), new object[1] { clientString }), "clientString");
				}
			}
			else if (clientString[i] == '.' || clientString[i] == '$' || clientString[i] == '^' || clientString[i] == '{' || clientString[i] == '}' || clientString[i] == '[' || clientString[i] == '(' || clientString[i] == '|' || clientString[i] == ')' || clientString[i] == '*' || clientString[i] == '+' || clientString[i] == '?')
			{
				stringBuilder.Append('\\');
				stringBuilder.Append(clientString[i]);
			}
			else
			{
				stringBuilder.Append(clientString[i]);
			}
		}
		stringBuilder.Append('$');
		return stringBuilder.ToString();
	}

	public IExecutionContext CreateExecutionContext()
	{
		return (IExecutionContext)(object)new Microsoft.SharePoint.BusinessData.Runtime.ExecutionContext();
	}

	public ILoadController GetLoadController()
	{
		return loadController;
	}
}
