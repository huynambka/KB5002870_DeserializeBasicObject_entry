using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("f81d8446-53a4-4752-a2d4-834f87a2e267")]
internal class SPContentServiceAppPermissionProvider : SPAppPermissionProvider
{
	private class SPContentServiceAppPermissionUIElements : IDisposable
	{
		private const string Nbsp = "&#160;";

		private Label m_tenantPerm;

		private SPAppPrincipalPermissionKind? m_tenantPermKind;

		private Label m_sitePerm;

		private SPAppPrincipalPermissionKind? m_sitePermKind;

		private Label m_webPerm;

		private SPAppPrincipalPermissionKind? m_webPermKind;

		private Label m_listPerm;

		private SPAppPrincipalPermissionKind? m_listPermKind;

		private Label m_appOnly;

		private DropDownList m_listDdl;

		private XElement m_permissionRequestXml;

		private bool m_descriptionOnly;

		public SPAppPrincipalPermissionKind? TenantPermKind => m_tenantPermKind;

		public SPAppPrincipalPermissionKind? SitePermKind => m_sitePermKind;

		public SPAppPrincipalPermissionKind? WebPermKind => m_webPermKind;

		public SPAppPrincipalPermissionKind? ListPermKind => m_listPermKind;

		public DropDownList ListDropDownList => m_listDdl;

		public SPContentServiceAppPermissionUIElements(XElement permissionRequestXml, bool descriptionOnly)
		{
			m_permissionRequestXml = permissionRequestXml;
			m_descriptionOnly = descriptionOnly;
		}

		public void CreateControls()
		{
			GetRight(m_permissionRequestXml, "http://sharepoint/content/tenant", out var right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind = GetAppPrincipalPermissionKind(right);
				m_tenantPerm = new Label();
				m_tenantPerm.Text = SPHttpUtility.HtmlEncode(GetLocalizedStringForPermission(appPrincipalPermissionKind, "http://sharepoint/content/tenant"));
				m_tenantPermKind = appPrincipalPermissionKind;
			}
			GetRight(m_permissionRequestXml, "http://sharepoint/content/sitecollection", out right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind2 = GetAppPrincipalPermissionKind(right);
				m_sitePerm = new Label();
				m_sitePerm.Text = SPHttpUtility.HtmlEncode(GetLocalizedStringForPermission(appPrincipalPermissionKind2, "http://sharepoint/content/sitecollection"));
				m_sitePermKind = appPrincipalPermissionKind2;
			}
			GetRight(m_permissionRequestXml, "http://sharepoint/content/sitecollection/web", out right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind3 = GetAppPrincipalPermissionKind(right);
				m_webPerm = new Label();
				m_webPerm.Text = SPHttpUtility.HtmlEncode(GetLocalizedStringForPermission(appPrincipalPermissionKind3, "http://sharepoint/content/sitecollection/web"));
				m_webPermKind = appPrincipalPermissionKind3;
			}
			XElement right2 = GetRight(m_permissionRequestXml, "http://sharepoint/content/sitecollection/web/list", out right);
			if (!string.IsNullOrEmpty(right))
			{
				CreateListControl(right2, right);
			}
			SPAppPermissionRequestXmlAppInfo sPAppPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(m_permissionRequestXml.ToString());
			if (sPAppPermissionRequestXmlAppInfo.AllowAppOnlyPolicy)
			{
				m_appOnly = new Label();
				string valueToEncode = SPResource.GetString(CultureInfo.CurrentUICulture, "AppOnlyPermissionExplanation");
				m_appOnly.Text = SPHttpUtility.HtmlEncode(valueToEncode);
			}
		}

