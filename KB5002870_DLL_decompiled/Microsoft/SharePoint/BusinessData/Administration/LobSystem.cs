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

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LobSystem : IndividuallySecurableMetadataObject
{
	private EntityCollection entityCollection;

	private SystemType systemType;

	private LobSystemInstanceCollection lobSystemInstanceCollection;

	private IList<AdministrableProperty> administrableProperties;

	public SystemType SystemType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return systemType;
		}
		set
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (!Enum.IsDefined(typeof(SystemType), value))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_BadType"), "value");
			}
			systemType = value;
		}
	}

	internal Type SystemUtilityType
	{
		get
		{
			try
			{
				return Type.GetType(MetadataCatalog.ServiceApplicationProxy.GetSystemUtilityTypeNameForLobSystem((LobSystemStruct)CreateStruct()), throwOnError: true);
			}
			catch (TypeLoadException)
			{
				throw new InvalidMetadataPropertyException("SystemUtilityTypeName", base.Name, GetType());
			}
			catch (FileNotFoundException)
			{
				throw new InvalidMetadataPropertyException("SystemUtilityTypeName", base.Name, GetType());
			}
			catch (FileLoadException)
			{
				throw new InvalidMetadataPropertyException("SystemUtilityTypeName", base.Name, GetType());
			}
		}
	}

	public EntityCollection Entities => entityCollection;

	public LobSystemInstanceCollection LobSystemInstances => lobSystemInstanceCollection;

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
						object obj = Activator.CreateInstance(SystemUtilityType, nonPublic: true);
						IAdministrableSystem val = (IAdministrableSystem)((obj is IAdministrableSystem) ? obj : null);
						if (val != null)
						{
							administrableProperties = val.AdministrableLobSystemProperties;
						}
						if (administrableProperties == null)
						{
							administrableProperties = new List<AdministrableProperty>(0);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1731355446u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while trying to get IAdministrableSystem.AdministrableLobSystemProperties.");
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							ULS.SendTraceTag(1731355447u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception  at level {0}: {1}", num, ex2.ToString());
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

	public bool HasProxyAssembly => GetProxyAssembly() != null;

	internal LobSystem(uint id, string name, bool isCached, int version, SystemType systemType, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SystemType = systemType;
		entityCollection = new EntityCollection(this, activeOnly: false, metadataCatalog);
		lobSystemInstanceCollection = new LobSystemInstanceCollection(this, metadataCatalog);
	}

	public int GetEntityCount()
	{
		return MetadataCatalog.ServiceApplicationProxy.GetEntityCount(base.Id, MetadataCatalog.PartitionId);
	}

	internal string GetDisplayTypeName()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		string result = "";
		SystemType val = systemType;
		switch (val - 1)
		{
		default:
			switch (val - 6)
			{
			case 0:
				result = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Custom");
				break;
			case 2:
				result = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WCF");
				break;
			case 4:
				result = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_OData");
				break;
			}
			break;
		case 1:
			result = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WebService");
			break;
		case 0:
			result = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Database");
			break;
		}
		return result;
	}

	internal string GetAuthenticationPropertyName()
	{
		string result = "";
		string displayTypeName = GetDisplayTypeName();
		if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Database"), StringComparison.Ordinal))
		{
			result = "DBAuthenticationMode";
		}
		else if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WebService"), StringComparison.Ordinal))
		{
			result = "WebServiceAuthenticationMode";
		}
		return result;
	}

	internal string GetAuthenticationDisplayName(int intVal)
	{
		string result = Resources.ResourceManager.GetString("ApplicationRegistry_Admin_AuthMode_None");
		string displayTypeName = GetDisplayTypeName();
		if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_Database"), StringComparison.Ordinal))
		{
			result = ((DbAuthenticationMode)intVal).ToString();
		}
		else if (displayTypeName.Equals(Resources.ResourceManager.GetString("ApplicationRegistry_Admin_LobSystem_WebService"), StringComparison.Ordinal))
		{
			result = ((HttpAuthenticationMode)intVal).ToString();
		}
		return result;
	}

	public void GenerateProxyAssembly()
	{
		MetadataCatalog.ServiceApplicationProxy.GenerateProxyAssemblyForLobSystem((LobSystemStruct)CreateStruct());
	}

	public void DeleteProxyAssembly()
	{
		MetadataCatalog.ServiceApplicationProxy.DeleteProxyAssemblyForLobSystem((LobSystemStruct)CreateStruct());
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public static LobSystem GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		LobSystemStruct lobSystemById = metadataCatalog.ServiceApplicationProxy.GetLobSystemById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(lobSystemById, metadataCatalog);
	}

	public static LobSystem Create(string name, bool isCached, SystemType systemType, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "LobSystem" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "LobSystem" }), "name");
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
		LobSystemStruct rawValues = new LobSystemStruct(0u, name, isCached, 0, systemType, metadataCatalog.PartitionId);
		LobSystemStruct lobSystemStruct = (LobSystemStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, metadataCatalog.CreateStruct());
		if (lobSystemStruct != null)
		{
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return CreateFrom(lobSystemStruct, metadataCatalog);
		}
		return null;
	}

	public override void Read()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		LobSystemStruct lobSystemById = MetadataCatalog.ServiceApplicationProxy.GetLobSystemById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(lobSystemById);
		SystemType = lobSystemById.SystemType;
	}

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
		MetadataObjectStruct mergedStruct = new LobSystemStruct();
		metadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref mergedStruct, string.Empty);
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((LobSystemStruct)mergedStruct, metadataCatalog);
	}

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
		MetadataObjectStruct mergedStruct = new LobSystemStruct();
		metadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref mergedStruct, settingId);
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((LobSystemStruct)mergedStruct, metadataCatalog);
	}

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
		MetadataObjectStruct readStruct = new LobSystemStruct();
		metadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref readStruct);
		if (readStruct != null)
		{
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return CreateFrom((LobSystemStruct)readStruct, metadataCatalog);
		}
		return null;
	}

	internal static LobSystem CreateFrom(LobSystemStruct lobSystemStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return new LobSystem(lobSystemStruct.Id, lobSystemStruct.Name, lobSystemStruct.IsCached, lobSystemStruct.ObjectVersion, lobSystemStruct.SystemType, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new LobSystemStruct(this);
	}

	public byte[] GetProxyAssembly()
	{
		return MetadataCatalog.ServiceApplicationProxy.GetLobSystemProxyAssemblyBytesByLobSystemId((LobSystemStruct)CreateStruct());
	}

	public IList<byte[]> GetAllAssemblies()
	{
		return MetadataCatalog.ServiceApplicationProxy.GetLobSystemAllAssembliesBytes((LobSystemStruct)CreateStruct());
	}

	public void PersistAssembly(byte[] assembly, IList<byte[]> dependentAssemblies)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.Local, allowContentApplicationAccess: false))
		{
			throw new AccessDeniedException(ExceptionHelper.Instance.GetLocalizedMessage((StandardExceptionMessageTags)7));
		}
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		if ((int)SystemType != 9)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystem_MethodSupportedOnlyForDotNetAssembly"), new object[2]
			{
				MethodBase.GetCurrentMethod().Name,
				(object)(SystemType)9
			}));
		}
		ULS.SendTraceTag(963076919u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Persisting Assembly binary to Database");
		VerifyAssemblyInSeparateAppDomain(assembly);
		if (dependentAssemblies != null)
		{
			foreach (byte[] dependentAssembly in dependentAssemblies)
			{
				VerifyAssemblyInSeparateAppDomain(dependentAssembly);
			}
		}
		byte[] compiledBytes = CompositeByteArray.Pack(assembly, dependentAssemblies);
		FormDigestWrapper.ValidateFormDigest();
		ProxyGenerationResult val = new ProxyGenerationResult();
		val.CompiledBytes = compiledBytes;
		MetadataCatalog.ServiceApplicationProxy.SetLobSystemDataByLobSystemId(base.Id, val, MetadataCatalog.PartitionId);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	private static string VerifyAssemblyInSeparateAppDomain(byte[] block)
	{
		AppDomain appDomain = null;
		try
		{
			Assembly assembly = Assembly.Load(block);
			return assembly.FullName;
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
	}
}
