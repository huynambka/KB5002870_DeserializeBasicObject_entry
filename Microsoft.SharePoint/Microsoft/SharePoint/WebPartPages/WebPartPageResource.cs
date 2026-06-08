using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EE0 RID: 12000
	[SubsetCallableType]
	internal class WebPartPageResource
	{
		// Token: 0x0601D030 RID: 118832 RVA: 0x009EDBFE File Offset: 0x009EBDFE
		private WebPartPageResource()
		{
		}

		// Token: 0x0601D031 RID: 118833 RVA: 0x009EDC06 File Offset: 0x009EBE06
		internal static string GetString(string name, params object[] values)
		{
			return CoreResource.GetString(ResourceGroup.WebPartPage, name, values);
		}

		// Token: 0x0601D032 RID: 118834 RVA: 0x009EDC10 File Offset: 0x009EBE10
		public static string GetVersionedString15(string name, params object[] values)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				name += "_15";
			}
			return CoreResource.GetString(ResourceGroup.WebPartPage, name, values);
		}

		// Token: 0x0601D033 RID: 118835 RVA: 0x009EDC30 File Offset: 0x009EBE30
		[SubsetCallableIncludeInternalMember]
		internal static string GetString(string name)
		{
			return CoreResource.GetString(ResourceGroup.WebPartPage, name, new object[0]);
		}

		// Token: 0x0601D034 RID: 118836 RVA: 0x009EDC40 File Offset: 0x009EBE40
		[SubsetCallableIncludeInternalMember]
		internal static string GetStringTemp(string name, string value0)
		{
			return CoreResource.GetString(ResourceGroup.WebPartPage, name, new object[] { value0 });
		}

		// Token: 0x0601D035 RID: 118837 RVA: 0x009EDC60 File Offset: 0x009EBE60
		[SubsetCallableIncludeInternalMember]
		internal static string GetStringTemp(string name, string value0, string value1)
		{
			return CoreResource.GetString(ResourceGroup.WebPartPage, name, new object[] { value0, value1 });
		}

		// Token: 0x0601D036 RID: 118838 RVA: 0x009EDC84 File Offset: 0x009EBE84
		[SubsetCallableIncludeInternalMember]
		internal static string GetStringTemp(string name, string value0, string value1, string value2)
		{
			return CoreResource.GetString(ResourceGroup.WebPartPage, name, new object[] { value0, value1, value2 });
		}
	}
}
