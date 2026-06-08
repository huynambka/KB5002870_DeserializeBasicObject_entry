using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true, ServerTypeId = "{C971BEDB-702E-47AE-9A24-41137291A744}", CollectionChildItemType = typeof(ScriptSafeDomain), CollectionIndexerMethodClientName = "GetByDomainName", CollectionCreateEntityMethodClientName = "Create")]
[Guid("49A32BD4-891E-42C3-9BE4-A1751AFCCC1C")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScriptSafeDomainsCollection : SPScriptSafeCollection
{
	internal static readonly Guid SettingScriptSafeDomainKillSwitch = new Guid("5E72C8C9-6D56-4D84-AFA0-E0AB8DF37844");

	internal SPScriptSafeDomainsCollection(SPSite site, ScriptSafeRecordTypes type = ScriptSafeRecordTypes.ExternalDomain)
		: base(site, type)
	{
	}

	[ClientCallableMethod(Name = "Create")]
	public ScriptSafeDomain Create([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] ScriptSafeDomainEntityData parameters)
	{
		if (SPKillSwitch.IsActivated(SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
		{
			throw new SPExperimentalFeatureException();
		}
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin || !m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			throw new UnauthorizedAccessException();
		}
		string text = ValidateAndNormalizeValue(parameters.DomainName);
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("DomainName");
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			m_site.ScriptSafeDomains.Add(text);
		}
		return new ScriptSafeDomain(text, m_site);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public ScriptSafeDomain GetByDomainName([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string domainName)
	{
		if (SPKillSwitch.IsActivated(SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
		{
			throw new SPExperimentalFeatureException();
		}
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin || !m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			throw new UnauthorizedAccessException();
		}
		string text = ValidateAndNormalizeValue(domainName);
		foreach (string customScriptSafeDomain in m_site.CustomScriptSafeDomains)
		{
			if (customScriptSafeDomain.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				return new ScriptSafeDomain(text, m_site);
			}
		}
		throw new ResourceNotFoundException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(string domain)
	{
		InternalAdd(domain);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Remove(string domain)
	{
		InternalRemove(domain);
	}

	protected internal override string ValidateAndNormalizeValue(string item)
	{
		ULS.SendTraceTag(70923u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Validating domain {0} as a valid domain", item);
		int num = item.IndexOf("://", StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			item = item.Substring(num + 3);
		}
		item = item.TrimEnd('/').ToLower(CultureInfo.CurrentCulture);
		if (item.Length == 0)
		{
			ULS.SendTraceTag(70924u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Domain validation for {0} failed. Value is emtpy.", item);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidDomain"), "item");
		}
		try
		{
			SPUtility.ValidateHostName(item);
			return item;
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(131362u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Domain validation for {0} failed. Details {1}", item, ex.ToString());
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidDomain"), "item", ex);
		}
	}
}
