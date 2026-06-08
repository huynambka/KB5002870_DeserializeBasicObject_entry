using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.AppModel;

[Guid("E35199BF-3211-4334-A279-A8752D370E55")]
internal sealed class AppPermissionProvider : SPAppPermissionProvider
{
	private class PermissionControl : CompositeControl
	{
		private SPAppPermissionRequestContext permissionRequestContext;

		private Label descriptionLabel;

		public PermissionControl(SPAppPermissionRequestContext permissionRequestContext)
		{
			this.permissionRequestContext = permissionRequestContext;
			this.permissionRequestContext.PermissionGranting += GrantingAccess;
			this.permissionRequestContext.PermissionGrant += GrantAccess;
		}

		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			descriptionLabel = new Label();
			descriptionLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.AppModel_QueryAsUserIgnoreAppPrincipalRight_DisplayName));
			Controls.Add(descriptionLabel);
		}

		private void GrantingAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
		}

		private void GrantAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
			AppPermission appPermission = AppPermission.Create(canQueryAsUserIgnoreAppPrincipal: true);
			permissionRequestContext.SetTenantScopedPermissions(appPermission.Serialize());
		}

		public override void Dispose()
		{
			base.Dispose();
		}
	}

	public const string TypeId = "E35199BF-3211-4334-A279-A8752D370E55";

	public const string ContentAppPermissionProviderTypeId = "F81D8446-53A4-4752-A2D4-834F87A2E267";

	internal const string GetTenantPermsFromTokenKillSwitch = "A5BAB1F6-1F4E-453A-91D5-29C5A811CE01";

	private const string ScopeSearchAttributeValue = "http://sharepoint/search";

	private const string NameQueryAsUserAttributeValue = "QueryAsUserIgnoreAppPrincipal";

	private const string ScopeAliasFastSearch = "FastSearch";

	private const string ScopeAliasTenant = "AllSites";

	private readonly IList<string> ScopeFastSearchPerms = new List<string> { "QuerySP", "QueryEX" };

	private readonly IList<string> ScopeTenantsPerms = new List<string> { "Read", "Write", "Manage", "FullControl" };

	private static IDictionary<string, string> permissionMap;

	public override string DisplayName => StringResourceManager.GetString(LocStringId.AppModel_SearchAppPermissionProvider_DisplayName);

	private static IDictionary<string, string> PermissionAliasMap
	{
		get
		{
			if (permissionMap == null)
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("sites.search.all", "fastSearch.querysp");
				permissionMap = dictionary;
			}
			return permissionMap;
		}
	}

	public override bool CanHandle(Uri permissionRequestScope)
	{
		if (permissionRequestScope != null)
		{
			return string.Equals(permissionRequestScope.ToString(), "http://sharepoint/search", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
	{
		if (permissionRequestContext == null)
		{
			throw new ArgumentNullException("permissionRequestContext");
		}
		Control result = null;
		if (RequestingQueryAsUser(permissionRequestContext.PermissionRequestXml))
		{
			result = new PermissionControl(permissionRequestContext);
		}
		return result;
	}

	public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
	{
		if (permissionRequestXml == null)
		{
			throw new ArgumentNullException("permissionRequestXml");
		}
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (RequestingQueryAsUser(permissionRequestXml))
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteEncodedText(StringResourceManager.GetString(LocStringId.AppModel_QueryAsUserIgnoreAppPrincipalRight_DisplayName));
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	public override void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
	{
		if (permRequestContext != null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SearchAppPermissionScopes) && SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionRequestXml, new Uri("http://sharepoint/search")))
		{
			permRequestContext.SetTenantScopedPermissions(AppPermission.Create(canQueryAsUserIgnoreAppPrincipal: true).Serialize());
			ULS.SendTraceTag(6853588u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Medium, "Granting Search permissions for well-known app principals [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName);
		}
	}

	public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SearchAppPermissionScopes);
		if (permRequestContext == null || string.IsNullOrWhiteSpace(permRequestContext.PermissionScopeString) || !flag)
		{
			ULS.SendTraceTag(6853589u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Medium, "Not granting search permissions from token, flighted={1} [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, flag);
			return;
		}
		string permissionScopeString = permRequestContext.PermissionScopeString;
		if (CheckScopeAndPermission("FastSearch", ScopeFastSearchPerms, permissionScopeString))
		{
			permRequestContext.SetTenantScopedPermissions(AppPermission.Create(canQueryAsUserIgnoreAppPrincipal: true).Serialize());
			ULS.SendTraceTag(6853590u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Medium, "Granting Search permissions from token using scope '{1}' [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, "FastSearch");
		}
		else if (CheckScopeAndPermission("AllSites", ScopeTenantsPerms, permissionScopeString))
		{
			permRequestContext.SetTenantScopedPermissions(AppPermission.Create(canQueryAsUserIgnoreAppPrincipal: true).Serialize());
			ULS.SendTraceTag(6853591u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Medium, "Granting Search permissions from token using scope '{1}' [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, "AllSites");
		}
		else
		{
			ULS.SendTraceTag(6853592u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Medium, "Not granting Search permissions from token since permission is {1} - [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, permissionScopeString);
		}
	}

	public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		if (permissionRequestXml == null)
		{
			throw new ArgumentNullException("permissionRequestXml");
		}
		List<string> list = new List<string>();
		if (RequestingQueryAsUser(permissionRequestXml))
		{
			list.Add(StringResourceManager.GetString(LocStringId.AppModel_QueryAsUserIgnoreAppPrincipalRight_DisplayName));
		}
		return list.ToArray();
	}

	protected override IEnumerable<string> GetMissingServiceDependencyNames(Uri permissionRequestScope, SPWeb hostWeb)
	{
		if (!((SPAppPermissionProvider)this).CanHandle(permissionRequestScope))
		{
			throw new InvalidOperationException();
		}
		List<string> list = new List<string>();
		SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
		if (context == (SPServiceContext)null || (SPPersistedObject)(object)context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) == (SPPersistedObject)null)
		{
			list.Add(StringResourceManager.GetString(LocStringId.AppModel_SearchServiceDisplayName));
		}
		return list;
	}

	private bool CheckScopeAndPermission(string scopeAlias, IEnumerable<string> permissions, string permissionScopeString)
	{
		IList<string> source = null;
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionScopeString, scopeAlias, ref source) && source.Any((string right) => permissions.Any((string rightFound) => right.ToUpperInvariant().Contains(rightFound.ToUpperInvariant()))))
		{
			return true;
		}
		return false;
	}

	private static XElement GetRight(XElement permissionRequestXml, string scope, out string right)
	{
		right = null;
		IEnumerable<XElement> source = from elem in permissionRequestXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement)
			where elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null && elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value == scope
			select elem;
		XElement xElement = source.FirstOrDefault();
		if (xElement != null && xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute) != null)
		{
			right = xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute).Value;
		}
		return xElement;
	}

	private static bool RequestingQueryAsUser(XElement permissionRequestXml)
	{
		if (GetRight(permissionRequestXml, "http://sharepoint/search", out var right) != null)
		{
			return string.CompareOrdinal(right, "QueryAsUserIgnoreAppPrincipal") == 0;
		}
		return false;
	}

	public static bool HasTenantReadPermission(SPServiceContext serviceContext, SPAppRequestContext appContext)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		int num = 0;
		string text = "";
		if (SPKillSwitch.IsActivated(new Guid("A5BAB1F6-1F4E-453A-91D5-29C5A811CE01"), "6/22/2016", "GetTenantPermsFromTokenKillSwitch"))
		{
			SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(SPContext.Current.Web);
			SPAppPrincipal appPrincipal = appContext.GetAppPrincipal(SPServiceContext.Current);
			num = (int)val.GetAppPrincipalSiteSubscriptionContentPermission(appPrincipal);
			text = "disabled";
		}
		else
		{
			SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = appContext.GetTenantPermissionInfo(serviceContext, new Guid("F81D8446-53A4-4752-A2D4-834F87A2E267"));
			if (tenantPermissionInfo != null)
			{
				byte[] permBinary = tenantPermissionInfo.GetPermBinary();
				num = BitConverter.ToInt32(permBinary, 0);
			}
			text = "enabled";
		}
		bool flag = num == 2 || num == 3 || num == 4 || num == 5;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(19416909u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Verbose, "Checking tenant content app permissions for appid {0}: perm={1} fromToken={2} (HasReadPermission: {3})", appContext.AppIdentifier, num, text, flag);
		}
		return flag;
	}

	public static void CheckQueryAsUserIgnoreAppPrincipal(Microsoft.Office.Server.Search.Query.Query query)
	{
		if (!CheckAppHasTenantWidePermission())
		{
			KeywordQueryProperties keywordQueryProperties = query.QueryProperties as KeywordQueryProperties;
			SPWeb web = SPContext.Current.Web;
			if (keywordQueryProperties == null)
			{
				string message = StringResourceManager.GetString(LocStringId.AppModel_QueryAsUserIgnoreAppPrincipalRight_DeniedException);
				throw new UnauthorizedAccessException(message);
			}
			SPAppRequestContext current = SPAppRequestContext.Current;
			ULS.SendTraceTag(2430473u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Medium, "AppPrincipal: {0} does not have query permissions. Setting query scope to {1}.", (current == null) ? "(none)" : current.AppIdentifier, "<PII web.NonHostHeaderUrl>");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(keywordQueryProperties.HiddenConstraints);
			stringBuilder.Append(" site:\"" + web.NonHostHeaderUrl + "\" ");
			keywordQueryProperties.HiddenConstraints = stringBuilder.ToString();
		}
	}

	public static bool CheckAppHasTenantWidePermission()
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null)
		{
			bool flag = false;
			SPServiceContext current2 = SPServiceContext.Current;
			if (current2 != (SPServiceContext)null)
			{
				flag = current.HasFullControl(current2);
			}
			if (!flag)
			{
				ULS.SendTraceTag(1713809u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Monitorable, "Validating app permissions during query execution for appid {0}", current.AppIdentifier);
				SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = current.GetTenantPermissionInfo(SPServiceContext.Current, new Guid("E35199BF-3211-4334-A279-A8752D370E55"));
				bool flag2 = false;
				if (tenantPermissionInfo != null)
				{
					byte[] permBinary = tenantPermissionInfo.GetPermBinary();
					if (AppPermission.TryDeserialize(permBinary, out var perm) && perm.CanQueryAsUserIgnoreAppPrincipal)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					flag2 = HasTenantReadPermission(current2, current);
				}
				return flag2;
			}
			return true;
		}
		return true;
	}

	public override IEnumerable<string> GetSupportedAppPermissionsFromToken(IEnumerable<string> appPermissions)
	{
		if (appPermissions == null)
		{
			return null;
		}
		IList<string> list = null;
		IList<string> list2 = new List<string>();
		foreach (string appPermission in appPermissions)
		{
			string value = null;
			if (PermissionAliasMap.TryGetValue(appPermission, out value))
			{
				list2.Add(value);
			}
			else if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "FastSearch", ref list))
			{
				list2.Add(appPermission);
			}
		}
		return list2;
	}
}
