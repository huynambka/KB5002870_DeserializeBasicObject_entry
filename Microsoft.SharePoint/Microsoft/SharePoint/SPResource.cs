using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C4 RID: 5572
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPResource
	{
		// Token: 0x0600E3A9 RID: 58281 RVA: 0x00598488 File Offset: 0x00596688
		private SPResource()
		{
		}

		// Token: 0x0600E3AA RID: 58282 RVA: 0x00598490 File Offset: 0x00596690
		public static string GetString(string name, params object[] values)
		{
			return CoreResource.GetString(ResourceGroup.SharePoint, name, values);
		}

		// Token: 0x0600E3AB RID: 58283 RVA: 0x0059849A File Offset: 0x0059669A
		public static string GetString(CultureInfo culture, string name, params object[] values)
		{
			return CoreResource.GetString(culture, ResourceGroup.SharePoint, name, values);
		}

		// Token: 0x0600E3AC RID: 58284 RVA: 0x005984A5 File Offset: 0x005966A5
		public static string GetVersionedString15(string name, params object[] values)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				name += "_15";
			}
			return CoreResource.GetString(ResourceGroup.SharePoint, name, values);
		}

		// Token: 0x0600E3AD RID: 58285 RVA: 0x005984C5 File Offset: 0x005966C5
		public static string GetVersionedString15(CultureInfo culture, string name, params object[] values)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				name += "_15";
			}
			return CoreResource.GetString(culture, ResourceGroup.SharePoint, name, values);
		}

		// Token: 0x0600E3AE RID: 58286 RVA: 0x005984E6 File Offset: 0x005966E6
		public static string GetVersionedString15(SPSite site, CultureInfo culture, string name, params object[] values)
		{
			if (site.CompatibilityLevel >= 15)
			{
				name += "_15";
			}
			return CoreResource.GetString(culture, ResourceGroup.SharePoint, name, values);
		}
	}
}
