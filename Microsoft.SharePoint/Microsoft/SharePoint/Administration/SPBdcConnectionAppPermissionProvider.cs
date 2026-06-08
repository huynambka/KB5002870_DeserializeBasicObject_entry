using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000768 RID: 1896
	[Guid("387db76f-037d-489b-b8f7-905ccf8adb9c")]
	internal sealed class SPBdcConnectionAppPermissionProvider : SPAppPermissionProvider
	{
		// Token: 0x060049DD RID: 18909 RVA: 0x002419A0 File Offset: 0x0023FBA0
		public override bool CanHandle(Uri permissionRequestScope)
		{
			string text = permissionRequestScope.ToString();
			return string.Compare(text, "http://sharepoint/bcs/connection", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x002419C5 File Offset: 0x0023FBC5
		public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
		{
			if (SPBdcConnectionAppPermissionProvider.ShouldShowPermissionProviderUI(permissionRequestContext))
			{
				return new SPBdcConnectionAppPermissionProvider.SPBdcConnectionAppPermissionUI(permissionRequestContext);
			}
			return null;
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x002419D8 File Offset: 0x0023FBD8
		public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
		{
			if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionRequestXml, new Uri("http://sharepoint/bcs/connection")))
			{
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("BdcConnectionAppPermissionProviderPermissionsDescription", new object[0])));
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
			}
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x00241A2C File Offset: 0x0023FC2C
		public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
		{
			if (permRequestContext == null || string.IsNullOrWhiteSpace(permRequestContext.PermissionScopeString) || !DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.BdcConnectionAppPermissionScopes, null, null))
			{
				ULS.SendTraceTag(6686940U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App permissions scopes feature for Bdc Connection is disabled");
				return;
			}
			IList<string> list = null;
			if (!SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionScopeString, "BCSConnection", out list))
			{
				ULS.SendTraceTag(6686941U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App doesn't contain the permission request for BCSConnection scope");
				return;
			}
			string text = "Read";
			bool flag = false;
			if (list != null && list.Count > 0)
			{
				foreach (string text2 in list)
				{
					if (string.Compare(text, text2, StringComparison.InvariantCultureIgnoreCase) != 0)
					{
						ULS.SendTraceTag(6686942U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The app permission right for Bdc Connection [permissions = {0}] is not supported", new object[] { permRequestContext.PermissionScopeString });
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					SPAppPrincipalPermission spappPrincipalPermission = new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.Read);
					permRequestContext.SetTenantScopedPermissions(spappPrincipalPermission.ToBinary());
					ULS.SendTraceTag(6686943U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Granting BDC Connection permissions from token [ProviderName = {0}]", new object[] { this.DisplayName });
				}
			}
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x00241B68 File Offset: 0x0023FD68
		public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
		{
			if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionRequestXml, new Uri("http://sharepoint/bcs/connection")))
			{
				return new string[] { SPResource.GetString("BdcConnectionAppPermissionProviderPermissionsDescription", new object[0]) };
			}
			return null;
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x00241BA4 File Offset: 0x0023FDA4
		public override void RemovePermission(SPWeb hostWeb, string appId)
		{
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(hostWeb);
			appRegistrationAdmin.RemoveAppPermission(appId, new Guid?(new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c")));
			ULS.SendTraceTag(1339846U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully removed permissions to Bdc connections for app {0}.", new object[] { appId });
		}

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060049E3 RID: 18915 RVA: 0x00241BF0 File Offset: 0x0023FDF0
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("BdcConnectionAppPermissionProviderDisplayName", new object[0]);
			}
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x00241C02 File Offset: 0x0023FE02
		protected override IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
		{
			if (!this.CanHandle(permissionRequestScope))
			{
				throw new InvalidOperationException();
			}
			return Enumerable.Empty<Guid>();
		}

		// Token: 0x060049E5 RID: 18917 RVA: 0x00241C18 File Offset: 0x0023FE18
		protected override IEnumerable<string> GetMissingServiceDependencyNames(Uri permissionRequestScope, SPWeb hostWeb)
		{
			if (!this.CanHandle(permissionRequestScope))
			{
				throw new InvalidOperationException();
			}
			string[] array = new string[] { "SPO_Enterprise", "SPO_MidSize", "SPO_Standard", "SPO_Yammer" };
			SPSiteSubscription siteSubscription = hostWeb.Site.SiteSubscription;
			bool flag = false;
			if (siteSubscription != null && siteSubscription.Id != SPSiteSubscriptionIdentifier.Default)
			{
				foreach (string text in array)
				{
					if (SPTenantAdmin.CheckTenantLicenses(siteSubscription, new string[] { text }))
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				try
				{
					SPBdcConnectionAppPermissionProvider.GetBdcConnections(ConnectionSettingsType.OData);
				}
				catch (SPException ex)
				{
					flag = false;
					ULS.SendTraceTag(2449427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The Secure Store Service is either unavailable or not running in the farm. Secure Store Service is required for Apps which use BDC connections. {0}", new object[] { ex.ToString() });
				}
				catch (Exception ex2)
				{
					if (string.Compare(ex2.GetType().ToString(), "Microsoft.Office.Server.ProductExpiredException", StringComparison.Ordinal) == 0)
					{
						flag = false;
						ULS.SendTraceTag(2449428U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The Secure Store Service is unavailable for this product or SKU. Secure Store Service is required for Apps which use BDC connections. {0}", new object[] { ex2.ToString() });
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(2449429U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unexpected error while trying to retrieve BDC connections from the Secure Store Service. The Secure Store Service may be unavailable or not running in the farm. Secure Store Service is required for Apps which use BDC connections. {0}", new object[] { ex2.ToString() });
					}
				}
			}
			if (!flag)
			{
				return new string[] { SPResource.GetString("SecureStoreServiceDisplayName", new object[0]) };
			}
			return Enumerable.Empty<string>();
		}

		// Token: 0x060049E6 RID: 18918 RVA: 0x00241DC0 File Offset: 0x0023FFC0
		private static bool ShouldShowPermissionProviderUI(SPAppPermissionRequestContext permissionRequestContext)
		{
			return SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionRequestContext.PermissionRequestXml, new Uri("http://sharepoint/bcs/connection"));
		}

		// Token: 0x060049E7 RID: 18919 RVA: 0x00241DDC File Offset: 0x0023FFDC
		internal static bool IsBdcConnectionExist(string connectionId)
		{
			Exception ex = null;
			IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
			ConnectionSettings connectionSettings = null;
			try
			{
				connectionSettings = connectionSettingsProvider.GetConnectionSettings(connectionId, false);
			}
			catch (SecureStoreConnectionSettingsNotFoundException)
			{
				ULS.SendTraceTag(2183958U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Connection Setting with Id : '{0}' is missing in Secure Store", new object[] { connectionId });
			}
			catch (SecureStoreException ex2)
			{
				ex = ex2;
			}
			catch (SPEndpointAddressNotFoundException ex3)
			{
				ex = ex3;
			}
			catch (ServerTooBusyException ex4)
			{
				ex = ex4;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(2183959U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the connection for connection id : {0} from Secure Store. {1}", new object[]
				{
					connectionId,
					ex.ToString()
				});
				throw new SPException(SPResource.GetString("FailedToGetListOfBdcConnections", new object[0]), ex);
			}
			return connectionSettings != null;
		}

		// Token: 0x060049E8 RID: 18920 RVA: 0x00241EC0 File Offset: 0x002400C0
		internal static bool IsBdcMetadataConnectionExist(string connectionId)
		{
			Exception ex = null;
			IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
			ConnectionSettings connectionSettings = null;
			try
			{
				connectionSettings = connectionSettingsProvider.GetChildConnectionSettings(connectionId);
			}
			catch (SecureStoreConnectionSettingsNotFoundException)
			{
				ULS.SendTraceTag(2183960U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Metadata connection does not exist for Connection Setting with Id : '{0}' is missing in Secure Store", new object[] { connectionId });
			}
			catch (SecureStoreException ex2)
			{
				ex = ex2;
			}
			catch (SPEndpointAddressNotFoundException ex3)
			{
				ex = ex3;
			}
			catch (ServerTooBusyException ex4)
			{
				ex = ex4;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(2183961U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the Metadata connection for connection id : {0} from Secure Store. {1}", new object[]
				{
					connectionId,
					ex.ToString()
				});
				throw new SPException(SPResource.GetString("FailedToGetListOfBdcConnections", new object[0]), ex);
			}
			return connectionSettings != null;
		}

		// Token: 0x060049E9 RID: 18921 RVA: 0x00241FA0 File Offset: 0x002401A0
		internal static IEnumerable<ConnectionSettings> GetBdcConnections(ConnectionSettingsType connectionType)
		{
			IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
			IEnumerable<ConnectionSettings> enumerable = null;
			Exception ex = null;
			try
			{
				enumerable = connectionSettingsProvider.GetAllConnectionSettings(connectionType);
			}
			catch (SecureStoreException ex2)
			{
				ex = ex2;
			}
			catch (SPEndpointAddressNotFoundException ex3)
			{
				ex = ex3;
			}
			catch (ServerTooBusyException ex4)
			{
				ex = ex4;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(1624142U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the list of external connections from Secure Store. {0}", new object[] { ex.ToString() });
				throw new SPException(SPResource.GetString("FailedToGetListOfBdcConnections", new object[0]), ex);
			}
			return enumerable;
		}

		// Token: 0x060049EA RID: 18922 RVA: 0x00242044 File Offset: 0x00240244
		internal static ConnectionSettings GetBdcConnection(string connectionId, out ConnectionSettings metadataConnection)
		{
			IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
			ConnectionSettings connectionSettings = null;
			Exception ex = null;
			metadataConnection = null;
			try
			{
				connectionSettings = connectionSettingsProvider.GetConnectionSettings(connectionId, false);
				metadataConnection = connectionSettingsProvider.GetChildConnectionSettings(connectionId);
			}
			catch (SecureStoreConnectionSettingsNotFoundException ex2)
			{
				ex = ex2;
			}
			catch (SecureStoreException ex3)
			{
				ex = ex3;
			}
			catch (SPEndpointAddressNotFoundException ex4)
			{
				ex = ex4;
			}
			catch (ServerTooBusyException ex5)
			{
				ex = ex5;
			}
			if (connectionSettings == null && ex != null)
			{
				ULS.SendTraceTag(1667092U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get BDC connection with name '{0}' from Secure Store. {1}", new object[]
				{
					connectionId,
					ex.ToString()
				});
				throw new SPException(SPResource.GetString("FailedToGetBdcConnection", new object[] { connectionId }), ex);
			}
			return connectionSettings;
		}

		// Token: 0x060049EB RID: 18923 RVA: 0x00242118 File Offset: 0x00240318
		internal static string[] GetPermissibleConnectionsForApp(SPServiceContext serviceContext, string appId, bool throwIfAppNotExists = true)
		{
			return SPBdcConnectionAppPermissionProvider.GetAppPermissions(serviceContext, appId, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"), throwIfAppNotExists);
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x0024212C File Offset: 0x0024032C
		internal static void CheckIfAppIsAuthorizedToUseConnection(string appIdentifier, string connectionSettingsId, ConnectionSettingsType connectionType)
		{
			IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
			bool flag = false;
			string[] permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.Current, appIdentifier, true);
			foreach (string text in permissibleConnectionsForApp)
			{
				if (connectionType == ConnectionSettingsType.OData && string.Compare(connectionSettingsId, text, StringComparison.Ordinal) == 0)
				{
					flag = true;
					break;
				}
				if (connectionType == ConnectionSettingsType.ODataMetadata && string.Compare(connectionSettingsId, text, StringComparison.Ordinal) == 0)
				{
					ConnectionSettings childConnectionSettings = connectionSettingsProvider.GetChildConnectionSettings(text);
					if (childConnectionSettings != null)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				string @string = SPResource.GetString("BdcConnectionAccessDenied", new object[] { appIdentifier, connectionSettingsId });
				ULS.SendTraceTag(1890499U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, @string);
				throw new UnauthorizedAccessException(@string);
			}
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x002421DC File Offset: 0x002403DC
		internal static string[] GetAppPermissions(SPServiceContext serviceContext, string appId, Guid providerTypeId, bool throwIfAppNotExists = true)
		{
			AppRegistration appRegistration = new AppRegistration(serviceContext);
			SPAppPrincipalWithTenantPermissions spappPrincipalWithTenantPermissions = null;
			Exception ex = null;
			try
			{
				spappPrincipalWithTenantPermissions = appRegistration.GetAppPermissions(appId, new Guid?(providerTypeId), throwIfAppNotExists);
			}
			catch (SPEndpointAddressNotFoundException ex2)
			{
				ex = ex2;
			}
			catch (ServerTooBusyException ex3)
			{
				ex = ex3;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(1667093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the list of permissions which the App '{0}' has been granted to by the permission provider '{1}' from the App management shared service. {2}", new object[]
				{
					appId,
					providerTypeId,
					ex.ToString()
				});
				throw new SPException(SPResource.GetString("FailedToGetPermissionsForApp", new object[] { appId }), ex);
			}
			if (spappPrincipalWithTenantPermissions != null && spappPrincipalWithTenantPermissions.Permissions.Count > 0)
			{
				SPAppPrincipalTenantPermissionInfo spappPrincipalTenantPermissionInfo = spappPrincipalWithTenantPermissions.Permissions[0];
				byte[] permBinary = spappPrincipalTenantPermissionInfo.GetPermBinary();
				if (permBinary != null)
				{
					string @string = Encoding.Unicode.GetString(permBinary);
					return BdcClientUtil.SplitStrings(@string);
				}
			}
			return new string[0];
		}

		// Token: 0x060049EE RID: 18926 RVA: 0x002422D4 File Offset: 0x002404D4
		internal static void GrantAppPermissions(SPWeb web, string appId, string permissionId, Guid providerTypeId)
		{
			string[] appPermissions = SPBdcConnectionAppPermissionProvider.GetAppPermissions(SPServiceContext.GetContext(web.Site), appId, providerTypeId, true);
			if (appPermissions.Contains(permissionId))
			{
				return;
			}
			string[] array = new string[appPermissions.Length + 1];
			Array.Copy(appPermissions, array, appPermissions.Length);
			array[appPermissions.Length] = permissionId;
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
			Exception ex = null;
			try
			{
				SPAppPrincipalInfo appInfo = appRegistrationAdmin.GetAppInfo(appId);
				appRegistrationAdmin.PutAppPermission(new SPAppPrincipalTenantPermissionInfo(appInfo, providerTypeId)
				{
					Perm = Encoding.Unicode.GetBytes(BdcClientUtil.CombineStrings(array))
				});
			}
			catch (SPEndpointAddressNotFoundException ex2)
			{
				ex = ex2;
			}
			catch (ServerTooBusyException ex3)
			{
				ex = ex3;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(1667094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to grant permissions to App '{0}' on connection or target application '{1}' for providerTypeId '{2}'. {3}", new object[]
				{
					appId,
					permissionId,
					providerTypeId,
					ex.ToString()
				});
				throw new SPException(SPResource.GetString("FailedToGrantPermissionsToApp", new object[] { appId, permissionId }), ex);
			}
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x002423F0 File Offset: 0x002405F0
		internal static string[] GetPermissibleTargetApplicationsForApp(SPServiceContext serviceContext, string appId)
		{
			return SPBdcConnectionAppPermissionProvider.GetAppPermissions(serviceContext, appId, new Guid("ba328b59-b160-4e33-8ec5-5841725f877a"), true);
		}

		// Token: 0x060049F0 RID: 18928 RVA: 0x00242404 File Offset: 0x00240604
		internal static void GrantAppPermissionsOnTargetApplication(SPWeb web, string appId, string targetApplicationId)
		{
			SPBdcConnectionAppPermissionProvider.GrantAppPermissions(web, appId, targetApplicationId, new Guid("ba328b59-b160-4e33-8ec5-5841725f877a"));
		}

		// Token: 0x04002E07 RID: 11783
		private const string ScopeConnectionUriString = "http://sharepoint/bcs/connection";

		// Token: 0x04002E08 RID: 11784
		private const string ScopeAlias = "BCSConnection";

		// Token: 0x04002E09 RID: 11785
		private const string Nbsp = "&#160;";

		// Token: 0x04002E0A RID: 11786
		private const string TargetApplicationPermissionProviderTypeId = "ba328b59-b160-4e33-8ec5-5841725f877a";

		// Token: 0x02000769 RID: 1897
		private class SPBdcConnectionAppPermissionUI : CompositeControl
		{
			// Token: 0x060049F2 RID: 18930 RVA: 0x00242420 File Offset: 0x00240620
			public SPBdcConnectionAppPermissionUI(SPAppPermissionRequestContext permissionRequestContext)
			{
				this.m_permissonRequestContext = permissionRequestContext;
				this.m_permissonRequestContext.PermissionGranting += new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantingAccess);
				this.m_permissonRequestContext.PermissionGrant += new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantAccess);
				this.isUserAdminScope = this.IsCurrentUserAdmin();
			}

			// Token: 0x060049F3 RID: 18931 RVA: 0x00242474 File Offset: 0x00240674
			protected override void CreateChildControls()
			{
				base.CreateChildControls();
				this.m_labelTitle = new Label();
				this.m_labelTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BdcConnectionAppPermissionProviderUITitleText", new object[0]));
				this.m_listConnections = new CheckBoxList();
				this.m_connectionsPanel = new Panel();
				this.m_connectionsPanel.ScrollBars = ScrollBars.Vertical;
				this.m_connectionsPanel.Controls.Add(this.m_labelTitle);
				this.m_connectionsPanel.Controls.Add(this.m_listConnections);
				this.Controls.Add(this.m_connectionsPanel);
				string text = "Read";
				string permissionRequestRight = this.GetPermissionRequestRight();
				if (string.IsNullOrEmpty(permissionRequestRight) || string.Compare(permissionRequestRight, text, StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppBdcConnectionPermissionRight", new object[] { permissionRequestRight, "http://sharepoint/bcs/connection", text }));
				}
				this.BindListToConnections();
			}

			// Token: 0x060049F4 RID: 18932 RVA: 0x00242560 File Offset: 0x00240760
			protected override void RenderContents(HtmlTextWriter writer)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.m_labelTitle.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.m_listConnections.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
			}

			// Token: 0x060049F5 RID: 18933 RVA: 0x002425BA File Offset: 0x002407BA
			private void GrantingAccess(object sender, EventArgs args)
			{
				this.EnsureChildControls();
			}

			// Token: 0x060049F6 RID: 18934 RVA: 0x002425C4 File Offset: 0x002407C4
			private void GrantAccess(object sender, EventArgs args)
			{
				this.EnsureChildControls();
				if (this.isUserAdminScope)
				{
					List<string> list = new List<string>(1);
					foreach (object obj in this.m_listConnections.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							list.Add(listItem.Value);
						}
					}
					this.m_permissonRequestContext.SetTenantScopedPermissions(Encoding.Unicode.GetBytes(BdcClientUtil.CombineStrings(list.ToArray())));
				}
			}

			// Token: 0x060049F7 RID: 18935 RVA: 0x00242664 File Offset: 0x00240864
			public override void Dispose()
			{
				if (this.m_permissonRequestContext != null)
				{
					this.m_permissonRequestContext.PermissionGranting -= new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantingAccess);
					this.m_permissonRequestContext.PermissionGrant -= new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantAccess);
				}
				if (this.m_labelTitle != null)
				{
					this.m_labelTitle.Dispose();
					this.m_labelTitle = null;
				}
				if (this.m_listConnections != null)
				{
					this.m_listConnections.Dispose();
					this.m_listConnections = null;
				}
				if (this.m_connectionsPanel != null)
				{
					this.m_connectionsPanel.Dispose();
					this.m_connectionsPanel = null;
				}
				base.Dispose();
			}

			// Token: 0x060049F8 RID: 18936 RVA: 0x00242728 File Offset: 0x00240928
			private string GetPermissionRequestRight()
			{
				string text = string.Empty;
				IEnumerable<XElement> enumerable = from elem in this.m_permissonRequestContext.PermissionRequestXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement)
					where elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null && elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value == "http://sharepoint/bcs/connection"
					select elem;
				XElement xelement = enumerable.FirstOrDefault<XElement>();
				if (xelement != null && xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute) != null)
				{
					text = xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute).Value;
				}
				return text;
			}

			// Token: 0x060049F9 RID: 18937 RVA: 0x002427A4 File Offset: 0x002409A4
			private void BindListToConnections()
			{
				this.m_listConnections.Items.Clear();
				IEnumerable<ConnectionSettings> bdcConnections = SPBdcConnectionAppPermissionProvider.GetBdcConnections(ConnectionSettingsType.OData);
				if (bdcConnections.Any<ConnectionSettings>())
				{
					string[] permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.Current, this.m_permissonRequestContext.AppId, false);
					foreach (ConnectionSettings connectionSettings in bdcConnections.OrderBy<ConnectionSettings, string>((ConnectionSettings connection) => connection.Name))
					{
						string text = SPHttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(connectionSettings.Description) ? connectionSettings.Name : SPResource.GetString("BdcConnectionDisplayFormatString", new object[] { connectionSettings.Name, connectionSettings.Description }));
						ListItem listItem = new ListItem(text, connectionSettings.Name);
						if (permissibleConnectionsForApp.Contains(connectionSettings.Name))
						{
							listItem.Selected = true;
							listItem.Enabled = false;
						}
						if (listItem.Selected || this.isUserAdminScope)
						{
							this.m_listConnections.Items.Add(listItem);
						}
					}
				}
				if (this.m_listConnections.Items.Count == 0)
				{
					this.m_labelTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NoBdcConnectionsConfigured", new object[0]));
					return;
				}
				if (!this.isUserAdminScope)
				{
					this.m_listConnections.Enabled = false;
				}
			}

			// Token: 0x060049FA RID: 18938 RVA: 0x00242924 File Offset: 0x00240B24
			private bool IsCurrentUserAdmin()
			{
				return SPFarm.LocalOrThrow.CurrentUserIsAdministrator(true) || this.IsCurrentUserTenantAdmin() || this.IsCurrentUserSiteAdmin();
			}

			// Token: 0x060049FB RID: 18939 RVA: 0x00242943 File Offset: 0x00240B43
			private bool IsCurrentUserTenantAdmin()
			{
				return SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
			}

			// Token: 0x060049FC RID: 18940 RVA: 0x0024296D File Offset: 0x00240B6D
			private bool IsCurrentUserSiteAdmin()
			{
				return SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsSiteAdmin;
			}

			// Token: 0x04002E0B RID: 11787
			private const string Nbsp = "&#160;";

			// Token: 0x04002E0C RID: 11788
			private SPAppPermissionRequestContext m_permissonRequestContext;

			// Token: 0x04002E0D RID: 11789
			private Panel m_connectionsPanel;

			// Token: 0x04002E0E RID: 11790
			private Label m_labelTitle;

			// Token: 0x04002E0F RID: 11791
			private CheckBoxList m_listConnections;

			// Token: 0x04002E10 RID: 11792
			private bool isUserAdminScope;
		}
	}
}
