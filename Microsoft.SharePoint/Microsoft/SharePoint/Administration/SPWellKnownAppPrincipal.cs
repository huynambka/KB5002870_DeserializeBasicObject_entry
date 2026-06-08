using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A7F RID: 2687
	[Guid("BF8EA125-7930-48AB-9667-91554B959189")]
	public sealed class SPWellKnownAppPrincipal : SPPersistedObject
	{
		// Token: 0x1700213A RID: 8506
		// (get) Token: 0x060072D0 RID: 29392 RVA: 0x0034DBA7 File Offset: 0x0034BDA7
		// (set) Token: 0x060072D1 RID: 29393 RVA: 0x0034DBAF File Offset: 0x0034BDAF
		public string ClientId
		{
			get
			{
				return this.clientId;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					throw new ArgumentException(null, value);
				}
				this.clientId = value;
			}
		}

		// Token: 0x1700213B RID: 8507
		// (get) Token: 0x060072D2 RID: 29394 RVA: 0x0034DBC8 File Offset: 0x0034BDC8
		internal bool AllowAppOnlyPolicy
		{
			get
			{
				return this.allowAppOnlyPolicy;
			}
		}

		// Token: 0x1700213C RID: 8508
		// (get) Token: 0x060072D3 RID: 29395 RVA: 0x0034DBD0 File Offset: 0x0034BDD0
		// (set) Token: 0x060072D4 RID: 29396 RVA: 0x0034DBD8 File Offset: 0x0034BDD8
		public string PermissionXml
		{
			get
			{
				return this.permissionXml;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					this.allowAppOnlyPolicy = false;
				}
				else
				{
					SPAppPermissionRequestXmlAppInfo spappPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(value);
					this.allowAppOnlyPolicy = spappPermissionRequestXmlAppInfo.AllowAppOnlyPolicy;
				}
				this.permissionXml = value;
			}
		}

		// Token: 0x1700213D RID: 8509
		// (get) Token: 0x060072D5 RID: 29397 RVA: 0x0034DC10 File Offset: 0x0034BE10
		internal List<SPWellKnownAppPermission> Permissions
		{
			get
			{
				return this.permissions;
			}
		}

		// Token: 0x060072D6 RID: 29398 RVA: 0x0034DC18 File Offset: 0x0034BE18
		public SPWellKnownAppPrincipal()
			: this(default(Guid).ToString())
		{
		}

		// Token: 0x060072D7 RID: 29399 RVA: 0x0034DC42 File Offset: 0x0034BE42
		public SPWellKnownAppPrincipal(string clientId)
			: this(clientId, null)
		{
		}

		// Token: 0x060072D8 RID: 29400 RVA: 0x0034DC4C File Offset: 0x0034BE4C
		public SPWellKnownAppPrincipal(string clientId, string persmissionXml)
			: this(clientId, persmissionXml, SPWebService.ContentService)
		{
		}

		// Token: 0x060072D9 RID: 29401 RVA: 0x0034DC5B File Offset: 0x0034BE5B
		internal SPWellKnownAppPrincipal(string clientId, string persmissionXml, SPPersistedObject parent)
			: base(clientId, parent)
		{
			this.clientId = clientId;
			this.PermissionXml = persmissionXml;
			this.permissions = new List<SPWellKnownAppPermission>();
		}

		// Token: 0x060072DA RID: 29402 RVA: 0x0034DC80 File Offset: 0x0034BE80
		public override void Update()
		{
			this.Permissions.Clear();
			if (!string.IsNullOrWhiteSpace(this.PermissionXml))
			{
				ULS.SendTraceTag(4030726U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Updating permissions for well-known app principal [ClientId = {0}, PermissionXml= {1}]", new object[] { this.ClientId, this.PermissionXml });
				XElement xelement = SPAppPermissionProvider.CreatePermissionsXElement(this.PermissionXml);
				ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
				foreach (SPAppPermissionProvider spappPermissionProvider in readOnlyCollection)
				{
					SPAppPermissionRequestContext spappPermissionRequestContext = new SPAppPermissionRequestContext();
					spappPermissionRequestContext.PermissionRequestXml = xelement;
					spappPermissionProvider.PermissionRequestContext = spappPermissionRequestContext;
					ULS.SendTraceTag(4030727U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Calling permissionProvider [ProviderName = {0}] for principal [ClientId = {1}] to grant permissions without user consent", new object[] { spappPermissionProvider.DisplayName, this.ClientId });
					spappPermissionProvider.GrantPermissionsWithoutConsent(spappPermissionRequestContext);
					if (spappPermissionProvider.PermissionRequestContext.GetTenantScopedPermissions() != null)
					{
						SPWellKnownAppPermission spwellKnownAppPermission = new SPWellKnownAppPermission();
						spwellKnownAppPermission.ProviderTypeId = spappPermissionProvider.GetType().GUID;
						spwellKnownAppPermission.Permissions = spappPermissionProvider.PermissionRequestContext.GetTenantScopedPermissions();
						ULS.SendTraceTag(4030728U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Granting permissions for well-known app principal [Perm = {0}, ProviderTypeId = {1}, ClientId = {2}]", new object[]
						{
							BitConverter.ToString(spwellKnownAppPermission.Permissions),
							spwellKnownAppPermission.ProviderTypeId.ToString(),
							this.ClientId
						});
						this.Permissions.Add(spwellKnownAppPermission);
					}
				}
			}
			base.Update();
		}

		// Token: 0x060072DB RID: 29403 RVA: 0x0034DE2C File Offset: 0x0034C02C
		public static bool TryGetWellKnownAppPrincipal(string clientId, out SPWellKnownAppPrincipal wellKnownAppPrincipal)
		{
			wellKnownAppPrincipal = null;
			bool flag = false;
			if (string.IsNullOrWhiteSpace(clientId))
			{
				ULS.SendTraceTag(4030729U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ClientId is null, empty or whitespace.");
				return flag;
			}
			foreach (SPWellKnownAppPrincipal spwellKnownAppPrincipal in SPWebService.ContentService.WellKnownAppPrincipals)
			{
				if (string.Compare(spwellKnownAppPrincipal.ClientId, clientId, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					wellKnownAppPrincipal = spwellKnownAppPrincipal;
					break;
				}
			}
			return flag;
		}

		// Token: 0x060072DC RID: 29404 RVA: 0x0034DEB4 File Offset: 0x0034C0B4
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
			SPWellKnownAppPrincipal spwellKnownAppPrincipal = new SPWellKnownAppPrincipal(clientId, permissionsXml, webService);
			spwellKnownAppPrincipal.Update();
			return spwellKnownAppPrincipal;
		}

		// Token: 0x04004294 RID: 17044
		[Persisted]
		private string clientId;

		// Token: 0x04004295 RID: 17045
		[Persisted]
		private bool allowAppOnlyPolicy;

		// Token: 0x04004296 RID: 17046
		[Persisted]
		private string permissionXml;

		// Token: 0x04004297 RID: 17047
		[Persisted]
		private List<SPWellKnownAppPermission> permissions;
	}
}
