using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[Guid("0D4A59A6-7CBC-4be5-8241-4D40FD280158")]
internal sealed class AppPermissionProvider : SPAppPermissionProvider
{
	private class TermStoreAccessPermissionControl : CompositeControl
	{
		private SPAppPermissionRequestContext permissionRequestContext;

		private System.Web.UI.WebControls.Label descriptionLabel;

		public TermStoreAccessPermissionControl(SPAppPermissionRequestContext permissionRequestContext)
		{
			this.permissionRequestContext = permissionRequestContext;
			this.permissionRequestContext.PermissionGranting += GrantingAccess;
			this.permissionRequestContext.PermissionGrant += GrantAccess;
		}

		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			descriptionLabel = new System.Web.UI.WebControls.Label();
			descriptionLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetString("PermAccessTermStore"));
			Controls.Add(descriptionLabel);
		}

		private void GrantingAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
		}

		private void GrantAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
			AppPermission appPermission = AppPermission.Create(canAccessTermStore: true, canModifyTermStore: false);
			permissionRequestContext.SetTenantScopedPermissions(appPermission.Serialize());
		}

		public override void Dispose()
		{
			base.Dispose();
		}
	}

	private class TermStoreModifyPermissionControl : CompositeControl
	{
		private SPAppPermissionRequestContext permissionRequestContext;

		private System.Web.UI.WebControls.Label descriptionLabel;

		public TermStoreModifyPermissionControl(SPAppPermissionRequestContext permissionRequestContext)
		{
			this.permissionRequestContext = permissionRequestContext;
			this.permissionRequestContext.PermissionGranting += GrantingAccess;
			this.permissionRequestContext.PermissionGrant += GrantAccess;
		}

		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			descriptionLabel = new System.Web.UI.WebControls.Label();
			descriptionLabel.Text = SPHttpUtility.HtmlEncode(Resources.GetString("PermModifyTermStore"));
			Controls.Add(descriptionLabel);
		}

		private void GrantingAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
		}

		private void GrantAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
			AppPermission appPermission = AppPermission.Create(canAccessTermStore: true, canModifyTermStore: true);
			permissionRequestContext.SetTenantScopedPermissions(appPermission.Serialize());
		}

		public override void Dispose()
		{
			base.Dispose();
		}
	}

	public const string TypeId = "0D4A59A6-7CBC-4be5-8241-4D40FD280158";

	private const string ScopeTaxonomyAttributeValue = "http://sharepoint/taxonomy";

	private const string CanAccessTermStoreAttributeValue = "Read";

	private const string CanModifyTermStoreAttributeValue = "Write";

	private const string CanAccessTermStoreEvsTokenValue = "Read";

	private const string CanModifyTermStoreEvsTokenValue = "Write";

	private const string ScopeAliasTaxonomy = "TermStore";

	public static Guid TypeID = new Guid("0D4A59A6-7CBC-4be5-8241-4D40FD280158");

	private static IDictionary<string, string> permissionMap = null;

	private static IDictionary<string, string> PermissionAliasMap
	{
		get
		{
			if (permissionMap == null)
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("termstore.read.all", "termstore.read");
				dictionary.Add("termstore.readwrite.all", "termstore.write");
				permissionMap = dictionary;
			}
			return permissionMap;
		}
	}

	public override string DisplayName => "Enterprise Managed Metadata";

	public override void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyAppPermissionScopes);
		if (permRequestContext == null || !flag)
		{
			ULS.SendTraceTag(7479493u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not granting TermStore permissions from token, flighted={1} [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, flag);
			return;
		}
		bool flag2 = false;
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionRequestXml, new Uri("http://sharepoint/taxonomy")))
		{
			if (CanModifyTermStore(permRequestContext.PermissionRequestXml))
			{
				flag2 = true;
				AppPermission appPermission = AppPermission.Create(canAccessTermStore: true, canModifyTermStore: true);
				permRequestContext.SetTenantScopedPermissions(appPermission.Serialize());
				ULS.SendTraceTag(7479494u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Granting TermStore write permissions for app");
			}
			else if (CanAccessTermStore(permRequestContext.PermissionRequestXml))
			{
				flag2 = true;
				AppPermission appPermission2 = AppPermission.Create(canAccessTermStore: true, canModifyTermStore: false);
				permRequestContext.SetTenantScopedPermissions(appPermission2.Serialize());
				ULS.SendTraceTag(7479495u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Granting TermStore read permissions for app");
			}
		}
		if (!flag2)
		{
			ULS.SendTraceTag(7479496u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "App doesn't contain the permission request for TermStore scope");
		}
	}

	public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyAppPermissionScopes);
		if (permRequestContext == null || string.IsNullOrWhiteSpace(permRequestContext.PermissionScopeString) || !flag)
		{
			ULS.SendTraceTag(7479497u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not granting TermStore permissions, flighted={1} [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, flag);
			return;
		}
		bool flag2 = false;
		bool flag3 = false;
		string permissionScopeString = permRequestContext.PermissionScopeString;
		IList<string> list = default(IList<string>);
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permissionScopeString, "TermStore", ref list))
		{
			foreach (string item in list)
			{
				if (string.Equals(item, "Read", StringComparison.OrdinalIgnoreCase))
				{
					flag3 = true;
				}
				if (string.Equals(item, "Write", StringComparison.OrdinalIgnoreCase))
				{
					flag2 = true;
					flag3 = true;
					break;
				}
			}
		}
		if (flag2 || flag3)
		{
			AppPermission appPermission = AppPermission.Create(flag3, flag2);
			permRequestContext.SetTenantScopedPermissions(appPermission.Serialize());
			ULS.SendTraceTag(7479498u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Granting TermStore write:{0} and read:{1} permissions for app", flag2, flag3);
		}
		else
		{
			ULS.SendTraceTag(7479499u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not granting TermStore permissions from token since permission is {1} - [ProviderName = {0}]", ((SPAppPermissionProvider)this).DisplayName, permissionScopeString);
		}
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
			else if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "TermStore", ref list))
			{
				list2.Add(appPermission);
			}
		}
		return list2;
	}

	public override bool CanHandle(Uri permissionRequestScope)
	{
		if (permissionRequestScope != null)
		{
			return string.Equals(permissionRequestScope.ToString(), "http://sharepoint/taxonomy", StringComparison.OrdinalIgnoreCase);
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
		if (CanModifyTermStore(permissionRequestContext.PermissionRequestXml))
		{
			result = new TermStoreModifyPermissionControl(permissionRequestContext);
		}
		else if (CanAccessTermStore(permissionRequestContext.PermissionRequestXml))
		{
			result = new TermStoreAccessPermissionControl(permissionRequestContext);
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
		if (CanModifyTermStore(permissionRequestXml))
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteEncodedText(Resources.GetString("PermModifyTermStore"));
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		else if (CanAccessTermStore(permissionRequestXml))
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteEncodedText(Resources.GetString("PermAccessTermStore"));
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		if (permissionRequestXml == null)
		{
			throw new ArgumentNullException("permissionRequestXml");
		}
		List<string> list = new List<string>();
		if (CanModifyTermStore(permissionRequestXml))
		{
			list.Add(Resources.GetString("PermModifyTermStore"));
		}
		else if (CanAccessTermStore(permissionRequestXml))
		{
			list.Add(Resources.GetString("PermAccessTermStore"));
		}
		return list.ToArray();
	}

	protected override IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
	{
		if (permissionRequestScope == null)
		{
			throw new ArgumentNullException("permissionRequestScope");
		}
		if (!((SPAppPermissionProvider)this).CanHandle(permissionRequestScope))
		{
			throw new InvalidOperationException();
		}
		List<Guid> list = new List<Guid>();
		list.Add(TaxonomyFeatureReceiver.FeatureId);
		return list;
	}

	protected override IEnumerable<string> GetMissingServiceDependencyNames(Uri permissionRequestScope, SPWeb hostWeb)
	{
		if (permissionRequestScope == null)
		{
			throw new ArgumentNullException("permissionRequestScope");
		}
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		List<string> list = new List<string>();
		TaxonomySession taxonomySession = new TaxonomySession(hostWeb.Site);
		if (taxonomySession.TermStores.Count == 0 && taxonomySession.OfflineTermStoreNames.Count == 0)
		{
			list.Add(Resources.GetString("ServiceApplicationName"));
		}
		return list;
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

	private static bool CanAccessTermStore(XElement permissionRequestXml)
	{
		if (GetRight(permissionRequestXml, "http://sharepoint/taxonomy", out var right) != null)
		{
			return string.CompareOrdinal(right, "Read") == 0;
		}
		return false;
	}

	private static bool CanModifyTermStore(XElement permissionRequestXml)
	{
		if (GetRight(permissionRequestXml, "http://sharepoint/taxonomy", out var right) != null)
		{
			return string.CompareOrdinal(right, "Write") == 0;
		}
		return false;
	}
}
