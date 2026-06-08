using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003375 RID: 13173
	internal class DBFile
	{
		// Token: 0x0601EE70 RID: 126576 RVA: 0x00AA5911 File Offset: 0x00AA3B11
		internal DBFile(string logicalFileName, string physicalFileName, BackupPhysicalNameMatcher matcher)
		{
			this.logicalName = logicalFileName;
			this.physicalName = physicalFileName;
			this.newPhysicalName = matcher.Match(physicalFileName);
		}

		// Token: 0x04019631 RID: 103985
		internal string logicalName;

		// Token: 0x04019632 RID: 103986
		internal string physicalName;

		// Token: 0x04019633 RID: 103987
		internal string newPhysicalName;
	}
}
