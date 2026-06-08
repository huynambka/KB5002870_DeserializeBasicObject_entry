using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BCE RID: 3022
	[Guid("48479192-8275-4843-84B9-F938C82F8740")]
	[Obsolete("Rating usage collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRatingUsageDefinition : SPUsageProvider
	{
		// Token: 0x06008093 RID: 32915 RVA: 0x003A1CFF File Offset: 0x0039FEFF
		public SPRatingUsageDefinition()
		{
		}

		// Token: 0x06008094 RID: 32916 RVA: 0x003A1D07 File Offset: 0x0039FF07
		public SPRatingUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x170025BB RID: 9659
		// (get) Token: 0x06008095 RID: 32917 RVA: 0x003A1D17 File Offset: 0x0039FF17
		public override string TableName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170025BC RID: 9660
		// (get) Token: 0x06008096 RID: 32918 RVA: 0x003A1D1E File Offset: 0x0039FF1E
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170025BD RID: 9661
		// (get) Token: 0x06008097 RID: 32919 RVA: 0x003A1D21 File Offset: 0x0039FF21
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170025BE RID: 9662
		// (get) Token: 0x06008098 RID: 32920 RVA: 0x003A1D28 File Offset: 0x0039FF28
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPRatingUsageEntry);
			}
		}

		// Token: 0x170025BF RID: 9663
		// (get) Token: 0x06008099 RID: 32921 RVA: 0x003A1D34 File Offset: 0x0039FF34
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170025C0 RID: 9664
		// (get) Token: 0x0600809A RID: 32922 RVA: 0x003A1D37 File Offset: 0x0039FF37
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPRatingUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170025C1 RID: 9665
		// (get) Token: 0x0600809B RID: 32923 RVA: 0x003A1D49 File Offset: 0x0039FF49
		public static SPRatingUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPRatingUsageDefinition>();
			}
		}

		// Token: 0x0600809C RID: 32924 RVA: 0x003A1D50 File Offset: 0x0039FF50
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x0600809D RID: 32925 RVA: 0x003A1D54 File Offset: 0x0039FF54
		public override object[] ParseLogFileEntry(string line)
		{
			string[] array = line.Split(new char[] { '\t' });
			object[] array2 = new object[SPUsageEntry.CommonColumnCount + 8];
			object[] array3 = base.ParseLogFileCommonEntry(array);
			array3.CopyTo(array2, 0);
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.DeserializeBase64String(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = base.TryGetDateTime(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<bool>(array[commonColumnCount++], new SPUsageProvider.TryParse<bool>(bool.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<byte>(array[commonColumnCount++], new SPUsageProvider.TryParse<byte>(byte.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			return array2;
		}

		// Token: 0x0600809E RID: 32926 RVA: 0x003A1F76 File Offset: 0x003A0176
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPRatingUsageEntry(value);
		}
	}
}
