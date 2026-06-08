using System;
using System.Configuration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B7F RID: 2943
	internal sealed class SPServiceApplicationConfigurationSection : ConfigurationSection
	{
		// Token: 0x06007D15 RID: 32021 RVA: 0x0039482D File Offset: 0x00392A2D
		static SPServiceApplicationConfigurationSection()
		{
			SPServiceApplicationConfigurationSection.s_Properties.Add(SPServiceApplicationConfigurationSection.s_ServiceApplicationIdProperty);
		}

		// Token: 0x17002460 RID: 9312
		// (get) Token: 0x06007D17 RID: 32023 RVA: 0x00394874 File Offset: 0x00392A74
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SPServiceApplicationConfigurationSection.s_Properties;
			}
		}

		// Token: 0x17002461 RID: 9313
		// (get) Token: 0x06007D18 RID: 32024 RVA: 0x0039487C File Offset: 0x00392A7C
		// (set) Token: 0x06007D19 RID: 32025 RVA: 0x003948A9 File Offset: 0x00392AA9
		[ConfigurationProperty("applicationId", DefaultValue = "00000000-0000-0000-0000-000000000000")]
		public Guid ApplicationId
		{
			get
			{
				object obj = base[SPServiceApplicationConfigurationSection.s_ServiceApplicationIdProperty];
				if (!(obj is Guid))
				{
					return Guid.Empty;
				}
				return (Guid)obj;
			}
			set
			{
				base[SPServiceApplicationConfigurationSection.s_ServiceApplicationIdProperty] = value;
			}
		}

		// Token: 0x0400465F RID: 18015
		internal const string DefaultName = "serviceApplications";

		// Token: 0x04004660 RID: 18016
		internal const string DefaultPath = "microsoft.sharepoint/serviceApplications";

		// Token: 0x04004661 RID: 18017
		private const string ServiceApplicationIdKey = "applicationId";

		// Token: 0x04004662 RID: 18018
		private static readonly ConfigurationPropertyCollection s_Properties = new ConfigurationPropertyCollection();

		// Token: 0x04004663 RID: 18019
		private static readonly ConfigurationProperty s_ServiceApplicationIdProperty = new ConfigurationProperty("applicationId", typeof(Guid), Guid.Empty, ConfigurationPropertyOptions.None);
	}
}
