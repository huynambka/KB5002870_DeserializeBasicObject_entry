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

namespace Microsoft.SharePoint.Administration;

[Guid("387db76f-037d-489b-b8f7-905ccf8adb9c")]
internal sealed class SPBdcConnectionAppPermissionProvider : SPAppPermissionProvider
{
	private class SPBdcConnectionAppPermissionUI : CompositeControl
	{
		private const string Nbsp = "&#160;";

		private SPAppPermissionRequestContext m_permissonRequestContext;

		private Panel m_connectionsPanel;

		private Label m_labelTitle;

		private CheckBoxList m_listConnections;

		private bool isUserAdminScope;

		public SPBdcConnectionAppPermissionUI(SPAppPermissionRequestContext permissionRequestContext)
		{
			m_permissonRequestContext = permissionRequestContext;
			m_permissonRequestContext.PermissionGranting += GrantingAccess;
			m_permissonRequestContext.PermissionGrant += GrantAccess;
			isUserAdminScope = IsCurrentUserAdmin();
		}

		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			m_labelTitle = new Label();
			m_labelTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BdcConnectionAppPermissionProviderUITitleText"));
			m_listConnections = new CheckBoxList();
			m_connectionsPanel = new Panel();
			m_connectionsPanel.ScrollBars = ScrollBars.Vertical;
			m_connectionsPanel.Controls.Add(m_labelTitle);
			m_connectionsPanel.Controls.Add(m_listConnections);
			Controls.Add(m_connectionsPanel);
			string text = "Read";
			string permissionRequestRight = GetPermissionRequestRight();
			if (string.IsNullOrEmpty(permissionRequestRight) || string.Compare(permissionRequestRight, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppBdcConnectionPermissionRight", permissionRequestRight, "http://sharepoint/bcs/connection", text));
			}
			BindListToConnections();
		}

		protected override void RenderContents(HtmlTextWriter writer)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			m_labelTitle.RenderControl(writer);
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			m_listConnections.RenderControl(writer);
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write("&#160;");
			writer.RenderEndTag();
		}

