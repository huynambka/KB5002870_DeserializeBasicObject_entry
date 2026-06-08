using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003376 RID: 13174
	internal class BackupPhysicalNameMatcher
	{
		// Token: 0x0601EE71 RID: 126577 RVA: 0x00AA5934 File Offset: 0x00AA3B34
		internal BackupPhysicalNameMatcher(string tempBaseName)
		{
			this.tempBase = tempBaseName;
		}

		// Token: 0x0601EE72 RID: 126578 RVA: 0x00AA5943 File Offset: 0x00AA3B43
		internal string Match(string oldName)
		{
			return this.tempBase + oldName.Substring(oldName.LastIndexOf(Path.DirectorySeparatorChar) + 1);
		}

		// Token: 0x04019634 RID: 103988
		private string tempBase;
	}
}
