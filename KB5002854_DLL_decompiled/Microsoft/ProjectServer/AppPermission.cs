using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.ProjectServer;

[Serializable]
internal class AppPermission
{
	internal static IEnumerable<AppPermission> CurrentRequest
	{
		get
		{
			if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.AppIdentifier != null)
			{
				return AppPermissionCollection.Instance.GetByAppId(SPAppRequestContext.Current.AppIdentifier);
			}
			return null;
		}
	}

	public string AppPrincipalName { get; set; }

	public string Scope { get; set; }

	public AppPermissions.Right Perm { get; set; }

	public Guid ProjectUID { get; set; }

	public Guid ClientId { get; set; }

	internal static AppPermission[] DeserializeProjectPerms(byte[] perms)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		if (perms == null)
		{
			ULS.SendTraceTag(3027280u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "The permissions binary is null, so nothing to deserialize.");
			return null;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream memoryStream = new MemoryStream(perms, writable: false);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		Type[] array = new Type[4]
		{
			typeof(AppPermission),
			typeof(AppPermission[]),
			typeof(Guid),
			typeof(string)
		};
		string text = "Class: AppPermission Method: DeserializeProjectPerms";
		SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)array, true, true, text);
		binaryFormatter.Binder = (SerializationBinder)(object)binder;
		AppPermission[] array2 = binaryFormatter.Deserialize(memoryStream) as AppPermission[];
		if (array2 == null)
		{
			ULS.SendTraceTag(3027281u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "No apppermissions returned as the deserialized permissions from the app request context did not have any permissions.");
		}
		return array2;
	}

	public static bool Check(AppPermissions.Scope type, AppPermissions.Right perms, Guid projectId = default(Guid))
	{
		return Check(type, perms, CurrentRequest, projectId);
	}

	private static bool Check(AppPermissions.Scope type, AppPermissions.Right perms, IEnumerable<AppPermission> appPerms, Guid projectId = default(Guid))
	{
		string scope = type.ToString();
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose))
		{
			StringBuilder permsToLog = new StringBuilder();
			appPerms?.Apply(delegate(AppPermission p)
			{
				permsToLog.AppendFormat("AppPrincipalName={0}, ClientId={1}, Perm={2}, ProjectUID={3}, Scope={4}\n", p.AppPrincipalName, p.ClientId, p.Perm, p.ProjectUID, p.Scope);
			});
			ULS.SendTraceWithCallStackTag(17950878u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Performing app permission checks for scope {0}. Permissions: {1}. The app permissions received are [{2}] and the projectId is {3} ", type, perms, permsToLog.ToString(), projectId);
		}
		if (appPerms != null && !appPerms.Any((AppPermission entry) => (perms & entry.Perm) != AppPermissions.Right.None && string.Equals(scope, entry.Scope, StringComparison.OrdinalIgnoreCase) && projectId == entry.ProjectUID))
		{
			if (AllowWorkflow(type, perms) && SPAppRequestContext.Current != null)
			{
				return SPAppRequestContext.Current.AppIdentifier == AppPermissionCollection.Instance.WorkFlowAppId;
			}
			return false;
		}
		return true;
	}

	private static bool AllowWorkflow(AppPermissions.Scope type, AppPermissions.Right perms)
	{
		switch (type)
		{
		case AppPermissions.Scope.Workflow:
			return perms == AppPermissions.Right.Elevate;
		case AppPermissions.Scope.BasicProjectAll:
		case AppPermissions.Scope.EnterpriseResources:
		{
			AppPermissions.Right right = AppPermissions.Right.Read | AppPermissions.Right.Write;
			if ((perms & ~right) == 0)
			{
				return (perms & right) != 0;
			}
			return false;
		}
		case AppPermissions.Scope.Reporting:
			return perms == AppPermissions.Right.Read;
		default:
			return false;
		}
	}

	public static bool Check(string appId, AppPermissions.Scope type, AppPermissions.Right perms, Guid siteGuid, Guid projectId = default(Guid))
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		AppPermission[] appPerms = null;
		using (IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(siteGuid, (SPUrlZone)0))
		{
			if (platformContext.PWAWebId == Guid.Empty)
			{
				return false;
			}
			SPWeb val = platformContext.Site.OpenWeb(platformContext.PWAWebId);
			try
			{
				SPAppPrincipalPermissionsManager val2 = new SPAppPrincipalPermissionsManager(val);
				SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(val);
				SPAppPrincipal val3 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromNameIdentifier(appId));
				byte[] appPrincipalSiteSubscriptionPermission = val2.GetAppPrincipalSiteSubscriptionPermission(val3, new Guid("99dce5f7-7743-4b6d-89d4-5bfbbbc2ef63"));
				if (appPrincipalSiteSubscriptionPermission == null)
				{
					return false;
				}
				appPerms = DeserializeProjectPerms(appPrincipalSiteSubscriptionPermission);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return Check(type, perms, appPerms, projectId);
	}
}
