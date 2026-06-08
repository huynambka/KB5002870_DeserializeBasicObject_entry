using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public static class SearchStaticHelperWrapper
{
	public const string BdcSearchPHTitlePropertyName = "Title";

	public const string BdcSearchPHLastModifiedTimestampPropertyName = "__BdcLastModifiedTimestamp";

	public const string BdcSearchPHUrlPropertyName = "__BdcUrl";

	public const string BdcSearchPHEntityNamePropertyName = "__BdcEntityName";

	public const string BdcSearchPHSystemInstanceNamePropertyName = "__BdcSystemInstanceName";

	public const string BdcSearchPHContentClassPropertyName = "Content-Class";

	private static Type appDomainProxyType = typeof(SearchStaticHelperProxy);

	public static void SetBdcSspContext(string sspAppId)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			SearchStaticHelper.SetStaticBdcSspContext(sspAppId);
			return;
		}
		try
		{
			AppDomainRouter.ExecuteStatic(sspAppId, allowAppDomainCreation: true, "SetStaticBdcSspContext", appDomainProxyType, new object[1] { sspAppId });
		}
		catch (Exception ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926250862u, ULSCat.msoulscat_SPS_BusinessData, "Exception setting SSP context; will unload AppDomain for secondary SSP with Id '" + sspAppId + "'. Exception was: " + ex);
			}
			AppDomainRouter.UnloadSspAppDomain(sspAppId);
			throw;
		}
	}

	public static string NormalizeBdcUri(string sspAppId, string unnormalizedUrl)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.NormalizeBdcUri(unnormalizedUrl);
		}
		return (string)AppDomainRouter.ExecuteStatic(sspAppId, "NormalizeBdcUri", appDomainProxyType, new object[1] { unnormalizedUrl });
	}

	public static uint[] GetSystemInstanceIds(string sspAppId)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.GetSystemInstanceIds();
		}
		return (uint[])AppDomainRouter.ExecuteStatic(sspAppId, "GetSystemInstanceIds", appDomainProxyType, new object[0]);
	}

	public static uint[] GetEntityIds(string sspAppId, uint systemInstanceId)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.GetEntityIds(systemInstanceId);
		}
		return (uint[])AppDomainRouter.ExecuteStatic(sspAppId, "GetEntityIds", appDomainProxyType, new object[1] { systemInstanceId });
	}

	public static EntityInstanceEnumeratorHandle GetEntityInstanceIds(string sspAppId, uint entityId, uint systemInstanceId)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.GetEntityInstanceIds(entityId, systemInstanceId);
		}
		return (EntityInstanceEnumeratorHandle)AppDomainRouter.ExecuteStatic(sspAppId, "GetEntityInstanceIds", appDomainProxyType, new object[2] { entityId, systemInstanceId });
	}

	public static bool AdvanceEntityInstanceEnumerator(string sspAppId, EntityInstanceEnumeratorHandle handle)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.AdvanceEntityInstanceEnumerator(handle);
		}
		return (bool)AppDomainRouter.ExecuteStatic(sspAppId, "AdvanceEntityInstanceEnumerator", appDomainProxyType, new object[1] { handle });
	}

	public static IdPacket GetCurrentIdPacketFromEntityInstanceEnumerator(string sspAppId, EntityInstanceEnumeratorHandle handle)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.GetCurrentIdPacketFromEntityInstanceEnumerator(handle);
		}
		return (IdPacket)AppDomainRouter.ExecuteStatic(sspAppId, "GetCurrentIdPacketFromEntityInstanceEnumerator", appDomainProxyType, new object[1] { handle });
	}

	public static void CloseEntityInstanceEnumerator(string sspAppId, EntityInstanceEnumeratorHandle handle)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			SearchStaticHelper.CloseEntityInstanceEnumerator(handle);
			return;
		}
		AppDomainRouter.ExecuteStatic(sspAppId, "CloseEntityInstanceEnumerator", appDomainProxyType, new object[1] { handle });
	}

	public static object[] GetEntityInstance(string sspAppId, string serializedEntityInstanceId, uint entityId, uint systemInstanceId)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.GetEntityInstance(serializedEntityInstanceId, entityId, systemInstanceId);
		}
		return (object[])AppDomainRouter.ExecuteStatic(sspAppId, "GetEntityInstance", appDomainProxyType, new object[3] { serializedEntityInstanceId, entityId, systemInstanceId });
	}

	public static string[] GetEntitySecurity(string sspAppId, uint entityId)
	{
		if (AppDomainRouter.UsesDefaultAppDomain(sspAppId))
		{
			return SearchStaticHelper.GetEntitySecurity(entityId);
		}
		return (string[])AppDomainRouter.ExecuteStatic(sspAppId, "GetEntitySecurity", appDomainProxyType, new object[1] { entityId });
	}
}
