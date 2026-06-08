using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

internal class AccessFlightingContext
{
	public string Farm { get; private set; }

	public string FarmLabel { get; private set; }

	public string Tenant { get; private set; }

	public string User { get; private set; }

	public string CurrentUILanguage { get; private set; }

	private AccessFlightingContext(string user, string tenant, Dictionary<string, string> farm, string cultureName)
	{
		User = user;
		Tenant = tenant;
		Farm = farm["farm"];
		FarmLabel = farm["farmlabel"];
		CurrentUILanguage = cultureName;
	}

	public static AccessFlightingContext CreateAccessFlightingContext()
	{
		return new AccessFlightingContext(GetCurrentUser(), GetCurrentTenant(), GetCurrentFarm(), GetCurrentUILanguage());
	}

	private static Dictionary<string, string> GetCurrentFarm()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Guid guid = Guid.Empty;
		string value = string.Empty;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			guid = ((SPPersistedObject)local).Id;
			if (((SPPersistedObject)local).Properties.ContainsKey("farmlabel") && ((SPPersistedObject)local).Properties["farmlabel"] != null)
			{
				value = ((SPPersistedObject)local).Properties["farmlabel"].ToString();
				if (string.IsNullOrWhiteSpace(value))
				{
					ULS.SendTraceTag(6870553u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessFlightingContext: Farm label is null or white space, it is not added to the farmContext.");
				}
			}
			else
			{
				ULS.SendTraceTag(6870554u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessFlightingContext: Farm label is not available in properties bag.");
			}
		}
		dictionary["farm"] = guid.ToString();
		dictionary["farmlabel"] = value;
		return dictionary;
	}

	private static string GetCurrentTenant()
	{
		Guid guid = Guid.Empty;
		if (SPServiceContext.Current != (SPServiceContext)null && SPServiceContext.Current.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null)
		{
			_ = SPServiceContext.Current.SiteSubscriptionId.Id;
			guid = SPServiceContext.Current.SiteSubscriptionId.Id;
		}
		return guid.ToString();
	}

	private static string GetCurrentUser()
	{
		if (ContextScope.Current != null && ContextScope.Current.RequestContext != null && ContextScope.Current.RequestContext.RequestUser != null && ContextScope.Current.RequestContext.RequestUser.LoginName != null)
		{
			return ContextScope.Current.RequestContext.RequestUser.LoginName;
		}
		return string.Empty;
	}

	private static string GetCurrentUILanguage()
	{
		if (ContextScope.Current != null && ContextScope.Current.RequestContext != null && ContextScope.Current.RequestContext.RequestApplication != null && ContextScope.Current.RequestContext.RequestApplication.Culture != null)
		{
			return ContextScope.Current.RequestContext.RequestApplication.Culture.Name;
		}
		return string.Empty;
	}
}
