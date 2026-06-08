using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPGenericServiceCapabilityChecker : SPCapabilityChecker
{
	private Guid capabilityID = Guid.Empty;

	private string capabilityName = string.Empty;

	private string serviceProxyType = string.Empty;

	private string userLicenseEntityID = string.Empty;

	public override Guid CapabilityID => capabilityID;

	internal string CapabilityName
	{
		get
		{
			if (capabilityName.StartsWith("$Resources", StringComparison.Ordinal))
			{
				return SPUtility.GetLocalizedString(capabilityName, null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return capabilityName;
		}
	}

	internal SPGenericServiceCapabilityChecker(Guid svcCapabilityID, string svcCapabilityName, string svcProxyType, string licenseID)
	{
		capabilityID = svcCapabilityID;
		capabilityName = svcCapabilityName;
		userLicenseEntityID = licenseID;
		serviceProxyType = svcProxyType;
	}

	public override IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
	{
		SPServiceApplicationProxyGroup serviceApplicationProxyGroup = hostWeb.Site.WebApplication.ServiceApplicationProxyGroup;
		List<string> list = new List<string>();
		if (serviceApplicationProxyGroup != null)
		{
			foreach (SPServiceApplicationProxy proxy in serviceApplicationProxyGroup.Proxies)
			{
				string a = proxy.GetType().ToString();
				if (string.Equals(a, serviceProxyType, StringComparison.Ordinal))
				{
					return list;
				}
			}
		}
		list.Add(CapabilityName);
		return list;
	}

	public override IEnumerable<string> CheckUsageRightForCurrentUser(SPWeb hostWeb)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(userLicenseEntityID) && !hostWeb.Site.WebApplication.IsUserLicensedForEntity(userLicenseEntityID))
		{
			list.Add(CapabilityName);
		}
		return list;
	}
}
