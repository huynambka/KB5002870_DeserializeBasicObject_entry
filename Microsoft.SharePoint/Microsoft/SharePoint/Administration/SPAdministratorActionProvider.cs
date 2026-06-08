using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BAB RID: 2987
	[Guid("0E82641E-4C17-416D-AD88-6C1A37C0F567")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAdministratorActionProvider : SPUsageProvider
	{
		// Token: 0x06007E7B RID: 32379 RVA: 0x0039B118 File Offset: 0x00399318
		public SPAdministratorActionProvider()
		{
		}

		// Token: 0x06007E7C RID: 32380 RVA: 0x0039B19C File Offset: 0x0039939C
		public SPAdministratorActionProvider(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = true;
		}

		// Token: 0x170024D6 RID: 9430
		// (get) Token: 0x06007E7D RID: 32381 RVA: 0x0039B1D4 File Offset: 0x003993D4
		public override string TableName
		{
			get
			{
				return "AdministrativeActions";
			}
		}

		// Token: 0x170024D7 RID: 9431
		// (get) Token: 0x06007E7E RID: 32382 RVA: 0x0039B1DB File Offset: 0x003993DB
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x170024D8 RID: 9432
		// (get) Token: 0x06007E7F RID: 32383 RVA: 0x0039B1E8 File Offset: 0x003993E8
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPAdministratorActionEntry);
			}
		}

		// Token: 0x170024D9 RID: 9433
		// (get) Token: 0x06007E80 RID: 32384 RVA: 0x0039B1F4 File Offset: 0x003993F4
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAdministratorActionProviderDescription", new object[0]);
			}
		}

		// Token: 0x06007E81 RID: 32385 RVA: 0x0039B206 File Offset: 0x00399406
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPAdministratorActionEntry(value);
		}

		// Token: 0x06007E82 RID: 32386 RVA: 0x0039B210 File Offset: 0x00399410
		public static void LogAdministratorAction(string action, string target, Dictionary<string, string> details)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPAdministratorActionUsage))
			{
				if (details != null)
				{
					details.Clear();
				}
				return;
			}
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (local != null)
				{
					string text = "{}";
					if (details != null)
					{
						JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
						text = javaScriptSerializer.Serialize(details);
					}
					SPAdministratorActionEntry spadministratorActionEntry = new SPAdministratorActionEntry(action, target, text);
					if (!local.LogUsage(spadministratorActionEntry))
					{
						ULS.SendTraceTag(19141059U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to write Admin Action usage entry.");
					}
				}
				if (details != null)
				{
					details.Clear();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19141060U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occurred while writing a SPAdministratorAction usage entry.  Exception details: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06007E83 RID: 32387 RVA: 0x0039B2CC File Offset: 0x003994CC
		public static void LogAdministratorAction(string action, string target)
		{
			SPAdministratorActionProvider.LogAdministratorAction(action, target, null);
		}

		// Token: 0x04004784 RID: 18308
		private const string name = "AdministrativeActions";

		// Token: 0x04004785 RID: 18309
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("Action", SqlDbType.NVarChar, 100),
			new SPColumnDefinition("Target", SqlDbType.NVarChar, 100),
			new SPColumnDefinition("Details", SqlDbType.NVarChar, 512)
		});
	}
}
