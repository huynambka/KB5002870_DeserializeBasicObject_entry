using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BCC RID: 3020
	[Obsolete("Query usage collection is no longer necessary for the new analytics platform.")]
	[Guid("AF82E8A4-4FF9-4d63-8A43-BD3FF93E2802")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPQueryUsageDefinition : SPUsageProvider
	{
		// Token: 0x06008051 RID: 32849 RVA: 0x003A12AF File Offset: 0x0039F4AF
		public SPQueryUsageDefinition()
		{
		}

		// Token: 0x06008052 RID: 32850 RVA: 0x003A12B7 File Offset: 0x0039F4B7
		public SPQueryUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x1700259B RID: 9627
		// (get) Token: 0x06008053 RID: 32851 RVA: 0x003A12C7 File Offset: 0x0039F4C7
		public override string TableName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700259C RID: 9628
		// (get) Token: 0x06008054 RID: 32852 RVA: 0x003A12CE File Offset: 0x0039F4CE
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700259D RID: 9629
		// (get) Token: 0x06008055 RID: 32853 RVA: 0x003A12D1 File Offset: 0x0039F4D1
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700259E RID: 9630
		// (get) Token: 0x06008056 RID: 32854 RVA: 0x003A12D8 File Offset: 0x0039F4D8
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPQueryUsageEntry);
			}
		}

		// Token: 0x1700259F RID: 9631
		// (get) Token: 0x06008057 RID: 32855 RVA: 0x003A12E4 File Offset: 0x0039F4E4
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170025A0 RID: 9632
		// (get) Token: 0x06008058 RID: 32856 RVA: 0x003A12E7 File Offset: 0x0039F4E7
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPQueryUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170025A1 RID: 9633
		// (get) Token: 0x06008059 RID: 32857 RVA: 0x003A12F9 File Offset: 0x0039F4F9
		public static SPQueryUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPQueryUsageDefinition>();
			}
		}

		// Token: 0x0600805A RID: 32858 RVA: 0x003A1300 File Offset: 0x0039F500
		public override void Update()
		{
			if (this.Enabled)
			{
				SPClickthroughUsageDefinition local = SPClickthroughUsageDefinition.Local;
				if (null == local)
				{
					throw new InvalidOperationException("Failed to enable Clickthrough Usage Definition");
				}
				local.Enabled = true;
				local.Update();
			}
			else
			{
				SPClickthroughUsageDefinition local2 = SPClickthroughUsageDefinition.Local;
				if (null == local2)
				{
					throw new InvalidOperationException("Failed to disable Clickthrough Usage Definition");
				}
				local2.Enabled = false;
				local2.Update();
			}
			base.Update();
		}

		// Token: 0x0600805B RID: 32859 RVA: 0x003A136B File Offset: 0x0039F56B
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x0600805C RID: 32860 RVA: 0x003A1370 File Offset: 0x0039F570
		public override object[] ParseLogFileEntry(string line)
		{
			string[] array = line.Split(new char[] { '\t' });
			object[] array2 = new object[SPUsageEntry.CommonColumnCount + 8];
			object[] array3 = base.ParseLogFileCommonEntry(array);
			array3.CopyTo(array2, 0);
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.DeserializeBase64String(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<bool>(array[commonColumnCount++], new SPUsageProvider.TryParse<bool>(bool.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = base.TryGetDateTime(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<byte>(array[commonColumnCount++], new SPUsageProvider.TryParse<byte>(byte.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
			array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			return array2;
		}

		// Token: 0x0600805D RID: 32861 RVA: 0x003A15C1 File Offset: 0x0039F7C1
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPQueryUsageEntry(value);
		}
	}
}
