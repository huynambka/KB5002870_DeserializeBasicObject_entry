using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPBECWebServiceChecker : SPCapabilityChecker
{
	public override Guid CapabilityID => WellknownCapabilityID.BECWebServiceCapabilityID;

	public override IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
	{
		SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
		if (context == null || (SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(context) == null && SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(context) == null))
		{
			string item = SPResource.GetString(CultureInfo.CurrentUICulture, "BecOrOnlineAppPrincipalManagementServiceApplicationProxyTypeName");
			List<string> list = new List<string>();
			list.Add(item);
			return list;
		}
		return new List<string>();
	}
}
