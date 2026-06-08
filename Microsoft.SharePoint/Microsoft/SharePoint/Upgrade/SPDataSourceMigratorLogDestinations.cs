using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003370 RID: 13168
	internal class SPDataSourceMigratorLogDestinations
	{
		// Token: 0x0601EE42 RID: 126530 RVA: 0x00AA527C File Offset: 0x00AA347C
		internal SPDataSourceMigratorLogDestinations()
		{
			this.toConsole = false;
			this.toFile = null;
			this.toFile = null;
			this.toULS = true;
			this.toSPLog = null;
		}

		// Token: 0x17009FC0 RID: 40896
		// (get) Token: 0x0601EE43 RID: 126531 RVA: 0x00AA52A7 File Offset: 0x00AA34A7
		// (set) Token: 0x0601EE44 RID: 126532 RVA: 0x00AA52AF File Offset: 0x00AA34AF
		internal bool ToConsole
		{
			get
			{
				return this.toConsole;
			}
			set
			{
				this.toConsole = value;
			}
		}

		// Token: 0x17009FC1 RID: 40897
		// (get) Token: 0x0601EE45 RID: 126533 RVA: 0x00AA52B8 File Offset: 0x00AA34B8
		// (set) Token: 0x0601EE46 RID: 126534 RVA: 0x00AA52C0 File Offset: 0x00AA34C0
		internal string ToFile
		{
			get
			{
				return this.toFile;
			}
			set
			{
				this.toFile = value;
			}
		}

		// Token: 0x17009FC2 RID: 40898
		// (get) Token: 0x0601EE47 RID: 126535 RVA: 0x00AA52C9 File Offset: 0x00AA34C9
		// (set) Token: 0x0601EE48 RID: 126536 RVA: 0x00AA52D1 File Offset: 0x00AA34D1
		internal bool ToULS
		{
			get
			{
				return this.toULS;
			}
			set
			{
				this.toULS = value;
			}
		}

		// Token: 0x17009FC3 RID: 40899
		// (get) Token: 0x0601EE49 RID: 126537 RVA: 0x00AA52DA File Offset: 0x00AA34DA
		// (set) Token: 0x0601EE4A RID: 126538 RVA: 0x00AA52E2 File Offset: 0x00AA34E2
		internal SPLog ToSPLog
		{
			get
			{
				return this.toSPLog;
			}
			set
			{
				this.toSPLog = value;
			}
		}

		// Token: 0x04019621 RID: 103969
		private bool toConsole;

		// Token: 0x04019622 RID: 103970
		private string toFile;

		// Token: 0x04019623 RID: 103971
		private bool toULS;

		// Token: 0x04019624 RID: 103972
		private SPLog toSPLog;

		// Token: 0x04019625 RID: 103973
		internal static string DefaultLogFile = Path.GetTempPath() + "SPDataSourceMigratorLog.log";
	}
}
