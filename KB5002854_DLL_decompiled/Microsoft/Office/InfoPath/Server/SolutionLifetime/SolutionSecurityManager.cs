using System;
using System.Configuration;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionSecurityManager : ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private SecurityLevel _securityLevel;

	private PermissionSet _domainPermissions;

	private bool _fullTrustConfigLevel;

	internal PermissionSet DomainPermissions => _domainPermissions;

	internal SecurityLevel SolutionSecurityLevel => _securityLevel;

	internal bool FullTrustLevelConfig => _fullTrustConfigLevel;

	internal SolutionSecurityManager(Solution solution)
	{
		_solution = solution;
		_securityLevel = SecurityLevel.Invalid;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		Initialize();
	}

	private void Initialize()
	{
		_securityLevel = _solution.Information.RequestedSecurityLevel;
		_fullTrustConfigLevel = GetConfigLevel() == "Full";
		SetDomainPermissions();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		Initialize();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal bool IsDomainSafeUrl(string domainUrl)
	{
		return IsDomainSafeUrl(domainUrl, null);
	}

	internal bool IsDomainSafeUrl(string domainUrl, Document document)
	{
		bool result = false;
		if (domainUrl.Length != 0 && Uri.TryCreate(domainUrl, UriKind.Absolute, out var result2) && ProtocolAllowed(result2))
		{
			if (SolutionSecurityLevel == SecurityLevel.FullTrust)
			{
				result = true;
			}
			else if (document != null)
			{
				result = SiteAndWebCache.ValidateDomainCompatibility(document.ContextSite, result2);
			}
			else if (SPAlternateUrl.ContextUri != null)
			{
				result = SiteAndWebCache.ValidateDomainCompatibility(SPAlternateUrl.ContextUri, result2);
			}
		}
		return result;
	}

	internal static bool IsPTCDomainSafeUrl(string domainUrl)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		bool result = false;
		if (domainUrl.Length != 0 && Uri.TryCreate(domainUrl, UriKind.Absolute, out var result2) && ProtocolAllowed(result2))
		{
			try
			{
				SPSite val = new SPSite(domainUrl);
				if (val != null)
				{
					result = true;
					val.Close();
				}
			}
			catch (Exception exception)
			{
				if (UserMessages.IsFatalException(exception))
				{
					throw;
				}
			}
		}
		return result;
	}

	private static bool ProtocolAllowed(Uri domainUri)
	{
		if (!(domainUri.Scheme == Uri.UriSchemeHttp) && !(domainUri.Scheme == Uri.UriSchemeHttps) && !(domainUri.Scheme == Uri.UriSchemeFile))
		{
			return domainUri.Scheme == Uri.UriSchemeFtp;
		}
		return true;
	}

	internal static void CheckPermissionsForOMCall(Solution solution, SecurityLevel methodSecurityLevel)
	{
		if (methodSecurityLevel == SecurityLevel.Domain)
		{
			SecurityZone zone = (solution.SecurityManager.FullTrustLevelConfig ? SecurityZone.Intranet : SecurityZone.MyComputer);
			new ZoneIdentityPermission(zone).Demand();
		}
		else
		{
			new NamedPermissionSet("FullTrust").Demand();
		}
	}

	private void SetDomainPermissions()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		_domainPermissions = new PermissionSet(PermissionState.None);
		_domainPermissions.AddPermission(new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME"));
		_domainPermissions.AddPermission(new SecurityPermission(SecurityPermissionFlag.Execution));
		_domainPermissions.AddPermission(new DnsPermission(PermissionState.Unrestricted));
		_domainPermissions.AddPermission(new WebPermission(PermissionState.Unrestricted));
		_domainPermissions.AddPermission(new UrlIdentityPermission(_solution.BusinessLogicLoader.SetEvidenceUrl()));
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			SharePointPermission val = new SharePointPermission(PermissionState.None);
			val.ObjectModel = true;
			_domainPermissions.AddPermission((IPermission)val);
		}
		if (_fullTrustConfigLevel)
		{
			_domainPermissions.AddPermission(new ZoneIdentityPermission(SecurityZone.Intranet));
			_domainPermissions.AddPermission(new AspNetHostingPermission(AspNetHostingPermissionLevel.Unrestricted));
		}
		else
		{
			_domainPermissions.AddPermission(new ZoneIdentityPermission(SecurityZone.MyComputer));
			_domainPermissions.AddPermission(new AspNetHostingPermission(AspNetHostingPermissionLevel.Minimal));
		}
	}

	private static string GetConfigLevel()
	{
		string level = "WSS_Minimal";
		if (HttpContext.Current != null)
		{
			Configuration webConfig;
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				webConfig = WebConfigurationManager.OpenWebConfiguration("/");
				if (webConfig != null && webConfig.GetSection("system.web/trust") is TrustSection trustSection)
				{
					level = trustSection.Level;
				}
			});
		}
		ULS.SendTraceTag(1831954534u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Found " + level + "trust level in web.config");
		return level;
	}
}
