using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000733 RID: 1843
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPAppPermissionProvider
	{
		// Token: 0x060047FC RID: 18428 RVA: 0x00235CEC File Offset: 0x00233EEC
		public virtual void BindGrantDelegatesWithoutUI(SPAppPermissionRequestContext permissionRequestContext)
		{
			ULS.SendTraceTag(36292444U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "SPAppPermission provider {0} needs to implement BindGrantDelegatesWithoutUI.", new object[] { base.GetType().AssemblyQualifiedName });
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x00235D25 File Offset: 0x00233F25
		public virtual Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
		{
			return null;
		}

		// Token: 0x060047FE RID: 18430
		public abstract void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer);

		// Token: 0x060047FF RID: 18431 RVA: 0x00235D28 File Offset: 0x00233F28
		public virtual string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
		{
			ULS.SendTraceTag(6688966U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "SPAppPermission provider {0} needs to implement GeneratePermissionDescriptionStrings.", new object[] { base.GetType().AssemblyQualifiedName });
			return null;
		}

		// Token: 0x06004800 RID: 18432 RVA: 0x00235D62 File Offset: 0x00233F62
		public virtual void RemovePermission(SPWeb hostWeb, string appId)
		{
		}

		// Token: 0x06004801 RID: 18433
		public abstract bool CanHandle(Uri permissionRequestScope);

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x06004802 RID: 18434 RVA: 0x00235D64 File Offset: 0x00233F64
		public virtual string DisplayName
		{
			get
			{
				return base.GetType().FullName;
			}
		}

		// Token: 0x06004803 RID: 18435 RVA: 0x00235D71 File Offset: 0x00233F71
		protected virtual IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
		{
			if (permissionRequestScope == null)
			{
				throw new ArgumentNullException("permissionRequestScope");
			}
			return Enumerable.Empty<Guid>();
		}

		// Token: 0x06004804 RID: 18436 RVA: 0x00235D8C File Offset: 0x00233F8C
		protected virtual IEnumerable<string> GetMissingServiceDependencyNames(Uri permissionRequestScope, SPWeb hostWeb)
		{
			if (permissionRequestScope == null)
			{
				throw new ArgumentNullException("permissionRequestScope");
			}
			if (hostWeb == null)
			{
				throw new ArgumentNullException("hostWeb");
			}
			return Enumerable.Empty<string>();
		}

		// Token: 0x06004805 RID: 18437 RVA: 0x00235DB5 File Offset: 0x00233FB5
		protected virtual IEnumerable<SPCapability> GetMissingCustomDependencies(Uri permissionRequestScope, SPWeb hostWeb)
		{
			return Enumerable.Empty<SPCapability>();
		}

		// Token: 0x06004806 RID: 18438 RVA: 0x00235DBC File Offset: 0x00233FBC
		protected virtual IEnumerable<string> CheckUsageRightForCurrentUser(Uri permissionRequestScope, SPWeb hostWeb)
		{
			if (permissionRequestScope == null)
			{
				throw new ArgumentNullException("permissionRequestScope");
			}
			if (hostWeb == null)
			{
				throw new ArgumentNullException("hostWeb");
			}
			return Enumerable.Empty<string>();
		}

		// Token: 0x06004807 RID: 18439 RVA: 0x00235DE5 File Offset: 0x00233FE5
		protected virtual IEnumerable<string> CheckUsageRightForCurrentTenant(Uri permissionRequestScope, SPWeb hostWeb)
		{
			if (permissionRequestScope == null)
			{
				throw new ArgumentNullException("permissionRequestScope");
			}
			if (hostWeb == null)
			{
				throw new ArgumentNullException("hostWeb");
			}
			return Enumerable.Empty<string>();
		}

		// Token: 0x06004808 RID: 18440 RVA: 0x00235E10 File Offset: 0x00234010
		public virtual void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
		{
			ULS.SendTraceTag(4030725U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "No permissions are granted for permissions provider [ProviderName = {0}]", new object[] { this.DisplayName });
		}

		// Token: 0x06004809 RID: 18441 RVA: 0x00235E44 File Offset: 0x00234044
		public virtual void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
		{
			ULS.SendTraceTag(4764557U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "No permissions are granted for permissions provider [ProviderName = {0}]", new object[] { this.DisplayName });
		}

		// Token: 0x0600480A RID: 18442 RVA: 0x00235E78 File Offset: 0x00234078
		public virtual IEnumerable<string> GetSupportedAppPermissionsFromToken(IEnumerable<string> appPermissions)
		{
			return null;
		}

		// Token: 0x0600480B RID: 18443 RVA: 0x00235E7C File Offset: 0x0023407C
		internal List<SPCapability> GetMissingDependencies(Uri permissionRequestScope, SPAppPrerequisitesCheckingContext context, bool shouldLog)
		{
			List<SPCapability> list;
			using (new SPMonitoredScope(base.GetType().Name + ": GetMissingDependencies"))
			{
				List<SPCapability> missingFeatureDependencies = this.GetMissingFeatureDependencies(permissionRequestScope, context, shouldLog);
				IEnumerable<string> missingServiceDependencyNames = this.GetMissingServiceDependencyNames(permissionRequestScope, context.Web);
				if (missingServiceDependencyNames != null)
				{
					foreach (string text in missingServiceDependencyNames)
					{
						missingFeatureDependencies.Add(new SPCapability(Guid.Empty, text, null, SPCapabilityStatus.Unavailable, SPCapabilityType.Service));
					}
				}
				IEnumerable<SPCapability> missingCustomDependencies = this.GetMissingCustomDependencies(permissionRequestScope, context.Web);
				if (missingCustomDependencies != null)
				{
					foreach (SPCapability spcapability in missingCustomDependencies)
					{
						if (spcapability.Status == SPCapabilityStatus.Enabled)
						{
							ULS.SendTraceTag(2433227U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Capability {0} is returned as missing capability, but its status is {1}.", new object[] { spcapability.Name, spcapability.Status });
						}
						else
						{
							missingFeatureDependencies.Add(spcapability);
						}
					}
				}
				IEnumerable<string> enumerable = this.CheckUsageRightForCurrentUser(permissionRequestScope, context.Web);
				if (enumerable != null)
				{
					foreach (string text2 in enumerable)
					{
						missingFeatureDependencies.Add(new SPCapability(Guid.Empty, text2, null, SPCapabilityStatus.UnlicensedForUser, SPCapabilityType.Capability));
					}
				}
				IEnumerable<string> enumerable2 = this.CheckUsageRightForCurrentTenant(permissionRequestScope, context.Web);
				if (enumerable2 != null)
				{
					foreach (string text3 in enumerable2)
					{
						missingFeatureDependencies.Add(new SPCapability(Guid.Empty, text3, null, SPCapabilityStatus.UnlicensedForTenant, SPCapabilityType.Capability));
					}
				}
				list = missingFeatureDependencies;
			}
			return list;
		}

		// Token: 0x0600480C RID: 18444 RVA: 0x002360CC File Offset: 0x002342CC
		internal List<SPCapability> GetMissingFeatureDependencies(Uri permissionRequestScope, SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, bool shouldLog)
		{
			IEnumerable<string> enumerable = null;
			IEnumerable<Guid> featureDependencies = this.GetFeatureDependencies(permissionRequestScope);
			if (featureDependencies != null)
			{
				enumerable = featureDependencies.Select<Guid, string>((Guid featureGuid) => featureGuid.ToString("B"));
			}
			List<SPCapability> list;
			if (enumerable == null || enumerable.Count<string>() == 0)
			{
				list = new List<SPCapability>();
			}
			else
			{
				SPAppPrerequisiteCollection spappPrerequisiteCollection = new SPAppPrerequisiteCollection(enumerable, AppPrerequisiteType.Feature, shouldLog);
				list = spappPrerequisiteCollection.CheckMissingCapabilities(prerequisitesCheckingContext);
			}
			return list;
		}

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x0600480D RID: 18445 RVA: 0x00236131 File Offset: 0x00234331
		// (set) Token: 0x0600480E RID: 18446 RVA: 0x00236139 File Offset: 0x00234339
		internal SPAppPermissionRequestContext PermissionRequestContext { get; set; }

		// Token: 0x0600480F RID: 18447 RVA: 0x0023615C File Offset: 0x0023435C
		internal static SPAppPermissionRequestXmlAppInfo ValidateAppPermissionRequestsAndExtractAppInfo(string permissionXml)
		{
			SPAppPermissionRequestXmlAppInfo ret = null;
			SPAppPermissionProvider.ValidateAppPermissionRequests(permissionXml, delegate(XElement permissionRequestsElement, XElement appPrincipalElement)
			{
				ret = SPAppPermissionProvider.ParseAppPermissionRequestXmlAppInfo(permissionRequestsElement, appPrincipalElement);
			});
			return ret;
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x00236190 File Offset: 0x00234390
		internal static SPAppPermissionRequestXmlAppInfo ParseAppPermissionRequestXmlAppInfo(XElement permissionRequestsElement, XElement appPrincipalElement)
		{
			SPAppPermissionRequestXmlAppInfo spappPermissionRequestXmlAppInfo = new SPAppPermissionRequestXmlAppInfo();
			if (appPrincipalElement != null)
			{
				if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteWebApplication") != null)
				{
					XElement xelement = appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteWebApplication");
					XAttribute xattribute = xelement.Attribute("ClientId");
					spappPermissionRequestXmlAppInfo.AppPrincipal = ((xattribute == null) ? string.Empty : xattribute.Value);
				}
				else if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Internal") != null)
				{
					XElement xelement = appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Internal");
					spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo = new SPAppPermissionRequestPrincipalCreationInfo();
					spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.InternalAppPrincipal = true;
					XAttribute xattribute = xelement.Attribute("AllowedRemoteHostUrl");
					string text = ((xattribute == null) ? string.Empty : xattribute.Value);
					if (!string.IsNullOrWhiteSpace(text))
					{
						spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.EndpointAuthorities.Add(SPAppPrincipalInfo.GetEndpointAuthorityFromUrlOrEndpointAuthority(text));
					}
					xattribute = xelement.Attribute("RedirectUrl");
					spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.RedirectUrl = ((xattribute == null) ? string.Empty : xattribute.Value);
				}
				else if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication") != null)
				{
					spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo = new SPAppPermissionRequestPrincipalCreationInfo();
					spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.InternalAppPrincipal = false;
					XElement xelement = appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication");
					XElement xelement2 = xelement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}DebugInfo");
					if (xelement2 != null)
					{
						XAttribute xattribute = xelement2.Attribute("ClientSecret");
						spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.AppSecret = xattribute.Value;
						xattribute = xelement2.Attribute("AppUrl");
						foreach (string text2 in xattribute.Value.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
						{
							string text3 = text2.Trim();
							if (!string.IsNullOrEmpty(text3))
							{
								spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.EndpointAuthorities.Add(new Uri(text3, UriKind.Absolute).Authority);
							}
						}
						xattribute = xelement2.Attribute("RedirectUri");
						if (xattribute != null && !string.IsNullOrEmpty(xattribute.Value))
						{
							spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.RedirectUrl = xattribute.Value;
						}
					}
					spappPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.AutoDeployed = true;
				}
				if (permissionRequestsElement != null)
				{
					XAttribute xattribute = permissionRequestsElement.Attribute("AllowAppOnlyPolicy");
					spappPermissionRequestXmlAppInfo.AllowAppOnlyPolicy = xattribute != null && XmlConvert.ToBoolean(xattribute.Value);
				}
				return spappPermissionRequestXmlAppInfo;
			}
			throw SPUtility.GetStandardArgumentNullException("appPrincipalElement");
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x002364DC File Offset: 0x002346DC
		internal static List<Uri> ExtractPermissionScopesAndAppPrincipalType(string permissionXml, out SPAppPrincipalDeploymentType appPrincipalTypeOutput)
		{
			List<Uri> scopeList = new List<Uri>();
			SPAppPrincipalDeploymentType appPrincipalType = SPAppPrincipalDeploymentType.Internal;
			SPAppPermissionProvider.ValidateAppPermissionRequests(permissionXml, delegate(XElement permissionRequestsElement, XElement appPrincipalElement)
			{
				if (permissionRequestsElement != null)
				{
					foreach (XElement xelement in permissionRequestsElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequest"))
					{
						XAttribute xattribute = xelement.Attribute("Scope");
						Uri uri = new Uri(xattribute.Value, UriKind.RelativeOrAbsolute);
						scopeList.Add(uri);
					}
				}
				if (appPrincipalElement != null)
				{
					if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteWebApplication") != null)
					{
						appPrincipalType = SPAppPrincipalDeploymentType.RemoteWebApplication;
						return;
					}
					if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication") != null)
					{
						appPrincipalType = SPAppPrincipalDeploymentType.AutoDeployedWebApplication;
						return;
					}
					appPrincipalType = SPAppPrincipalDeploymentType.Internal;
				}
			});
			appPrincipalTypeOutput = appPrincipalType;
			return scopeList;
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x00236524 File Offset: 0x00234724
		internal static void GenerateDescriptionForPermissionRequestXml(SPWeb web, XElement permissionXml, HtmlTextWriter writer, bool includeError)
		{
			if (permissionXml == null)
			{
				throw new ArgumentNullException("permissionXml");
			}
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			bool flag = false;
			string text;
			if (includeError && !SPAppPermissionProvider.GetCheckRequiredRightsResult(web, permissionXml, Guid.Empty, null, out flag, out text))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-error");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(text));
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write("&#160;");
				writer.RenderEndTag();
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			foreach (SPAppPermissionProvider spappPermissionProvider in SPAppPermissionProvider.CreateProviders())
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				try
				{
					spappPermissionProvider.GeneratePermissionDescriptionHtml(permissionXml, writer);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2397593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Permission provider '{0}' threw an exception for method 'GeneratePermissionDescriptionHtml'. Exception:{1}", new object[] { spappPermissionProvider.DisplayName, ex });
					throw;
				}
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x00236648 File Offset: 0x00234848
		internal static string[] GenerateDescriptionStringsForPermissionRequestXml(XElement permissionXml)
		{
			if (permissionXml == null)
			{
				throw new ArgumentNullException("permissionXml");
			}
			List<string> list = new List<string>();
			foreach (SPAppPermissionProvider spappPermissionProvider in SPAppPermissionProvider.CreateProviders())
			{
				string[] array = spappPermissionProvider.GeneratePermissionDescriptionStrings(permissionXml);
				if (array != null)
				{
					foreach (string text in array)
					{
						list.Add(text);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x002366DC File Offset: 0x002348DC
		internal static bool GetCheckRequiredRightsResult(SPWeb web, XElement permissionXml, Guid productId, string fullPermissionXml, out bool needsTenantApproval, out string errorMessage)
		{
			needsTenantApproval = false;
			SPAppPermissionProvider.SPAppPermissionRequiredRight spappPermissionRequiredRight;
			SPAppPermissionProvider.SPAppPermissionRequiredRight spappPermissionRequiredRight2;
			List<string> list = SPAppPermissionProvider.CheckRequiredRights(web, permissionXml, productId, fullPermissionXml, out spappPermissionRequiredRight, out spappPermissionRequiredRight2);
			if (list.Count == 0)
			{
				errorMessage = null;
				return true;
			}
			bool flag = SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(web) && SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current);
			if (spappPermissionRequiredRight2 == SPAppPermissionProvider.SPAppPermissionRequiredRight.TenantAdmin && !flag)
			{
				ULS.SendTraceTag(3540810U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Inside normal flow for when an app needs tenant approval but the user can't give it.");
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "UserDoesNotHaveEnoughPermissionToGrantAppPermission_TenantAdmin", new object[0]);
			}
			else if (spappPermissionRequiredRight2 == SPAppPermissionProvider.SPAppPermissionRequiredRight.TenantAdmin && spappPermissionRequiredRight == SPAppPermissionProvider.SPAppPermissionRequiredRight.None && flag)
			{
				ULS.SendTraceTag(3540811U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Inside app permission request flow case.  Setting needsTenantApproval to true.");
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "Storefront_AppDetails_NeedTenantAdminApproval", new object[0]);
				needsTenantApproval = true;
			}
			else if (spappPermissionRequiredRight == SPAppPermissionProvider.SPAppPermissionRequiredRight.SiteCollectionAdmin)
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "UserDoesNotHaveEnoughPermissionToGrantAppPermission_SiteAdmin", new object[0]);
			}
			else
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "UserDoesNotHaveEnoughPermissionToGrantAppPermission_WebAdmin", new object[0]);
			}
			return false;
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x002367CC File Offset: 0x002349CC
		internal static XElement CreatePermissionsXElement(string permissionsXml)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[] { permissionsXml });
			XDocument xdocument = XDocument.Parse(text);
			XElement xelement = xdocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
			if (xelement == null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[] { "<AppPermissionRequests/>" });
				xdocument = XDocument.Parse(text);
				xelement = xdocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
			}
			return xelement;
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x00236874 File Offset: 0x00234A74
		private static List<string> CheckRequiredRights(SPWeb web, XElement permissionXml, Guid productId, string fullPermissionXml, out SPAppPermissionProvider.SPAppPermissionRequiredRight highestNonTenantAdminRequiredRight, out SPAppPermissionProvider.SPAppPermissionRequiredRight highestRequiredRight)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (permissionXml == null)
			{
				throw new ArgumentNullException("permissionXml");
			}
			List<string> list = new List<string>();
			XAttribute xattribute = permissionXml.Attribute("AllowAppOnlyPolicy");
			bool flag = xattribute != null && XmlConvert.ToBoolean(xattribute.Value);
			if (flag && !SPAppPermissionProvider.DoesUserHasRequiredRight(web, SPAppPermissionProvider.SPAppPermissionRequiredRight.SiteCollectionAdmin))
			{
				list.Add("AllowAppOnlyPolicy");
				highestRequiredRight = SPAppPermissionProvider.SPAppPermissionRequiredRight.SiteCollectionAdmin;
				highestNonTenantAdminRequiredRight = SPAppPermissionProvider.SPAppPermissionRequiredRight.SiteCollectionAdmin;
			}
			else
			{
				highestRequiredRight = SPAppPermissionProvider.SPAppPermissionRequiredRight.None;
				highestNonTenantAdminRequiredRight = SPAppPermissionProvider.SPAppPermissionRequiredRight.None;
			}
			foreach (XElement xelement in permissionXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement))
			{
				if (xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null)
				{
					string scopeString = xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value;
					SPAppPermissionProvider.SPAppPermissionRequiredRight spappPermissionRequiredRight = SPAppPermissionProvider.SPAppPermissionRequiredRight.None;
					bool flag2 = false;
					bool flag3 = false;
					if (SPAppPermissionProvider.ScopeRequiredRightMap.TryGetValue(scopeString, out spappPermissionRequiredRight) && (!SPAppPermissionProvider.DoesUserHasRequiredRight(web, spappPermissionRequiredRight) || !SPAppPermissionProvider.IsAllowedSiteForRequest(web, spappPermissionRequiredRight, flag)))
					{
						if (SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current) && fullPermissionXml != null && spappPermissionRequiredRight == SPAppPermissionProvider.SPAppPermissionRequiredRight.TenantAdmin && productId != Guid.Empty)
						{
							ULS.SendTraceTag(3540812U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Entered into permission flow codepath to check if the needed tenant right can be ignored. {0}", new object[] { fullPermissionXml });
							if (!flag3)
							{
								flag2 = SPAppApprovalUtility.IsAppTenantRightRequestApproved(productId, SPAppApprovalUtility.NormalizeAppPermissionXml(fullPermissionXml), web);
								ULS.SendTraceTag(3540813U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Tenant rights request auto approved: {0}", new object[] { flag2 });
							}
							if (flag2)
							{
								continue;
							}
						}
						KeyValuePair<string, string> keyValuePair = SPAppPermissionProvider.AliasMap.FirstOrDefault<KeyValuePair<string, string>>((KeyValuePair<string, string> p) => p.Value == scopeString);
						if (keyValuePair.Key != null)
						{
							list.Add(keyValuePair.Key);
						}
						else
						{
							list.Add(scopeString);
						}
						if (highestRequiredRight < spappPermissionRequiredRight)
						{
							highestRequiredRight = spappPermissionRequiredRight;
						}
						if (highestNonTenantAdminRequiredRight < spappPermissionRequiredRight && spappPermissionRequiredRight != SPAppPermissionProvider.SPAppPermissionRequiredRight.TenantAdmin)
						{
							highestNonTenantAdminRequiredRight = spappPermissionRequiredRight;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x00236AA0 File Offset: 0x00234CA0
		private static bool DoesUserHasRequiredRight(SPWeb web, SPAppPermissionProvider.SPAppPermissionRequiredRight requiredRight)
		{
			switch (requiredRight)
			{
			case SPAppPermissionProvider.SPAppPermissionRequiredRight.None:
				return true;
			case SPAppPermissionProvider.SPAppPermissionRequiredRight.WebAdmin:
				return SPAppPrincipalPermissionsManager.IsUserWebAdmin(web);
			case SPAppPermissionProvider.SPAppPermissionRequiredRight.SiteCollectionAdmin:
				return SPAppPrincipalPermissionsManager.IsUserSiteAdmin(web);
			case SPAppPermissionProvider.SPAppPermissionRequiredRight.TenantAdmin:
				return SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator();
			default:
				return false;
			}
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x00236AE0 File Offset: 0x00234CE0
		private static bool IsAllowedSiteForRequest(SPWeb web, SPAppPermissionProvider.SPAppPermissionRequiredRight requiredRight, bool allowAppOnlyPolicy)
		{
			if (allowAppOnlyPolicy && requiredRight == SPAppPermissionProvider.SPAppPermissionRequiredRight.TenantAdmin)
			{
				bool flag = SPAppPermissionProvider.IsCentralAdmin(web);
				bool flag2 = SPAppPermissionProvider.IsTenantAdmin(web);
				SPUserEngagement.WriteLog("AppOnlyTenantPermissionRequest", new Dictionary<string, object>
				{
					{ "IsCentralAdmin", flag },
					{ "IsTenantAdmin", flag2 }
				});
				return flag || flag2;
			}
			return true;
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x00236B3D File Offset: 0x00234D3D
		private static bool IsCentralAdmin(SPWeb web)
		{
			return web != null && web.Site != null && web.Site.WebApplication is SPAdministrationWebApplication;
		}

		// Token: 0x0600481A RID: 18458 RVA: 0x00236B5F File Offset: 0x00234D5F
		private static bool IsTenantAdmin(SPWeb web)
		{
			return web != null && web.Site != null && web.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x00236B7C File Offset: 0x00234D7C
		protected static bool DoesAppContainPermissionRequestForScope(XElement permissionXml, Uri permissionRequestScope)
		{
			if (permissionXml == null)
			{
				throw new ArgumentNullException("permissionXml");
			}
			if (permissionRequestScope == null)
			{
				throw new ArgumentNullException("permissionRequestScope");
			}
			string text = permissionRequestScope.ToString();
			foreach (XElement xelement in permissionXml.Elements(SPAppPermissionProvider.AppPermissionRequestElement))
			{
				if (xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute) != null && string.Compare(xelement.Attribute(SPAppPermissionProvider.AppPermissionRequestScopeAttribute).Value, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x00236C20 File Offset: 0x00234E20
		protected static bool DoesAppContainPermissionRequestForScope(string permissions, string requiredScope, out IList<string> permissionsFound)
		{
			permissionsFound = null;
			if (string.IsNullOrWhiteSpace(permissions))
			{
				return false;
			}
			if (string.IsNullOrWhiteSpace(requiredScope))
			{
				return false;
			}
			requiredScope = requiredScope.Trim();
			string[] array = permissions.Split(SPAppPermissionProvider.PermissionScopesDelimiters, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				string[] array3 = text.Split(SPAppPermissionProvider.PermissionScopesRightDelimiters, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length == 2 && string.Equals(array3[0], requiredScope, StringComparison.OrdinalIgnoreCase))
				{
					if (permissionsFound == null)
					{
						permissionsFound = new List<string>();
					}
					permissionsFound.Add(array3[1]);
				}
			}
			return permissionsFound != null;
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x00236CB0 File Offset: 0x00234EB0
		protected static SPAppPrincipalPermissionKind FindMaximumSPAppPrincipalPermissionKind(IList<string> rights)
		{
			SPAppPrincipalPermissionKind spappPrincipalPermissionKind = SPAppPrincipalPermissionKind.None;
			if (rights == null)
			{
				return spappPrincipalPermissionKind;
			}
			SPAppPrincipalPermissionKind spappPrincipalPermissionKind2 = SPAppPrincipalPermissionKind.None;
			foreach (string text in rights)
			{
				if (Enum.TryParse<SPAppPrincipalPermissionKind>(text, true, out spappPrincipalPermissionKind2) && spappPrincipalPermissionKind2 > spappPrincipalPermissionKind)
				{
					spappPrincipalPermissionKind = spappPrincipalPermissionKind2;
				}
			}
			return spappPrincipalPermissionKind;
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x00236D0C File Offset: 0x00234F0C
		internal static ReadOnlyCollection<SPAppPermissionProvider> CreateProviders()
		{
			List<SPAppPermissionProvider> list = new List<SPAppPermissionProvider>();
			Uri uri = new Uri("http://sharepoint/content/sitecollection/web");
			foreach (Type type in SPAppPermissionProvider.ProviderTypes)
			{
				SPAppPermissionProvider spappPermissionProvider = Activator.CreateInstance(type) as SPAppPermissionProvider;
				if (spappPermissionProvider != null)
				{
					try
					{
						spappPermissionProvider.CanHandle(uri);
						list.Add(spappPermissionProvider);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2413082U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Error when adding permission provider {0}, Exception={1}", new object[]
						{
							type.FullName,
							ex.ToString()
						});
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600481F RID: 18463 RVA: 0x00236DD4 File Offset: 0x00234FD4
		internal static string TransformPermissionsFromToken(string appPermissions)
		{
			if (string.IsNullOrWhiteSpace(appPermissions))
			{
				return string.Empty;
			}
			appPermissions = appPermissions.Trim(SPAppPermissionProvider.InvalidCharsForPermissions);
			appPermissions = appPermissions.Replace(SPAppPermissionProvider.QuoteString, string.Empty);
			appPermissions = appPermissions.Replace(SPAppPermissionProvider.CommaChar, SPAppPermissionProvider.PermissionScopesSpaceDelimiter);
			appPermissions = appPermissions.ToLowerInvariant();
			string[] array = appPermissions.Split(SPAppPermissionProvider.PermissionScopesDelimiters, StringSplitOptions.RemoveEmptyEntries);
			StringBuilder stringBuilder = new StringBuilder(appPermissions.Length);
			ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
			string text = string.Empty;
			foreach (SPAppPermissionProvider spappPermissionProvider in readOnlyCollection)
			{
				IEnumerable<string> supportedAppPermissionsFromToken = spappPermissionProvider.GetSupportedAppPermissionsFromToken(array);
				if (supportedAppPermissionsFromToken != null)
				{
					foreach (string text2 in supportedAppPermissionsFromToken)
					{
						stringBuilder.Append(text);
						stringBuilder.Append(text2);
						text = SPAppPermissionProvider.PermissionScopesSpaceDelimiter;
					}
				}
			}
			string text3 = stringBuilder.ToString();
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsNoSharePointPermissions, null, null) && text3.Length == 0)
			{
				text3 = SPAppPermissionProvider.NoPermissions;
			}
			ULS.SendTraceTag(7894434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Incoming scopes '{0}', transformed scopes '{1}'", new object[] { appPermissions, text3 });
			appPermissions = text3;
			return appPermissions;
		}

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06004820 RID: 18464 RVA: 0x00236FE0 File Offset: 0x002351E0
		private static HashSet<Type> ProviderTypes
		{
			get
			{
				HashSet<Type> ret = SPAppPermissionProvider.s_providerTypes;
				if (ret == null)
				{
					ret = new HashSet<Type>();
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						List<SPAppPermissionProvider.SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = SPAppPermissionProvider.GetRegisteredPermissionProvidersFromSetupDirectory();
						foreach (SPAppPermissionProvider.SPAppPermissionProviderInfo spappPermissionProviderInfo in registeredPermissionProvidersFromSetupDirectory)
						{
							string typeName = spappPermissionProviderInfo.TypeName;
							Type type = Type.GetType(typeName);
							if (type == null)
							{
								ULS.SendTraceTag(816031U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get type {0}.", new object[] { typeName });
							}
							else
							{
								ret.Add(type);
							}
						}
					});
					SPAppPermissionProvider.s_providerTypes = ret;
				}
				return ret;
			}
		}

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06004821 RID: 18465 RVA: 0x00237168 File Offset: 0x00235368
		internal static Dictionary<string, string> AliasMap
		{
			get
			{
				Dictionary<string, string> ret = SPAppPermissionProvider.s_aliasMap;
				if (ret == null)
				{
					ret = new Dictionary<string, string>();
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						List<SPAppPermissionProvider.SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = SPAppPermissionProvider.GetRegisteredPermissionProvidersFromSetupDirectory();
						foreach (SPAppPermissionProvider.SPAppPermissionProviderInfo spappPermissionProviderInfo in registeredPermissionProvidersFromSetupDirectory)
						{
							foreach (string text in spappPermissionProviderInfo.AliasMap.Keys)
							{
								if (ret.ContainsKey(text) && ret[text] != spappPermissionProviderInfo.AliasMap[text])
								{
									ULS.SendTraceTag(1401604U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The alias {0} in the permission provider is mapped to both {1} and {2}.", new object[]
									{
										text,
										ret[text],
										spappPermissionProviderInfo.AliasMap[text]
									});
								}
								ret[text] = spappPermissionProviderInfo.AliasMap[text];
							}
						}
					});
					SPAppPermissionProvider.s_aliasMap = ret;
				}
				return ret;
			}
		}

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06004822 RID: 18466 RVA: 0x002372F8 File Offset: 0x002354F8
		private static Dictionary<string, SPAppPermissionProvider.SPAppPermissionRequiredRight> ScopeRequiredRightMap
		{
			get
			{
				Dictionary<string, SPAppPermissionProvider.SPAppPermissionRequiredRight> ret = SPAppPermissionProvider.s_scopeRequiredRightMap;
				if (ret == null)
				{
					ret = new Dictionary<string, SPAppPermissionProvider.SPAppPermissionRequiredRight>();
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						List<SPAppPermissionProvider.SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = SPAppPermissionProvider.GetRegisteredPermissionProvidersFromSetupDirectory();
						foreach (SPAppPermissionProvider.SPAppPermissionProviderInfo spappPermissionProviderInfo in registeredPermissionProvidersFromSetupDirectory)
						{
							foreach (string text in spappPermissionProviderInfo.ScopeRequiredRightMap.Keys)
							{
								if (ret.ContainsKey(text) && ret[text] != spappPermissionProviderInfo.ScopeRequiredRightMap[text])
								{
									ULS.SendTraceTag(2216089U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} in the permission provider has duplicated requried right {1} and {2}.", new object[]
									{
										text,
										ret[text],
										spappPermissionProviderInfo.ScopeRequiredRightMap[text]
									});
								}
								ret[text] = spappPermissionProviderInfo.ScopeRequiredRightMap[text];
							}
						}
					});
					SPAppPermissionProvider.s_scopeRequiredRightMap = ret;
				}
				return ret;
			}
		}

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06004823 RID: 18467 RVA: 0x00237488 File Offset: 0x00235688
		internal static Dictionary<string, bool> ScopeAllowImplicitFlowMap
		{
			get
			{
				Dictionary<string, bool> ret = SPAppPermissionProvider.s_scopeAllowImplicitFlowMap;
				if (ret == null)
				{
					ret = new Dictionary<string, bool>();
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						List<SPAppPermissionProvider.SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = SPAppPermissionProvider.GetRegisteredPermissionProvidersFromSetupDirectory();
						foreach (SPAppPermissionProvider.SPAppPermissionProviderInfo spappPermissionProviderInfo in registeredPermissionProvidersFromSetupDirectory)
						{
							foreach (string text in spappPermissionProviderInfo.ScopeAllowImplicitFlowMap.Keys)
							{
								if (ret.ContainsKey(text) && ret[text] != spappPermissionProviderInfo.ScopeAllowImplicitFlowMap[text])
								{
									ULS.SendTraceTag(3526877U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The scope {0} in the permission provider has duplicated AllowImplicitFlow {1} and {2}.", new object[]
									{
										text,
										ret[text],
										spappPermissionProviderInfo.ScopeAllowImplicitFlowMap[text]
									});
								}
								ret[text] = spappPermissionProviderInfo.ScopeAllowImplicitFlowMap[text];
							}
						}
					});
					SPAppPermissionProvider.s_scopeAllowImplicitFlowMap = ret;
				}
				return ret;
			}
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x002374E4 File Offset: 0x002356E4
		private static List<SPAppPermissionProvider.SPAppPermissionProviderInfo> GetRegisteredPermissionProvidersFromSetupDirectory()
		{
			List<SPAppPermissionProvider.SPAppPermissionProviderInfo> list = new List<SPAppPermissionProvider.SPAppPermissionProviderInfo>();
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
			if (Directory.Exists(currentGenericSetupPath))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(currentGenericSetupPath);
				foreach (FileInfo fileInfo in directoryInfo.GetFiles("AppPermissionProvider.*.xml"))
				{
					ULS.SendTraceTag(816032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Reading AppPermissionProvider name from {0}.", new object[] { fileInfo.FullName });
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlReader xmlReader = XmlReader.Create(fileInfo.FullName))
					{
						xmlDocument.Load(xmlReader);
					}
					XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("Type");
					if (xmlNode != null)
					{
						ULS.SendTraceTag(816033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get the AppPermissionProvider name {0} from file {1}.", new object[] { xmlNode.InnerText, fileInfo.FullName });
						SPAppPermissionProvider.SPAppPermissionProviderInfo spappPermissionProviderInfo = new SPAppPermissionProvider.SPAppPermissionProviderInfo();
						spappPermissionProviderInfo.TypeName = xmlNode.InnerText.Trim();
						XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes("Aliases/Alias");
						if (xmlNodeList != null)
						{
							foreach (object obj in xmlNodeList)
							{
								XmlNode xmlNode2 = (XmlNode)obj;
								if (xmlNode2.NodeType == XmlNodeType.Element && xmlNode2.Attributes["Name"] != null && xmlNode2.Attributes["Value"] != null)
								{
									spappPermissionProviderInfo.AliasMap[xmlNode2.Attributes["Name"].Value] = xmlNode2.Attributes["Value"].Value;
									if (xmlNode2.Attributes["RequiredRight"] != null)
									{
										spappPermissionProviderInfo.ScopeRequiredRightMap[xmlNode2.Attributes["Value"].Value] = (SPAppPermissionProvider.SPAppPermissionRequiredRight)Enum.Parse(typeof(SPAppPermissionProvider.SPAppPermissionRequiredRight), xmlNode2.Attributes["RequiredRight"].Value);
									}
									if (xmlNode2.Attributes["AllowImplicitFlow"] != null)
									{
										spappPermissionProviderInfo.ScopeAllowImplicitFlowMap[xmlNode2.Attributes["Value"].Value] = XmlConvert.ToBoolean(xmlNode2.Attributes["AllowImplicitFlow"].Value);
									}
								}
							}
						}
						list.Add(spappPermissionProviderInfo);
					}
					else
					{
						ULS.SendTraceTag(816034U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot find Type element in file {0}.", new object[] { fileInfo.FullName });
					}
				}
			}
			else
			{
				ULS.SendTraceTag(816035U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Directory {0} does not exist.", new object[] { currentGenericSetupPath });
			}
			return list;
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x00237808 File Offset: 0x00235A08
		private static void ValidateAppPermissionRequests(string permissionXml, Action<XElement, XElement> processPermissionXml)
		{
			if (string.IsNullOrWhiteSpace(permissionXml))
			{
				throw new ArgumentNullException("permissionXml");
			}
			if (permissionXml.IndexOf("<AppPrincipal", StringComparison.Ordinal) < 0)
			{
				permissionXml += "<AppPrincipal><Internal/></AppPrincipal>";
			}
			string text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[] { permissionXml });
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(SPAppManifest.XsdContent)))
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/manifest", xmlReader);
				XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
				xmlReaderSettings.XmlResolver = xmlSecureResolver;
				xmlReaderSettings.IgnoreComments = true;
				xmlReaderSettings.IgnoreWhitespace = true;
				try
				{
					using (XmlReader xmlReader2 = XmlReader.Create(new StringReader(text), xmlReaderSettings))
					{
						XDocument xdocument = XDocument.Load(xmlReader2);
						XElement xelement = xdocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
						XElement xelement2 = xdocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrincipal");
						processPermissionXml(xelement, xelement2);
					}
				}
				catch (XmlSchemaValidationException ex)
				{
					ULS.SendTraceTag(1647629U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "App permission validation failed {0}", new object[] { ex.ToString() });
					throw new SPException(ex.Message, ex);
				}
			}
		}

		// Token: 0x04002D06 RID: 11526
		private const string AllowImplicitFlowAttributeName = "AllowImplicitFlow";

		// Token: 0x04002D07 RID: 11527
		internal static string EmptyPermissionRequestXml = "<AppPermissionRequests xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\"></AppPermissionRequests>";

		// Token: 0x04002D08 RID: 11528
		private static readonly string PermissionScopesSpaceDelimiter = " ";

		// Token: 0x04002D09 RID: 11529
		internal static readonly string[] PermissionScopesDelimiters = new string[] { SPAppPermissionProvider.PermissionScopesSpaceDelimiter };

		// Token: 0x04002D0A RID: 11530
		private static readonly string[] PermissionScopesRightDelimiters = new string[] { "." };

		// Token: 0x04002D0B RID: 11531
		private static readonly char[] InvalidCharsForPermissions = new char[] { ' ', '[', ']' };

		// Token: 0x04002D0C RID: 11532
		private static readonly string CommaChar = ",";

		// Token: 0x04002D0D RID: 11533
		private static readonly string QuoteString = "\"";

		// Token: 0x04002D0E RID: 11534
		private static readonly string NoPermissions = "nopermissions";

		// Token: 0x04002D0F RID: 11535
		protected static readonly XName AppPermissionRequestElement = XName.Get("AppPermissionRequest", "http://schemas.microsoft.com/sharepoint/2012/app/manifest");

		// Token: 0x04002D10 RID: 11536
		protected static readonly XName AppPermissionRequestPropertyElement = XName.Get("Property", "http://schemas.microsoft.com/sharepoint/2012/app/manifest");

		// Token: 0x04002D11 RID: 11537
		protected static readonly XName AppPermissionRequestScopeAttribute = XName.Get("Scope");

		// Token: 0x04002D12 RID: 11538
		protected static readonly XName AppPermissionRequestRightAttribute = XName.Get("Right");

		// Token: 0x04002D13 RID: 11539
		protected static readonly XName AppPermissionRequestPropertyNameAttribute = XName.Get("Name");

		// Token: 0x04002D14 RID: 11540
		protected static readonly XName AppPermissionRequestPropertyValueAttribute = XName.Get("Value");

		// Token: 0x04002D15 RID: 11541
		private static HashSet<Type> s_providerTypes;

		// Token: 0x04002D16 RID: 11542
		private static Dictionary<string, string> s_aliasMap;

		// Token: 0x04002D17 RID: 11543
		private static Dictionary<string, SPAppPermissionProvider.SPAppPermissionRequiredRight> s_scopeRequiredRightMap;

		// Token: 0x04002D18 RID: 11544
		private static Dictionary<string, bool> s_scopeAllowImplicitFlowMap;

		// Token: 0x02000734 RID: 1844
		private enum SPAppPermissionRequiredRight
		{
			// Token: 0x04002D1C RID: 11548
			None,
			// Token: 0x04002D1D RID: 11549
			WebAdmin,
			// Token: 0x04002D1E RID: 11550
			SiteCollectionAdmin,
			// Token: 0x04002D1F RID: 11551
			TenantAdmin
		}

		// Token: 0x02000735 RID: 1845
		private class SPAppPermissionProviderInfo
		{
			// Token: 0x04002D20 RID: 11552
			public string TypeName;

			// Token: 0x04002D21 RID: 11553
			public Dictionary<string, string> AliasMap = new Dictionary<string, string>();

			// Token: 0x04002D22 RID: 11554
			public Dictionary<string, SPAppPermissionProvider.SPAppPermissionRequiredRight> ScopeRequiredRightMap = new Dictionary<string, SPAppPermissionProvider.SPAppPermissionRequiredRight>();

			// Token: 0x04002D23 RID: 11555
			public Dictionary<string, bool> ScopeAllowImplicitFlowMap = new Dictionary<string, bool>();
		}
	}
}
