using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC0 RID: 3008
	[Guid("250f0316-c7a8-4a24-98c3-bd87365caaf4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFeatureUseProvider : SPUsageProvider
	{
		// Token: 0x06007F63 RID: 32611 RVA: 0x0039E5AB File Offset: 0x0039C7AB
		public SPFeatureUseProvider()
		{
		}

		// Token: 0x06007F64 RID: 32612 RVA: 0x0039E61F File Offset: 0x0039C81F
		public SPFeatureUseProvider(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x1700252E RID: 9518
		// (get) Token: 0x06007F65 RID: 32613 RVA: 0x0039E657 File Offset: 0x0039C857
		public override string TableName
		{
			get
			{
				return "FeatureUsed";
			}
		}

		// Token: 0x1700252F RID: 9519
		// (get) Token: 0x06007F66 RID: 32614 RVA: 0x0039E65E File Offset: 0x0039C85E
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x17002530 RID: 9520
		// (get) Token: 0x06007F67 RID: 32615 RVA: 0x0039E66B File Offset: 0x0039C86B
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPFeatureUseEntry);
			}
		}

		// Token: 0x17002531 RID: 9521
		// (get) Token: 0x06007F68 RID: 32616 RVA: 0x0039E677 File Offset: 0x0039C877
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPFeatureUseProviderDescription", new object[0]);
			}
		}

		// Token: 0x06007F69 RID: 32617 RVA: 0x0039E689 File Offset: 0x0039C889
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPFeatureUseEntry(value);
		}

		// Token: 0x06007F6A RID: 32618 RVA: 0x0039E694 File Offset: 0x0039C894
		public static void LogFeatureUse(string featureName)
		{
			string text = null;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Request != null)
			{
				text = httpContext.Request.UserAgent;
			}
			SPFeatureUseProvider.LogFeatureUse(featureName, text);
		}

		// Token: 0x06007F6B RID: 32619 RVA: 0x0039E6C8 File Offset: 0x0039C8C8
		public static void LogFeatureUse(string featureName, string userAgent)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				SPFeatureUseEntry spfeatureUseEntry = new SPFeatureUseEntry
				{
					FeatureName = featureName,
					UserAgent = userAgent
				};
				local.LogUsage(spfeatureUseEntry);
			}
		}

		// Token: 0x040047FA RID: 18426
		private const string name = "FeatureUsed";

		// Token: 0x040047FB RID: 18427
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("Feature", SqlDbType.NVarChar, 1000),
			new SPColumnDefinition("UserAgent", SqlDbType.NVarChar, 512)
		});
	}
}
