using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000759 RID: 1881
	internal class SPAsyncFeatureActivationJobDefinition2 : SPAsyncFeatureActivationJobDefinition
	{
		// Token: 0x0600494E RID: 18766 RVA: 0x0023F23B File Offset: 0x0023D43B
		public SPAsyncFeatureActivationJobDefinition2()
		{
		}

		// Token: 0x0600494F RID: 18767 RVA: 0x0023F243 File Offset: 0x0023D443
		public SPAsyncFeatureActivationJobDefinition2(SPWebApplication webApplication)
			: base("job-async-feature-activation2", webApplication)
		{
		}

		// Token: 0x06004950 RID: 18768 RVA: 0x0023F251 File Offset: 0x0023D451
		public SPAsyncFeatureActivationJobDefinition2(string displayName, SPWebApplication webApplication)
			: base(displayName, webApplication)
		{
		}

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06004951 RID: 18769 RVA: 0x0023F25B File Offset: 0x0023D45B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinition2TimerJobTitle", new object[0]);
			}
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06004952 RID: 18770 RVA: 0x0023F272 File Offset: 0x0023D472
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinition2TimerJobDescription", new object[0]);
			}
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x0023F289 File Offset: 0x0023D489
		public override Guid WorkItemType()
		{
			return SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType;
		}

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x06004954 RID: 18772 RVA: 0x0023F290 File Offset: 0x0023D490
		public override int BatchFetchLimit
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x04002DC2 RID: 11714
		internal new const string DefaultName = "job-async-feature-activation2";
	}
}
