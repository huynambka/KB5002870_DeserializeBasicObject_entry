using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ApplicationServerLobSystemStruct : ILobSystemStruct, IMetadataStruct, IScopedNameProvider, ICompositeAssemblyProvider
{
	private long id;

	private string name;

	private bool isCached;

	private int objectVersion;

	private SystemType systemType;

	private Type systemUtilityType;

	private Type connectionManagerType;

	private Guid partitionId;

	private BdcServiceApplication bdcServiceApplication;

	string IScopedNameProvider.ScopedName => bdcServiceApplication.Id.ToString() + partitionId.ToString() + Name + "_" + Id.ToString(CultureInfo.InvariantCulture);

	public SystemType SystemType => systemType;

	public Type ConnectionManagerType => connectionManagerType;

	public Type SystemUtilityType => systemUtilityType;

	public long Id => id;

	public bool IsCached => isCached;

	public string Name => name;

	internal Guid PartitionId => partitionId;

	internal IBdcServiceApplication BdcServiceApplication => bdcServiceApplication;

	internal ApplicationServerLobSystemStruct(LobSystemStruct lobSystemStruct, Type systemUtilityType, Type connectionManagerType, BdcServiceApplication bdcServiceApplication)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		id = Convert.ToInt64(lobSystemStruct.Id);
		name = lobSystemStruct.Name;
		isCached = lobSystemStruct.IsCached;
		objectVersion = lobSystemStruct.ObjectVersion;
		systemType = lobSystemStruct.SystemType;
		this.systemUtilityType = systemUtilityType;
		this.connectionManagerType = connectionManagerType;
		partitionId = lobSystemStruct.PartitionId;
		this.bdcServiceApplication = bdcServiceApplication;
	}

	internal ApplicationServerLobSystemStruct(uint id, string name, bool isCached, int objectVersion, SystemType systemType, Type systemUtilityType, Type connectionManagerType, Guid partitionId, BdcServiceApplication bdcServiceApplication)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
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

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	CompositeAssembly ICompositeAssemblyProvider.GetCompositeAssembly()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.SharedService.GetCompositeAssembly:  Proxy Provider Type : " + SystemUtilityType))
		{
			LobSystemStruct metadataObjectStruct = new LobSystemStruct(Convert.ToUInt32(Id), Name, IsCached, objectVersion, SystemType, PartitionId);
			object obj = Activator.CreateInstance(SystemUtilityType);
			ISystemProxyGenerator val = (ISystemProxyGenerator)((obj is ISystemProxyGenerator) ? obj : null);
			if (val != null)
			{
				using (new SPMonitoredScope("ApplicationServerLobSystemStruct.GetCompositeAssembly: proxyProviderype: " + ((object)val).GetType()))
				{
					byte[] array = BdcEventBroker.Instance.NotifyOnPreGenerateProxyAssembly((ILobSystemStruct)(object)this, BdcServiceApplication.GetServiceApplicationId());
					ProxyGenerationResult val2 = null;
					if (array != null)
					{
						val2.CompiledBytes = array;
					}
					else
					{
						NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
						PropertyStruct[] allProperties = BdcServiceApplication.GetAllProperties(metadataObjectStruct, null, merged: false);
						foreach (PropertyStruct propertyStruct in allProperties)
						{
							namedPropertyDictionary.Set(propertyStruct.Name, propertyStruct.GetValue());
						}
						val2 = val.GenerateProxyAssembly((ILobSystemStruct)(object)this, (INamedPropertyDictionary)(object)namedPropertyDictionary);
					}
					if (val2.CompiledBytes != null)
					{
						BdcEventBroker.Instance.NotifyOnPostGenerateProxyAssembly(val2.CompiledBytes, (ILobSystemStruct)(object)this, BdcServiceApplication.GetServiceApplicationId());
					}
					if (!val2.IsValid)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[1] { Name }));
					}
					if (val2.CompiledBytes != null)
					{
						BdcServiceApplication.SetLobSystemDataByLobSystemId(Convert.ToUInt32(Id), val2, PartitionId);
						return CompositeAssembly.CreateCompositeAssembly((ILobSystemStruct)(object)this, val2);
					}
					return new CompositeAssembly(val2.Assembly);
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[1] { Name }));
		}
	}
}
