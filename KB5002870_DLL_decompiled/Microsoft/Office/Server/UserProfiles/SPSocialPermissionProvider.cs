using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Microfeed;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("fcaec196-a98c-4f8f-b60f-e1a82272a6d2")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSocialPermissionProvider : SPAppPermissionProvider
{
	internal class PermissionsBypassScope : Microsoft.Office.Server.UserProfiles.ScopedRequestSingleton
	{
		private const string SingletonKeyName = "osrv_PermissionsBypassScope";

		public static bool ExistsInCurrentScope => Microsoft.Office.Server.UserProfiles.ScopedRequestSingleton.GetSingleton<PermissionsBypassScope>("osrv_PermissionsBypassScope") != null;

		public PermissionsBypassScope(string reason)
			: base("osrv_PermissionsBypassScope", "Reason: {0}`", reason)
		{
		}
	}

	private class SPSocialAppPermissionUIElement : IDisposable
	{
		private const string Nbsp = "&#160;";

		private Label m_permissionLabel;

		private Label m_permissionKindLabel;

		private Microsoft.Office.Server.UserProfiles.SPSocialAppPermission m_permission;

		public SPSocialAppPermissionUIElement(Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission)
		{
			m_permission = permission;
		}

		private static string GetLocalizedStringForPermission(SPAppPrincipalPermissionKind perm)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected I4, but got Unknown
			return (int)perm switch
			{
				2 => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermRead", new object[0]), 
				3 => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermWrite", new object[0]), 
				4 => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermManage", new object[0]), 
				5 => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermFullControl", new object[0]), 
				0 => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermNone", new object[0]), 
				_ => throw new ArgumentOutOfRangeException("perm"), 
			};
		}

		private static string GetLocalizedDescriptionForPermissionScope(Microsoft.Office.Server.UserProfiles.SocialPermissionScope scope)
		{
			string text = null;
			return GetLocalizedString(scope switch
			{
				Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Tenant => "$Resources:osrvcore,SocialDataStoreScopeTenantPermissionString", 
				Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Microfeed => "$Resources:osrvcore,SocialDataStoreScopePubFeedListPermissionString", 
				Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Core => "$Resources:osrvcore,SocialDataStoreScopeSocialListPermissionString", 
				Microsoft.Office.Server.UserProfiles.SocialPermissionScope.SocialTrimming => "$Resources:osrvcore,PermissionScopeSocialTrimmingPermissionString", 
				_ => throw new ArgumentOutOfRangeException("scope"), 
			});
		}

		public void CreateControls()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			m_permissionLabel = new Label();
			m_permissionLabel.Text = SPHttpUtility.HtmlEncode(GetLocalizedString(m_permission.DisplayName));
			m_permissionKindLabel = new Label();
			m_permissionKindLabel.Text = SPHttpUtility.HtmlEncode(GetLocalizedStringForPermission(m_permission.PermissionKind));
		}

		internal void RenderContents(HtmlTextWriter writer)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			m_permissionLabel.RenderControl(writer);
			writer.WriteEncodedText(SPResource.GetString(CultureInfo.CurrentUICulture, "LabelSeparatorColon", new object[0]));
			writer.Write("&#160;");
			m_permissionKindLabel.RenderControl(writer);
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write("&#160;");
			writer.RenderEndTag();
		}

		internal string GetPermissionDescription()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			string localizedDescriptionForPermissionScope = GetLocalizedDescriptionForPermissionScope(m_permission.PermissionScope);
			string localizedStringForPermission = GetLocalizedStringForPermission(m_permission.PermissionKind);
			return string.Format(CultureInfo.CurrentUICulture, localizedDescriptionForPermissionScope, new object[1] { localizedStringForPermission });
		}

		public void AddControlsToControlTree(ControlCollection controls)
		{
			controls.Add(m_permissionLabel);
			controls.Add(m_permissionKindLabel);
		}

		public void Dispose()
		{
			if (m_permissionLabel != null)
			{
				m_permissionLabel.Dispose();
				m_permissionLabel = null;
			}
			if (m_permissionKindLabel != null)
			{
				m_permissionKindLabel.Dispose();
				m_permissionKindLabel = null;
			}
		}
	}

	private class SPSocialAppPermissionUIElementCollection : IDisposable
	{
		private List<SPSocialAppPermissionUIElement> m_elements = new List<SPSocialAppPermissionUIElement>();

		public void AddPermission(Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission)
		{
			m_elements.Add(new SPSocialAppPermissionUIElement(permission));
		}

		public void CreateControls()
		{
			foreach (SPSocialAppPermissionUIElement element in m_elements)
			{
				element.CreateControls();
			}
		}

		public void RenderContents(HtmlTextWriter writer)
		{
			foreach (SPSocialAppPermissionUIElement element in m_elements)
			{
				element.RenderContents(writer);
			}
		}

		public void AddControlsToControlTree(ControlCollection controls)
		{
			foreach (SPSocialAppPermissionUIElement element in m_elements)
			{
				element.AddControlsToControlTree(controls);
			}
		}

		public string[] GetPermissionDescriptions()
		{
			List<string> list = new List<string>();
			foreach (SPSocialAppPermissionUIElement element in m_elements)
			{
				string permissionDescription = element.GetPermissionDescription();
				list.Add(permissionDescription);
			}
			return list.ToArray();
		}

		public void Dispose()
		{
			foreach (SPSocialAppPermissionUIElement element in m_elements)
			{
				element.Dispose();
			}
		}
	}

	private class SPSocialAppPermissionRequestParser
	{
		private XElement m_permissionRequestXml;

		public IEnumerable<Microsoft.Office.Server.UserProfiles.SPSocialAppPermission> Permissions
		{
			get
			{
				foreach (string permissionScope in PermissionScopes)
				{
					Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission = ReadPermission(permissionScope);
					if (permission != null)
					{
						yield return permission;
					}
				}
			}
		}

		public SPSocialAppPermissionRequestParser(XElement elementXml)
		{
			m_permissionRequestXml = elementXml;
		}

		private XElement GetRight(string scope, out string right)
		{
			right = null;
			IEnumerable<XElement> source = from elem in m_permissionRequestXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement)
				where elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null && elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value == scope
				select elem;
			XElement xElement = source.FirstOrDefault();
			if (xElement != null && xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute) != null)
			{
				right = xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute).Value;
			}
			return xElement;
		}

		private static SPAppPrincipalPermissionKind GetAppPrincipalPermissionKind(string right)
		{
			return (SPAppPrincipalPermissionKind)(right switch
			{
				"Read" => 2, 
				"Write" => 3, 
				"Manage" => 4, 
				"FullControl" => 5, 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, GetLocalizedString("$Resources:osrvcore,PermissionKindNotValid"), new object[1] { "right" })), 
			});
		}

		private Microsoft.Office.Server.UserProfiles.SPSocialAppPermission ReadPermission(string name)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			GetRight(name, out var right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind = GetAppPrincipalPermissionKind(right);
				return Microsoft.Office.Server.UserProfiles.SPSocialAppPermission.Create(name, appPrincipalPermissionKind);
			}
			return null;
		}
	}

	private class SPSocialAppPermissionUI : CompositeControl
	{
		private SPAppPermissionRequestContext m_permissonRequestContext;

		private SPSocialAppPermissionRequestParser m_permissionRequestParser;

		private SPSocialAppPermissionUIElementCollection m_elements;

		private List<Microsoft.Office.Server.UserProfiles.SPSocialAppPermission> m_permissions;

		public SPSocialAppPermissionUI(SPAppPermissionRequestContext permissionRequestContext)
		{
			m_permissonRequestContext = permissionRequestContext;
			m_permissonRequestContext.PermissionGranting += GrantingAccess;
			m_permissonRequestContext.PermissionGrant += GrantAccess;
			m_permissionRequestParser = new SPSocialAppPermissionRequestParser(permissionRequestContext.PermissionRequestXml);
			m_elements = new SPSocialAppPermissionUIElementCollection();
			m_permissions = new List<Microsoft.Office.Server.UserProfiles.SPSocialAppPermission>();
		}

		private void EnsurePermissions()
		{
			foreach (Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission in m_permissionRequestParser.Permissions)
			{
				m_permissions.Add(permission);
				m_elements.AddPermission(permission);
			}
		}

		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			EnsurePermissions();
			m_elements.CreateControls();
			m_elements.AddControlsToControlTree(Controls);
		}

		protected override void RenderContents(HtmlTextWriter writer)
		{
			m_elements.RenderContents(writer);
		}

		private void GrantingAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
		}

		private void GrantAccess(object sender, EventArgs args)
		{
			EnsureChildControls();
			GrantPermission(SPContext.Current.Web, m_permissonRequestContext, m_permissonRequestContext.AppPrincipal, m_permissions.ToArray());
		}

		public override void Dispose()
		{
			base.Dispose();
			if (m_elements != null)
			{
				m_elements.Dispose();
			}
		}
	}

	internal const string TypeId = "fcaec196-a98c-4f8f-b60f-e1a82272a6d2";

	internal const string PrivateAPITypeId = "a2ccc2e2-1703-4bd9-955f-77b2550d6f0d";

	internal const string SocialTrimmingTypeId = "17a6290f-30a3-49fd-8b2b-5f4da225c424";

	internal const string ScopeTenant = "http://sharepoint/social/tenant";

	internal const string ScopeListSocial = "http://sharepoint/social/core";

	internal const string ScopeListPubFeed = "http://sharepoint/social/microfeed";

	internal const string ScopeSocialTrimming = "http://sharepoint/social/trimming";

	internal const string ScopeAliasTenant = "AllProfiles";

	private const string res_SocialDataStoreList_List_Title = "$Resources:spscore,SocialDataStoreList_List_Title";

	private const string res_APPDisplayName = "$Resources:osrvcore,SocialDataStoreAppPermissionProviderDisplayName";

	private const string res_FeedCapabilityName = "$Resources:osrvcore,FeedCapabilityName";

	private const string res_PersonalSiteAppUnavailableMessage = "$Resources:osrvcore,PersonalSiteAppUnavailableMessage";

	private const string res_SiteFeedFeatureRequiredMessage = "$Resources:osrvcore,SiteFeedFeatureRequiredMessage";

	private const string res_PermissionKindNotValid = "$Resources:osrvcore,PermissionKindNotValid";

	internal const int AppPrincipalPermKind_Mask = 65535;

	private static IDictionary<string, string> permissionMap;

	internal static IEnumerable<string> PermissionScopes
	{
		get
		{
			yield return "http://sharepoint/social/tenant";
			yield return "http://sharepoint/social/core";
			yield return "http://sharepoint/social/microfeed";
			yield return "http://sharepoint/social/trimming";
		}
	}

	public override string DisplayName => GetLocalizedString("$Resources:osrvcore,SocialDataStoreAppPermissionProviderDisplayName");

	private static IDictionary<string, string> PermissionAliasMap
	{
		get
		{
			if (permissionMap == null)
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("user.read", "allprofiles.read");
				dictionary.Add("user.read.all", "allprofiles.read");
				dictionary.Add("user.readwrite.all", "allprofiles.write");
				permissionMap = dictionary;
			}
			return permissionMap;
		}
	}

	public static IDisposable ElevateSocialPermissions(string reason)
	{
		return new PermissionsBypassScope(reason);
	}

	private static string GetLocalizedString(string key)
	{
		return SPUtility.GetLocalizedString(key, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
	}

	private static bool IsFeatureEnabled(SPWeb web, Guid featureId, SPFeatureScope scope)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		SPFeature val = null;
		if ((int)scope == 2)
		{
			val = web.Site.Features[featureId];
		}
		else
		{
			if ((int)scope != 3)
			{
				throw new ArgumentOutOfRangeException("scope");
			}
			val = web.Features[featureId];
		}
		return val != null;
	}

	private static bool IsScope(Uri permissionRequestScope, string permissionScope)
	{
		return Uri.Compare(permissionRequestScope, new Uri(permissionScope), UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal static Microsoft.Office.Server.UserProfiles.SocialPermissionScope GetPermissionScope(string permissionScope)
	{
		if (string.IsNullOrEmpty(permissionScope) || !Uri.IsWellFormedUriString(permissionScope, UriKind.Absolute))
		{
			return Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Invalid;
		}
		return GetPermissionScope(new Uri(permissionScope));
	}

	internal static Microsoft.Office.Server.UserProfiles.SocialPermissionScope GetPermissionScope(Uri permissionScope)
	{
		if (IsScope(permissionScope, "http://sharepoint/social/tenant"))
		{
			return Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Tenant;
		}
		if (IsScope(permissionScope, "http://sharepoint/social/microfeed"))
		{
			return Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Microfeed;
		}
		if (IsScope(permissionScope, "http://sharepoint/social/core"))
		{
			return Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Core;
		}
		if (IsScope(permissionScope, "http://sharepoint/social/trimming"))
		{
			return Microsoft.Office.Server.UserProfiles.SocialPermissionScope.SocialTrimming;
		}
		return Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Invalid;
	}

	public override void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (permRequestContext == null || permRequestContext.PermissionRequestXml == null)
		{
			return;
		}
		SPSocialAppPermissionRequestParser sPSocialAppPermissionRequestParser = new SPSocialAppPermissionRequestParser(permRequestContext.PermissionRequestXml);
		foreach (Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission in sPSocialAppPermissionRequestParser.Permissions)
		{
			if (permission.PermissionScope == Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Tenant)
			{
				int value = permission.PermissionKind & 0xFFFF;
				permRequestContext.SetTenantScopedPermissions(BitConverter.GetBytes(value));
				ULS.SendTraceTag(4981840u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SPSocialPermissionProvider.GrantPermissionsWithoutConsent: Granted permission '{0}' for scope '{1}'.", permission.PermissionKind, Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Tenant);
			}
		}
	}

	public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected I4, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		IList<string> list = default(IList<string>);
		if (permRequestContext == null || string.IsNullOrEmpty(permRequestContext.PermissionScopeString))
		{
			ULS.SendTraceTag(6922648u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SPSocialPermissionProvider.GrantPermissionsWithoutConsentFromToken: invalid permission request context.");
		}
		else if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionScopeString, "AllProfiles", ref list))
		{
			SPAppPrincipalPermissionKind val = SPAppPermissionProvider.FindMaximumSPAppPrincipalPermissionKind(list);
			if ((int)val == 0 || (int)val == 1)
			{
				ULS.SendTraceTag(6922649u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SPSocialPermissionProvider.GrantPermissionsWithoutConsentFromToken: Invalid permission '{0}' for scope '{1}'.  Not granting permissions.", val, Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Tenant);
			}
			else
			{
				int value = val & 0xFFFF;
				permRequestContext.SetTenantScopedPermissions(BitConverter.GetBytes(value));
				ULS.SendTraceTag(6922650u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SPSocialPermissionProvider.GrantPermissionsWithoutConsentFromToken: Granted permission '{0}' for scope '{1}'.", val, Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Tenant);
			}
		}
	}

	public static bool VerifyPrivateAPIAccess()
	{
		return VerifyAppAccess(new Guid("a2ccc2e2-1703-4bd9-955f-77b2550d6f0d"), SPServiceContext.Current, (SPAppPrincipalPermissionKind)4);
	}

	public static bool VerifySocialTrimmingAccess()
	{
		return VerifyAppAccess(new Guid("17a6290f-30a3-49fd-8b2b-5f4da225c424"), SPServiceContext.Current, (SPAppPrincipalPermissionKind)6, requireAll: false);
	}

	public static bool VerifyAppAccess(SPAppPrincipalPermissionKind permissionRequired)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return VerifyAppAccess(SPServiceContext.Current, (SPAppPrincipalPermissionKind)(permissionRequired | 4), requireAll: false);
	}

	public static bool VerifyAppAccess(SPServiceContext serviceContext, SPAppPrincipalPermissionKind permissionRequired, bool requireAll = true)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return VerifyAppAccess(new Guid("fcaec196-a98c-4f8f-b60f-e1a82272a6d2"), serviceContext, permissionRequired, requireAll);
	}

	public static bool VerifyAppAccess(Guid typeId, SPServiceContext serviceContext, SPAppPrincipalPermissionKind permissionRequired, bool requireAll = true)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected I4, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between I4 and Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected I4, but got Unknown
		if (SPAppRequestContext.Current != null)
		{
			ULS.SendTraceTag(1679425u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "SPSocialPermissionProvider.VerifyAppAccess: Executing in an application context {0}", SPAppRequestContext.Current.AppIdentifier);
			if (PermissionsBypassScope.ExistsInCurrentScope)
			{
				ULS.SendTraceTag(2480096u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "SPSocialPermissionProvider.VerifyAppAccess: PermissionsBypassScope is set. Returning true.");
				return true;
			}
			if (serviceContext == (SPServiceContext)null)
			{
				ULS.SendTraceTag(1679426u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SPSocialPermissionProvider.VerifyAppAccess: Invalid service context, cannot determine permissions.");
				throw new UnauthorizedAccessException();
			}
			if (SPAppRequestContext.Current.HasFullControl(serviceContext))
			{
				ULS.SendTraceTag(2380806u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SPSocialPermissionProvider.VerifyAppAccess: HasFullControl returns true; return true to caller.");
				return true;
			}
			try
			{
				SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = SPAppRequestContext.Current.GetTenantPermissionInfo(serviceContext, typeId);
				if (tenantPermissionInfo == null)
				{
					ULS.SendTraceTag(1679427u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "SPSocialPermissionProvider.VerifyAppAccess: Application does not have any permissions defined for {0}", typeId);
					return false;
				}
				byte[] permBinary = tenantPermissionInfo.GetPermBinary();
				int permissionKind = BitConverter.ToInt32(permBinary, 0);
				permissionKind = VerifyPermissionMask(permissionKind);
				int num = permissionRequired & permissionKind;
				bool flag = ((!requireAll) ? (num != 0) : (num == (int)permissionRequired));
				ULS.SendTraceTag(1679428u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "SPSocialPermissionProvider.VerifyAppAccess: Comparing {0} provider effective permissions '0x{1:x8}' to required permissions '0x{2:x8}': '0x{3:x8}' HasAccess: {4}", typeId, permissionKind, (int)permissionRequired, num, flag);
				return flag;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1679429u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SPSocialPermissionProvider.VerifyAppAccess: Exception occurred accessing application permissions for {0}: {1}", typeId, ex.Message);
				throw new UnauthorizedAccessException();
			}
		}
		return true;
	}

	private static int VerifyPermissionMask(int permissionKind)
	{
		return permissionKind & 0xFFFF;
	}

	protected override IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
	{
		if (permissionRequestScope == null)
		{
			throw new ArgumentNullException("permissionRequestScope");
		}
		return GetPermissionScope(permissionRequestScope) switch
		{
			Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Microfeed => new Guid[1]
			{
				new Guid("EA23650B-0340-4708-B465-441A41C37AF7")
			}, 
			Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Core => new Guid[1]
			{
				new Guid("FA8379C9-791A-4FB0-812E-D0CFCAC809C8")
			}, 
			_ => new Guid[0], 
		};
	}

	protected override IEnumerable<string> CheckUsageRightForCurrentUser(Uri permissionRequestScope, SPWeb hostWeb)
	{
		if (permissionRequestScope == null)
		{
			throw new ArgumentNullException("permissionRequestScope");
		}
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		Microsoft.Office.Server.UserProfiles.SocialPermissionScope permissionScope = GetPermissionScope(permissionRequestScope);
		if (permissionScope == Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Core || (permissionScope == Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Microfeed && hostWeb.WebTemplateId == 21))
		{
			string text = ((permissionScope != Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Core) ? GetLocalizedString("$Resources:osrvcore,FeedCapabilityName") : StringResourceManager.GetString("$Resources:spscore,SocialDataStoreList_List_Title"));
			try
			{
				SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
				if (Microsoft.Office.Server.Administration.UserProfileApplicationProxy.IsAvailable(context))
				{
					UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
					if (userProfile == null || (userProfile.PersonalSiteCapabilities & PersonalSiteCapabilities.Social) == 0 || !userProfile.CanCreatePersonalSite || !userProfile.CanUseMicrobloggingAndFollowing)
					{
						return new string[1] { text };
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2480097u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SPSocialPermissionProvider.CheckUsageRightForCurrentUser: Exception occurred checking rights for permission scope {0}: {1}", permissionRequestScope, ex.Message);
				return new string[1] { text };
			}
		}
		return new string[0];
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
		if (GetPermissionScope(permissionRequestScope) != Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Invalid)
		{
			SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
			if (!Microsoft.Office.Server.Administration.UserProfileApplicationProxy.IsAvailable(context))
			{
				return new string[1] { StringResourceManager.GetString("UserProfileApplication") };
			}
		}
		return new string[0];
	}

	protected override IEnumerable<SPCapability> GetMissingCustomDependencies(Uri permissionRequestScope, SPWeb hostWeb)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		Microsoft.Office.Server.UserProfiles.SocialPermissionScope permissionScope = GetPermissionScope(permissionRequestScope);
		if (hostWeb.WebTemplateId != 21)
		{
			switch (permissionScope)
			{
			case Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Core:
				return (IEnumerable<SPCapability>)(object)new SPCapability[1]
				{
					new SPCapability(StringResourceManager.GetString("$Resources:spscore,SocialDataStoreList_List_Title"), (SPCapabilityStatus)0, GetLocalizedString("$Resources:osrvcore,PersonalSiteAppUnavailableMessage"))
				};
			case Microsoft.Office.Server.UserProfiles.SocialPermissionScope.Microfeed:
				if (!IsFeatureEnabled(hostWeb, new Guid("EA23650B-0340-4708-B465-441A41C37AF7"), (SPFeatureScope)3))
				{
					return (IEnumerable<SPCapability>)(object)new SPCapability[1]
					{
						new SPCapability(GetLocalizedString("$Resources:osrvcore,FeedCapabilityName"), (SPCapabilityStatus)1, GetLocalizedString("$Resources:osrvcore,SiteFeedFeatureRequiredMessage"))
					};
				}
				break;
			}
		}
		return (IEnumerable<SPCapability>)(object)new SPCapability[0];
	}

	public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
	{
		return new SPSocialAppPermissionUI(permissionRequestContext);
	}

	public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
	{
		SPSocialAppPermissionRequestParser sPSocialAppPermissionRequestParser = new SPSocialAppPermissionRequestParser(permissionRequestXml);
		using SPSocialAppPermissionUIElementCollection sPSocialAppPermissionUIElementCollection = new SPSocialAppPermissionUIElementCollection();
		foreach (Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission in sPSocialAppPermissionRequestParser.Permissions)
		{
			sPSocialAppPermissionUIElementCollection.AddPermission(permission);
		}
		sPSocialAppPermissionUIElementCollection.CreateControls();
		sPSocialAppPermissionUIElementCollection.RenderContents(writer);
	}

	public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		string[] array = null;
		SPSocialAppPermissionRequestParser sPSocialAppPermissionRequestParser = new SPSocialAppPermissionRequestParser(permissionRequestXml);
		using SPSocialAppPermissionUIElementCollection sPSocialAppPermissionUIElementCollection = new SPSocialAppPermissionUIElementCollection();
		foreach (Microsoft.Office.Server.UserProfiles.SPSocialAppPermission permission in sPSocialAppPermissionRequestParser.Permissions)
		{
			sPSocialAppPermissionUIElementCollection.AddPermission(permission);
		}
		return sPSocialAppPermissionUIElementCollection.GetPermissionDescriptions();
	}

	public override bool CanHandle(Uri scope)
	{
		if (scope == null)
		{
			return false;
		}
		string scope2 = scope.ToString();
		return Microsoft.Office.Server.UserProfiles.SPSocialAppPermission.CanHandle(scope2);
	}

	internal static void GrantPermission(SPWeb hostWeb, SPAppPermissionRequestContext context, SPAppPrincipal appPrincipal, Microsoft.Office.Server.UserProfiles.SPSocialAppPermission[] permissions)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		SPAppPrincipalPermissionsManager mgr = new SPAppPrincipalPermissionsManager(hostWeb);
		foreach (Microsoft.Office.Server.UserProfiles.SPSocialAppPermission sPSocialAppPermission in permissions)
		{
			sPSocialAppPermission.Grant(hostWeb, mgr, appPrincipal, context);
		}
	}

	public override void RemovePermission(SPWeb hostWeb, string appId)
	{
		RemovePermissionInternal(hostWeb, appId);
	}

	internal static void RemovePermissionInternal(SPWeb hostWeb, string appId)
	{
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		SPAppPrincipal appPrincipal = Microsoft.Office.Server.UserProfiles.SPS2SAppContext.GetAppPrincipal(hostWeb, appId);
		RemovePermissionInternal(hostWeb, appPrincipal);
	}

	internal static void RemovePermissionInternal(SPWeb hostWeb, SPAppPrincipal appPrincipal)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(hostWeb);
		using (Microsoft.Office.Server.UserProfiles.SPSocialDataStore sPSocialDataStore = new Microsoft.Office.Server.UserProfiles.SPSocialDataStore(hostWeb))
		{
			if (sPSocialDataStore.List != null)
			{
				val.RemoveAppPrincipalPermissionFromList(appPrincipal, sPSocialDataStore.List);
			}
		}
		SPList val2 = null;
		try
		{
			val2 = MBUtilities.GetPublishedFeedListHelper(hostWeb);
		}
		catch (MicrofeedException)
		{
		}
		if (val2 != null)
		{
			val.RemoveAppPrincipalPermissionFromList(appPrincipal, val2);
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
			else if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "AllProfiles", ref list))
			{
				list2.Add(appPermission);
			}
		}
		return list2;
	}
}
