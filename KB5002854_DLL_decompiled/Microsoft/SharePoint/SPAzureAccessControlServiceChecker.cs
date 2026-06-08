using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPAzureAccessControlServiceChecker : SPCapabilityChecker
{
	public override Guid CapabilityID => WellknownCapabilityID.AzureAccessControlServiceCapabilityID;

	public override IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
	{
		SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
		if (context == null || SPAzureAccessControlServiceApplicationProxy.GetServiceApplicationProxy(context) == null)
		{
			string item = SPResource.GetString(CultureInfo.CurrentUICulture, "AzureAccessControlServiceApplicationProxyTypeName");
			List<string> list = new List<string>();
			list.Add(item);
			return list;
		}
		return new List<string>();
	}
}
