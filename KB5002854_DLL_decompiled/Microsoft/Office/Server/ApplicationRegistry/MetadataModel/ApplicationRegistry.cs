using System;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ApplicationRegistry
{
	private static object syncRoot = new object();

	private static ILobSystemMaterializer lobSystemMaterializer = MaterializerFactory.CreateLobSystemMaterializer();

	private static ILobSystemInstanceMaterializer lobSystemInstanceMaterializer = MaterializerFactory.CreateLobSystemInstanceMaterializer();

	private static uint[] lobSystemIds = null;

	private static uint lobSystemCacheInvalidationStamp = uint.MaxValue;

	private static uint[] lobSystemInstanceIds = null;

	private static uint lobSystemInstanceCacheInvalidationStamp = uint.MaxValue;

	private ApplicationRegistry()
	{
	}

	public static NamedLobSystemDictionary GetLobSystems()
	{
		if (lobSystemIds == null || lobSystemCacheInvalidationStamp != lobSystemMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot)
			{
				if (lobSystemIds == null || lobSystemCacheInvalidationStamp != lobSystemMaterializer.CacheInvalidationStamp)
				{
					lobSystemIds = lobSystemMaterializer.GetLobSystemIds();
					lobSystemCacheInvalidationStamp = lobSystemMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return lobSystemMaterializer.GetNamedLobSystemDictionary(lobSystemIds);
	}

	public static NamedLobSystemInstanceDictionary GetLobSystemInstances()
	{
		if (lobSystemInstanceIds == null || lobSystemInstanceCacheInvalidationStamp != lobSystemInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot)
			{
				if (lobSystemInstanceIds == null || lobSystemInstanceCacheInvalidationStamp != lobSystemInstanceMaterializer.CacheInvalidationStamp)
				{
					lobSystemInstanceIds = lobSystemInstanceMaterializer.GetLobSystemInstanceIds();
					lobSystemInstanceCacheInvalidationStamp = lobSystemInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return lobSystemInstanceMaterializer.GetNamedLobSystemInstanceDictionary(lobSystemInstanceIds);
	}

	public static LobSystemInstance GetLobSystemInstanceByName(string name)
	{
		PortalLog.EnterFunctionTag(925986676u, ULSCat.msoulscat_applicationregistry_cs, "ApplicationRegistry.GetLobSystemInstanceByName");
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name.Length == 0 || name.Length > 250)
		{
			throw new ArgumentOutOfRangeException("name", name);
		}
		LobSystemInstance lobSystemInstance = null;
		lobSystemInstance = ((lobSystemInstanceIds != null && lobSystemInstanceCacheInvalidationStamp == lobSystemInstanceMaterializer.CacheInvalidationStamp) ? lobSystemInstanceMaterializer.GetLobSystemInstanceByName(name, lobSystemInstanceIds) : GetLobSystemInstances()[name]);
		PortalLog.LeaveFunctionTag(925986677u, ULSCat.msoulscat_applicationregistry_cs, "ApplicationRegistry.GetLobSystemInstanceByName");
		return lobSystemInstance;
	}
}