		private void CreateListControl(XElement elem, string right)
		{
			int? num = null;
			Guid? guid = null;
			XElement xElement = (from e in elem.Elements(SPAppPermissionProvider.AppPermissionRequestPropertyElement)
				where e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute) != null && e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute).Value == "BaseTemplateId"
				select e).FirstOrDefault();
			if (xElement != null && xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute) != null && int.TryParse(xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute).Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				num = result;
			}
			xElement = (from e in elem.Elements(SPAppPermissionProvider.AppPermissionRequestPropertyElement)
				where e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute) != null && e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute).Value == "ListId"
				select e).FirstOrDefault();
			if (xElement != null && xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute) != null && Guid.TryParse(xElement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute).Value, out var result2))
			{
				guid = result2;
			}
			SPAppPrincipalPermissionKind appPrincipalPermissionKind = GetAppPrincipalPermissionKind(right);
			m_listPerm = new Label();
			m_listPerm.Text = SPHttpUtility.HtmlEncode(GetLocalizedStringForPermission(appPrincipalPermissionKind, "http://sharepoint/content/sitecollection/web/list"));
			if (!m_descriptionOnly)
			{
				List<SPList> list = new List<SPList>();
				if (guid.HasValue)
				{
					SPList item = SPContext.Current.Web.Lists[guid.Value];
					list.Add(item);
				}
				else if (num.HasValue)
				{
					SPListCollection listsOfTemplate = SPContext.Current.Web.GetListsOfTemplate((SPListTemplateType)num.Value);
					foreach (SPList item4 in listsOfTemplate)
					{
						if (!item4.Hidden)
						{
							list.Add(item4);
						}
					}
				}
				else
				{
					SPListCollection lists = SPContext.Current.Web.Lists;
					foreach (SPList item5 in lists)
					{
						if (!item5.Hidden)
						{
							list.Add(item5);
						}
					}
				}
				m_listDdl = new DropDownList();
				m_listDdl.ID = "DdlList";
				foreach (SPList item6 in list)
				{
					string text = item6.Title;
					if (string.IsNullOrEmpty(text))
					{
						text = item6.ID.ToString("D");
					}
					ListItem item2 = new ListItem(text, item6.ID.ToString("D"));
					m_listDdl.Items.Add(item2);
				}
				if (m_listDdl.Items.Count == 0)
				{
					ListItem item3 = new ListItem(SPResource.GetString(CultureInfo.CurrentUICulture, "DropDownListNoneValue"), "");
					m_listDdl.Items.Add(item3);
				}
			}
			m_listPermKind = appPrincipalPermissionKind;
		}

		public void RenderContents(HtmlTextWriter writer)
		{
			bool flag = false;
			if (m_tenantPermKind.HasValue)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				m_tenantPerm.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
				flag = true;
			}
			if (m_sitePermKind.HasValue)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				m_sitePerm.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
				flag = true;
			}
			if (m_webPermKind.HasValue)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				m_webPerm.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
				flag = true;
			}
			if (m_listPermKind.HasValue)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				m_listPerm.RenderControl(writer);
				writer.RenderEndTag();
				if (m_listDdl != null)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "4px");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					m_listDdl.RenderControl(writer);
					writer.RenderEndTag();
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
				flag = true;
			}
			if (m_appOnly != null)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				m_appOnly.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
				flag = true;
			}
			if (!flag)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("AppPrincipalPermWebGuest")));
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("AppPrincipalPermUserInfo")));
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write("&#160;");
			writer.RenderEndTag();
		}

		internal string[] GetPermissionDescriptions(XElement permissionRequestXml)
		{
			List<string> list = new List<string>();
			string scope = "http://sharepoint/content/tenant";
			GetRight(m_permissionRequestXml, scope, out var right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind = GetAppPrincipalPermissionKind(right);
				list.Add(GetLocalizedStringForPermissionDescription(scope, appPrincipalPermissionKind));
			}
			scope = "http://sharepoint/content/sitecollection";
			GetRight(m_permissionRequestXml, scope, out right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind2 = GetAppPrincipalPermissionKind(right);
				list.Add(GetLocalizedStringForPermissionDescription(scope, appPrincipalPermissionKind2));
			}
			scope = "http://sharepoint/content/sitecollection/web";
			GetRight(m_permissionRequestXml, scope, out right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind3 = GetAppPrincipalPermissionKind(right);
				list.Add(GetLocalizedStringForPermissionDescription(scope, appPrincipalPermissionKind3));
			}
			scope = "http://sharepoint/content/sitecollection/web/list";
			GetRight(m_permissionRequestXml, scope, out right);
			if (!string.IsNullOrEmpty(right))
			{
				SPAppPrincipalPermissionKind appPrincipalPermissionKind4 = GetAppPrincipalPermissionKind(right);
				list.Add(GetLocalizedStringForPermissionDescription(scope, appPrincipalPermissionKind4));
			}
			SPAppPermissionRequestXmlAppInfo sPAppPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(m_permissionRequestXml.ToString());
			if (sPAppPermissionRequestXmlAppInfo.AllowAppOnlyPolicy)
			{
				list.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "AppOnlyPermissionExplanation"));
			}
			if (list.Count == 0)
			{
				list.Add(SPResource.GetString("AppPrincipalPermDescriptionWebGuest"));
			}
			list.Add(SPResource.GetString("AppPrincipalPermDescriptionUserInfo"));
			return list.ToArray();
		}

		internal static SPAppPrincipalPermissionKind GetAppPrincipalPermissionKind(string right)
		{
			return right switch
			{
				"Read" => SPAppPrincipalPermissionKind.Read, 
				"Write" => SPAppPrincipalPermissionKind.Write, 
				"Manage" => SPAppPrincipalPermissionKind.Manage, 
				"FullControl" => SPAppPrincipalPermissionKind.FullControl, 
				_ => throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppPermissionRight", right)), 
			};
		}

		internal static SPAppPrincipalPermissionKind GetAppPrincipalPermissionKindCaseInsensitive(string right)
		{
			if (string.IsNullOrWhiteSpace(right))
			{
				throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppPermissionRight", right));
			}
			SPAppPrincipalPermissionKind result = SPAppPrincipalPermissionKind.None;
			if (!Enum.TryParse<SPAppPrincipalPermissionKind>(right, ignoreCase: true, out result))
			{
				throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppPermissionRight", right));
			}
			return result;
		}

		private string GetLocalizedStringForPermission(SPAppPrincipalPermissionKind perm, string scope)
		{
			string text = "AppPrincipalPermNone";
			return SPResource.GetString(name: perm switch
			{
				SPAppPrincipalPermissionKind.Read => scope switch
				{
					"http://sharepoint/content/tenant" => "AppPrincipalPermAllSiteRead", 
					"http://sharepoint/content/sitecollection" => "AppPrincipalPermSiteRead", 
					"http://sharepoint/content/sitecollection/web" => "AppPrincipalPermWebRead", 
					"http://sharepoint/content/sitecollection/web/list" => "AppPrincipalPermListRead", 
					_ => throw new ArgumentOutOfRangeException("scope"), 
				}, 
				SPAppPrincipalPermissionKind.Write => scope switch
				{
					"http://sharepoint/content/tenant" => "AppPrincipalPermAllSiteWrite", 
					"http://sharepoint/content/sitecollection" => "AppPrincipalPermSiteWrite", 
					"http://sharepoint/content/sitecollection/web" => "AppPrincipalPermWebWrite", 
					"http://sharepoint/content/sitecollection/web/list" => "AppPrincipalPermListWrite", 
					_ => throw new ArgumentOutOfRangeException("scope"), 
				}, 
				SPAppPrincipalPermissionKind.Manage => scope switch
				{
					"http://sharepoint/content/tenant" => "AppPrincipalPermAllSiteManage", 
					"http://sharepoint/content/sitecollection" => "AppPrincipalPermSiteManage", 
					"http://sharepoint/content/sitecollection/web" => "AppPrincipalPermWebManage", 
					"http://sharepoint/content/sitecollection/web/list" => "AppPrincipalPermListManage", 
					_ => throw new ArgumentOutOfRangeException("scope"), 
				}, 
				SPAppPrincipalPermissionKind.FullControl => scope switch
				{
					"http://sharepoint/content/tenant" => "AppPrincipalPermAllSiteFullControl", 
					"http://sharepoint/content/sitecollection" => "AppPrincipalPermSiteFullControl", 
					"http://sharepoint/content/sitecollection/web" => "AppPrincipalPermWebFullControl", 
					"http://sharepoint/content/sitecollection/web/list" => "AppPrincipalPermListFullControl", 
					_ => throw new ArgumentOutOfRangeException("scope"), 
				}, 
				_ => throw new ArgumentOutOfRangeException("perm"), 
			}, culture: CultureInfo.CurrentUICulture, values: new object[0]);
		}

		private static string GetLocalizedStringForPermissionKind(SPAppPrincipalPermissionKind perm)
		{
			return perm switch
			{
				SPAppPrincipalPermissionKind.Read => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermRead"), 
				SPAppPrincipalPermissionKind.Write => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermWrite"), 
				SPAppPrincipalPermissionKind.Manage => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermManage"), 
				SPAppPrincipalPermissionKind.FullControl => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermFullControl"), 
				SPAppPrincipalPermissionKind.None => SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermNone"), 
				_ => throw new ArgumentOutOfRangeException("perm"), 
			};
		}

		private string GetLocalizedStringForPermissionDescription(string scope, SPAppPrincipalPermissionKind permKind)
		{
			string localizedStringForPermissionKind = GetLocalizedStringForPermissionKind(permKind);
			string text = null;
			return SPResource.GetString(name: scope switch
			{
				"http://sharepoint/content/tenant" => "AppPrincipalPermTenant", 
				"http://sharepoint/content/sitecollection" => "AppPrincipalPermSite", 
				"http://sharepoint/content/sitecollection/web" => "AppPrincipalPermWeb", 
				"http://sharepoint/content/sitecollection/web/list" => "AppPrincipalPermList", 
				_ => throw new ArgumentOutOfRangeException("scope"), 
			}, culture: CultureInfo.CurrentUICulture, values: new object[1] { localizedStringForPermissionKind });
		}

		internal static XElement GetRight(XElement permissionRequestXml, string scope, out string right)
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

		public void AddControlsToControlTree(ControlCollection controls)
		{
			if (m_tenantPermKind.HasValue)
			{
				controls.Add(m_tenantPerm);
			}
			if (m_sitePermKind.HasValue)
			{
				controls.Add(m_sitePerm);
			}
			if (m_webPermKind.HasValue)
			{
				controls.Add(m_webPerm);
			}
			if (m_listPermKind.HasValue)
			{
				controls.Add(m_listPerm);
				if (m_listDdl != null)
				{
					controls.Add(m_listDdl);
				}
			}
		}

		public void Dispose()
		{
			if (m_tenantPerm != null)
			{
				m_tenantPerm.Dispose();
				m_tenantPerm = null;
			}
			if (m_sitePerm != null)
			{
				m_sitePerm.Dispose();
				m_sitePerm = null;
			}
			if (m_webPerm != null)
			{
				m_webPerm.Dispose();
				m_webPerm = null;
			}
			if (m_listPerm != null)
			{
				m_listPerm.Dispose();
				m_listPerm = null;
			}
			if (m_listDdl != null)
			{
				m_listDdl.Dispose();
				m_listDdl = null;
			}
		}
	}

	private class SPContentServiceAppPermissionUI : CompositeControl
	{
		private const string Nbsp = "&#160;";

		private static Guid CallUtilityToGrantPermissionsKillSwitch = new Guid("{9E29DEEB-A0FD-4C27-859E-52B3B28F2100}");

		private SPAppPermissionRequestContext m_permissonRequestContext;

		private SPContentServiceAppPermissionUIElements m_elements;

		protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

		public SPContentServiceAppPermissionUI(SPAppPermissionRequestContext permissionRequestContext)
		{
			m_permissonRequestContext = permissionRequestContext;
			m_permissonRequestContext.PermissionGranting += GrantingAccess;
			m_permissonRequestContext.PermissionGrant += GrantAccess;
			m_elements = new SPContentServiceAppPermissionUIElements(permissionRequestContext.PermissionRequestXml, descriptionOnly: false);
		}

		protected override void CreateChildControls()
		{
			base.CreateChildControls();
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
			if (!SPKillSwitch.IsActivated(CallUtilityToGrantPermissionsKillSwitch, "2/18/2018", "Call utility method to add permissions"))
			{
				Guid listId = Guid.Empty;
				if (m_elements.ListPermKind.HasValue && !string.IsNullOrEmpty(m_elements.ListDropDownList.SelectedValue))
				{
					listId = new Guid(m_elements.ListDropDownList.SelectedValue);
				}
				AppPrincipalHelper.GrantContentServicePermissions(SPContext.Current.Web, m_permissonRequestContext, m_elements.TenantPermKind, m_elements.SitePermKind, m_elements.WebPermKind, m_elements.ListPermKind, listId);
				return;
			}
			SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(SPContext.Current.Web);
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(SPContext.Current.Web);
			SPAppPrincipalInfo appInfo = appRegistrationAdmin.GetAppInfo(m_permissonRequestContext.AppId);
			if (m_elements.TenantPermKind.HasValue)
			{
				SPAppPrincipalPermission sPAppPrincipalPermission = new SPAppPrincipalPermission(m_elements.TenantPermKind.Value);
				m_permissonRequestContext.SetTenantScopedPermissions(sPAppPrincipalPermission.ToBinary());
			}
			if (m_elements.SitePermKind.HasValue)
			{
				sPAppPrincipalPermissionsManager.AddAppPrincipalToSite(appInfo, new SPAppPrincipalPermission(m_elements.SitePermKind.Value));
			}
			if (m_elements.WebPermKind.HasValue)
			{
				sPAppPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(m_elements.WebPermKind.Value));
			}
			bool flag = false;
			SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = sPAppPrincipalPermissionsManager.GetAppPrincipalAndPermissions(appInfo.Name);
			if (appPrincipalAndPermissions != null)
			{
				SPAppPrincipalScopedPermission sPAppPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission scopePerm) => scopePerm.WebId == SPContext.Current.Web.ID && scopePerm.ListId == Guid.Empty);
				if (sPAppPrincipalScopedPermission != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				sPAppPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.Guest));
			}
			if (m_elements.ListPermKind.HasValue && !string.IsNullOrEmpty(m_elements.ListDropDownList.SelectedValue))
			{
				SPList byId = SPContext.Current.Web.Lists.GetById(new Guid(m_elements.ListDropDownList.SelectedValue));
				sPAppPrincipalPermissionsManager.AddAppPrincipalToList(appInfo, byId, new SPAppPrincipalPermission(m_elements.ListPermKind.Value));
			}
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

	private const string ScopeTenant = "http://sharepoint/content/tenant";

	private const string ScopeSPSite = "http://sharepoint/content/sitecollection";

	private const string ScopeSPWeb = "http://sharepoint/content/sitecollection/web";

	private const string ScopeSPList = "http://sharepoint/content/sitecollection/web/list";

	private const string PropertyBaseTemplateId = "BaseTemplateId";

	internal const string PropertyListId = "ListId";

	internal const string ScopeAliasList = "List";

	internal const string ScopeAliasTenant = "AllSites";

	internal const string ScopeAliasMyFiles = "MyFiles";

	internal const string ScopeAliasGroup = "Group";

	internal const string ScopeAliasAllFiles = "AllFiles";

	private SPAppPrincipalPermissionKind? m_sitePermKind = null;

	private SPAppPrincipalPermissionKind? m_webPermKind = null;

	private SPAppPermissionRequestContext m_appPermRequestContext;

	private static IDictionary<string, string> permissionMap;

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "ContentServiceAppPermissionProviderDisplayName");

	private static IDictionary<string, string> PermissionAliasMap
	{
		get
		{
			if (permissionMap == null)
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("files.read", "myfiles.read");
				dictionary.Add("files.readwrite", "myfiles.write");
				dictionary.Add("files.read.all", "allfiles.read");
				dictionary.Add("files.readwrite.all", "allfiles.write");
				dictionary.Add("sites.read.all", "allsites.read");
				dictionary.Add("sites.readwrite.all", "allsites.write");
				dictionary.Add("sites.manage.all", "allsites.manage");
				dictionary.Add("sites.fullcontrol.all", "allsites.fullcontrol");
				dictionary.Add("group.read.all", "group.read");
				dictionary.Add("group.readwrite.all", "group.write");
				dictionary.Add("accessrequest.approval", "allsites.read");
				permissionMap = dictionary;
			}
			return permissionMap;
		}
	}

	public override void BindGrantDelegatesWithoutUI(SPAppPermissionRequestContext permissionRequestContext)
	{
		m_appPermRequestContext = permissionRequestContext;
		SPContentServiceAppPermissionUIElements.GetRight(permissionRequestContext.PermissionRequestXml, "http://sharepoint/content/sitecollection", out var right);
		if (!string.IsNullOrEmpty(right))
		{
			m_sitePermKind = SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(right);
		}
		SPContentServiceAppPermissionUIElements.GetRight(permissionRequestContext.PermissionRequestXml, "http://sharepoint/content/sitecollection/web", out right);
		if (!string.IsNullOrEmpty(right))
		{
			m_webPermKind = SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(right);
		}
		permissionRequestContext.PermissionGrant += GrantAccess;
	}

	private void GrantAccess(object sender, EventArgs args)
	{
		AppPrincipalHelper.GrantContentServicePermissions(SPContext.Current.Web, m_appPermRequestContext, null, m_sitePermKind, m_webPermKind, null, Guid.Empty);
	}

	public override void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
	{
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionRequestXml, new Uri("http://sharepoint/content/tenant")))
		{
			string right = null;
			SPContentServiceAppPermissionUIElements.GetRight(permRequestContext.PermissionRequestXml, "http://sharepoint/content/tenant", out right);
			SPAppPrincipalPermissionKind appPrincipalPermissionKind = SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(right);
			SPAppPrincipalPermission sPAppPrincipalPermission = new SPAppPrincipalPermission(appPrincipalPermissionKind);
			permRequestContext.SetTenantScopedPermissions(sPAppPrincipalPermission.ToBinary());
		}
	}

	public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
		if (permRequestContext == null || string.IsNullOrWhiteSpace(permRequestContext.PermissionScopeString))
		{
			return;
		}
		IList<string> permissionsFound = null;
		if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionScopeString, "AllSites", out permissionsFound))
		{
			SPAppPrincipalPermissionKind sPAppPrincipalPermissionKind = SPAppPermissionProvider.FindMaximumSPAppPrincipalPermissionKind(permissionsFound);
			if (sPAppPrincipalPermissionKind != SPAppPrincipalPermissionKind.None)
			{
				SPAppPrincipalPermission sPAppPrincipalPermission = new SPAppPrincipalPermission(sPAppPrincipalPermissionKind);
				permRequestContext.SetTenantScopedPermissions(sPAppPrincipalPermission.ToBinary());
			}
		}
	}

	public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
	{
		return new SPContentServiceAppPermissionUI(permissionRequestContext);
	}

	public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
	{
		SPContentServiceAppPermissionUIElements sPContentServiceAppPermissionUIElements = new SPContentServiceAppPermissionUIElements(permissionRequestXml, descriptionOnly: true);
		sPContentServiceAppPermissionUIElements.CreateControls();
		sPContentServiceAppPermissionUIElements.RenderContents(writer);
	}

	public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		SPContentServiceAppPermissionUIElements sPContentServiceAppPermissionUIElements = new SPContentServiceAppPermissionUIElements(permissionRequestXml, descriptionOnly: false);
		return sPContentServiceAppPermissionUIElements.GetPermissionDescriptions(permissionRequestXml);
	}

	public override bool CanHandle(Uri scope)
	{
		string a = scope.ToString();
		if (string.Equals(a, "http://sharepoint/content/tenant", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "http://sharepoint/content/sitecollection", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "http://sharepoint/content/sitecollection/web", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "http://sharepoint/content/sitecollection/web/list", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public override void RemovePermission(SPWeb hostWeb, string appId)
	{
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(hostWeb);
		SPAppPrincipalInfo appPrincipal = new SPAppPrincipalInfo(appId);
		sPAppPrincipalPermissionsManager.RemoveAppPrincipalPermissionFromWeb(appPrincipal, removePermissionFromSubtree: true);
	}

	public override IEnumerable<string> GetSupportedAppPermissionsFromToken(IEnumerable<string> appPermissions)
	{
		if (appPermissions == null)
		{
			return null;
		}
		IList<string> permissionsFound = null;
		IList<string> list = new List<string>();
		foreach (string appPermission in appPermissions)
		{
			string value = null;
			if (PermissionAliasMap.TryGetValue(appPermission, out value))
			{
				list.Add(value);
			}
			else if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "AllSites", out permissionsFound) || SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "MyFiles", out permissionsFound) || SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "Group", out permissionsFound) || SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(appPermission, "AllFiles", out permissionsFound))
			{
				list.Add(appPermission);
			}
		}
		return list;
	}
}
