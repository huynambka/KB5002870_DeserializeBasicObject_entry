using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal static class HybridService
{
	public static Stream ExecuteRemoteLOB(Stream inputStream)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		SPContext current = SPContext.Current;
		return ODataHybridHelper.InvokeODataService(inputStream, current);
	}
}
