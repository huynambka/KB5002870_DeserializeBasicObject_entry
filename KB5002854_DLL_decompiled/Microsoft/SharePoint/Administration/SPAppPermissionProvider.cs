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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAppPermissionProvider
{
	private enum SPAppPermissionRequiredRight
	{
		None,
		WebAdmin,
		SiteCollectionAdmin,
		TenantAdmin
	}

	private class SPAppPermissionProviderInfo
	{
		public string TypeName;

		public Dictionary<string, string> AliasMap = new Dictionary<string, string>();

		public Dictionary<string, SPAppPermissionRequiredRight> ScopeRequiredRightMap = new Dictionary<string, SPAppPermissionRequiredRight>();

		public Dictionary<string, bool> ScopeAllowImplicitFlowMap = new Dictionary<string, bool>();
	}

	private const string AllowImplicitFlowAttributeName = "AllowImplicitFlow";

	internal static string EmptyPermissionRequestXml = "<AppPermissionRequests xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\"></AppPermissionRequests>";

	private static readonly string PermissionScopesSpaceDelimiter = " ";

	internal static readonly string[] PermissionScopesDelimiters = new string[1] { PermissionScopesSpaceDelimiter };

	private static readonly string[] PermissionScopesRightDelimiters = new string[1] { "." };

	private static readonly char[] InvalidCharsForPermissions = new char[3] { ' ', '[', ']' };

	private static readonly string CommaChar = ",";

	private static readonly string QuoteString = "\"";

	private static readonly string NoPermissions = "nopermissions";

	protected static readonly XName AppPermissionRequestElement = XName.Get("AppPermissionRequest", "http://schemas.microsoft.com/sharepoint/2012/app/manifest");

	protected static readonly XName AppPermissionRequestPropertyElement = XName.Get("Property", "http://schemas.microsoft.com/sharepoint/2012/app/manifest");

	protected static readonly XName AppPermissionRequestScopeAttribute = XName.Get("Scope");

	protected static readonly XName AppPermissionRequestRightAttribute = XName.Get("Right");

	protected static readonly XName AppPermissionRequestPropertyNameAttribute = XName.Get("Name");

	protected static readonly XName AppPermissionRequestPropertyValueAttribute = XName.Get("Value");

	private static HashSet<Type> s_providerTypes;

	private static Dictionary<string, string> s_aliasMap;

	private static Dictionary<string, SPAppPermissionRequiredRight> s_scopeRequiredRightMap;

	private static Dictionary<string, bool> s_scopeAllowImplicitFlowMap;

	public virtual string DisplayName => GetType().FullName;

	internal SPAppPermissionRequestContext PermissionRequestContext { get; set; }

	private static HashSet<Type> ProviderTypes
	{
		get
		{
			HashSet<Type> ret = s_providerTypes;
			if (ret == null)
			{
				ret = new HashSet<Type>();
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					List<SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = GetRegisteredPermissionProvidersFromSetupDirectory();
					foreach (SPAppPermissionProviderInfo item in registeredPermissionProvidersFromSetupDirectory)
					{
						string typeName = item.TypeName;
						Type type = Type.GetType(typeName);
						if (type == null)
						{
							ULS.SendTraceTag(816031u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get type {0}.", typeName);
						}
						else
						{
							ret.Add(type);
						}
					}
				});
				s_providerTypes = ret;
			}
			return ret;
		}
	}

	internal static Dictionary<string, string> AliasMap
	{
		get
		{
			Dictionary<string, string> ret = s_aliasMap;
			if (ret == null)
			{
				ret = new Dictionary<string, string>();
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					List<SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = GetRegisteredPermissionProvidersFromSetupDirectory();
					foreach (SPAppPermissionProviderInfo item in registeredPermissionProvidersFromSetupDirectory)
					{
						foreach (string key in item.AliasMap.Keys)
						{
							if (ret.ContainsKey(key) && ret[key] != item.AliasMap[key])
							{
								ULS.SendTraceTag(1401604u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The alias {0} in the permission provider is mapped to both {1} and {2}.", key, ret[key], item.AliasMap[key]);
							}
							ret[key] = item.AliasMap[key];
						}
					}
				});
				s_aliasMap = ret;
			}
			return ret;
		}
	}

	private static Dictionary<string, SPAppPermissionRequiredRight> ScopeRequiredRightMap
	{
		get
		{
			Dictionary<string, SPAppPermissionRequiredRight> ret = s_scopeRequiredRightMap;
			if (ret == null)
			{
				ret = new Dictionary<string, SPAppPermissionRequiredRight>();
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					List<SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = GetRegisteredPermissionProvidersFromSetupDirectory();
					foreach (SPAppPermissionProviderInfo item in registeredPermissionProvidersFromSetupDirectory)
					{
						foreach (string key in item.ScopeRequiredRightMap.Keys)
						{
							if (ret.ContainsKey(key) && ret[key] != item.ScopeRequiredRightMap[key])
							{
								ULS.SendTraceTag(2216089u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} in the permission provider has duplicated requried right {1} and {2}.", key, ret[key], item.ScopeRequiredRightMap[key]);
							}
							ret[key] = item.ScopeRequiredRightMap[key];
						}
					}
				});
				s_scopeRequiredRightMap = ret;
			}
			return ret;
		}
	}

	internal static Dictionary<string, bool> ScopeAllowImplicitFlowMap
	{
		get
		{
			Dictionary<string, bool> ret = s_scopeAllowImplicitFlowMap;
			if (ret == null)
			{
				ret = new Dictionary<string, bool>();
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					List<SPAppPermissionProviderInfo> registeredPermissionProvidersFromSetupDirectory = GetRegisteredPermissionProvidersFromSetupDirectory();
					foreach (SPAppPermissionProviderInfo item in registeredPermissionProvidersFromSetupDirectory)
					{
						foreach (string key in item.ScopeAllowImplicitFlowMap.Keys)
						{
							if (ret.ContainsKey(key) && ret[key] != item.ScopeAllowImplicitFlowMap[key])
							{
								ULS.SendTraceTag(3526877u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The scope {0} in the permission provider has duplicated AllowImplicitFlow {1} and {2}.", key, ret[key], item.ScopeAllowImplicitFlowMap[key]);
							}
							ret[key] = item.ScopeAllowImplicitFlowMap[key];
						}
					}
				});
				s_scopeAllowImplicitFlowMap = ret;
			}
			return ret;
		}
	}

	public virtual void BindGrantDelegatesWithoutUI(SPAppPermissionRequestContext permissionRequestContext)
	{
		ULS.SendTraceTag(36292444u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "SPAppPermission provider {0} needs to implement BindGrantDelegatesWithoutUI.", GetType().AssemblyQualifiedName);
	}

	public virtual Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
	{
		return null;
	}

	public abstract void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer);

	public virtual string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		ULS.SendTraceTag(6688966u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "SPAppPermission provider {0} needs to implement GeneratePermissionDescriptionStrings.", GetType().AssemblyQualifiedName);
		return null;
	}

	public virtual void RemovePermission(SPWeb hostWeb, string appId)
	{
	}

	public abstract bool CanHandle(Uri permissionRequestScope);

	protected virtual IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
	{
		if (permissionRequestScope == null)
		{
			throw new ArgumentNullException("permissionRequestScope");
		}
		return Enumerable.Empty<Guid>();
	}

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

	protected virtual IEnumerable<SPCapability> GetMissingCustomDependencies(Uri permissionRequestScope, SPWeb hostWeb)
	{
		return Enumerable.Empty<SPCapability>();
	}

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

	public virtual void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
	{
		ULS.SendTraceTag(4030725u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "No permissions are granted for permissions provider [ProviderName = {0}]", DisplayName);
	}

	public virtual void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
		ULS.SendTraceTag(4764557u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "No permissions are granted for permissions provider [ProviderName = {0}]", DisplayName);
	}

	public virtual IEnumerable<string> GetSupportedAppPermissionsFromToken(IEnumerable<string> appPermissions)
	{
		return null;
	}

	internal List<SPCapability> GetMissingDependencies(Uri permissionRequestScope, SPAppPrerequisitesCheckingContext context, bool shouldLog)
	{
		using (new SPMonitoredScope(GetType().Name + ": GetMissingDependencies"))
		{
			List<SPCapability> missingFeatureDependencies = GetMissingFeatureDependencies(permissionRequestScope, context, shouldLog);
			IEnumerable<string> missingServiceDependencyNames = GetMissingServiceDependencyNames(permissionRequestScope, context.Web);
			if (missingServiceDependencyNames != null)
			{
				foreach (string item in missingServiceDependencyNames)
				{
					missingFeatureDependencies.Add(new SPCapability(Guid.Empty, item, null, SPCapabilityStatus.Unavailable, SPCapabilityType.Service));
				}
			}
			IEnumerable<SPCapability> missingCustomDependencies = GetMissingCustomDependencies(permissionRequestScope, context.Web);
			if (missingCustomDependencies != null)
			{
				foreach (SPCapability item2 in missingCustomDependencies)
				{
					if (item2.Status == SPCapabilityStatus.Enabled)
					{
						ULS.SendTraceTag(2433227u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Capability {0} is returned as missing capability, but its status is {1}.", item2.Name, item2.Status);
					}
					else
					{
						missingFeatureDependencies.Add(item2);
					}
				}
			}
			IEnumerable<string> enumerable = CheckUsageRightForCurrentUser(permissionRequestScope, context.Web);
			if (enumerable != null)
			{
				foreach (string item3 in enumerable)
				{
					missingFeatureDependencies.Add(new SPCapability(Guid.Empty, item3, null, SPCapabilityStatus.UnlicensedForUser, SPCapabilityType.Capability));
				}
			}
			IEnumerable<string> enumerable2 = CheckUsageRightForCurrentTenant(permissionRequestScope, context.Web);
			if (enumerable2 != null)
			{
				foreach (string item4 in enumerable2)
				{
					missingFeatureDependencies.Add(new SPCapability(Guid.Empty, item4, null, SPCapabilityStatus.UnlicensedForTenant, SPCapabilityType.Capability));
				}
			}
			return missingFeatureDependencies;
		}
	}

	internal List<SPCapability> GetMissingFeatureDependencies(Uri permissionRequestScope, SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, bool shouldLog)
	{
		IEnumerable<string> enumerable = null;
		IEnumerable<Guid> featureDependencies = GetFeatureDependencies(permissionRequestScope);
		if (featureDependencies != null)
		{
			enumerable = featureDependencies.Select((Guid featureGuid) => featureGuid.ToString("B"));
		}
		List<SPCapability> list = null;
		if (enumerable == null || enumerable.Count() == 0)
		{
			return new List<SPCapability>();
		}
		SPAppPrerequisiteCollection sPAppPrerequisiteCollection = new SPAppPrerequisiteCollection(enumerable, AppPrerequisiteType.Feature, shouldLog);
		return sPAppPrerequisiteCollection.CheckMissingCapabilities(prerequisitesCheckingContext);
	}

	internal static SPAppPermissionRequestXmlAppInfo ValidateAppPermissionRequestsAndExtractAppInfo(string permissionXml)
	{
		SPAppPermissionRequestXmlAppInfo ret = null;
		ValidateAppPermissionRequests(permissionXml, delegate(XElement permissionRequestsElement, XElement appPrincipalElement)
		{
			ret = ParseAppPermissionRequestXmlAppInfo(permissionRequestsElement, appPrincipalElement);
		});
		return ret;
	}

	internal static SPAppPermissionRequestXmlAppInfo ParseAppPermissionRequestXmlAppInfo(XElement permissionRequestsElement, XElement appPrincipalElement)
	{
		SPAppPermissionRequestXmlAppInfo sPAppPermissionRequestXmlAppInfo = new SPAppPermissionRequestXmlAppInfo();
		if (appPrincipalElement != null)
		{
			if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteWebApplication") != null)
			{
				XElement xElement = appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteWebApplication");
				XAttribute xAttribute = xElement.Attribute("ClientId");
				sPAppPermissionRequestXmlAppInfo.AppPrincipal = ((xAttribute == null) ? string.Empty : xAttribute.Value);
			}
			else if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Internal") != null)
			{
				XElement xElement = appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Internal");
				sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo = new SPAppPermissionRequestPrincipalCreationInfo();
				sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.InternalAppPrincipal = true;
				XAttribute xAttribute = xElement.Attribute("AllowedRemoteHostUrl");
				string value = ((xAttribute == null) ? string.Empty : xAttribute.Value);
				if (!string.IsNullOrWhiteSpace(value))
				{
					sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.EndpointAuthorities.Add(SPAppPrincipalInfo.GetEndpointAuthorityFromUrlOrEndpointAuthority(value));
				}
				xAttribute = xElement.Attribute("RedirectUrl");
				sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.RedirectUrl = ((xAttribute == null) ? string.Empty : xAttribute.Value);
			}
			else if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication") != null)
			{
				sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo = new SPAppPermissionRequestPrincipalCreationInfo();
				sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.InternalAppPrincipal = false;
				XElement xElement = appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication");
				XElement xElement2 = xElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}DebugInfo");
				if (xElement2 != null)
				{
					XAttribute xAttribute = xElement2.Attribute("ClientSecret");
					sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.AppSecret = xAttribute.Value;
					xAttribute = xElement2.Attribute("AppUrl");
					string[] array = xAttribute.Value.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text in array)
					{
						string text2 = text.Trim();
						if (!string.IsNullOrEmpty(text2))
						{
							sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.EndpointAuthorities.Add(new Uri(text2, UriKind.Absolute).Authority);
						}
					}
					xAttribute = xElement2.Attribute("RedirectUri");
					if (xAttribute != null && !string.IsNullOrEmpty(xAttribute.Value))
					{
						sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.RedirectUrl = xAttribute.Value;
					}
				}
				sPAppPermissionRequestXmlAppInfo.AppPrincipalCreatioinInfo.AutoDeployed = true;
			}
			if (permissionRequestsElement != null)
			{
				XAttribute xAttribute = permissionRequestsElement.Attribute("AllowAppOnlyPolicy");
				sPAppPermissionRequestXmlAppInfo.AllowAppOnlyPolicy = xAttribute != null && XmlConvert.ToBoolean(xAttribute.Value);
			}
			return sPAppPermissionRequestXmlAppInfo;
		}
		throw SPUtility.GetStandardArgumentNullException("appPrincipalElement");
	}

	internal static List<Uri> ExtractPermissionScopesAndAppPrincipalType(string permissionXml, out SPAppPrincipalDeploymentType appPrincipalTypeOutput)
	{
		List<Uri> scopeList = new List<Uri>();
		SPAppPrincipalDeploymentType appPrincipalType = SPAppPrincipalDeploymentType.Internal;
		ValidateAppPermissionRequests(permissionXml, delegate(XElement permissionRequestsElement, XElement appPrincipalElement)
		{
			if (permissionRequestsElement != null)
			{
				foreach (XElement item2 in permissionRequestsElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequest"))
				{
					XAttribute xAttribute = item2.Attribute("Scope");
					Uri item = new Uri(xAttribute.Value, UriKind.RelativeOrAbsolute);
					scopeList.Add(item);
				}
			}
			if (appPrincipalElement != null)
			{
				if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteWebApplication") != null)
				{
					appPrincipalType = SPAppPrincipalDeploymentType.RemoteWebApplication;
				}
				else if (appPrincipalElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication") != null)
				{
					appPrincipalType = SPAppPrincipalDeploymentType.AutoDeployedWebApplication;
				}
				else
				{
					appPrincipalType = SPAppPrincipalDeploymentType.Internal;
				}
			}
		});
		appPrincipalTypeOutput = appPrincipalType;
		return scopeList;
	}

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
		bool needsTenantApproval = false;
		if (includeError && !GetCheckRequiredRightsResult(web, permissionXml, Guid.Empty, null, out needsTenantApproval, out var errorMessage))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-error");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(errorMessage));
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write("&#160;");
			writer.RenderEndTag();
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		foreach (SPAppPermissionProvider item in CreateProviders())
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			try
			{
				item.GeneratePermissionDescriptionHtml(permissionXml, writer);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2397593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Permission provider '{0}' threw an exception for method 'GeneratePermissionDescriptionHtml'. Exception:{1}", item.DisplayName, ex);
				throw;
			}
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}

	internal static string[] GenerateDescriptionStringsForPermissionRequestXml(XElement permissionXml)
	{
		if (permissionXml == null)
		{
			throw new ArgumentNullException("permissionXml");
		}
		List<string> list = new List<string>();
		foreach (SPAppPermissionProvider item2 in CreateProviders())
		{
			string[] array = item2.GeneratePermissionDescriptionStrings(permissionXml);
			if (array != null)
			{
				string[] array2 = array;
				foreach (string item in array2)
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	internal static bool GetCheckRequiredRightsResult(SPWeb web, XElement permissionXml, Guid productId, string fullPermissionXml, out bool needsTenantApproval, out string errorMessage)
	{
		needsTenantApproval = false;
		SPAppPermissionRequiredRight highestNonTenantAdminRequiredRight;
		SPAppPermissionRequiredRight highestRequiredRight;
		List<string> list = CheckRequiredRights(web, permissionXml, productId, fullPermissionXml, out highestNonTenantAdminRequiredRight, out highestRequiredRight);
		if (list.Count == 0)
		{
			errorMessage = null;
			return true;
		}
		bool flag = SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(web) && SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current);
		if (highestRequiredRight == SPAppPermissionRequiredRight.TenantAdmin && !flag)
		{
			ULS.SendTraceTag(3540810u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Inside normal flow for when an app needs tenant approval but the user can't give it.");
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "UserDoesNotHaveEnoughPermissionToGrantAppPermission_TenantAdmin");
		}
		else if (highestRequiredRight == SPAppPermissionRequiredRight.TenantAdmin && highestNonTenantAdminRequiredRight == SPAppPermissionRequiredRight.None && flag)
		{
			ULS.SendTraceTag(3540811u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Inside app permission request flow case.  Setting needsTenantApproval to true.");
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "Storefront_AppDetails_NeedTenantAdminApproval");
			needsTenantApproval = true;
		}
		else if (highestNonTenantAdminRequiredRight == SPAppPermissionRequiredRight.SiteCollectionAdmin)
		{
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "UserDoesNotHaveEnoughPermissionToGrantAppPermission_SiteAdmin");
		}
		else
		{
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "UserDoesNotHaveEnoughPermissionToGrantAppPermission_WebAdmin");
		}
		return false;
	}

	internal static XElement CreatePermissionsXElement(string permissionsXml)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[1] { permissionsXml });
		XDocument xDocument = XDocument.Parse(text);
		XElement xElement = xDocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
		if (xElement == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[1] { "<AppPermissionRequests/>" });
			xDocument = XDocument.Parse(text);
			xElement = xDocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
		}
		return xElement;
	}

	private static List<string> CheckRequiredRights(SPWeb web, XElement permissionXml, Guid productId, string fullPermissionXml, out SPAppPermissionRequiredRight highestNonTenantAdminRequiredRight, out SPAppPermissionRequiredRight highestRequiredRight)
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
		XAttribute xAttribute = permissionXml.Attribute("AllowAppOnlyPolicy");
		bool flag = xAttribute != null && XmlConvert.ToBoolean(xAttribute.Value);
		if (flag && !DoesUserHasRequiredRight(web, SPAppPermissionRequiredRight.SiteCollectionAdmin))
		{
			list.Add("AllowAppOnlyPolicy");
			highestRequiredRight = SPAppPermissionRequiredRight.SiteCollectionAdmin;
			highestNonTenantAdminRequiredRight = SPAppPermissionRequiredRight.SiteCollectionAdmin;
		}
		else
		{
			highestRequiredRight = SPAppPermissionRequiredRight.None;
			highestNonTenantAdminRequiredRight = SPAppPermissionRequiredRight.None;
		}
		foreach (XElement item in permissionXml.Elements(AppPermissionRequestElement))
		{
			if (item.Attribute(AppPermissionRequestScopeAttribute) == null)
			{
				continue;
			}
			string scopeString = item.Attribute(AppPermissionRequestScopeAttribute).Value;
			SPAppPermissionRequiredRight value = SPAppPermissionRequiredRight.None;
			bool flag2 = false;
			bool flag3 = false;
			if (!ScopeRequiredRightMap.TryGetValue(scopeString, out value) || (DoesUserHasRequiredRight(web, value) && IsAllowedSiteForRequest(web, value, flag)))
			{
				continue;
			}
			if (SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current) && fullPermissionXml != null && value == SPAppPermissionRequiredRight.TenantAdmin && productId != Guid.Empty)
			{
				ULS.SendTraceTag(3540812u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Entered into permission flow codepath to check if the needed tenant right can be ignored. {0}", fullPermissionXml);
				if (!flag3)
				{
					flag2 = SPAppApprovalUtility.IsAppTenantRightRequestApproved(productId, SPAppApprovalUtility.NormalizeAppPermissionXml(fullPermissionXml), web);
					flag3 = true;
					ULS.SendTraceTag(3540813u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Tenant rights request auto approved: {0}", flag2);
				}
				if (flag2)
				{
					continue;
				}
			}
			KeyValuePair<string, string> keyValuePair = AliasMap.FirstOrDefault((KeyValuePair<string, string> p) => p.Value == scopeString);
			if (keyValuePair.Key != null)
			{
				list.Add(keyValuePair.Key);
			}
			else
			{
				list.Add(scopeString);
			}
			if (highestRequiredRight < value)
			{
				highestRequiredRight = value;
			}
			if (highestNonTenantAdminRequiredRight < value && value != SPAppPermissionRequiredRight.TenantAdmin)
			{
				highestNonTenantAdminRequiredRight = value;
			}
		}
		return list;
	}

	private static bool DoesUserHasRequiredRight(SPWeb web, SPAppPermissionRequiredRight requiredRight)
	{
		return requiredRight switch
		{
			SPAppPermissionRequiredRight.None => true, 
			SPAppPermissionRequiredRight.WebAdmin => SPAppPrincipalPermissionsManager.IsUserWebAdmin(web), 
			SPAppPermissionRequiredRight.SiteCollectionAdmin => SPAppPrincipalPermissionsManager.IsUserSiteAdmin(web), 
			SPAppPermissionRequiredRight.TenantAdmin => SPAppPrincipalPermissionsManager.IsCurrentUserTenantAdministrator(), 
			_ => false, 
		};
	}

	private static bool IsAllowedSiteForRequest(SPWeb web, SPAppPermissionRequiredRight requiredRight, bool allowAppOnlyPolicy)
	{
		if (allowAppOnlyPolicy && requiredRight == SPAppPermissionRequiredRight.TenantAdmin)
		{
			bool flag = IsCentralAdmin(web);
			bool flag2 = IsTenantAdmin(web);
			SPUserEngagement.WriteLog("AppOnlyTenantPermissionRequest", new Dictionary<string, object>
			{
				{ "IsCentralAdmin", flag },
				{ "IsTenantAdmin", flag2 }
			});
			if (!flag)
			{
				return flag2;
			}
			return true;
		}
		return true;
	}

	private static bool IsCentralAdmin(SPWeb web)
	{
		if (web != null && web.Site != null)
		{
			return web.Site.WebApplication is SPAdministrationWebApplication;
		}
		return false;
	}

	private static bool IsTenantAdmin(SPWeb web)
	{
		if (web != null && web.Site != null)
		{
			return web.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
		}
		return false;
	}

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
		string strB = permissionRequestScope.ToString();
		foreach (XElement item in permissionXml.Elements(AppPermissionRequestElement))
		{
			if (item.Attribute(AppPermissionRequestScopeAttribute) != null && string.Compare(item.Attribute(AppPermissionRequestScopeAttribute).Value, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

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
		string[] array = permissions.Split(PermissionScopesDelimiters, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(PermissionScopesRightDelimiters, StringSplitOptions.RemoveEmptyEntries);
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

	protected static SPAppPrincipalPermissionKind FindMaximumSPAppPrincipalPermissionKind(IList<string> rights)
	{
		SPAppPrincipalPermissionKind sPAppPrincipalPermissionKind = SPAppPrincipalPermissionKind.None;
		if (rights == null)
		{
			return sPAppPrincipalPermissionKind;
		}
		SPAppPrincipalPermissionKind result = SPAppPrincipalPermissionKind.None;
		foreach (string right in rights)
		{
			if (Enum.TryParse<SPAppPrincipalPermissionKind>(right, ignoreCase: true, out result) && result > sPAppPrincipalPermissionKind)
			{
				sPAppPrincipalPermissionKind = result;
			}
		}
		return sPAppPrincipalPermissionKind;
	}

	internal static ReadOnlyCollection<SPAppPermissionProvider> CreateProviders()
	{
		List<SPAppPermissionProvider> list = new List<SPAppPermissionProvider>();
		Uri permissionRequestScope = new Uri("http://sharepoint/content/sitecollection/web");
		foreach (Type providerType in ProviderTypes)
		{
			if (Activator.CreateInstance(providerType) is SPAppPermissionProvider sPAppPermissionProvider)
			{
				try
				{
					sPAppPermissionProvider.CanHandle(permissionRequestScope);
					list.Add(sPAppPermissionProvider);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2413082u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "Error when adding permission provider {0}, Exception={1}", providerType.FullName, ex.ToString());
				}
			}
		}
		return list.AsReadOnly();
	}

	internal static string TransformPermissionsFromToken(string appPermissions)
	{
		if (string.IsNullOrWhiteSpace(appPermissions))
		{
			return string.Empty;
		}
		appPermissions = appPermissions.Trim(InvalidCharsForPermissions);
		appPermissions = appPermissions.Replace(QuoteString, string.Empty);
		appPermissions = appPermissions.Replace(CommaChar, PermissionScopesSpaceDelimiter);
		appPermissions = appPermissions.ToLowerInvariant();
		string[] appPermissions2 = appPermissions.Split(PermissionScopesDelimiters, StringSplitOptions.RemoveEmptyEntries);
		StringBuilder stringBuilder = new StringBuilder(appPermissions.Length);
		ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = CreateProviders();
		string value = string.Empty;
		foreach (SPAppPermissionProvider item in readOnlyCollection)
		{
			IEnumerable<string> supportedAppPermissionsFromToken = item.GetSupportedAppPermissionsFromToken(appPermissions2);
			if (supportedAppPermissionsFromToken == null)
			{
				continue;
			}
			foreach (string item2 in supportedAppPermissionsFromToken)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(item2);
				value = PermissionScopesSpaceDelimiter;
			}
		}
		string text = stringBuilder.ToString();
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsNoSharePointPermissions, null, null) && text.Length == 0)
		{
			text = NoPermissions;
		}
		ULS.SendTraceTag(7894434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Incoming scopes '{0}', transformed scopes '{1}'", appPermissions, text);
		appPermissions = text;
		return appPermissions;
	}

	private static List<SPAppPermissionProviderInfo> GetRegisteredPermissionProvidersFromSetupDirectory()
	{
		List<SPAppPermissionProviderInfo> list = new List<SPAppPermissionProviderInfo>();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
		if (Directory.Exists(currentGenericSetupPath))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(currentGenericSetupPath);
			FileInfo[] files = directoryInfo.GetFiles("AppPermissionProvider.*.xml");
			foreach (FileInfo fileInfo in files)
			{
				ULS.SendTraceTag(816032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Reading AppPermissionProvider name from {0}.", fileInfo.FullName);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader reader = XmlReader.Create(fileInfo.FullName))
				{
					xmlDocument.Load(reader);
				}
				XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("Type");
				if (xmlNode != null)
				{
					ULS.SendTraceTag(816033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get the AppPermissionProvider name {0} from file {1}.", xmlNode.InnerText, fileInfo.FullName);
					SPAppPermissionProviderInfo sPAppPermissionProviderInfo = new SPAppPermissionProviderInfo();
					sPAppPermissionProviderInfo.TypeName = xmlNode.InnerText.Trim();
					XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes("Aliases/Alias");
					if (xmlNodeList != null)
					{
						foreach (XmlNode item in xmlNodeList)
						{
							if (item.NodeType == XmlNodeType.Element && item.Attributes["Name"] != null && item.Attributes["Value"] != null)
							{
								sPAppPermissionProviderInfo.AliasMap[item.Attributes["Name"].Value] = item.Attributes["Value"].Value;
								if (item.Attributes["RequiredRight"] != null)
								{
									sPAppPermissionProviderInfo.ScopeRequiredRightMap[item.Attributes["Value"].Value] = (SPAppPermissionRequiredRight)Enum.Parse(typeof(SPAppPermissionRequiredRight), item.Attributes["RequiredRight"].Value);
								}
								if (item.Attributes["AllowImplicitFlow"] != null)
								{
									sPAppPermissionProviderInfo.ScopeAllowImplicitFlowMap[item.Attributes["Value"].Value] = XmlConvert.ToBoolean(item.Attributes["AllowImplicitFlow"].Value);
								}
							}
						}
					}
					list.Add(sPAppPermissionProviderInfo);
				}
				else
				{
					ULS.SendTraceTag(816034u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot find Type element in file {0}.", fileInfo.FullName);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(816035u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Directory {0} does not exist.", currentGenericSetupPath);
		}
		return list;
	}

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
		string s = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[1] { permissionXml });
		using XmlReader schemaDocument = XmlReader.Create(new StringReader(SPAppManifest.XsdContent));
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/manifest", schemaDocument);
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
		xmlReaderSettings.XmlResolver = xmlResolver;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		try
		{
			using XmlReader reader = XmlReader.Create(new StringReader(s), xmlReaderSettings);
			XDocument xDocument = XDocument.Load(reader);
			XElement arg = xDocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
			XElement arg2 = xDocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrincipal");
			processPermissionXml(arg, arg2);
		}
		catch (XmlSchemaValidationException ex)
		{
			ULS.SendTraceTag(1647629u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "App permission validation failed {0}", ex.ToString());
			throw new SPException(ex.Message, ex);
		}
	}
}
