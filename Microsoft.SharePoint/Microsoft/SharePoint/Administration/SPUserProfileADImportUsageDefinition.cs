using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C46 RID: 3142
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUserProfileADImportUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600872E RID: 34606 RVA: 0x003C02B8 File Offset: 0x003BE4B8
		public SPUserProfileADImportUsageDefinition()
		{
		}

		// Token: 0x0600872F RID: 34607 RVA: 0x003C02C0 File Offset: 0x003BE4C0
		public SPUserProfileADImportUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002849 RID: 10313
		// (get) Token: 0x06008730 RID: 34608 RVA: 0x003C02C9 File Offset: 0x003BE4C9
		public override string TableName
		{
			get
			{
				return "UserProfileADImport";
			}
		}

		// Token: 0x1700284A RID: 10314
		// (get) Token: 0x06008731 RID: 34609 RVA: 0x003C02D0 File Offset: 0x003BE4D0
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("ImportStartTime", SqlDbType.DateTime),
						new SPColumnDefinition("DcName", SqlDbType.NVarChar, 128),
						new SPColumnDefinition("ImportEndTime", SqlDbType.DateTime),
						new SPColumnDefinition("ImportSuccessCount", SqlDbType.BigInt),
						new SPColumnDefinition("ImportFailureCount", SqlDbType.BigInt),
						new SPColumnDefinition("ImportIgnoredCount", SqlDbType.BigInt),
						new SPColumnDefinition("ImportTimeSpentInDirectory", SqlDbType.BigInt),
						new SPColumnDefinition("ImportTimeSpentInProfile", SqlDbType.BigInt),
						new SPColumnDefinition("ImportTimeSpentInDefrag", SqlDbType.BigInt),
						new SPColumnDefinition("ImportDefragCount", SqlDbType.BigInt),
						new SPColumnDefinition("ImportMaxDefragTime", SqlDbType.BigInt),
						new SPColumnDefinition("RetrySuccessCount", SqlDbType.BigInt),
						new SPColumnDefinition("RetryFailureCount", SqlDbType.BigInt),
						new SPColumnDefinition("RetryIgnoredCount", SqlDbType.BigInt),
						new SPColumnDefinition("RetryTimeSpentInDirectory", SqlDbType.BigInt),
						new SPColumnDefinition("RetryTimeSpentInProfile", SqlDbType.BigInt),
						new SPColumnDefinition("Message1", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message2", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message3", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message4", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message5", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message6", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message7", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("Message8", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("NumTenants", SqlDbType.BigInt),
						new SPColumnDefinition("NumOUs", SqlDbType.BigInt),
						new SPColumnDefinition("ExportAdds", SqlDbType.BigInt),
						new SPColumnDefinition("ExportDeletes", SqlDbType.BigInt),
						new SPColumnDefinition("ExportUpdates", SqlDbType.BigInt),
						new SPColumnDefinition("TotalUsersInDB", SqlDbType.BigInt),
						new SPColumnDefinition("TotalGroupsInDB", SqlDbType.BigInt),
						new SPColumnDefinition("TerminationCode", SqlDbType.TinyInt),
						new SPColumnDefinition("TotalUsersImported", SqlDbType.BigInt),
						new SPColumnDefinition("TotalGroupsImported", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700284B RID: 10315
		// (get) Token: 0x06008732 RID: 34610 RVA: 0x003C0574 File Offset: 0x003BE774
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPUserProfileADImportUsageEntry);
			}
		}

		// Token: 0x1700284C RID: 10316
		// (get) Token: 0x06008733 RID: 34611 RVA: 0x003C0580 File Offset: 0x003BE780
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUserProfileADImportUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x1700284D RID: 10317
		// (get) Token: 0x06008734 RID: 34612 RVA: 0x003C0592 File Offset: 0x003BE792
		public static SPUserProfileADImportUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPUserProfileADImportUsageDefinition>();
			}
		}

		// Token: 0x06008735 RID: 34613 RVA: 0x003C0599 File Offset: 0x003BE799
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPUserProfileADImportUsageEntry(value);
		}

		// Token: 0x04004BF0 RID: 19440
		private const string ProviderName = "UserProfileADImport";

		// Token: 0x04004BF1 RID: 19441
		private List<SPColumnDefinition> m_Columns;
	}
}