		private void GrantingAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
		}

		private void GrantAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
			if (!isUserAdminScope)
			{
				return;
			}
			List<string> list = new List<string>(1);
			foreach (ListItem item in m_listConnections.Items)
			{
				if (item.Selected)
				{
					list.Add(item.Value);
				}
			}
			m_permissonRequestContext.SetTenantScopedPermissions(Encoding.Unicode.GetBytes(BdcClientUtil.CombineStrings(list.ToArray())));
		}

		public override void Dispose()
		{
			if (m_permissonRequestContext != null)
			{
				m_permissonRequestContext.PermissionGranting -= GrantingAccess;
				m_permissonRequestContext.PermissionGrant -= GrantAccess;
			}
			if (m_labelTitle != null)
			{
				m_labelTitle.Dispose();
				m_labelTitle = null;
			}
			if (m_listConnections != null)
			{
				m_listConnections.Dispose();
				m_listConnections = null;
			}
			if (m_connectionsPanel != null)
			{
				m_connectionsPanel.Dispose();
				m_connectionsPanel = null;
			}
			base.Dispose();
		}

		private string GetPermissionRequestRight()
		{
			string result = string.Empty;
			IEnumerable<XElement> source = from elem in m_permissonRequestContext.PermissionRequestXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement)
				where elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null && elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value == "http://sharepoint/bcs/connection"
				select elem;
			XElement xElement = source.FirstOrDefault();
			if (xElement != null && xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute) != null)
			{
				result = xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute).Value;
			}
			return result;
		}

		private void BindListToConnections()
		{
			m_listConnections.Items.Clear();
			IEnumerable<ConnectionSettings> bdcConnections = GetBdcConnections((ConnectionSettingsType)1);
			if (bdcConnections.Any())
			{
				string[] permissibleConnectionsForApp = GetPermissibleConnectionsForApp(SPServiceContext.Current, m_permissonRequestContext.AppId, throwIfAppNotExists: false);
				foreach (ConnectionSettings item in bdcConnections.OrderBy((ConnectionSettings connection) => connection.Name))
				{
					string text = SPHttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(item.Description) ? item.Name : SPResource.GetString("BdcConnectionDisplayFormatString", item.Name, item.Description));
					ListItem listItem = new ListItem(text, item.Name);
					if (permissibleConnectionsForApp.Contains(item.Name))
					{
						listItem.Selected = true;
						listItem.Enabled = false;
					}
					if (listItem.Selected || isUserAdminScope)
					{
						m_listConnections.Items.Add(listItem);
					}
				}
			}
			if (m_listConnections.Items.Count == 0)
			{
				m_labelTitle.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NoBdcConnectionsConfigured"));
			}
			else if (!isUserAdminScope)
			{
				m_listConnections.Enabled = false;
			}
		}

		private bool IsCurrentUserAdmin()
		{
			if (!SPFarm.LocalOrThrow.CurrentUserIsAdministrator(allowContentApplicationAccess: true) && !IsCurrentUserTenantAdmin())
			{
				return IsCurrentUserSiteAdmin();
			}
			return true;
		}

		private bool IsCurrentUserTenantAdmin()
		{
			if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration)
			{
				return true;
			}
			return false;
		}

		private bool IsCurrentUserSiteAdmin()
		{
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsSiteAdmin)
			{
				return true;
			}
			return false;
		}
	}

	private const string ScopeConnectionUriString = "http://sharepoint/bcs/connection";

	private const string ScopeAlias = "BCSConnection";

	private const string Nbsp = "&#160;";

	private const string TargetApplicationPermissionProviderTypeId = "ba328b59-b160-4e33-8ec5-5841725f877a";

	public override string DisplayName => SPResource.GetString("BdcConnectionAppPermissionProviderDisplayName");

	public override bool CanHandle(Uri permissionRequestScope)
	{
		string strA = permissionRequestScope.ToString();
		if (string.Compare(strA, "http://sharepoint/bcs/connection", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
	{
		if (ShouldShowPermissionProviderUI(permissionRequestContext))
		{
			return new SPBdcConnectionAppPermissionUI(permissionRequestContext);
		}
		return null;
	}

	public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
	{
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionRequestXml, new Uri("http://sharepoint/bcs/connection")))
		{
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("BdcConnectionAppPermissionProviderPermissionsDescription")));
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write("&#160;");
			writer.RenderEndTag();
		}
	}

	public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
		if (permRequestContext == null || string.IsNullOrWhiteSpace(permRequestContext.PermissionScopeString) || !DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.BdcConnectionAppPermissionScopes, null, null))
		{
			ULS.SendTraceTag(6686940u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App permissions scopes feature for Bdc Connection is disabled");
			return;
		}
		IList<string> permissionsFound = null;
		if (!SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionScopeString, "BCSConnection", out permissionsFound))
		{
			ULS.SendTraceTag(6686941u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App doesn't contain the permission request for BCSConnection scope");
			return;
		}
		string strA = "Read";
		bool flag = false;
		if (permissionsFound == null || permissionsFound.Count <= 0)
		{
			return;
		}
		foreach (string item in permissionsFound)
		{
			if (string.Compare(strA, item, StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				ULS.SendTraceTag(6686942u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The app permission right for Bdc Connection [permissions = {0}] is not supported", permRequestContext.PermissionScopeString);
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			SPAppPrincipalPermission sPAppPrincipalPermission = new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.Read);
			permRequestContext.SetTenantScopedPermissions(sPAppPrincipalPermission.ToBinary());
			ULS.SendTraceTag(6686943u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Granting BDC Connection permissions from token [ProviderName = {0}]", DisplayName);
		}
	}

	public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionRequestXml, new Uri("http://sharepoint/bcs/connection")))
		{
			return new string[1] { SPResource.GetString("BdcConnectionAppPermissionProviderPermissionsDescription") };
		}
		return null;
	}

	public override void RemovePermission(SPWeb hostWeb, string appId)
	{
		AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(hostWeb);
		appRegistrationAdmin.RemoveAppPermission(appId, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"));
		ULS.SendTraceTag(1339846u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully removed permissions to Bdc connections for app {0}.", appId);
	}

	protected override IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
	{
		if (!CanHandle(permissionRequestScope))
		{
			throw new InvalidOperationException();
		}
		return Enumerable.Empty<Guid>();
	}

	protected override IEnumerable<string> GetMissingServiceDependencyNames(Uri permissionRequestScope, SPWeb hostWeb)
	{
		if (!CanHandle(permissionRequestScope))
		{
			throw new InvalidOperationException();
		}
		string[] array = new string[4] { "SPO_Enterprise", "SPO_MidSize", "SPO_Standard", "SPO_Yammer" };
		SPSiteSubscription siteSubscription = hostWeb.Site.SiteSubscription;
		bool flag = false;
		if (siteSubscription != null && siteSubscription.Id != SPSiteSubscriptionIdentifier.Default)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (SPTenantAdmin.CheckTenantLicenses(siteSubscription, text))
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
				GetBdcConnections((ConnectionSettingsType)1);
			}
			catch (SPException ex)
			{
				flag = false;
				ULS.SendTraceTag(2449427u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The Secure Store Service is either unavailable or not running in the farm. Secure Store Service is required for Apps which use BDC connections. {0}", ex.ToString());
			}
			catch (Exception ex2)
			{
				if (string.Compare(ex2.GetType().ToString(), "Microsoft.Office.Server.ProductExpiredException", StringComparison.Ordinal) == 0)
				{
					flag = false;
					ULS.SendTraceTag(2449428u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The Secure Store Service is unavailable for this product or SKU. Secure Store Service is required for Apps which use BDC connections. {0}", ex2.ToString());
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(2449429u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unexpected error while trying to retrieve BDC connections from the Secure Store Service. The Secure Store Service may be unavailable or not running in the farm. Secure Store Service is required for Apps which use BDC connections. {0}", ex2.ToString());
				}
			}
		}
		if (!flag)
		{
			return new string[1] { SPResource.GetString("SecureStoreServiceDisplayName") };
		}
		return Enumerable.Empty<string>();
	}

	private static bool ShouldShowPermissionProviderUI(SPAppPermissionRequestContext permissionRequestContext)
	{
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionRequestContext.PermissionRequestXml, new Uri("http://sharepoint/bcs/connection")))
		{
			return true;
		}
		return false;
	}

	internal static bool IsBdcConnectionExist(string connectionId)
	{
		//IL_003e: Expected O, but got Unknown
		Exception ex = null;
		IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
		ConnectionSettings val = null;
		try
		{
			val = connectionSettingsProvider.GetConnectionSettings(connectionId, false);
		}
		catch (SecureStoreConnectionSettingsNotFoundException)
		{
			ULS.SendTraceTag(2183958u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Connection Setting with Id : '{0}' is missing in Secure Store", connectionId);
		}
		catch (SecureStoreException ex3)
		{
			SecureStoreException ex4 = ex3;
			ex = (Exception)(object)ex4;
		}
		catch (SPEndpointAddressNotFoundException ex5)
		{
			ex = ex5;
		}
		catch (ServerTooBusyException ex6)
		{
			ex = ex6;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(2183959u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the connection for connection id : {0} from Secure Store. {1}", connectionId, ex.ToString());
			throw new SPException(SPResource.GetString("FailedToGetListOfBdcConnections"), ex);
		}
		return val != null;
	}

	internal static bool IsBdcMetadataConnectionExist(string connectionId)
	{
		//IL_003d: Expected O, but got Unknown
		Exception ex = null;
		IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
		ConnectionSettings val = null;
		try
		{
			val = connectionSettingsProvider.GetChildConnectionSettings(connectionId);
		}
		catch (SecureStoreConnectionSettingsNotFoundException)
		{
			ULS.SendTraceTag(2183960u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Metadata connection does not exist for Connection Setting with Id : '{0}' is missing in Secure Store", connectionId);
		}
		catch (SecureStoreException ex3)
		{
			SecureStoreException ex4 = ex3;
			ex = (Exception)(object)ex4;
		}
		catch (SPEndpointAddressNotFoundException ex5)
		{
			ex = ex5;
		}
		catch (ServerTooBusyException ex6)
		{
			ex = ex6;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(2183961u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the Metadata connection for connection id : {0} from Secure Store. {1}", connectionId, ex.ToString());
			throw new SPException(SPResource.GetString("FailedToGetListOfBdcConnections"), ex);
		}
		return val != null;
	}

	internal static IEnumerable<ConnectionSettings> GetBdcConnections(ConnectionSettingsType connectionType)
	{
		//IL_0015: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
		IEnumerable<ConnectionSettings> result = null;
		Exception ex = null;
		try
		{
			result = connectionSettingsProvider.GetAllConnectionSettings(connectionType);
		}
		catch (SecureStoreException ex2)
		{
			SecureStoreException ex3 = ex2;
			ex = (Exception)(object)ex3;
		}
		catch (SPEndpointAddressNotFoundException ex4)
		{
			ex = ex4;
		}
		catch (ServerTooBusyException ex5)
		{
			ex = ex5;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(1624142u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the list of external connections from Secure Store. {0}", ex.ToString());
			throw new SPException(SPResource.GetString("FailedToGetListOfBdcConnections"), ex);
		}
		return result;
	}

	internal static ConnectionSettings GetBdcConnection(string connectionId, out ConnectionSettings metadataConnection)
	{
		//IL_0022: Expected O, but got Unknown
		//IL_0028: Expected O, but got Unknown
		IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
		ConnectionSettings val = null;
		Exception ex = null;
		metadataConnection = null;
		try
		{
			val = connectionSettingsProvider.GetConnectionSettings(connectionId, false);
			metadataConnection = connectionSettingsProvider.GetChildConnectionSettings(connectionId);
		}
		catch (SecureStoreConnectionSettingsNotFoundException ex2)
		{
			SecureStoreConnectionSettingsNotFoundException ex3 = ex2;
			ex = (Exception)(object)ex3;
		}
		catch (SecureStoreException ex4)
		{
			SecureStoreException ex5 = ex4;
			ex = (Exception)(object)ex5;
		}
		catch (SPEndpointAddressNotFoundException ex6)
		{
			ex = ex6;
		}
		catch (ServerTooBusyException ex7)
		{
			ex = ex7;
		}
		if (val == null && ex != null)
		{
			ULS.SendTraceTag(1667092u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get BDC connection with name '{0}' from Secure Store. {1}", connectionId, ex.ToString());
			throw new SPException(SPResource.GetString("FailedToGetBdcConnection", connectionId), ex);
		}
		return val;
	}

	internal static string[] GetPermissibleConnectionsForApp(SPServiceContext serviceContext, string appId, bool throwIfAppNotExists = true)
	{
		return GetAppPermissions(serviceContext, appId, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"), throwIfAppNotExists);
	}

	internal static void CheckIfAppIsAuthorizedToUseConnection(string appIdentifier, string connectionSettingsId, ConnectionSettingsType connectionType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		IConnectionSettingsProvider connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
		bool flag = false;
		string[] permissibleConnectionsForApp = GetPermissibleConnectionsForApp(SPServiceContext.Current, appIdentifier);
		string[] array = permissibleConnectionsForApp;
		foreach (string text in array)
		{
			if ((int)connectionType == 1 && string.Compare(connectionSettingsId, text, StringComparison.Ordinal) == 0)
			{
				flag = true;
				break;
			}
			if ((int)connectionType == 2 && string.Compare(connectionSettingsId, text, StringComparison.Ordinal) == 0)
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
			string text2 = SPResource.GetString("BdcConnectionAccessDenied", appIdentifier, connectionSettingsId);
			ULS.SendTraceTag(1890499u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text2);
			throw new UnauthorizedAccessException(text2);
		}
	}

	internal static string[] GetAppPermissions(SPServiceContext serviceContext, string appId, Guid providerTypeId, bool throwIfAppNotExists = true)
	{
		AppRegistration appRegistration = new AppRegistration(serviceContext);
		SPAppPrincipalWithTenantPermissions sPAppPrincipalWithTenantPermissions = null;
		Exception ex = null;
		try
		{
			sPAppPrincipalWithTenantPermissions = appRegistration.GetAppPermissions(appId, providerTypeId, throwIfAppNotExists);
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
			ULS.SendTraceTag(1667093u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to get the list of permissions which the App '{0}' has been granted to by the permission provider '{1}' from the App management shared service. {2}", appId, providerTypeId, ex.ToString());
			throw new SPException(SPResource.GetString("FailedToGetPermissionsForApp", appId), ex);
		}
		if (sPAppPrincipalWithTenantPermissions != null && sPAppPrincipalWithTenantPermissions.Permissions.Count > 0)
		{
			SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = sPAppPrincipalWithTenantPermissions.Permissions[0];
			byte[] permBinary = sPAppPrincipalTenantPermissionInfo.GetPermBinary();
			if (permBinary != null)
			{
				string combinedEncoded = Encoding.Unicode.GetString(permBinary);
				return BdcClientUtil.SplitStrings(combinedEncoded);
			}
		}
		return new string[0];
	}

	internal static void GrantAppPermissions(SPWeb web, string appId, string permissionId, Guid providerTypeId)
	{
		string[] appPermissions = GetAppPermissions(SPServiceContext.GetContext(web.Site), appId, providerTypeId);
		if (!appPermissions.Contains(permissionId))
		{
			string[] array = new string[appPermissions.Length + 1];
			Array.Copy(appPermissions, array, appPermissions.Length);
			array[appPermissions.Length] = permissionId;
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
			SPAppPrincipalInfo sPAppPrincipalInfo = null;
			SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = null;
			Exception ex = null;
			try
			{
				sPAppPrincipalInfo = appRegistrationAdmin.GetAppInfo(appId);
				sPAppPrincipalTenantPermissionInfo = new SPAppPrincipalTenantPermissionInfo(sPAppPrincipalInfo, providerTypeId);
				sPAppPrincipalTenantPermissionInfo.Perm = Encoding.Unicode.GetBytes(BdcClientUtil.CombineStrings(array));
				appRegistrationAdmin.PutAppPermission(sPAppPrincipalTenantPermissionInfo);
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
				ULS.SendTraceTag(1667094u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to grant permissions to App '{0}' on connection or target application '{1}' for providerTypeId '{2}'. {3}", appId, permissionId, providerTypeId, ex.ToString());
				throw new SPException(SPResource.GetString("FailedToGrantPermissionsToApp", appId, permissionId), ex);
			}
		}
	}

	internal static string[] GetPermissibleTargetApplicationsForApp(SPServiceContext serviceContext, string appId)
	{
		return GetAppPermissions(serviceContext, appId, new Guid("ba328b59-b160-4e33-8ec5-5841725f877a"));
	}

	internal static void GrantAppPermissionsOnTargetApplication(SPWeb web, string appId, string targetApplicationId)
	{
		GrantAppPermissions(web, appId, targetApplicationId, new Guid("ba328b59-b160-4e33-8ec5-5841725f877a"));
	}
}
