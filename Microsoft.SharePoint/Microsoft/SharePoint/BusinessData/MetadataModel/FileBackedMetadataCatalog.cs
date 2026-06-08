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

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003634 RID: 13876
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class FileBackedMetadataCatalog : MarshalByRefObject, IMetadataCatalog, IDisposable
	{
		// Token: 0x060203C7 RID: 132039 RVA: 0x00B2C00D File Offset: 0x00B2A20D
		public FileBackedMetadataCatalog()
		{
			this.Initialize();
		}

		// Token: 0x060203C8 RID: 132040 RVA: 0x00B2C040 File Offset: 0x00B2A240
		public FileBackedMetadataCatalog(SPWeb parentWeb)
			: this()
		{
			if (parentWeb.IsAppWeb)
			{
				this.AppInstance = SprocWrappers.GetAppInstanceById(parentWeb.Site.SqlSession, parentWeb.Site.ID, parentWeb.ParentWebId, parentWeb.AppInstanceId, Thread.CurrentThread.CurrentUICulture.LCID);
				this.AppWebId = parentWeb.ID;
			}
		}

		// Token: 0x1700A507 RID: 42247
		// (get) Token: 0x060203C9 RID: 132041 RVA: 0x00B2C0A3 File Offset: 0x00B2A2A3
		// (set) Token: 0x060203CA RID: 132042 RVA: 0x00B2C0AB File Offset: 0x00B2A2AB
		internal SPAppInstance AppInstance { get; private set; }

		// Token: 0x1700A508 RID: 42248
		// (get) Token: 0x060203CB RID: 132043 RVA: 0x00B2C0B4 File Offset: 0x00B2A2B4
		// (set) Token: 0x060203CC RID: 132044 RVA: 0x00B2C0BC File Offset: 0x00B2A2BC
		internal Guid AppWebId { get; private set; }

		// Token: 0x1700A509 RID: 42249
		// (get) Token: 0x060203CD RID: 132045 RVA: 0x00B2C0C5 File Offset: 0x00B2A2C5
		// (set) Token: 0x060203CE RID: 132046 RVA: 0x00B2C0CD File Offset: 0x00B2A2CD
		internal int AppBdcModelVersion { get; set; }

		// Token: 0x060203CF RID: 132047 RVA: 0x00B2C0D8 File Offset: 0x00B2A2D8
		~FileBackedMetadataCatalog()
		{
			this.Dispose(false);
		}

		// Token: 0x060203D0 RID: 132048 RVA: 0x00B2C108 File Offset: 0x00B2A308
		public void SubscribeOnPreGenerateProxyAssemblyBytes(OnPreGenerateProxyAssemblyBytes onPreGenerateProxyAssemblyBytesDelegate)
		{
			BdcEventBroker.Instance.SubscribeOnPreGenerateProxyAssembly(onPreGenerateProxyAssemblyBytesDelegate, this);
		}

		// Token: 0x060203D1 RID: 132049 RVA: 0x00B2C116 File Offset: 0x00B2A316
		public void SubscribeOnPostGenerateProxyAssemblyBytes(OnPostGenerateProxyAssemblyBytes onPostGenerateProxyAssemblyBytesDelegate)
		{
			BdcEventBroker.Instance.SubscribeOnPostGenerateProxyAssembly(onPostGenerateProxyAssemblyBytesDelegate, this);
		}

		// Token: 0x060203D2 RID: 132050 RVA: 0x00B2C124 File Offset: 0x00B2A324
		public IEntity GetEntity(string @namespace, string name)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("namespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			IDictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>> dictionary = null;
			this.entities.TryGetValue(@namespace, out dictionary);
			if (dictionary == null)
			{
				ULS.SendTraceTag(2471646U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Entity Namespace '{0}' was not found.", new object[] { @namespace }));
				throw new MetadataObjectNotFoundException(typeof(IEntity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNamespaceNotFound"), new object[] { @namespace }), ExceptionHelper.Instance);
			}
			if (!dictionary.ContainsKey(name))
			{
				ULS.SendTraceTag(2471647U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The requested Entity '{1}' under Namespace '{0}' was not found.", new object[] { @namespace, name }));
				throw new MetadataObjectNotFoundException(typeof(IEntity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNameSpaceAndNameNotFound"), new object[] { @namespace, name }), ExceptionHelper.Instance);
			}
			return this.GetEntity(dictionary[name]);
		}

		// Token: 0x060203D3 RID: 132051 RVA: 0x00B2C24F File Offset: 0x00B2A44F
		public ILobSystem GetLobSystem(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.lobSystems[name];
		}

		// Token: 0x060203D4 RID: 132052 RVA: 0x00B2C26C File Offset: 0x00B2A46C
		public INamedEntityDictionary GetEntities(string @namespace, string wildcardedName)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("namespace");
			}
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			Regex regex = new Regex(this.CreateWildcardedStringRegex(wildcardedName));
			NamedEntityDictionary namedEntityDictionary = new NamedEntityDictionary();
			IDictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>> dictionary = null;
			this.entities.TryGetValue(@namespace, out dictionary);
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>> keyValuePair in dictionary)
				{
					if (regex.IsMatch(keyValuePair.Key))
					{
						namedEntityDictionary.Set(keyValuePair.Key, this.GetEntity(keyValuePair.Value));
					}
				}
			}
			return namedEntityDictionary;
		}

		// Token: 0x060203D5 RID: 132053 RVA: 0x00B2C320 File Offset: 0x00B2A520
		public INamespacedEntityDictionaryDictionary GetEntities(string wildcardedName)
		{
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			Regex regex = new Regex(this.CreateWildcardedStringRegex(wildcardedName));
			NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
			foreach (KeyValuePair<string, IDictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>>> keyValuePair in this.entities)
			{
				foreach (KeyValuePair<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>> keyValuePair2 in keyValuePair.Value)
				{
					if (regex.Match(keyValuePair2.Key).Success)
					{
						INamedEntityDictionary namedEntityDictionary = null;
						namespacedEntityDictionaryDictionary.TryGetValue(keyValuePair.Key, out namedEntityDictionary);
						if (namedEntityDictionary == null)
						{
							namedEntityDictionary = new NamedEntityDictionary();
							namespacedEntityDictionaryDictionary.Set(keyValuePair.Key, namedEntityDictionary);
						}
						((NamedEntityDictionary)namedEntityDictionary).Set(keyValuePair2.Key, this.GetEntity(keyValuePair2.Value));
					}
				}
			}
			return namespacedEntityDictionaryDictionary;
		}

		// Token: 0x060203D6 RID: 132054 RVA: 0x00B2C430 File Offset: 0x00B2A630
		public INamedLobSystemDictionary GetLobSystems(string wildcardedName)
		{
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			Regex regex = new Regex(this.CreateWildcardedStringRegex(wildcardedName));
			NamedLobSystemDictionary namedLobSystemDictionary = new NamedLobSystemDictionary();
			foreach (KeyValuePair<string, ILobSystem> keyValuePair in this.lobSystems)
			{
				if (regex.Match(keyValuePair.Key).Success)
				{
					namedLobSystemDictionary.Set(keyValuePair.Key, keyValuePair.Value);
				}
			}
			return namedLobSystemDictionary;
		}

		// Token: 0x1700A50A RID: 42250
		// (get) Token: 0x060203D7 RID: 132055 RVA: 0x00B2C4C0 File Offset: 0x00B2A6C0
		public IRuntimeHelper Helper
		{
			get
			{
				return RuntimeHelper.Instance;
			}
		}

		// Token: 0x060203D8 RID: 132056 RVA: 0x00B2C4C8 File Offset: 0x00B2A6C8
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
			this.ImportPackage(xml, parseContext, packageContents);
			return parseContext.Errors;
		}

		// Token: 0x060203D9 RID: 132057 RVA: 0x00B2C548 File Offset: 0x00B2A748
		public string[] ImportPackage(string xml)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			ParseContext parseContext = new ParseContext();
			this.ImportPackage(xml, parseContext, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
			return parseContext.Errors;
		}

		// Token: 0x060203DA RID: 132058 RVA: 0x00B2C57C File Offset: 0x00B2A77C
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
				this.ImportPackage(memoryStream, context, packageContents);
			}
			finally
			{
				memoryStream.Close();
			}
		}

		// Token: 0x060203DB RID: 132059 RVA: 0x00B2C5D8 File Offset: 0x00B2A7D8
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
				this.ImportPackage(xmlTextReader, context, packageContents);
			}
			finally
			{
				if (xmlTextReader != null)
				{
					xmlTextReader.Close();
				}
			}
		}

		// Token: 0x060203DC RID: 132060 RVA: 0x00B2C654 File Offset: 0x00B2A854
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
				xmlReaderSettings.Schemas = FileBackedMetadataCatalog.metadataPackageSchemaSet;
			}
			else
			{
				xmlReaderSettings.Schemas = FileBackedMetadataCatalog.metadataResourcePackageSchemaSet;
			}
			XmlReader xmlReader = XmlReader.Create(reader, xmlReaderSettings);
			IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
			try
			{
				context.IsDirty = true;
				ULS.SendTraceTag(1987077477U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Import of package. ");
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					Model model = this.ReadXml(xmlReader, context, packageContents);
					this.AddModel(model, context);
					ULS.SendTraceTag(1987077478U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Import of package {0}. ", new object[] { model.Name });
				}
				else
				{
					this.MergeXml(xmlReader, context, packageContents);
					ULS.SendTraceTag(1987077495U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Merge of Resource file.");
				}
			}
			catch (XmlException ex)
			{
				this.models.Clear();
				this.entities.Clear();
				this.lobSystems.Clear();
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex.Message, ex.LineNumber, ex.LinePosition }), ex, context);
			}
			catch (XmlSchemaValidationException ex2)
			{
				this.models.Clear();
				this.entities.Clear();
				this.lobSystems.Clear();
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex2.Message, ex2.LineNumber, ex2.LinePosition }), ex2, context);
			}
			catch (PackageFormatException ex3)
			{
				this.models.Clear();
				this.entities.Clear();
				this.lobSystems.Clear();
				if (xmlLineInfo != null)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex3.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }), ex3.InnerException ?? ex3, context);
				}
				throw;
			}
			catch (Exception ex4)
			{
				this.models.Clear();
				this.entities.Clear();
				this.lobSystems.Clear();
				if (xmlLineInfo != null)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex4.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }), ex4, context);
				}
				throw new PackageFormatException(ex4.Message, ex4);
			}
			finally
			{
				xmlReader.Close();
			}
		}

		// Token: 0x060203DD RID: 132061 RVA: 0x00B2C9FC File Offset: 0x00B2ABFC
		private void CheckRevertToSelfAuth(Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem lobSystem)
		{
			INamedLobSystemInstanceDictionary lobSystemInstances = lobSystem.GetLobSystemInstances();
			foreach (ILobSystemInstance lobSystemInstance in lobSystemInstances.Values)
			{
				INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
				if (properties != null && properties.ContainsKey("AuthenticationMode"))
				{
					string text = properties["AuthenticationMode"] as string;
					if (DbAuthenticationMode.RevertToSelf == (DbAuthenticationMode)Enum.Parse(typeof(DbAuthenticationMode), text.Trim()))
					{
						ULS.SendTraceTag(537780511U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "RevertToSelf is not allowed.");
						throw new InvalidMetadataPropertyException("RevertToSelf is not allowed.");
					}
				}
			}
		}

		// Token: 0x060203DE RID: 132062 RVA: 0x00B2CBD4 File Offset: 0x00B2ADD4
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
			return ModelParser.ReadXml<Model, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem>(xmlReader, parseContext, packageContents, delegate(string name, bool isCached)
			{
				Model model2 = new Model(name);
				BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(model2.GetType(), model2, parseContext, this);
				return model2;
			}, delegate(Model model)
			{
				MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, parseContext, false, new HybridDictionary());
				MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, false, new HybridDictionary(), model.Name, typeof(Model));
				AccessControlListParser.ReadXml(xmlReader, parseContext, (packageContents & PackageContents.Permissions) != PackageContents.Permissions);
			}, delegate(Model unused)
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem lobSystem = Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem.ReadXml(xmlReader, parseContext, packageContents, this);
					this.CheckRevertToSelfAuth(lobSystem);
					this.AddLobSystem(lobSystem, parseContext);
					BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(lobSystem.GetType(), lobSystem, parseContext, this);
					return lobSystem;
				}
				throw new InvalidProgramException();
			});
		}

		// Token: 0x060203DF RID: 132063 RVA: 0x00B2CD58 File Offset: 0x00B2AF58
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
			ModelParser.MergeXml<Model, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem>(xmlReader, parseContext, packageContents, (string name) => new Model(""), delegate(Model model)
			{
				MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, parseContext, false, new HybridDictionary());
				MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, false, new HybridDictionary(), model.Name, typeof(Model));
				AccessControlListParser.ReadXml(xmlReader, parseContext, (packageContents & PackageContents.Permissions) != PackageContents.Permissions);
			}, delegate(Model unused)
			{
				if ((packageContents & PackageContents.Model) != PackageContents.Model)
				{
					Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem lobSystem = Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem.MergeXml(xmlReader, parseContext, packageContents, this);
					this.CheckRevertToSelfAuth(lobSystem);
					return lobSystem;
				}
				throw new InvalidProgramException();
			});
		}

		// Token: 0x060203E0 RID: 132064 RVA: 0x00B2CE20 File Offset: 0x00B2B020
		private void AddModel(Model model, ParseContext parseContext)
		{
			if (this.models.ContainsKey(model.Name))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_ModelLoaded"), new object[] { model.Name }), parseContext);
			}
			this.models[model.Name] = model;
		}

		// Token: 0x060203E1 RID: 132065 RVA: 0x00B2CE84 File Offset: 0x00B2B084
		private void AddLobSystem(Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem lobSystem, ParseContext parseContext)
		{
			ILobSystem lobSystem2 = null;
			this.lobSystems.TryGetValue(lobSystem.Name, out lobSystem2);
			if (lobSystem2 == null)
			{
				this.lobSystems.Set(lobSystem.Name, lobSystem);
			}
			else
			{
				bool flag = false;
				if (lobSystem.GetProperties().Count == lobSystem2.GetProperties().Count)
				{
					flag = true;
					foreach (KeyValuePair<string, object> keyValuePair in lobSystem.GetProperties())
					{
						object obj = null;
						lobSystem2.GetProperties().TryGetValue(keyValuePair.Key, out obj);
						if (obj != null && !obj.Equals(keyValuePair.Value))
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag || !lobSystem2.ConnectionManagerType.TypeHandle.Equals(lobSystem.ConnectionManagerType.TypeHandle) || !lobSystem2.SystemUtilityType.TypeHandle.Equals(lobSystem.SystemUtilityType.TypeHandle))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_Collision"), new object[] { lobSystem.Name }), parseContext);
				}
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_AlreadyLoaded"), new object[] { lobSystem.Name }));
			}
			this.MergeEntities(lobSystem2, lobSystem, parseContext);
		}

		// Token: 0x060203E2 RID: 132066 RVA: 0x00B2D000 File Offset: 0x00B2B200
		private void MergeEntities(ILobSystem old, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem newLobSystem, ParseContext parseContext)
		{
			Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem lobSystem = old as Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem;
			if (old != null && lobSystem == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_CannotMerge2"), new object[]
				{
					newLobSystem.Name,
					newLobSystem.GetType().FullName,
					lobSystem.GetType().FullName
				}), parseContext);
			}
			foreach (IEntity entity in newLobSystem.GetEntities())
			{
				Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity entity2 = (Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity)entity;
				if (entity2 != null)
				{
					if (lobSystem != null)
					{
						lobSystem.AddDataClass(entity2);
						if (!lobSystem.AddEntity(entity2))
						{
							parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_SkipEntity"), new object[]
							{
								entity2.Namespace,
								entity2.Name,
								entity2.Version,
								entity2.GetLobSystem().Name
							}));
						}
						entity2.SetLobSystem(lobSystem);
					}
					this.AddEntity(entity2, parseContext);
				}
				else
				{
					parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_IgnoreEntity"), new object[]
					{
						entity2.Namespace,
						entity2.Name,
						entity2.Version,
						entity2.GetLobSystem().Name,
						typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity).FullName
					}));
				}
			}
		}

		// Token: 0x060203E3 RID: 132067 RVA: 0x00B2D1A0 File Offset: 0x00B2B3A0
		private void AddEntity(Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity entity, ParseContext parseContext)
		{
			IDictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>> dictionary = null;
			this.entities.TryGetValue(entity.Namespace, out dictionary);
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>>(1);
				dictionary[entity.Name] = new Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>(entity, null);
				this.entities[entity.Namespace] = dictionary;
				return;
			}
			if (!dictionary.ContainsKey(entity.Name))
			{
				dictionary[entity.Name] = new Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>(entity, null);
				return;
			}
			Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>> pair = dictionary[entity.Name];
			Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity entity2;
			if (pair.First != null)
			{
				if (!(pair.First.Version == entity.Version))
				{
					SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity> sortedDictionary = new SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>(VersionComparer.Instance);
					sortedDictionary[entity.Version] = entity;
					sortedDictionary[pair.First.Version] = pair.First;
					dictionary[entity.Name] = new Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>(null, sortedDictionary);
					return;
				}
				entity2 = pair.First;
			}
			else
			{
				if (!pair.Second.ContainsKey(entity.Version))
				{
					pair.Second[entity.Version] = entity;
					return;
				}
				entity2 = pair.Second[entity.Version];
			}
			this.HandleEntityCollision(entity, entity2, parseContext);
		}

		// Token: 0x060203E4 RID: 132068 RVA: 0x00B2D2E0 File Offset: 0x00B2B4E0
		private void HandleEntityCollision(Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity entity, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity collidingEntity, ParseContext parseContext)
		{
			if (collidingEntity.GetLobSystem().Name.Equals(entity.GetLobSystem().Name))
			{
				parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_EntityCollision"), new object[] { entity.Namespace, entity.Name, entity.Version }));
				return;
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_EntityCollision2"), new object[]
			{
				collidingEntity.GetLobSystem().Name,
				entity.Namespace,
				entity.Name,
				entity.Version,
				entity.GetLobSystem().Name
			}), parseContext);
		}

		// Token: 0x060203E5 RID: 132069 RVA: 0x00B2D3AB File Offset: 0x00B2B5AB
		private void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				this.disposed = true;
				if (disposing)
				{
					BdcEventBroker.Instance.ReleaseEventsForScope(this);
					GC.SuppressFinalize(this);
				}
			}
		}

		// Token: 0x060203E6 RID: 132070 RVA: 0x00B2D3D0 File Offset: 0x00B2B5D0
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060203E7 RID: 132071 RVA: 0x00B2D42C File Offset: 0x00B2B62C
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private void Initialize()
		{
			FileBackedMetadataCatalog.metadataPackageSchemaSet = new XmlSchemaSet();
			FileBackedMetadataCatalog.metadataResourcePackageSchemaSet = new XmlSchemaSet();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
				FileBackedMetadataCatalog.metadataPackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog", Path.Combine(versionedGenericSetupPath, "BDCMetadata.xsd"));
				FileBackedMetadataCatalog.metadataResourcePackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources", Path.Combine(versionedGenericSetupPath, "BDCMetadataResource.xsd"));
			});
			this.loadController = new LoadController(PersistedLoadControllerThrottleData.Instance);
		}

		// Token: 0x060203E8 RID: 132072 RVA: 0x00B2D480 File Offset: 0x00B2B680
		private Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity GetEntity(Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>> entitySortedDictionaryUnion)
		{
			Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity first = entitySortedDictionaryUnion.First;
			if (first != null)
			{
				return first;
			}
			SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity> second = entitySortedDictionaryUnion.Second;
			if (second == null)
			{
				throw new InvalidProgramException();
			}
			IEnumerator<Version> enumerator = second.Keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return second[enumerator.Current];
			}
			throw new InvalidProgramException();
		}

		// Token: 0x060203E9 RID: 132073 RVA: 0x00B2D4D8 File Offset: 0x00B2B6D8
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
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_WildcardStringEndsWithEscape"), new object[] { clientString }), "clientString");
					}
					if (clientString[i + 1] == '\\')
					{
						stringBuilder.Append('\\');
						stringBuilder.Append('\\');
						i++;
					}
					else
					{
						if (clientString[i + 1] != '*')
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_WildcardStringBadEscape"), new object[] { clientString }), "clientString");
						}
						stringBuilder.Append("\\*");
						i++;
					}
				}
				else if (clientString[i] == '*')
				{
					stringBuilder.Append('.');
					stringBuilder.Append('*');
					stringBuilder.Append('?');
					if (i + 1 < clientString.Length && clientString[i + 1] == '*')
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FileBackedMetadataCatalog_SequentialWildcards"), new object[] { clientString }), "clientString");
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

		// Token: 0x060203EA RID: 132074 RVA: 0x00B2D707 File Offset: 0x00B2B907
		public IExecutionContext CreateExecutionContext()
		{
			return new Microsoft.SharePoint.BusinessData.Runtime.ExecutionContext();
		}

		// Token: 0x1700A50B RID: 42251
		// (get) Token: 0x060203EB RID: 132075 RVA: 0x00B2D70E File Offset: 0x00B2B90E
		public IExecutionContext CurrentExecutionContext
		{
			get
			{
				return Microsoft.SharePoint.BusinessData.Runtime.ExecutionContext.Current;
			}
		}

		// Token: 0x060203EC RID: 132076 RVA: 0x00B2D715 File Offset: 0x00B2B915
		public ILoadController GetLoadController()
		{
			return this.loadController;
		}

		// Token: 0x0401A55B RID: 107867
		private const string RegKeyValueOfficeClientPath = "Path";

		// Token: 0x0401A55C RID: 107868
		private const string BdcMetadataSchemaFile = "BDCMetadata.xsd";

		// Token: 0x0401A55D RID: 107869
		private const string BdcMetadataResourceSchemaFile = "BDCMetadataResource.xsd";

		// Token: 0x0401A55E RID: 107870
		private static XmlSchemaSet metadataPackageSchemaSet;

		// Token: 0x0401A55F RID: 107871
		private static XmlSchemaSet metadataResourcePackageSchemaSet;

		// Token: 0x0401A560 RID: 107872
		private bool disposed;

		// Token: 0x0401A561 RID: 107873
		private IDictionary<string, IDictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>>> entities = new Dictionary<string, IDictionary<string, Pair<Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity, SortedDictionary<Version, Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.Entity>>>>();

		// Token: 0x0401A562 RID: 107874
		private NamedLobSystemDictionary lobSystems = new NamedLobSystemDictionary();

		// Token: 0x0401A563 RID: 107875
		private IDictionary<string, Model> models = new Dictionary<string, Model>(5);

		// Token: 0x0401A564 RID: 107876
		private ILoadController loadController;
	}
}
