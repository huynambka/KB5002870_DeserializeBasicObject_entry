using System;
using System.Configuration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B7E RID: 2942
	internal sealed class SPServiceApplicationConfigurationSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x1700245F RID: 9311
		// (get) Token: 0x06007D14 RID: 32020 RVA: 0x00394816 File Offset: 0x00392A16
		[ConfigurationProperty("serviceApplications")]
		public SPServiceApplicationConfigurationSection ServiceApplications
		{
			get
			{
				return (SPServiceApplicationConfigurationSection)base.Sections["serviceApplications"];
			}
		}

		// Token: 0x0400465E RID: 18014
		internal const string DefaultName = "microsoft.sharepoint";
	}
}
