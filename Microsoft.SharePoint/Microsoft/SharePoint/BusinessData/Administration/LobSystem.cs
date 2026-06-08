using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D9 RID: 13785
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LobSystem : IndividuallySecurableMetadataObject
	{
		// Token: 0x060200D3 RID: 131283 RVA: 0x00B1A239 File Offset: 0x00B18439
		internal LobSystem(uint id, string name, bool isCached, int version, SystemType systemType, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.SystemType = systemType;
			this.entityCollection = new EntityCollection(this, false, metadataCatalog);
			this.lobSystemInstanceCollection = new LobSystemInstanceCollection(this, metadataCatalog);
		}

		// Token: 0x060200D4 RID: 131284 RVA: 0x00B1A26D File Offset: 0x00B1846D
		public int GetEntityCount()
		{
			return this.MetadataCatalog.ServiceApplicationProxy.GetEntityCount(base.Id, this.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A47A RID: 42106
		// (get) Token: 0x060200D5 RID: 131285 RVA: 0x00B1A290 File Offset: 0x00B18490
		// (set) Token: 0x060200D6 RID: 131286 RVA: 0x00B1A298 File Offset: 0x00B18498
		public SystemType SystemType
		{
			get
			{
				return this.systemType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(SystemType), value))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_BadType"), "value");
				}
				this.systemType = value;
			}
		}

		// Token: 0x1700A47B RID: 42107
		// (get) Token: 0x060200D7 RID: 131287 RVA: 0x00B1A2D4 File Offset: 0x00B184D4
		internal Type SystemUtilityType
		{
			get
			{
				Type type;
				try
				{
					type = Type.GetType(this.MetadataCatalog.ServiceApplicationProxy.GetSystemUtilityTypeNameForLobSystem((LobSystemStruct)this.CreateStruct()), true);
				}
				catch (TypeLoadException)
				{
					throw new InvalidMetadataPropertyException("SystemUtilityTypeName", base.Name, base.GetType());
				}
				catch (FileNotFoundException)
				{
					throw new InvalidMetadataPropertyException("SystemUtilityTypeName", base.Name, base.GetType());
				}
				catch (FileLoadException)
				{
					throw new InvalidMetadataPropertyException("SystemUtilityTypeName", base.Name, base.GetType());
				}
				return type;
			}
		}

		// Token: 0x1700A47C RID: 42108
		// (get) Token: 0x060200D8 RID: 131288 RVA: 0x00B1A378 File Offset: 0x00B18578
		public EntityCollection Entities
		{
			get
			{
				return this.entityCollection;
			}
		}

		// Token: 0x1700A47D RID: 42109
		// (get) Token: 0x060200D9 RID: 131289 RVA: 0x00B1A380 File Offset: 0x00B18580
		public LobSystemInstanceCollection LobSystemInstances
		{
			get
			{
				return this.lobSystemInstanceCollection;
			}
		}

		// Token: 0x1700A47E RID: 42110
		// (get) Token: 0x060200DA RID: 131290 RVA: 0x00B1A388 File Offset: 0x00B18588
		public IList<AdministrableProperty> GetConfigurableProperties
		{
			get
			{
				if (this.administrableProperties == null)
				{
					PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
					permissionSet.Assert();
					try
					{
						try
						{
							object obj = Activator.CreateInstance(this.SystemUtilityType, true);
							IAdministrableSystem administrableSystem = obj as IAdministrableSystem;
							if (administrableSystem != null)
							{
								this.administrableProperties = administrableSystem.AdministrableLobSystemProperties;
							}
							if (this.administrableProperties == null)
							{
								this.administrableProperties = new List<AdministrableProperty>(0);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1731355446U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while trying to get IAdministrableSystem.AdministrableLobSystemProperties.");
							Exception ex2 = ex;
							int num = 1;
							while (ex2 != null)
							{
								ULS.SendTraceTag(1731355447U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception  at level {0}: {1}", new object[]
								{
									num,
									ex2.ToString()
								});
								ex2 = ex2.InnerException;
								num++;
							}
							throw;
						}
						finally
						{
							PermissionSet.RevertAssert();
						}
					}
					catch
					{
						throw;
					}
				}
				return new List<AdministrableProperty>(this.administrableProperties);
			}
		}

		// Token: 0x060200DB RID: 131291 RVA: 0x00B1A490 File Offset: 0x00B18690
		internal string GetDisplayTypeName()
		{
			string text = "";
			SystemType systemType = this.systemType;
			switch (systemType)
			{
			case SystemType.Database:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Database");
				break;
			case SystemType.WebService:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WebService");
				break;
			default:
				switch (systemType)
				{
				case SystemType.Custom:
					text = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Custom");
					break;
				case SystemType.Wcf:
					text = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WCF");
					break;
				case SystemType.OData:
					text = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_OData");
					break;
				}
				break;
			}
			return text;
		}

		// Token: 0x060200DC RID: 131292 RVA: 0x00B1A534 File Offset: 0x00B18734
		internal string GetAuthenticationPropertyName()
		{
			string text = "";
			string displayTypeName = this.GetDisplayTypeName();
			if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Database"), StringComparison.Ordinal))
			{
				text = "DBAuthenticationMode";
			}
			else if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WebService"), StringComparison.Ordinal))
			{
				text = "WebServiceAuthenticationMode";
			}
			return text;
		}

		// Token: 0x060200DD RID: 131293 RVA: 0x00B1A590 File Offset: 0x00B18790
		internal string GetAuthenticationDisplayName(int intVal)
		{
			string text = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_AuthMode_None");
			string displayTypeName = this.GetDisplayTypeName();
			if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Database"), StringComparison.Ordinal))
			{
				text = ((DbAuthenticationMode)intVal).ToString();
			}
			else if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WebService"), StringComparison.Ordinal))
			{
				text = ((HttpAuthenticationMode)intVal).ToString();
			}
			return text;
		}

		// Token: 0x060200DE RID: 131294 RVA: 0x00B1A5FF File Offset: 0x00B187FF
		public void GenerateProxyAssembly()
		{
			this.MetadataCatalog.ServiceApplicationProxy.GenerateProxyAssemblyForLobSystem((LobSystemStruct)this.CreateStruct());
		}

		// Token: 0x060200DF RID: 131295 RVA: 0x00B1A61C File Offset: 0x00B1881C
		public void DeleteProxyAssembly()
		{
			this.MetadataCatalog.ServiceApplicationProxy.DeleteProxyAssemblyForLobSystem((LobSystemStruct)this.CreateStruct());
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x060200E0 RID: 131296 RVA: 0x00B1A64C File Offset: 0x00B1884C
		public static LobSystem GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			LobSystemStruct lobSystemById = metadataCatalog.ServiceApplicationProxy.GetLobSystemById(id, true, metadataCatalog.PartitionId);
			return LobSystem.CreateFrom(lobSystemById, metadataCatalog);
		}

		// Token: 0x060200E1 RID: 131297 RVA: 0x00B1A684 File Offset: 0x00B18884
		public static LobSystem Create(string name, bool isCached, SystemType systemType, AdministrationMetadataCatalog metadataCatalog)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "LobSystem" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "LobSystem" }), "name");
			}
			if (!Enum.IsDefined(typeof(SystemType), systemType))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_BadType"), "systemType");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			FormDigestWrapper.ValidateFormDigest();
			LobSystemStruct lobSystemStruct = new LobSystemStruct(0U, name, isCached, 0, systemType, metadataCatalog.PartitionId);
			LobSystemStruct lobSystemStruct2 = (LobSystemStruct)metadataCatalog.ServiceApplicationProxy.Create(lobSystemStruct, metadataCatalog.CreateStruct());
			if (lobSystemStruct2 != null)
			{
				metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
				return LobSystem.CreateFrom(lobSystemStruct2, metadataCatalog);
			}
			return null;
		}

		// Token: 0x060200E2 RID: 131298 RVA: 0x00B1A794 File Offset: 0x00B18994
		public override void Read()
		{
			LobSystemStruct lobSystemById = this.MetadataCatalog.ServiceApplicationProxy.GetLobSystemById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(lobSystemById);
			this.SystemType = lobSystemById.SystemType;
		}

		// Token: 0x060200E3 RID: 131299 RVA: 0x00B1A7D8 File Offset: 0x00B189D8
		[Obsolete("Use overload with settingId")]
		public static LobSystem MergeXml(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalog metadataCatalog)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new LobSystemStruct();
			metadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref metadataObjectStruct, string.Empty);
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return LobSystem.CreateFrom((LobSystemStruct)metadataObjectStruct, metadataCatalog);
		}

		// Token: 0x060200E4 RID: 131300 RVA: 0x00B1A85C File Offset: 0x00B18A5C
		public static LobSystem MergeXml(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalog metadataCatalog, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new LobSystemStruct();
			metadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref metadataObjectStruct, settingId);
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return LobSystem.CreateFrom((LobSystemStruct)metadataObjectStruct, metadataCatalog);
		}

		// Token: 0x060200E5 RID: 131301 RVA: 0x00B1A8DC File Offset: 0x00B18ADC
		public static LobSystem ReadXml(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalog metadataCatalog)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new LobSystemStruct();
			metadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref metadataObjectStruct);
			if (metadataObjectStruct != null)
			{
				metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
				return LobSystem.CreateFrom((LobSystemStruct)metadataObjectStruct, metadataCatalog);
			}
			return null;
		}

		// Token: 0x060200E6 RID: 131302 RVA: 0x00B1A95D File Offset: 0x00B18B5D
		internal static LobSystem CreateFrom(LobSystemStruct lobSystemStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new LobSystem(lobSystemStruct.Id, lobSystemStruct.Name, lobSystemStruct.IsCached, lobSystemStruct.ObjectVersion, lobSystemStruct.SystemType, metadataCatalog);
		}

		// Token: 0x060200E7 RID: 131303 RVA: 0x00B1A983 File Offset: 0x00B18B83
		internal override MetadataObjectStruct CreateStruct()
		{
			return new LobSystemStruct(this);
		}

		// Token: 0x1700A47F RID: 42111
		// (get) Token: 0x060200E8 RID: 131304 RVA: 0x00B1A98B File Offset: 0x00B18B8B
		public bool HasProxyAssembly
		{
			get
			{
				return this.GetProxyAssembly() != null;
			}
		}

		// Token: 0x060200E9 RID: 131305 RVA: 0x00B1A999 File Offset: 0x00B18B99
		public byte[] GetProxyAssembly()
		{
			return this.MetadataCatalog.ServiceApplicationProxy.GetLobSystemProxyAssemblyBytesByLobSystemId((LobSystemStruct)this.CreateStruct());
		}

		// Token: 0x060200EA RID: 131306 RVA: 0x00B1A9B6 File Offset: 0x00B18BB6
		public IList<byte[]> GetAllAssemblies()
		{
			return this.MetadataCatalog.ServiceApplicationProxy.GetLobSystemAllAssembliesBytes((LobSystemStruct)this.CreateStruct());
		}

		// Token: 0x060200EB RID: 131307 RVA: 0x00B1A9D4 File Offset: 0x00B18BD4
		public void PersistAssembly(byte[] assembly, IList<byte[]> dependentAssemblies)
		{
			if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.Local, false))
			{
				throw new AccessDeniedException(ExceptionHelper.Instance.GetLocalizedMessage(StandardExceptionMessageTags.AccessDeniedException));
			}
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (this.SystemType != SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_MethodSupportedOnlyForDotNetAssembly"), new object[]
				{
					MethodBase.GetCurrentMethod().Name,
					SystemType.DotNetAssembly
				}));
			}
			ULS.SendTraceTag(963076919U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Persisting Assembly binary to Database");
			LobSystem.VerifyAssemblyInSeparateAppDomain(assembly);
			if (dependentAssemblies != null)
			{
				foreach (byte[] array in dependentAssemblies)
				{
					LobSystem.VerifyAssemblyInSeparateAppDomain(array);
				}
			}
			byte[] array2 = CompositeByteArray.Pack(assembly, dependentAssemblies);
			FormDigestWrapper.ValidateFormDigest();
			ProxyGenerationResult proxyGenerationResult = new ProxyGenerationResult();
			proxyGenerationResult.CompiledBytes = array2;
			this.MetadataCatalog.ServiceApplicationProxy.SetLobSystemDataByLobSystemId(base.Id, proxyGenerationResult, this.MetadataCatalog.PartitionId);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x060200EC RID: 131308 RVA: 0x00B1AB04 File Offset: 0x00B18D04
		private static string VerifyAssemblyInSeparateAppDomain(byte[] block)
		{
			AppDomain appDomain = null;
			string fullName;
			try
			{
				Assembly assembly = Assembly.Load(block);
				fullName = assembly.FullName;
			}
			catch (BadImageFormatException)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_BadImageFormat"));
			}
			finally
			{
				if (appDomain != null)
				{
					AppDomain.Unload(appDomain);
				}
			}
			return fullName;
		}

		// Token: 0x0401A420 RID: 107552
		private EntityCollection entityCollection;

		// Token: 0x0401A421 RID: 107553
		private SystemType systemType;

		// Token: 0x0401A422 RID: 107554
		private LobSystemInstanceCollection lobSystemInstanceCollection;

		// Token: 0x0401A423 RID: 107555
		private IList<AdministrableProperty> administrableProperties;
	}
}
