using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200373B RID: 14139
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class ApplicationServerLobSystemStruct : ILobSystemStruct, IMetadataStruct, IScopedNameProvider, ICompositeAssemblyProvider
	{
		// Token: 0x06020B39 RID: 133945 RVA: 0x00B59C10 File Offset: 0x00B57E10
		internal ApplicationServerLobSystemStruct(LobSystemStruct lobSystemStruct, Type systemUtilityType, Type connectionManagerType, BdcServiceApplication bdcServiceApplication)
		{
			this.id = Convert.ToInt64(lobSystemStruct.Id);
			this.name = lobSystemStruct.Name;
			this.isCached = lobSystemStruct.IsCached;
			this.objectVersion = lobSystemStruct.ObjectVersion;
			this.systemType = lobSystemStruct.SystemType;
			this.systemUtilityType = systemUtilityType;
			this.connectionManagerType = connectionManagerType;
			this.partitionId = lobSystemStruct.PartitionId;
			this.bdcServiceApplication = bdcServiceApplication;
		}

		// Token: 0x06020B3A RID: 133946 RVA: 0x00B59C88 File Offset: 0x00B57E88
		internal ApplicationServerLobSystemStruct(uint id, string name, bool isCached, int objectVersion, SystemType systemType, Type systemUtilityType, Type connectionManagerType, Guid partitionId, BdcServiceApplication bdcServiceApplication)
		{
			this.id = Convert.ToInt64(id);
			this.name = name;
			this.isCached = isCached;
			this.objectVersion = objectVersion;
			this.systemType = systemType;
			this.systemUtilityType = systemUtilityType;
			this.connectionManagerType = connectionManagerType;
			this.partitionId = partitionId;
			this.bdcServiceApplication = bdcServiceApplication;
		}

		// Token: 0x1700A696 RID: 42646
		// (get) Token: 0x06020B3B RID: 133947 RVA: 0x00B59CE8 File Offset: 0x00B57EE8
		string IScopedNameProvider.ScopedName
		{
			get
			{
				return string.Concat(new string[]
				{
					this.bdcServiceApplication.Id.ToString(),
					this.partitionId.ToString(),
					this.Name,
					"_",
					this.Id.ToString(CultureInfo.InvariantCulture)
				});
			}
		}

		// Token: 0x06020B3C RID: 133948 RVA: 0x00B59D5C File Offset: 0x00B57F5C
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		CompositeAssembly ICompositeAssemblyProvider.GetCompositeAssembly()
		{
			using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.SharedService.GetCompositeAssembly:  Proxy Provider Type : " + this.SystemUtilityType))
			{
				LobSystemStruct lobSystemStruct = new LobSystemStruct(Convert.ToUInt32(this.Id), this.Name, this.IsCached, this.objectVersion, this.SystemType, this.PartitionId);
				ISystemProxyGenerator systemProxyGenerator = Activator.CreateInstance(this.SystemUtilityType) as ISystemProxyGenerator;
				if (systemProxyGenerator != null)
				{
					using (new SPMonitoredScope("ApplicationServerLobSystemStruct.GetCompositeAssembly: proxyProviderype: " + systemProxyGenerator.GetType()))
					{
						byte[] array = BdcEventBroker.Instance.NotifyOnPreGenerateProxyAssembly(this, this.BdcServiceApplication.GetServiceApplicationId());
						ProxyGenerationResult proxyGenerationResult = null;
						if (array != null)
						{
							proxyGenerationResult.CompiledBytes = array;
						}
						else
						{
							NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
							foreach (PropertyStruct propertyStruct in this.BdcServiceApplication.GetAllProperties(lobSystemStruct, null, false))
							{
								namedPropertyDictionary.Set(propertyStruct.Name, propertyStruct.GetValue());
							}
							proxyGenerationResult = systemProxyGenerator.GenerateProxyAssembly(this, namedPropertyDictionary);
						}
						if (proxyGenerationResult.CompiledBytes != null)
						{
							BdcEventBroker.Instance.NotifyOnPostGenerateProxyAssembly(proxyGenerationResult.CompiledBytes, this, this.BdcServiceApplication.GetServiceApplicationId());
						}
						if (!proxyGenerationResult.IsValid)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[] { this.Name }));
						}
						if (proxyGenerationResult.CompiledBytes != null)
						{
							this.BdcServiceApplication.SetLobSystemDataByLobSystemId(Convert.ToUInt32(this.Id), proxyGenerationResult, this.PartitionId);
							return CompositeAssembly.CreateCompositeAssembly(this, proxyGenerationResult);
						}
						return new CompositeAssembly(proxyGenerationResult.Assembly);
					}
				}
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[] { this.Name }));
			}
			CompositeAssembly compositeAssembly;
			return compositeAssembly;
		}

		// Token: 0x1700A697 RID: 42647
		// (get) Token: 0x06020B3D RID: 133949 RVA: 0x00B59F7C File Offset: 0x00B5817C
		public SystemType SystemType
		{
			get
			{
				return this.systemType;
			}
		}

		// Token: 0x1700A698 RID: 42648
		// (get) Token: 0x06020B3E RID: 133950 RVA: 0x00B59F84 File Offset: 0x00B58184
		public Type ConnectionManagerType
		{
			get
			{
				return this.connectionManagerType;
			}
		}

		// Token: 0x1700A699 RID: 42649
		// (get) Token: 0x06020B3F RID: 133951 RVA: 0x00B59F8C File Offset: 0x00B5818C
		public Type SystemUtilityType
		{
			get
			{
				return this.systemUtilityType;
			}
		}

		// Token: 0x1700A69A RID: 42650
		// (get) Token: 0x06020B40 RID: 133952 RVA: 0x00B59F94 File Offset: 0x00B58194
		public long Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700A69B RID: 42651
		// (get) Token: 0x06020B41 RID: 133953 RVA: 0x00B59F9C File Offset: 0x00B5819C
		public bool IsCached
		{
			get
			{
				return this.isCached;
			}
		}

		// Token: 0x1700A69C RID: 42652
		// (get) Token: 0x06020B42 RID: 133954 RVA: 0x00B59FA4 File Offset: 0x00B581A4
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700A69D RID: 42653
		// (get) Token: 0x06020B43 RID: 133955 RVA: 0x00B59FAC File Offset: 0x00B581AC
		internal Guid PartitionId
		{
			get
			{
				return this.partitionId;
			}
		}

		// Token: 0x1700A69E RID: 42654
		// (get) Token: 0x06020B44 RID: 133956 RVA: 0x00B59FB4 File Offset: 0x00B581B4
		internal IBdcServiceApplication BdcServiceApplication
		{
			get
			{
				return this.bdcServiceApplication;
			}
		}

		// Token: 0x0401AA52 RID: 109138
		private long id;

		// Token: 0x0401AA53 RID: 109139
		private string name;

		// Token: 0x0401AA54 RID: 109140
		private bool isCached;

		// Token: 0x0401AA55 RID: 109141
		private int objectVersion;

		// Token: 0x0401AA56 RID: 109142
		private SystemType systemType;

		// Token: 0x0401AA57 RID: 109143
		private Type systemUtilityType;

		// Token: 0x0401AA58 RID: 109144
		private Type connectionManagerType;

		// Token: 0x0401AA59 RID: 109145
		private Guid partitionId;

		// Token: 0x0401AA5A RID: 109146
		private BdcServiceApplication bdcServiceApplication;
	}
}
