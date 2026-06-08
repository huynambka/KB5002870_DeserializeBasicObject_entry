using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C9D RID: 3229
	internal class SPBackupRestoreTreeTextFormatter : IBackupRestoreTreeFormatter
	{
		// Token: 0x06008A64 RID: 35428 RVA: 0x003D3B68 File Offset: 0x003D1D68
		public SPBackupRestoreTreeTextFormatter()
			: this(false)
		{
		}

		// Token: 0x06008A65 RID: 35429 RVA: 0x003D3B71 File Offset: 0x003D1D71
		public SPBackupRestoreTreeTextFormatter(bool expandObjectGroups)
		{
			this.m_ExpandObjectGroups = expandObjectGroups;
		}

		// Token: 0x06008A66 RID: 35430 RVA: 0x003D3B8C File Offset: 0x003D1D8C
		public static void AppendSpaces(StringBuilder buffer, int length)
		{
			for (int i = 0; i < length; i++)
			{
				buffer.Append("    ");
			}
		}

		// Token: 0x06008A67 RID: 35431 RVA: 0x003D3BB4 File Offset: 0x003D1DB4
		public string Object(SPBackupRestoreObject obj, int depth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (!this.m_ExpandObjectGroups && !string.IsNullOrEmpty(obj.Information.ObjectGroup))
			{
				if (this.ObjectGroups.ContainsKey(obj.Information.ObjectGroup) && this.ObjectGroups[obj.Information.ObjectGroup])
				{
					return string.Empty;
				}
				this.ObjectGroups[obj.Information.ObjectGroup] = true;
				flag = true;
			}
			if (!obj.CanBackup || !obj.CanRestore)
			{
				stringBuilder.Append("*");
			}
			if (flag || (obj.Information.IsBackup && !obj.IBackupRestore.CanSelectForBackup) || (!obj.Information.IsBackup && !obj.IBackupRestore.CanSelectForRestore))
			{
				stringBuilder.Append("[");
			}
			if (flag)
			{
				stringBuilder.Append(obj.Information.ObjectGroup);
			}
			else
			{
				stringBuilder.Append(obj.Name);
			}
			if (flag || (obj.Information.IsBackup && !obj.IBackupRestore.CanSelectForBackup) || (!obj.Information.IsBackup && !obj.IBackupRestore.CanSelectForRestore))
			{
				stringBuilder.Append("]");
			}
			stringBuilder.Append(SPBackupRestore.TreeSeparator);
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06008A68 RID: 35432 RVA: 0x003D3D18 File Offset: 0x003D1F18
		public string PreObject(SPBackupRestoreObject obj, int depth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.m_ExpandObjectGroups && !string.IsNullOrEmpty(obj.Information.ObjectGroup))
			{
				if (this.ObjectGroups.ContainsKey(obj.Information.ObjectGroup))
				{
					return string.Empty;
				}
				this.ObjectGroups.Add(obj.Information.ObjectGroup, false);
			}
			SPBackupRestoreTreeTextFormatter.AppendSpaces(stringBuilder, depth);
			return stringBuilder.ToString();
		}

		// Token: 0x06008A69 RID: 35433 RVA: 0x003D3D87 File Offset: 0x003D1F87
		public string PreChildren(SPBackupRestoreObject obj, int depth)
		{
			this.ObjectGroups.Clear();
			return string.Empty;
		}

		// Token: 0x06008A6A RID: 35434 RVA: 0x003D3D99 File Offset: 0x003D1F99
		public string PostObject(SPBackupRestoreObject obj, int depth)
		{
			return string.Empty;
		}

		// Token: 0x06008A6B RID: 35435 RVA: 0x003D3DA0 File Offset: 0x003D1FA0
		public string PostChildren(SPBackupRestoreObject obj, int depth)
		{
			return string.Empty;
		}

		// Token: 0x04004DE9 RID: 19945
		private bool m_ExpandObjectGroups;

		// Token: 0x04004DEA RID: 19946
		private Dictionary<string, bool> ObjectGroups = new Dictionary<string, bool>();
	}
}
