using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB9 RID: 3001
	[Guid("88C87C0A-0337-4452-A8C7-EA6611AE5508")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPDelayedContentTypeActivationUsageProvider : SPUsageProvider
	{
		// Token: 0x06007EFC RID: 32508 RVA: 0x0039CFCC File Offset: 0x0039B1CC
		public SPDelayedContentTypeActivationUsageProvider()
		{
		}

		// Token: 0x06007EFD RID: 32509 RVA: 0x0039D09C File Offset: 0x0039B29C
		public SPDelayedContentTypeActivationUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002501 RID: 9473
		// (get) Token: 0x06007EFE RID: 32510 RVA: 0x0039D0CD File Offset: 0x0039B2CD
		public override string TableName
		{
			get
			{
				return "DelayedContentTypeActivationUsage";
			}
		}

		// Token: 0x17002502 RID: 9474
		// (get) Token: 0x06007EFF RID: 32511 RVA: 0x0039D0D4 File Offset: 0x0039B2D4
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x17002503 RID: 9475
		// (get) Token: 0x06007F00 RID: 32512 RVA: 0x0039D0E1 File Offset: 0x0039B2E1
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPDelayedContentTypeActivationUsageEntry);
			}
		}

		// Token: 0x17002504 RID: 9476
		// (get) Token: 0x06007F01 RID: 32513 RVA: 0x0039D0ED File Offset: 0x0039B2ED
		public override string Description
		{
			get
			{
				return "Delayed Content Type Activation Usage";
			}
		}

		// Token: 0x06007F02 RID: 32514 RVA: 0x0039D0F4 File Offset: 0x0039B2F4
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPDelayedContentTypeActivationUsageEntry(value);
		}

		// Token: 0x06007F03 RID: 32515 RVA: 0x0039D0FC File Offset: 0x0039B2FC
		internal static void LogUsage(Guid siteId, Guid webId, string webTemplate, bool classType, byte[] contentTypeId, bool success, string errorMessage)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				SPDelayedContentTypeActivationUsageEntry spdelayedContentTypeActivationUsageEntry = new SPDelayedContentTypeActivationUsageEntry
				{
					SiteId = siteId,
					WebId = webId,
					WebTemplate = webTemplate,
					ClassType = classType,
					ContentTypeId = contentTypeId,
					Success = success,
					ErrorMessage = ((errorMessage != null) ? ((errorMessage.Length > 3800) ? errorMessage.Substring(0, 3800) : errorMessage) : errorMessage)
				};
				local.LogUsage(spdelayedContentTypeActivationUsageEntry);
			}
		}

		// Token: 0x040047D3 RID: 18387
		private const string name = "DelayedContentTypeActivationUsage";

		// Token: 0x040047D4 RID: 18388
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("WebTemplate", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("ClassType", SqlDbType.Bit),
			new SPColumnDefinition("ContentTypeId", SqlDbType.VarBinary, 1024),
			new SPColumnDefinition("Success", SqlDbType.Bit),
			new SPColumnDefinition("ErrorMessage", SqlDbType.NVarChar, 3800)
		});
	}
}
