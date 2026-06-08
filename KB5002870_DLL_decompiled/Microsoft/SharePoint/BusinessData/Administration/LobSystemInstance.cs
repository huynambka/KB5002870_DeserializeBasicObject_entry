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

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LobSystemInstance : AccessControlledMetadataObject
{
	private uint lobSystemId;

	private IList<AdministrableProperty> administrableProperties;

	public string AuthenticationType
	{
		get
		{
			LobSystem lobSystem = LobSystem;
			Property property = GetProperty(lobSystem.GetAuthenticationPropertyName());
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
			throw new InvalidMetadataPropertyException(property.Name, base.Name, GetType());
		}
	}

	public bool IsThrottlingEnabled => MaximumConnections != -1;

	public int MaximumConnections
	{
		get
		{
			Property property = GetProperty("NumberOfConnections");
			if (property == null)
			{
				return -1;
			}
			if (property.Value is int)
			{
				return (int)property.Value;
			}
			throw new InvalidMetadataPropertyException(property.Name, base.Name, GetType());
		}
	}

	public LobSystem LobSystem
	{
		get
		{
			return LobSystem.GetById(lobSystemId, MetadataCatalog);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			lobSystemId = value.Id;
		}
	}

	public IList<AdministrableProperty> GetConfigurableProperties
	{
		get
		{
			if (administrableProperties == null)
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Assert();
				try
				{
					try
					{
						object obj = Activator.CreateInstance(LobSystem.SystemUtilityType, nonPublic: true);
						IAdministrableSystem val = (IAdministrableSystem)((obj is IAdministrableSystem) ? obj : null);
						if (val != null)
						{
							administrableProperties = val.AdministrableLobSystemInstanceProperties;
						}
						if (administrableProperties == null)
						{
							administrableProperties = new List<AdministrableProperty>(0);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1731355448u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while trying to get IAdministrableSystem.AdministrableLobSystemInstanceProperties.");
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							ULS.SendTraceTag(1731355449u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception  at level {0}: {1}", num, ex2.ToString());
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
			return new List<AdministrableProperty>(administrableProperties);
		}
	}

	internal uint LobSystemId => lobSystemId;

	internal LobSystemInstance(uint id, string name, bool isCached, int version, uint lobSystemId, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		this.lobSystemId = lobSystemId;
		if (this.lobSystemId == 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
	}

	public static LobSystemInstance GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		LobSystemInstanceStruct lobSystemInstanceById = metadataCatalog.ServiceApplicationProxy.GetLobSystemInstanceById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(lobSystemInstanceById, metadataCatalog);
	}

	internal static LobSystemInstance Create(string name, bool isCached, LobSystem lobSystem, AdministrationMetadataCatalog metadataCatalog)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "LobSystemInstance" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "LobSystemInstance" }), "name");
		}
		LobSystemInstanceStruct rawValues = new LobSystemInstanceStruct(0u, name, isCached, 0, lobSystem.Id, metadataCatalog.PartitionId);
		LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, lobSystem.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(lobSystemInstanceStruct, metadataCatalog);
	}

	public override void Read()
	{
		LobSystemInstanceStruct lobSystemInstanceById = MetadataCatalog.ServiceApplicationProxy.GetLobSystemInstanceById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(lobSystemInstanceById);
		lobSystemId = lobSystemInstanceById.LobSystemId;
	}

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
		MetadataObjectStruct mergedStruct = new LobSystemInstanceStruct();
		lobSystem.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, lobSystem.CreateStruct(), ref mergedStruct, settingId);
		lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((LobSystemInstanceStruct)mergedStruct, lobSystem.MetadataCatalog);
	}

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
		MetadataObjectStruct readStruct = new LobSystemInstanceStruct();
		lobSystem.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, lobSystem.CreateStruct(), ref readStruct);
		lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((LobSystemInstanceStruct)readStruct, lobSystem.MetadataCatalog);
	}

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

	internal static LobSystemInstance CreateFrom(LobSystemInstanceStruct lobSystemInstanceStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new LobSystemInstance(lobSystemInstanceStruct.Id, lobSystemInstanceStruct.Name, lobSystemInstanceStruct.IsCached, lobSystemInstanceStruct.ObjectVersion, lobSystemInstanceStruct.LobSystemId, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new LobSystemInstanceStruct(this);
	}
}
