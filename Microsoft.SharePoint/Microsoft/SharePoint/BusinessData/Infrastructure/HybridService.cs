using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003605 RID: 13829
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class HybridService
	{
		// Token: 0x060202D2 RID: 131794 RVA: 0x00B2639C File Offset: 0x00B2459C
		public static Stream ExecuteRemoteLOB(Stream inputStream)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			SPContext spcontext = SPContext.Current;
			return ODataHybridHelper.InvokeODataService(inputStream, spcontext);
		}
	}
}
