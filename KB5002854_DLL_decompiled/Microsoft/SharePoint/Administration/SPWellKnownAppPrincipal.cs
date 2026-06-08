using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("BF8EA125-7930-48AB-9667-91554B959189")]
public sealed class SPWellKnownAppPrincipal : SPPersistedObject
{
	[Persisted]
	private string clientId;

	[Persisted]
	private bool allowAppOnlyPolicy;

	[Persisted]
	private string permissionXml;

	[Persisted]
	private List<SPWellKnownAppPermission> permissions;

	public string ClientId
	{
		get
		{
			return clientId;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(null, value);
			}
			clientId = value;
		}
	}

	internal bool AllowAppOnlyPolicy => allowAppOnlyPolicy;

	public string PermissionXml
	{
		get
		{
			return permissionXml;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				allowAppOnlyPolicy = false;
			}
			else
			{
				SPAppPermissionRequestXmlAppInfo sPAppPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(value);
				allowAppOnlyPolicy = sPAppPermissionRequestXmlAppInfo.AllowAppOnlyPolicy;
			}
			permissionXml = value;
		}
	}

	internal List<SPWellKnownAppPermission> Permissions => permissions;

	public SPWellKnownAppPrincipal()
		: this(default(Guid).ToString())
	{
	}

	public SPWellKnownAppPrincipal(string clientId)
		: this(clientId, null)
	{
	}

	public SPWellKnownAppPrincipal(string clientId, string persmissionXml)
		: this(clientId, persmissionXml, SPWebService.ContentService)
	{
	}

	internal SPWellKnownAppPrincipal(string clientId, string persmissionXml, SPPersistedObject parent)
		: base(clientId, parent)
	{
		this.clientId = clientId;
		PermissionXml = persmissionXml;
		permissions = new List<SPWellKnownAppPermission>();
	}

	public override void Update()
	{
		Permissions.Clear();
		if (!string.IsNullOrWhiteSpace(PermissionXml))
		{
			ULS.SendTraceTag(4030726u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Updating permissions for well-known app principal [ClientId = {0}, PermissionXml= {1}]", ClientId, PermissionXml);
			XElement permissionRequestXml = SPAppPermissionProvider.CreatePermissionsXElement(PermissionXml);
			ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
			foreach (SPAppPermissionProvider item in readOnlyCollection)
			{
				SPAppPermissionRequestContext sPAppPermissionRequestContext = new SPAppPermissionRequestContext();
				sPAppPermissionRequestContext.PermissionRequestXml = permissionRequestXml;
				item.PermissionRequestContext = sPAppPermissionRequestContext;
				ULS.SendTraceTag(4030727u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Calling permissionProvider [ProviderName = {0}] for principal [ClientId = {1}] to grant permissions without user consent", item.DisplayName, ClientId);
				item.GrantPermissionsWithoutConsent(sPAppPermissionRequestContext);
				if (item.PermissionRequestContext.GetTenantScopedPermissions() != null)
				{
					SPWellKnownAppPermission sPWellKnownAppPermission = new SPWellKnownAppPermission();
					sPWellKnownAppPermission.ProviderTypeId = item.GetType().GUID;
					sPWellKnownAppPermission.Permissions = item.PermissionRequestContext.GetTenantScopedPermissions();
					ULS.SendTraceTag(4030728u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Granting permissions for well-known app principal [Perm = {0}, ProviderTypeId = {1}, ClientId = {2}]", BitConverter.ToString(sPWellKnownAppPermission.Permissions), sPWellKnownAppPermission.ProviderTypeId.ToString(), ClientId);
					Permissions.Add(sPWellKnownAppPermission);
				}
			}
		}
		base.Update();
	}

	public static bool TryGetWellKnownAppPrincipal(string clientId, out SPWellKnownAppPrincipal wellKnownAppPrincipal)
	{
		wellKnownAppPrincipal = null;
		bool result = false;
		if (string.IsNullOrWhiteSpace(clientId))
		{
			ULS.SendTraceTag(4030729u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ClientId is null, empty or whitespace.");
			return result;
		}
		foreach (SPWellKnownAppPrincipal wellKnownAppPrincipal2 in SPWebService.ContentService.WellKnownAppPrincipals)
		{
			if (string.Compare(wellKnownAppPrincipal2.ClientId, clientId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = true;
				wellKnownAppPrincipal = wellKnownAppPrincipal2;
				break;
			}
		}
		return result;
	}

	internal static SPWellKnownAppPrincipal Create(string clientId, string permissionsXml, SPWebService webService)
	{
		if (string.IsNullOrWhiteSpace(clientId))
		{
			throw new ArgumentNullException("clientId");
		}
		if (webService == null)
		{
			throw new ArgumentNullException("webService");
		}
		SPWellKnownAppPrincipal sPWellKnownAppPrincipal = new SPWellKnownAppPrincipal(clientId, permissionsXml, webService);
		sPWellKnownAppPrincipal.Update();
		return sPWellKnownAppPrincipal;
	}
}
