using System;
using System.Collections;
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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200081D RID: 2077
	[Guid("f81d8446-53a4-4752-a2d4-834f87a2e267")]
	internal class SPContentServiceAppPermissionProvider : SPAppPermissionProvider
	{
		// Token: 0x06005556 RID: 21846 RVA: 0x00294E24 File Offset: 0x00293024
		public override void BindGrantDelegatesWithoutUI(SPAppPermissionRequestContext permissionRequestContext)
		{
			this.m_appPermRequestContext = permissionRequestContext;
			string text;
			SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(permissionRequestContext.PermissionRequestXml, "http://sharepoint/content/sitecollection", out text);
			if (!string.IsNullOrEmpty(text))
			{
				this.m_sitePermKind = new SPAppPrincipalPermissionKind?(SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text));
			}
			SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(permissionRequestContext.PermissionRequestXml, "http://sharepoint/content/sitecollection/web", out text);
			if (!string.IsNullOrEmpty(text))
			{
				this.m_webPermKind = new SPAppPrincipalPermissionKind?(SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text));
			}
			permissionRequestContext.PermissionGrant += new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantAccess);
		}

		// Token: 0x06005557 RID: 21847 RVA: 0x00294EA4 File Offset: 0x002930A4
		private void GrantAccess(object sender, EventArgs args)
		{
			AppPrincipalHelper.GrantContentServicePermissions(SPContext.Current.Web, this.m_appPermRequestContext, null, this.m_sitePermKind, this.m_webPermKind, null, Guid.Empty);
		}

		// Token: 0x06005558 RID: 21848 RVA: 0x00294EEC File Offset: 0x002930EC
		public override void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
		{
			if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionRequestXml, new Uri("http://sharepoint/content/tenant")))
			{
				string text = null;
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(permRequestContext.PermissionRequestXml, "http://sharepoint/content/tenant", out text);
				SPAppPrincipalPermissionKind appPrincipalPermissionKind = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text);
				SPAppPrincipalPermission spappPrincipalPermission = new SPAppPrincipalPermission(appPrincipalPermissionKind);
				permRequestContext.SetTenantScopedPermissions(spappPrincipalPermission.ToBinary());
			}
		}

		// Token: 0x06005559 RID: 21849 RVA: 0x00294F40 File Offset: 0x00293140
		public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
		{
			if (permRequestContext == null || string.IsNullOrWhiteSpace(permRequestContext.PermissionScopeString))
			{
				return;
			}
			IList<string> list = null;
			if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(permRequestContext.PermissionScopeString, "AllSites", out list))
			{
				SPAppPrincipalPermissionKind spappPrincipalPermissionKind = SPAppPermissionProvider.FindMaximumSPAppPrincipalPermissionKind(list);
				if (spappPrincipalPermissionKind != SPAppPrincipalPermissionKind.None)
				{
					SPAppPrincipalPermission spappPrincipalPermission = new SPAppPrincipalPermission(spappPrincipalPermissionKind);
					permRequestContext.SetTenantScopedPermissions(spappPrincipalPermission.ToBinary());
				}
			}
		}

		// Token: 0x0600555A RID: 21850 RVA: 0x00294F91 File Offset: 0x00293191
		public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
		{
			return new SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUI(permissionRequestContext);
		}

		// Token: 0x0600555B RID: 21851 RVA: 0x00294F9C File Offset: 0x0029319C
		public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
		{
			SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements spcontentServiceAppPermissionUIElements = new SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements(permissionRequestXml, true);
			spcontentServiceAppPermissionUIElements.CreateControls();
			spcontentServiceAppPermissionUIElements.RenderContents(writer);
		}

		// Token: 0x0600555C RID: 21852 RVA: 0x00294FC0 File Offset: 0x002931C0
		public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
		{
			SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements spcontentServiceAppPermissionUIElements = new SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements(permissionRequestXml, false);
			return spcontentServiceAppPermissionUIElements.GetPermissionDescriptions(permissionRequestXml);
		}

		// Token: 0x0600555D RID: 21853 RVA: 0x00294FDC File Offset: 0x002931DC
		public override bool CanHandle(Uri scope)
		{
			string text = scope.ToString();
			return string.Equals(text, "http://sharepoint/content/tenant", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "http://sharepoint/content/sitecollection", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "http://sharepoint/content/sitecollection/web", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "http://sharepoint/content/sitecollection/web/list", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600555E RID: 21854 RVA: 0x0029502C File Offset: 0x0029322C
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
			SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(hostWeb);
			SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(appId);
			spappPrincipalPermissionsManager.RemoveAppPrincipalPermissionFromWeb(spappPrincipalInfo, true);
		}

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x0600555F RID: 21855 RVA: 0x00295070 File Offset: 0x00293270
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "ContentServiceAppPermissionProviderDisplayName", new object[0]);
			}
		}

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x06005560 RID: 21856 RVA: 0x00295088 File Offset: 0x00293288
		private static IDictionary<string, string> PermissionAliasMap
		{
			get
			{
				if (SPContentServiceAppPermissionProvider.permissionMap == null)
				{
					SPContentServiceAppPermissionProvider.permissionMap = new Dictionary<string, string>
					{
						{ "files.read", "myfiles.read" },
						{ "files.readwrite", "myfiles.write" },
						{ "files.read.all", "allfiles.read" },
						{ "files.readwrite.all", "allfiles.write" },
						{ "sites.read.all", "allsites.read" },
						{ "sites.readwrite.all", "allsites.write" },
						{ "sites.manage.all", "allsites.manage" },
						{ "sites.fullcontrol.all", "allsites.fullcontrol" },
						{ "group.read.all", "group.read" },
						{ "group.readwrite.all", "group.write" },
						{ "accessrequest.approval", "allsites.read" }
					};
				}
				return SPContentServiceAppPermissionProvider.permissionMap;
			}
		}

		// Token: 0x06005561 RID: 21857 RVA: 0x00295160 File Offset: 0x00293360
		public override IEnumerable<string> GetSupportedAppPermissionsFromToken(IEnumerable<string> appPermissions)
		{
			if (appPermissions == null)
			{
				return null;
			}
			IList<string> list = null;
			IList<string> list2 = new List<string>();
			foreach (string text in appPermissions)
			{
				string text2 = null;
				if (SPContentServiceAppPermissionProvider.PermissionAliasMap.TryGetValue(text, out text2))
				{
					list2.Add(text2);
				}
				else if (SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(text, "AllSites", out list) || SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(text, "MyFiles", out list) || SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(text, "Group", out list) || SPAppPermissionProvider.DoesAppContainPermissionRequestForScope(text, "AllFiles", out list))
				{
					list2.Add(text);
				}
			}
			return list2;
		}

		// Token: 0x04003451 RID: 13393
		private const string ScopeTenant = "http://sharepoint/content/tenant";

		// Token: 0x04003452 RID: 13394
		private const string ScopeSPSite = "http://sharepoint/content/sitecollection";

		// Token: 0x04003453 RID: 13395
		private const string ScopeSPWeb = "http://sharepoint/content/sitecollection/web";

		// Token: 0x04003454 RID: 13396
		private const string ScopeSPList = "http://sharepoint/content/sitecollection/web/list";

		// Token: 0x04003455 RID: 13397
		private const string PropertyBaseTemplateId = "BaseTemplateId";

		// Token: 0x04003456 RID: 13398
		internal const string PropertyListId = "ListId";

		// Token: 0x04003457 RID: 13399
		internal const string ScopeAliasList = "List";

		// Token: 0x04003458 RID: 13400
		internal const string ScopeAliasTenant = "AllSites";

		// Token: 0x04003459 RID: 13401
		internal const string ScopeAliasMyFiles = "MyFiles";

		// Token: 0x0400345A RID: 13402
		internal const string ScopeAliasGroup = "Group";

		// Token: 0x0400345B RID: 13403
		internal const string ScopeAliasAllFiles = "AllFiles";

		// Token: 0x0400345C RID: 13404
		private SPAppPrincipalPermissionKind? m_sitePermKind = null;

		// Token: 0x0400345D RID: 13405
		private SPAppPrincipalPermissionKind? m_webPermKind = null;

		// Token: 0x0400345E RID: 13406
		private SPAppPermissionRequestContext m_appPermRequestContext;

		// Token: 0x0400345F RID: 13407
		private static IDictionary<string, string> permissionMap;

		// Token: 0x0200081E RID: 2078
		private class SPContentServiceAppPermissionUIElements : IDisposable
		{
			// Token: 0x06005564 RID: 21860 RVA: 0x00295236 File Offset: 0x00293436
			public SPContentServiceAppPermissionUIElements(XElement permissionRequestXml, bool descriptionOnly)
			{
				this.m_permissionRequestXml = permissionRequestXml;
				this.m_descriptionOnly = descriptionOnly;
			}

			// Token: 0x170017E6 RID: 6118
			// (get) Token: 0x06005565 RID: 21861 RVA: 0x0029524C File Offset: 0x0029344C
			public SPAppPrincipalPermissionKind? TenantPermKind
			{
				get
				{
					return this.m_tenantPermKind;
				}
			}

			// Token: 0x170017E7 RID: 6119
			// (get) Token: 0x06005566 RID: 21862 RVA: 0x00295254 File Offset: 0x00293454
			public SPAppPrincipalPermissionKind? SitePermKind
			{
				get
				{
					return this.m_sitePermKind;
				}
			}

			// Token: 0x170017E8 RID: 6120
			// (get) Token: 0x06005567 RID: 21863 RVA: 0x0029525C File Offset: 0x0029345C
			public SPAppPrincipalPermissionKind? WebPermKind
			{
				get
				{
					return this.m_webPermKind;
				}
			}

			// Token: 0x170017E9 RID: 6121
			// (get) Token: 0x06005568 RID: 21864 RVA: 0x00295264 File Offset: 0x00293464
			public SPAppPrincipalPermissionKind? ListPermKind
			{
				get
				{
					return this.m_listPermKind;
				}
			}

			// Token: 0x170017EA RID: 6122
			// (get) Token: 0x06005569 RID: 21865 RVA: 0x0029526C File Offset: 0x0029346C
			public DropDownList ListDropDownList
			{
				get
				{
					return this.m_listDdl;
				}
			}

			// Token: 0x0600556A RID: 21866 RVA: 0x00295274 File Offset: 0x00293474
			public void CreateControls()
			{
				string text;
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, "http://sharepoint/content/tenant", out text);
				if (!string.IsNullOrEmpty(text))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text);
					this.m_tenantPerm = new Label();
					this.m_tenantPerm.Text = SPHttpUtility.HtmlEncode(this.GetLocalizedStringForPermission(appPrincipalPermissionKind, "http://sharepoint/content/tenant"));
					this.m_tenantPermKind = new SPAppPrincipalPermissionKind?(appPrincipalPermissionKind);
				}
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, "http://sharepoint/content/sitecollection", out text);
				if (!string.IsNullOrEmpty(text))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind2 = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text);
					this.m_sitePerm = new Label();
					this.m_sitePerm.Text = SPHttpUtility.HtmlEncode(this.GetLocalizedStringForPermission(appPrincipalPermissionKind2, "http://sharepoint/content/sitecollection"));
					this.m_sitePermKind = new SPAppPrincipalPermissionKind?(appPrincipalPermissionKind2);
				}
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, "http://sharepoint/content/sitecollection/web", out text);
				if (!string.IsNullOrEmpty(text))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind3 = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text);
					this.m_webPerm = new Label();
					this.m_webPerm.Text = SPHttpUtility.HtmlEncode(this.GetLocalizedStringForPermission(appPrincipalPermissionKind3, "http://sharepoint/content/sitecollection/web"));
					this.m_webPermKind = new SPAppPrincipalPermissionKind?(appPrincipalPermissionKind3);
				}
				XElement right = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, "http://sharepoint/content/sitecollection/web/list", out text);
				if (!string.IsNullOrEmpty(text))
				{
					this.CreateListControl(right, text);
				}
				SPAppPermissionRequestXmlAppInfo spappPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(this.m_permissionRequestXml.ToString());
				if (spappPermissionRequestXmlAppInfo.AllowAppOnlyPolicy)
				{
					this.m_appOnly = new Label();
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppOnlyPermissionExplanation", new object[0]);
					this.m_appOnly.Text = SPHttpUtility.HtmlEncode(@string);
				}
			}

			// Token: 0x0600556B RID: 21867 RVA: 0x0029544C File Offset: 0x0029364C
			private void CreateListControl(XElement elem, string right)
			{
				int? num = null;
				Guid? guid = null;
				XElement xelement = (from e in elem.Elements(SPAppPermissionProvider.AppPermissionRequestPropertyElement)
					where e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute) != null && e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute).Value == "BaseTemplateId"
					select e).FirstOrDefault<XElement>();
				int num2;
				if (xelement != null && xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute) != null && int.TryParse(xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute).Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
				{
					num = new int?(num2);
				}
				xelement = (from e in elem.Elements(SPAppPermissionProvider.AppPermissionRequestPropertyElement)
					where e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute) != null && e.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyNameAttribute).Value == "ListId"
					select e).FirstOrDefault<XElement>();
				Guid guid2;
				if (xelement != null && xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute) != null && Guid.TryParse(xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestPropertyValueAttribute).Value, out guid2))
				{
					guid = new Guid?(guid2);
				}
				SPAppPrincipalPermissionKind appPrincipalPermissionKind = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(right);
				this.m_listPerm = new Label();
				this.m_listPerm.Text = SPHttpUtility.HtmlEncode(this.GetLocalizedStringForPermission(appPrincipalPermissionKind, "http://sharepoint/content/sitecollection/web/list"));
				if (!this.m_descriptionOnly)
				{
					List<SPList> list = new List<SPList>();
					if (guid != null)
					{
						SPList splist = SPContext.Current.Web.Lists[guid.Value];
						list.Add(splist);
					}
					else
					{
						if (num != null)
						{
							SPListCollection listsOfTemplate = SPContext.Current.Web.GetListsOfTemplate((SPListTemplateType)num.Value);
							using (IEnumerator enumerator = listsOfTemplate.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									SPList splist2 = (SPList)obj;
									if (!splist2.Hidden)
									{
										list.Add(splist2);
									}
								}
								goto IL_021D;
							}
						}
						SPListCollection lists = SPContext.Current.Web.Lists;
						foreach (object obj2 in lists)
						{
							SPList splist3 = (SPList)obj2;
							if (!splist3.Hidden)
							{
								list.Add(splist3);
							}
						}
					}
					IL_021D:
					this.m_listDdl = new DropDownList();
					this.m_listDdl.ID = "DdlList";
					foreach (SPList splist4 in list)
					{
						string text = splist4.Title;
						if (string.IsNullOrEmpty(text))
						{
							text = splist4.ID.ToString("D");
						}
						ListItem listItem = new ListItem(text, splist4.ID.ToString("D"));
						this.m_listDdl.Items.Add(listItem);
					}
					if (this.m_listDdl.Items.Count == 0)
					{
						ListItem listItem2 = new ListItem(SPResource.GetString(CultureInfo.CurrentUICulture, "DropDownListNoneValue", new object[0]), "");
						this.m_listDdl.Items.Add(listItem2);
					}
				}
				this.m_listPermKind = new SPAppPrincipalPermissionKind?(appPrincipalPermissionKind);
			}

			// Token: 0x0600556C RID: 21868 RVA: 0x00295794 File Offset: 0x00293994
			public void RenderContents(HtmlTextWriter writer)
			{
				bool flag = false;
				if (this.m_tenantPermKind != null)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.m_tenantPerm.RenderControl(writer);
					writer.RenderEndTag();
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write("&#160;");
					writer.RenderEndTag();
					flag = true;
				}
				if (this.m_sitePermKind != null)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.m_sitePerm.RenderControl(writer);
					writer.RenderEndTag();
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write("&#160;");
					writer.RenderEndTag();
					flag = true;
				}
				if (this.m_webPermKind != null)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.m_webPerm.RenderControl(writer);
					writer.RenderEndTag();
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write("&#160;");
					writer.RenderEndTag();
					flag = true;
				}
				if (this.m_listPermKind != null)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.m_listPerm.RenderControl(writer);
					writer.RenderEndTag();
					if (this.m_listDdl != null)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "4px");
						writer.RenderBeginTag(HtmlTextWriterTag.Div);
						this.m_listDdl.RenderControl(writer);
						writer.RenderEndTag();
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write("&#160;");
					writer.RenderEndTag();
					flag = true;
				}
				if (this.m_appOnly != null)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.m_appOnly.RenderControl(writer);
					writer.RenderEndTag();
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write("&#160;");
					writer.RenderEndTag();
					flag = true;
				}
				if (!flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("AppPrincipalPermWebGuest", new object[0])));
					writer.RenderEndTag();
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.Write("&#160;");
					writer.RenderEndTag();
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("AppPrincipalPermUserInfo", new object[0])));
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
			}

			// Token: 0x0600556D RID: 21869 RVA: 0x002959A0 File Offset: 0x00293BA0
			internal string[] GetPermissionDescriptions(XElement permissionRequestXml)
			{
				List<string> list = new List<string>();
				string text = "http://sharepoint/content/tenant";
				string text2;
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, text, out text2);
				if (!string.IsNullOrEmpty(text2))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text2);
					list.Add(this.GetLocalizedStringForPermissionDescription(text, appPrincipalPermissionKind));
				}
				text = "http://sharepoint/content/sitecollection";
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, text, out text2);
				if (!string.IsNullOrEmpty(text2))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind2 = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text2);
					list.Add(this.GetLocalizedStringForPermissionDescription(text, appPrincipalPermissionKind2));
				}
				text = "http://sharepoint/content/sitecollection/web";
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, text, out text2);
				if (!string.IsNullOrEmpty(text2))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind3 = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text2);
					list.Add(this.GetLocalizedStringForPermissionDescription(text, appPrincipalPermissionKind3));
				}
				text = "http://sharepoint/content/sitecollection/web/list";
				SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetRight(this.m_permissionRequestXml, text, out text2);
				if (!string.IsNullOrEmpty(text2))
				{
					SPAppPrincipalPermissionKind appPrincipalPermissionKind4 = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetAppPrincipalPermissionKind(text2);
					list.Add(this.GetLocalizedStringForPermissionDescription(text, appPrincipalPermissionKind4));
				}
				SPAppPermissionRequestXmlAppInfo spappPermissionRequestXmlAppInfo = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(this.m_permissionRequestXml.ToString());
				if (spappPermissionRequestXmlAppInfo.AllowAppOnlyPolicy)
				{
					list.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "AppOnlyPermissionExplanation", new object[0]));
				}
				if (list.Count == 0)
				{
					list.Add(SPResource.GetString("AppPrincipalPermDescriptionWebGuest", new object[0]));
				}
				list.Add(SPResource.GetString("AppPrincipalPermDescriptionUserInfo", new object[0]));
				return list.ToArray();
			}

			// Token: 0x0600556E RID: 21870 RVA: 0x00295AF4 File Offset: 0x00293CF4
			internal static SPAppPrincipalPermissionKind GetAppPrincipalPermissionKind(string right)
			{
				if (right != null)
				{
					if (right == "Read")
					{
						return SPAppPrincipalPermissionKind.Read;
					}
					if (right == "Write")
					{
						return SPAppPrincipalPermissionKind.Write;
					}
					if (right == "Manage")
					{
						return SPAppPrincipalPermissionKind.Manage;
					}
					if (right == "FullControl")
					{
						return SPAppPrincipalPermissionKind.FullControl;
					}
				}
				throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppPermissionRight", new object[] { right }));
			}

			// Token: 0x0600556F RID: 21871 RVA: 0x00295B60 File Offset: 0x00293D60
			internal static SPAppPrincipalPermissionKind GetAppPrincipalPermissionKindCaseInsensitive(string right)
			{
				if (string.IsNullOrWhiteSpace(right))
				{
					throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppPermissionRight", new object[] { right }));
				}
				SPAppPrincipalPermissionKind spappPrincipalPermissionKind = SPAppPrincipalPermissionKind.None;
				if (!Enum.TryParse<SPAppPrincipalPermissionKind>(right, true, out spappPrincipalPermissionKind))
				{
					throw SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("InvalidAppPermissionRight", new object[] { right }));
				}
				return spappPrincipalPermissionKind;
			}

			// Token: 0x06005570 RID: 21872 RVA: 0x00295BBC File Offset: 0x00293DBC
			private string GetLocalizedStringForPermission(SPAppPrincipalPermissionKind perm, string scope)
			{
				string text;
				switch (perm)
				{
				case SPAppPrincipalPermissionKind.Read:
					if (scope != null)
					{
						if (scope == "http://sharepoint/content/tenant")
						{
							text = "AppPrincipalPermAllSiteRead";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection")
						{
							text = "AppPrincipalPermSiteRead";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web")
						{
							text = "AppPrincipalPermWebRead";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web/list")
						{
							text = "AppPrincipalPermListRead";
							break;
						}
					}
					throw new ArgumentOutOfRangeException("scope");
				case SPAppPrincipalPermissionKind.Write:
					if (scope != null)
					{
						if (scope == "http://sharepoint/content/tenant")
						{
							text = "AppPrincipalPermAllSiteWrite";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection")
						{
							text = "AppPrincipalPermSiteWrite";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web")
						{
							text = "AppPrincipalPermWebWrite";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web/list")
						{
							text = "AppPrincipalPermListWrite";
							break;
						}
					}
					throw new ArgumentOutOfRangeException("scope");
				case SPAppPrincipalPermissionKind.Manage:
					if (scope != null)
					{
						if (scope == "http://sharepoint/content/tenant")
						{
							text = "AppPrincipalPermAllSiteManage";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection")
						{
							text = "AppPrincipalPermSiteManage";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web")
						{
							text = "AppPrincipalPermWebManage";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web/list")
						{
							text = "AppPrincipalPermListManage";
							break;
						}
					}
					throw new ArgumentOutOfRangeException("scope");
				case SPAppPrincipalPermissionKind.FullControl:
					if (scope != null)
					{
						if (scope == "http://sharepoint/content/tenant")
						{
							text = "AppPrincipalPermAllSiteFullControl";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection")
						{
							text = "AppPrincipalPermSiteFullControl";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web")
						{
							text = "AppPrincipalPermWebFullControl";
							break;
						}
						if (scope == "http://sharepoint/content/sitecollection/web/list")
						{
							text = "AppPrincipalPermListFullControl";
							break;
						}
					}
					throw new ArgumentOutOfRangeException("scope");
				default:
					throw new ArgumentOutOfRangeException("perm");
				}
				return SPResource.GetString(CultureInfo.CurrentUICulture, text, new object[0]);
			}

			// Token: 0x06005571 RID: 21873 RVA: 0x00295DD0 File Offset: 0x00293FD0
			private static string GetLocalizedStringForPermissionKind(SPAppPrincipalPermissionKind perm)
			{
				switch (perm)
				{
				case SPAppPrincipalPermissionKind.None:
					return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermNone", new object[0]);
				case SPAppPrincipalPermissionKind.Read:
					return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermRead", new object[0]);
				case SPAppPrincipalPermissionKind.Write:
					return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermWrite", new object[0]);
				case SPAppPrincipalPermissionKind.Manage:
					return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermManage", new object[0]);
				case SPAppPrincipalPermissionKind.FullControl:
					return SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalPermFullControl", new object[0]);
				}
				throw new ArgumentOutOfRangeException("perm");
			}

			// Token: 0x06005572 RID: 21874 RVA: 0x00295E78 File Offset: 0x00294078
			private string GetLocalizedStringForPermissionDescription(string scope, SPAppPrincipalPermissionKind permKind)
			{
				string localizedStringForPermissionKind = SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements.GetLocalizedStringForPermissionKind(permKind);
				if (scope != null)
				{
					string text;
					if (!(scope == "http://sharepoint/content/tenant"))
					{
						if (!(scope == "http://sharepoint/content/sitecollection"))
						{
							if (!(scope == "http://sharepoint/content/sitecollection/web"))
							{
								if (!(scope == "http://sharepoint/content/sitecollection/web/list"))
								{
									goto IL_0064;
								}
								text = "AppPrincipalPermList";
							}
							else
							{
								text = "AppPrincipalPermWeb";
							}
						}
						else
						{
							text = "AppPrincipalPermSite";
						}
					}
					else
					{
						text = "AppPrincipalPermTenant";
					}
					return SPResource.GetString(CultureInfo.CurrentUICulture, text, new object[] { localizedStringForPermissionKind });
				}
				IL_0064:
				throw new ArgumentOutOfRangeException("scope");
			}

			// Token: 0x06005573 RID: 21875 RVA: 0x00295F40 File Offset: 0x00294140
			internal static XElement GetRight(XElement permissionRequestXml, string scope, out string right)
			{
				right = null;
				IEnumerable<XElement> enumerable = from elem in permissionRequestXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement)
					where elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null && elem.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value == scope
					select elem;
				XElement xelement = enumerable.FirstOrDefault<XElement>();
				if (xelement != null && xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute) != null)
				{
					right = xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestRightAttribute).Value;
				}
				return xelement;
			}

			// Token: 0x06005574 RID: 21876 RVA: 0x00295FA4 File Offset: 0x002941A4
			public void AddControlsToControlTree(ControlCollection controls)
			{
				if (this.m_tenantPermKind != null)
				{
					controls.Add(this.m_tenantPerm);
				}
				if (this.m_sitePermKind != null)
				{
					controls.Add(this.m_sitePerm);
				}
				if (this.m_webPermKind != null)
				{
					controls.Add(this.m_webPerm);
				}
				if (this.m_listPermKind != null)
				{
					controls.Add(this.m_listPerm);
					if (this.m_listDdl != null)
					{
						controls.Add(this.m_listDdl);
					}
				}
			}

			// Token: 0x06005575 RID: 21877 RVA: 0x0029602C File Offset: 0x0029422C
			public void Dispose()
			{
				if (this.m_tenantPerm != null)
				{
					this.m_tenantPerm.Dispose();
					this.m_tenantPerm = null;
				}
				if (this.m_sitePerm != null)
				{
					this.m_sitePerm.Dispose();
					this.m_sitePerm = null;
				}
				if (this.m_webPerm != null)
				{
					this.m_webPerm.Dispose();
					this.m_webPerm = null;
				}
				if (this.m_listPerm != null)
				{
					this.m_listPerm.Dispose();
					this.m_listPerm = null;
				}
				if (this.m_listDdl != null)
				{
					this.m_listDdl.Dispose();
					this.m_listDdl = null;
				}
			}

			// Token: 0x04003460 RID: 13408
			private const string Nbsp = "&#160;";

			// Token: 0x04003461 RID: 13409
			private Label m_tenantPerm;

			// Token: 0x04003462 RID: 13410
			private SPAppPrincipalPermissionKind? m_tenantPermKind;

			// Token: 0x04003463 RID: 13411
			private Label m_sitePerm;

			// Token: 0x04003464 RID: 13412
			private SPAppPrincipalPermissionKind? m_sitePermKind;

			// Token: 0x04003465 RID: 13413
			private Label m_webPerm;

			// Token: 0x04003466 RID: 13414
			private SPAppPrincipalPermissionKind? m_webPermKind;

			// Token: 0x04003467 RID: 13415
			private Label m_listPerm;

			// Token: 0x04003468 RID: 13416
			private SPAppPrincipalPermissionKind? m_listPermKind;

			// Token: 0x04003469 RID: 13417
			private Label m_appOnly;

			// Token: 0x0400346A RID: 13418
			private DropDownList m_listDdl;

			// Token: 0x0400346B RID: 13419
			private XElement m_permissionRequestXml;

			// Token: 0x0400346C RID: 13420
			private bool m_descriptionOnly;
		}

		// Token: 0x0200081F RID: 2079
		private class SPContentServiceAppPermissionUI : CompositeControl
		{
			// Token: 0x06005578 RID: 21880 RVA: 0x002960BC File Offset: 0x002942BC
			public SPContentServiceAppPermissionUI(SPAppPermissionRequestContext permissionRequestContext)
			{
				this.m_permissonRequestContext = permissionRequestContext;
				this.m_permissonRequestContext.PermissionGranting += new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantingAccess);
				this.m_permissonRequestContext.PermissionGrant += new EventHandler<SPAppPermissionRequestEventArgs>(this.GrantAccess);
				this.m_elements = new SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements(permissionRequestContext.PermissionRequestXml, false);
			}

			// Token: 0x06005579 RID: 21881 RVA: 0x00296116 File Offset: 0x00294316
			protected override void CreateChildControls()
			{
				base.CreateChildControls();
				this.m_elements.CreateControls();
				this.m_elements.AddControlsToControlTree(this.Controls);
			}

			// Token: 0x170017EB RID: 6123
			// (get) Token: 0x0600557A RID: 21882 RVA: 0x0029613A File Offset: 0x0029433A
			protected override HtmlTextWriterTag TagKey
			{
				get
				{
					return HtmlTextWriterTag.Div;
				}
			}

			// Token: 0x0600557B RID: 21883 RVA: 0x0029613E File Offset: 0x0029433E
			protected override void RenderContents(HtmlTextWriter writer)
			{
				this.m_elements.RenderContents(writer);
			}

			// Token: 0x0600557C RID: 21884 RVA: 0x0029614C File Offset: 0x0029434C
			private void GrantingAccess(object sender, EventArgs args)
			{
				this.EnsureChildControls();
			}

			// Token: 0x0600557D RID: 21885 RVA: 0x00296184 File Offset: 0x00294384
			private void GrantAccess(object sender, EventArgs args)
			{
				this.EnsureChildControls();
				if (!SPKillSwitch.IsActivated(SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUI.CallUtilityToGrantPermissionsKillSwitch, "2/18/2018", "Call utility method to add permissions"))
				{
					Guid empty = Guid.Empty;
					if (this.m_elements.ListPermKind != null && !string.IsNullOrEmpty(this.m_elements.ListDropDownList.SelectedValue))
					{
						empty = new Guid(this.m_elements.ListDropDownList.SelectedValue);
					}
					AppPrincipalHelper.GrantContentServicePermissions(SPContext.Current.Web, this.m_permissonRequestContext, this.m_elements.TenantPermKind, this.m_elements.SitePermKind, this.m_elements.WebPermKind, this.m_elements.ListPermKind, empty);
					return;
				}
				SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(SPContext.Current.Web);
				AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(SPContext.Current.Web);
				SPAppPrincipalInfo appInfo = appRegistrationAdmin.GetAppInfo(this.m_permissonRequestContext.AppId);
				if (this.m_elements.TenantPermKind != null)
				{
					SPAppPrincipalPermission spappPrincipalPermission = new SPAppPrincipalPermission(this.m_elements.TenantPermKind.Value);
					this.m_permissonRequestContext.SetTenantScopedPermissions(spappPrincipalPermission.ToBinary());
				}
				if (this.m_elements.SitePermKind != null)
				{
					spappPrincipalPermissionsManager.AddAppPrincipalToSite(appInfo, new SPAppPrincipalPermission(this.m_elements.SitePermKind.Value));
				}
				if (this.m_elements.WebPermKind != null)
				{
					spappPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(this.m_elements.WebPermKind.Value));
				}
				bool flag = false;
				SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = spappPrincipalPermissionsManager.GetAppPrincipalAndPermissions(appInfo.Name);
				if (appPrincipalAndPermissions != null)
				{
					SPAppPrincipalScopedPermission spappPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission scopePerm) => scopePerm.WebId == SPContext.Current.Web.ID && scopePerm.ListId == Guid.Empty);
					if (spappPrincipalScopedPermission != null)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					spappPrincipalPermissionsManager.AddAppPrincipalToWeb(appInfo, new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.Guest));
				}
				if (this.m_elements.ListPermKind != null && !string.IsNullOrEmpty(this.m_elements.ListDropDownList.SelectedValue))
				{
					SPList byId = SPContext.Current.Web.Lists.GetById(new Guid(this.m_elements.ListDropDownList.SelectedValue));
					spappPrincipalPermissionsManager.AddAppPrincipalToList(appInfo, byId, new SPAppPrincipalPermission(this.m_elements.ListPermKind.Value));
				}
			}

			// Token: 0x0600557E RID: 21886 RVA: 0x002963F0 File Offset: 0x002945F0
			public override void Dispose()
			{
				base.Dispose();
				if (this.m_elements != null)
				{
					this.m_elements.Dispose();
				}
			}

			// Token: 0x0400346F RID: 13423
			private const string Nbsp = "&#160;";

			// Token: 0x04003470 RID: 13424
			private static Guid CallUtilityToGrantPermissionsKillSwitch = new Guid("{9E29DEEB-A0FD-4C27-859E-52B3B28F2100}");

			// Token: 0x04003471 RID: 13425
			private SPAppPermissionRequestContext m_permissonRequestContext;

			// Token: 0x04003472 RID: 13426
			private SPContentServiceAppPermissionProvider.SPContentServiceAppPermissionUIElements m_elements;
		}
	}
}
