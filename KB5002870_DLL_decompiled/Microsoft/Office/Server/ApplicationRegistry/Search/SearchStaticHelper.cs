using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class SearchStaticHelper
{
	public const string BdcSearchPHTitlePropertyName = "Title";

	public const string BdcSearchPHLastModifiedTimestampPropertyName = "__BdcLastModifiedTimestamp";

	public const string BdcSearchPHUrlPropertyName = "__BdcUrl";

	public const string BdcSearchPHEntityNamePropertyName = "__BdcEntityName";

	public const string BdcSearchPHSystemInstanceNamePropertyName = "__BdcSystemInstanceName";

	public const string BdcSearchPHContentClassPropertyName = "Content-Class";

	private static string bdcSspContext;

	private static IDictionary<Type, VarEnum> typeHash;

	static SearchStaticHelper()
	{
		bdcSspContext = null;
		typeHash = new Dictionary<Type, VarEnum>();
		lock (typeHash)
		{
			typeHash[typeof(bool)] = VarEnum.VT_BOOL;
			typeHash[typeof(byte)] = VarEnum.VT_UI1;
			typeHash[typeof(DateTime)] = VarEnum.VT_FILETIME;
			typeHash[typeof(decimal)] = VarEnum.VT_DECIMAL;
			typeHash[typeof(double)] = VarEnum.VT_R8;
			typeHash[typeof(short)] = VarEnum.VT_I2;
			typeHash[typeof(int)] = VarEnum.VT_I4;
			typeHash[typeof(long)] = VarEnum.VT_I8;
			typeHash[typeof(sbyte)] = VarEnum.VT_I1;
			typeHash[typeof(float)] = VarEnum.VT_R4;
			typeHash[typeof(ushort)] = VarEnum.VT_UI2;
			typeHash[typeof(uint)] = VarEnum.VT_UI4;
			typeHash[typeof(ulong)] = VarEnum.VT_UI8;
			typeHash[typeof(string)] = VarEnum.VT_LPWSTR;
			typeHash[typeof(bool?)] = VarEnum.VT_BOOL;
			typeHash[typeof(byte?)] = VarEnum.VT_UI1;
			typeHash[typeof(DateTime?)] = VarEnum.VT_FILETIME;
			typeHash[typeof(decimal?)] = VarEnum.VT_DECIMAL;
			typeHash[typeof(double?)] = VarEnum.VT_R8;
			typeHash[typeof(short?)] = VarEnum.VT_I2;
			typeHash[typeof(int?)] = VarEnum.VT_I4;
			typeHash[typeof(long?)] = VarEnum.VT_I8;
			typeHash[typeof(sbyte?)] = VarEnum.VT_I1;
			typeHash[typeof(float?)] = VarEnum.VT_R4;
			typeHash[typeof(ushort?)] = VarEnum.VT_UI2;
			typeHash[typeof(uint?)] = VarEnum.VT_UI4;
			typeHash[typeof(ulong?)] = VarEnum.VT_UI8;
		}
	}

	public static void SetStaticBdcSspContext(string searchAppId)
	{
		SetBdcSspContext(searchAppId, isThreadStatic: false);
	}

	public static void SetThreadStaticBdcSspContext(string searchAppId)
	{
		SetBdcSspContext(searchAppId, isThreadStatic: true);
	}

	public static void SetBdcSspContext(string searchAppId)
	{
		SetThreadStaticBdcSspContext(searchAppId);
	}

	private static void SetBdcSspContext(string searchAppId, bool isThreadStatic)
	{
		lock (typeHash)
		{
			if (bdcSspContext == null)
			{
				if (string.IsNullOrEmpty(searchAppId))
				{
					if (searchAppId == null)
					{
						throw new ArgumentNullException("searchAppId");
					}
					throw new ArgumentException(StringResourceManager.GetString((LocStringId)8851));
				}
				ApplicationRegistryServiceApplicationProxy context = GetContext(searchAppId);
				if (isThreadStatic)
				{
					SqlSessionProvider.Instance().SetThreadLocalApplicationProxyToUse(context);
				}
				else
				{
					SqlSessionProvider.Instance().SetStaticApplicationProxyToUse(context);
				}
				bdcSspContext = searchAppId;
			}
			else
			{
				if (!searchAppId.Equals(bdcSspContext))
				{
					throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8853));
				}
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926250860u, ULSCat.msoulscat_SPS_BusinessData, "Running SetBdcSspContext in '" + AppDomain.CurrentDomain.FriendlyName + "' AppDomain: ");
				}
			}
		}
	}

	internal static ApplicationRegistryServiceApplicationProxy GetContext(string sspGuid)
	{
		Guid guid = new Guid(sspGuid);
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8740));
		}
		ApplicationRegistryServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies).GetValue<ApplicationRegistryServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8743));
		}
		ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy = null;
		foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
		{
			if (((ApplicationRegistryServiceApplicationProxy)(object)item).UpgradedSspId == guid)
			{
				applicationRegistryServiceApplicationProxy = (ApplicationRegistryServiceApplicationProxy)(object)item;
				break;
			}
		}
		if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8744), new object[1] { sspGuid }));
		}
		return applicationRegistryServiceApplicationProxy;
	}

	public static string NormalizeBdcUri(string uri)
	{
		return BdcUri.Normalize(uri).ToString().TrimEnd('/');
	}

	public static uint[] GetSystemInstanceIds()
	{
		NamedLobSystemDictionary lobSystems = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.ApplicationRegistry.GetLobSystems();
		IList<LobSystemInstance> list = new List<LobSystemInstance>(lobSystems.Count);
		foreach (LobSystem value in lobSystems.Values)
		{
			NamedLobSystemInstanceDictionary lobSystemInstances = value.GetLobSystemInstances();
			if (lobSystemInstances.Count == 1)
			{
				IEnumerator<LobSystemInstance> enumerator2 = lobSystemInstances.Values.GetEnumerator();
				enumerator2.MoveNext();
				list.Add(enumerator2.Current);
				continue;
			}
			foreach (LobSystemInstance value2 in lobSystemInstances.Values)
			{
				NamedPropertyDictionary properties = value2.GetProperties();
				if (properties.ContainsKey("UseForSearch"))
				{
					list.Add(value2);
					break;
				}
			}
		}
		uint[] array = new uint[list.Count];
		int num = 0;
		foreach (LobSystemInstance item in list)
		{
			array[checked(num++)] = item.Id;
		}
		return array;
	}

	public static uint[] GetEntityIds(uint systemInstanceId)
	{
		if (systemInstanceId == 0)
		{
			throw new ArgumentOutOfRangeException("systemInstanceId");
		}
		NamedEntityDictionary entities = LobSystemInstance.GetById(systemInstanceId).GetLobSystem().GetEntities();
		IList<uint> list = new List<uint>();
		foreach (Entity value in entities.Values)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (MethodInstance value2 in value.GetMethodInstances().Values)
			{
				if (value2.MethodInstanceType == MethodInstanceType.SpecificFinder)
				{
					flag = true;
				}
				else if (value2.MethodInstanceType == MethodInstanceType.IdEnumerator)
				{
					flag2 = true;
				}
			}
			if (flag2 && flag && value.GetIdentifierCount() > 0)
			{
				list.Add(value.Id);
			}
		}
		uint[] array = new uint[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	public static EntityInstanceEnumeratorHandle GetEntityInstanceIds(uint entityId, uint systemInstanceId)
	{
		ChunkingEntityInstanceEnumerator entityInstanceIdEnumerator = GetEntityInstanceIdEnumerator(entityId, systemInstanceId);
		return LiveEntityInstanceEnumeratorCache.CacheEnumerator(entityInstanceIdEnumerator);
	}

	public static bool AdvanceEntityInstanceEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		IEntityInstanceEnumerator enumerator = LiveEntityInstanceEnumeratorCache.GetEnumerator(handle);
		return enumerator.MoveNext();
	}

	public static IdPacket GetCurrentIdPacketFromEntityInstanceEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		if (LiveEntityInstanceEnumeratorCache.GetEnumerator(handle) is ChunkingEntityInstanceEnumerator chunkingEntityInstanceEnumerator)
		{
			IdPacket idPacket = new IdPacket();
			idPacket.Id = chunkingEntityInstanceEnumerator.GetId();
			idPacket.TimeStamp = chunkingEntityInstanceEnumerator.GetLastModifiedTimestamp();
			return idPacket;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8695)));
	}

	public static void CloseEntityInstanceEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		IEntityInstanceEnumerator enumerator = LiveEntityInstanceEnumeratorCache.GetEnumerator(handle);
		enumerator.Close();
		LiveEntityInstanceEnumeratorCache.RemoveEnumerator(handle);
	}

	public static object[] GetEntityInstance(string serializedEntityInstanceId, uint entityId, uint systemInstanceId)
	{
		if (serializedEntityInstanceId == null)
		{
			throw new ArgumentOutOfRangeException("serializedEntityInstanceId");
		}
		if (systemInstanceId == 0)
		{
			throw new ArgumentOutOfRangeException("systemInstanceId");
		}
		if (entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		LobSystemInstance byId = LobSystemInstance.GetById(systemInstanceId);
		Entity byId2 = Entity.GetById(entityId);
		NamedPropertyDictionary properties = byId2.GetProperties();
		string text = (properties.ContainsKey("Title") ? ((string)properties["Title"]) : "Title");
		object obj = null;
		string text2 = byId.Name + "." + byId2.Name;
		object[] subIdentifierValues = EntityInstanceIdEncoder.DecodeEntityInstanceId(serializedEntityInstanceId);
		IEntityInstance entityInstance = byId2.FindSpecific(subIdentifierValues, byId);
		Microsoft.Office.Server.ApplicationRegistry.MetadataModel.View view = null;
		view = ((!byId2.HasSpecificFinder()) ? byId2.GetFinderView() : byId2.GetSpecificFinderView());
		FieldCollection fields = view.Fields;
		IList<ProtocolHandlerProperty> list = new List<ProtocolHandlerProperty>(checked(fields.Count + 6));
		ProtocolHandlerProperty protocolHandlerProperty = null;
		foreach (Field item in fields)
		{
			if (item.TypeDescriptor.GetProperties().ContainsKey("SuppressCrawl"))
			{
				continue;
			}
			object formatted = entityInstance.GetFormatted(item);
			protocolHandlerProperty = new ProtocolHandlerProperty();
			protocolHandlerProperty.Name = text2 + "." + item.Name;
			protocolHandlerProperty.Value = formatted;
			if (formatted != null)
			{
				if (formatted is Enum)
				{
					protocolHandlerProperty.Value = formatted.ToString();
					protocolHandlerProperty.Type = typeHash[protocolHandlerProperty.Value.GetType()];
				}
				else if (formatted is Guid)
				{
					protocolHandlerProperty.Value = formatted.ToString();
					protocolHandlerProperty.Type = typeHash[protocolHandlerProperty.Value.GetType()];
				}
				else if (formatted is DateTime)
				{
					protocolHandlerProperty.Value = ((DateTime)formatted).ToFileTime();
					protocolHandlerProperty.Type = typeHash[typeof(DateTime)];
				}
				else
				{
					if (!typeHash.ContainsKey(formatted.GetType()))
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8803), new object[1] { formatted.GetType().FullName }), typeof(TypeDescriptor));
					}
					protocolHandlerProperty.Type = typeHash[formatted.GetType()];
				}
			}
			else
			{
				protocolHandlerProperty.Type = typeHash[typeof(string)];
				protocolHandlerProperty.Value = "";
			}
			if (text.Equals(item.Name))
			{
				obj = formatted;
			}
			list.Add(protocolHandlerProperty);
		}
		protocolHandlerProperty = new ProtocolHandlerProperty();
		protocolHandlerProperty.Name = "Title";
		if (obj != null)
		{
			if (!typeHash.ContainsKey(obj.GetType()))
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8803), new object[1] { obj.GetType().FullName }), typeof(TypeDescriptor));
			}
			protocolHandlerProperty.Type = typeHash[obj.GetType()];
			protocolHandlerProperty.Value = obj;
		}
		else
		{
			protocolHandlerProperty.Type = VarEnum.VT_LPWSTR;
			protocolHandlerProperty.Value = "";
		}
		list.Add(protocolHandlerProperty);
		protocolHandlerProperty = new ProtocolHandlerProperty();
		protocolHandlerProperty.Name = "__BdcUrl";
		protocolHandlerProperty.Type = VarEnum.VT_LPWSTR;
		if (byId2.ContainsDefaultAction())
		{
			Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action defaultAction = byId2.GetDefaultAction();
			protocolHandlerProperty.Value = entityInstance.GetActionUrl(defaultAction);
		}
		else
		{
			protocolHandlerProperty.Value = "http://noprofile";
		}
		list.Add(protocolHandlerProperty);
		protocolHandlerProperty = new ProtocolHandlerProperty();
		protocolHandlerProperty.Name = "__BdcEntityName";
		protocolHandlerProperty.Type = VarEnum.VT_LPWSTR;
		protocolHandlerProperty.Value = byId2.Name;
		list.Add(protocolHandlerProperty);
		protocolHandlerProperty = new ProtocolHandlerProperty();
		protocolHandlerProperty.Name = "__BdcSystemInstanceName";
		protocolHandlerProperty.Type = VarEnum.VT_LPWSTR;
		protocolHandlerProperty.Value = byId.Name;
		list.Add(protocolHandlerProperty);
		protocolHandlerProperty = new ProtocolHandlerProperty();
		protocolHandlerProperty.Name = "Content-Class";
		protocolHandlerProperty.Type = VarEnum.VT_LPWSTR;
		protocolHandlerProperty.Value = text2;
		list.Add(protocolHandlerProperty);
		protocolHandlerProperty = new ProtocolHandlerProperty();
		protocolHandlerProperty.Name = "__BdcLastModifiedTimestamp";
		protocolHandlerProperty.Type = VarEnum.VT_FILETIME;
		NamedPropertyDictionary properties2 = byId2.GetProperties();
		if (properties2.ContainsKey("__BdcLastModifiedTimestamp"))
		{
			if (!(properties2["__BdcLastModifiedTimestamp"] is string fieldName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8855), new object[2] { byId2.Name, "__BdcLastModifiedTimestamp" }));
			}
			object obj2 = entityInstance[fieldName];
			if (!(obj2 is DateTime))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8854), new object[2] { byId2.Name, "__BdcLastModifiedTimestamp" }));
			}
			protocolHandlerProperty.Value = ((DateTime)obj2).ToFileTimeUtc();
		}
		else
		{
			protocolHandlerProperty.Value = DateTime.Now.ToFileTimeUtc();
		}
		list.Add(protocolHandlerProperty);
		ProtocolHandlerProperty[] array = new ProtocolHandlerProperty[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	public static string[] GetEntitySecurity(uint entityId)
	{
		IList<string> list = new List<string>();
		if (entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		Entity byId = Entity.GetById(entityId);
		foreach (MethodInstance value in byId.GetMethodInstances().Values)
		{
			if (value.MethodInstanceType != MethodInstanceType.SpecificFinder)
			{
				continue;
			}
			IAccessControlList accessControlList = value.GetAccessControlList();
			foreach (IAccessControlEntry item in accessControlList)
			{
				if ((item.Rights & BdcRights.Execute) == BdcRights.Execute)
				{
					if (item is WindowsAccessControlEntry windowsAccessControlEntry)
					{
						list.Add("W" + windowsAccessControlEntry.Sddl);
					}
					else
					{
						list.Add("G" + item.IdentityName);
					}
				}
			}
			break;
		}
		string[] array = new string[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	private static ChunkingEntityInstanceEnumerator GetEntityInstanceIdEnumerator(uint entityId, uint systemInstanceId)
	{
		if (entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		LobSystemInstance byId = LobSystemInstance.GetById(systemInstanceId);
		Entity byId2 = Entity.GetById(entityId);
		new List<IList<object>>();
		IEntityInstanceEnumerator entityInstanceEnumerator = null;
		try
		{
			foreach (MethodInstance value in byId2.GetMethodInstances().Values)
			{
				if (value.MethodInstanceType == MethodInstanceType.IdEnumerator)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250861u, ULSCat.msoulscat_SPS_BusinessData, "Creating ChunkingEntityInstanceEnumerator off MethodInstance with Id '" + value.Id + "' and SystemInstance with Id '" + byId.Id + "'");
					}
					return new ChunkingEntityInstanceEnumerator(value, byId);
				}
			}
			throw new InvalidProgramException(StringResourceManager.GetString((LocStringId)8856));
		}
		catch (Exception)
		{
			entityInstanceEnumerator?.Close();
			throw;
		}
	}
}
