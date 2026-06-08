using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020FD RID: 8445
	internal sealed class SPSiteBackupMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x17006373 RID: 25459
		// (get) Token: 0x06014BBA RID: 84922 RVA: 0x007FFCDF File Offset: 0x007FDEDF
		public string Name
		{
			get
			{
				return "Site Backup Monitor";
			}
		}

		// Token: 0x17006374 RID: 25460
		// (get) Token: 0x06014BBB RID: 84923 RVA: 0x007FFCE6 File Offset: 0x007FDEE6
		public object Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006375 RID: 25461
		// (get) Token: 0x06014BBC RID: 84924 RVA: 0x007FFCE9 File Offset: 0x007FDEE9
		public string Description
		{
			get
			{
				return "Record performance data related to site backup";
			}
		}

		// Token: 0x17006376 RID: 25462
		// (get) Token: 0x06014BBD RID: 84925 RVA: 0x007FFCF0 File Offset: 0x007FDEF0
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014BBE RID: 84926 RVA: 0x007FFCF3 File Offset: 0x007FDEF3
		public SPSiteBackupMonitor()
		{
			this.BackupSchemaNames = new List<string>();
		}

		// Token: 0x06014BBF RID: 84927 RVA: 0x007FFD06 File Offset: 0x007FDF06
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06014BC0 RID: 84928 RVA: 0x007FFD08 File Offset: 0x007FDF08
		public string RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x17006377 RID: 25463
		// (get) Token: 0x06014BC1 RID: 84929 RVA: 0x007FFD0F File Offset: 0x007FDF0F
		// (set) Token: 0x06014BC2 RID: 84930 RVA: 0x007FFD17 File Offset: 0x007FDF17
		public long SiteBackupTimeMs { get; set; }

		// Token: 0x17006378 RID: 25464
		// (get) Token: 0x06014BC3 RID: 84931 RVA: 0x007FFD20 File Offset: 0x007FDF20
		// (set) Token: 0x06014BC4 RID: 84932 RVA: 0x007FFD28 File Offset: 0x007FDF28
		public long SiteBackupSqlQueryCount { get; set; }

		// Token: 0x17006379 RID: 25465
		// (get) Token: 0x06014BC5 RID: 84933 RVA: 0x007FFD31 File Offset: 0x007FDF31
		// (set) Token: 0x06014BC6 RID: 84934 RVA: 0x007FFD39 File Offset: 0x007FDF39
		public long RowBackupTimeMs { get; set; }

		// Token: 0x1700637A RID: 25466
		// (get) Token: 0x06014BC7 RID: 84935 RVA: 0x007FFD42 File Offset: 0x007FDF42
		// (set) Token: 0x06014BC8 RID: 84936 RVA: 0x007FFD4A File Offset: 0x007FDF4A
		public long TotalRowCount { get; set; }

		// Token: 0x1700637B RID: 25467
		// (get) Token: 0x06014BC9 RID: 84937 RVA: 0x007FFD53 File Offset: 0x007FDF53
		// (set) Token: 0x06014BCA RID: 84938 RVA: 0x007FFD5B File Offset: 0x007FDF5B
		public int TotalTableCount { get; set; }

		// Token: 0x1700637C RID: 25468
		// (get) Token: 0x06014BCB RID: 84939 RVA: 0x007FFD64 File Offset: 0x007FDF64
		// (set) Token: 0x06014BCC RID: 84940 RVA: 0x007FFD6C File Offset: 0x007FDF6C
		public long StreamBackupTimeMs { get; set; }

		// Token: 0x1700637D RID: 25469
		// (get) Token: 0x06014BCD RID: 84941 RVA: 0x007FFD75 File Offset: 0x007FDF75
		// (set) Token: 0x06014BCE RID: 84942 RVA: 0x007FFD7D File Offset: 0x007FDF7D
		public long TotalStreamCount { get; set; }

		// Token: 0x1700637E RID: 25470
		// (get) Token: 0x06014BCF RID: 84943 RVA: 0x007FFD86 File Offset: 0x007FDF86
		// (set) Token: 0x06014BD0 RID: 84944 RVA: 0x007FFD8E File Offset: 0x007FDF8E
		public long NullAbsIdStreamCount { get; set; }

		// Token: 0x1700637F RID: 25471
		// (get) Token: 0x06014BD1 RID: 84945 RVA: 0x007FFD97 File Offset: 0x007FDF97
		// (set) Token: 0x06014BD2 RID: 84946 RVA: 0x007FFD9F File Offset: 0x007FDF9F
		public List<string> BackupSchemaNames { get; set; }

		// Token: 0x17006380 RID: 25472
		// (get) Token: 0x06014BD3 RID: 84947 RVA: 0x007FFDA8 File Offset: 0x007FDFA8
		internal IList<string> UpdatableBackupSchemaNames
		{
			get
			{
				return this.BackupSchemaNames;
			}
		}
	}
}
