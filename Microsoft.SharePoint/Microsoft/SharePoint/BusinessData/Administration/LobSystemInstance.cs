using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035DB RID: 13787
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class LobSystemInstance : AccessControlledMetadataObject
	{
		// Token: 0x060200F3 RID: 131315 RVA: 0x00B1AD62 File Offset: 0x00B18F62
		internal LobSystemInstance(uint id, string name, bool isCached, int version, uint lobSystemId, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.lobSystemId = lobSystemId;
			if (this.lobSystemId == 0U)
			{
				throw new ArgumentOutOfRangeException("id");
			}
		}

		// Token: 0x1700A480 RID: 42112
		// (get) Token: 0x060200F4 RID: 131316 RVA: 0x00B1AD8C File Offset: 0x00B18F8C
		public string AuthenticationType
		{
			get
			{
				LobSystem lobSystem = this.LobSystem;
				Property property = this.GetProperty(lobSystem.GetAuthenticationPropertyName());
				if (property == null)
				{
					return null;
				}
				if (property.Value is Enum)
				{
					return lobSystem.GetAuthenticationDisplayName((int)property.Value);
				}
				if (property.Value is string)
				{
					return (string)property.Value;
				}
				throw new InvalidMetadataPropertyException(property.Name, base.Name, base.GetType());
			}
		}

		// Token: 0x1700A481 RID: 42113
		// (get) Token: 0x060200F5 RID: 131317 RVA: 0x00B1AE01 File Offset: 0x00B19001
		public bool IsThrottlingEnabled
		{
			get
			{
				return this.MaximumConnections != -1;
			}
		}

		// Token: 0x1700A482 RID: 42114
		// (get) Token: 0x060200F6 RID: 131318 RVA: 0x00B1AE10 File Offset: 0x00B19010
		public int MaximumConnections
		{
			get
			{
				Property property = this.GetProperty("NumberOfConnections");
				if (property == null)
				{
					return -1;
				}
				if (property.Value is int)
				{
					return (int)property.Value;
				}
				throw new InvalidMetadataPropertyException(property.Name, base.Name, base.GetType());
			}
		}

		// Token: 0x1700A483 RID: 42115
		// (get) Token: 0x060200F7 RID: 131319 RVA: 0x00B1AE5E File Offset: 0x00B1905E
		// (set) Token: 0x060200F8 RID: 131320 RVA: 0x00B1AE71 File Offset: 0x00B19071
		public LobSystem LobSystem
		{
			get
			{
				return LobSystem.GetById(this.lobSystemId, this.MetadataCatalog);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.lobSystemId = value.Id;
			}
		}

		// Token: 0x060200F9 RID: 131321 RVA: 0x00B1AE90 File Offset: 0x00B19090
		public static LobSystemInstance GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			LobSystemInstanceStruct lobSystemInstanceById = metadataCatalog.ServiceApplicationProxy.GetLobSystemInstanceById(id, true, metadataCatalog.PartitionId);
			return LobSystemInstance.CreateFrom(lobSystemInstanceById, metadataCatalog);
		}

		// Token: 0x1700A484 RID: 42116
		// (get) Token: 0x060200FA RID: 131322 RVA: 0x00B1AEC8 File Offset: 0x00B190C8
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
							object obj = Activator.CreateInstance(this.LobSystem.SystemUtilityType, true);
							IAdministrableSystem administrableSystem = obj as IAdministrableSystem;
							if (administrableSystem != null)
							{
								this.administrableProperties = administrableSystem.AdministrableLobSystemInstanceProperties;
							}
							if (this.administrableProperties == null)
							{
								this.administrableProperties = new List<AdministrableProperty>(0);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1731355448U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while trying to get IAdministrableSystem.AdministrableLobSystemInstanceProperties.");
							Exception ex2 = ex;
							int num = 1;
							while (ex2 != null)
							{
								ULS.SendTraceTag(1731355449U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception  at level {0}: {1}", new object[]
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

		// Token: 0x060200FB RID: 131323 RVA: 0x00B1AFD8 File Offset: 0x00B191D8
		internal static LobSystemInstance Create(string name, bool isCached, LobSystem lobSystem, AdministrationMetadataCatalog metadataCatalog)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "LobSystemInstance" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "LobSystemInstance" }), "name");
			}
			LobSystemInstanceStruct lobSystemInstanceStruct = new LobSystemInstanceStruct(0U, name, isCached, 0, lobSystem.Id, metadataCatalog.PartitionId);
			LobSystemInstanceStruct lobSystemInstanceStruct2 = (LobSystemInstanceStruct)metadataCatalog.ServiceApplicationProxy.Create(lobSystemInstanceStruct, lobSystem.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return LobSystemInstance.CreateFrom(lobSystemInstanceStruct2, metadataCatalog);
		}

		// Token: 0x060200FC RID: 131324 RVA: 0x00B1B0B0 File Offset: 0x00B192B0
		public override void Read()
		{
			LobSystemInstanceStruct lobSystemInstanceById = this.MetadataCatalog.ServiceApplicationProxy.GetLobSystemInstanceById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(lobSystemInstanceById);
			this.lobSystemId = lobSystemInstanceById.LobSystemId;
		}

		// Token: 0x060200FD RID: 131325 RVA: 0x00B1B0F4 File Offset: 0x00B192F4
		public static LobSystemInstance MergeXml(string xml, out string[] errors, PackageContents packageContents, LobSystem lobSystem, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new LobSystemInstanceStruct();
			lobSystem.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, lobSystem.CreateStruct(), ref metadataObjectStruct, settingId);
			lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return LobSystemInstance.CreateFrom((LobSystemInstanceStruct)metadataObjectStruct, lobSystem.MetadataCatalog);
		}

		// Token: 0x060200FE RID: 131326 RVA: 0x00B1B184 File Offset: 0x00B19384
		public static LobSystemInstance ReadXml(string xml, out string[] errors, PackageContents packageContents, LobSystem lobSystem)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new LobSystemInstanceStruct();
			lobSystem.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, lobSystem.CreateStruct(), ref metadataObjectStruct);
			lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return LobSystemInstance.CreateFrom((LobSystemInstanceStruct)metadataObjectStruct, lobSystem.MetadataCatalog);
		}

		// Token: 0x060200FF RID: 131327 RVA: 0x00B1B210 File Offset: 0x00B19410
		private Property GetProperty(string propertyName)
		{
			foreach (Property property in base.Properties)
			{
				if (property.Name.Equals(propertyName, StringComparison.Ordinal))
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x06020100 RID: 131328 RVA: 0x00B1B26C File Offset: 0x00B1946C
		internal static LobSystemInstance CreateFrom(LobSystemInstanceStruct lobSystemInstanceStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new LobSystemInstance(lobSystemInstanceStruct.Id, lobSystemInstanceStruct.Name, lobSystemInstanceStruct.IsCached, lobSystemInstanceStruct.ObjectVersion, lobSystemInstanceStruct.LobSystemId, metadataCatalog);
		}

		// Token: 0x06020101 RID: 131329 RVA: 0x00B1B292 File Offset: 0x00B19492
		internal override MetadataObjectStruct CreateStruct()
		{
			return new LobSystemInstanceStruct(this);
		}

		// Token: 0x1700A485 RID: 42117
		// (get) Token: 0x06020102 RID: 131330 RVA: 0x00B1B29A File Offset: 0x00B1949A
		internal uint LobSystemId
		{
			get
			{
				return this.lobSystemId;
			}
		}

		// Token: 0x0401A42A RID: 107562
		private uint lobSystemId;

		// Token: 0x0401A42B RID: 107563
		private IList<AdministrableProperty> administrableProperties;
	}
}
