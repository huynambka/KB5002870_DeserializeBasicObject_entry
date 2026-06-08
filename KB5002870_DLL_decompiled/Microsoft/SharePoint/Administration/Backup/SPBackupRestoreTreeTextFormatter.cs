using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreTreeTextFormatter : IBackupRestoreTreeFormatter
{
	private bool m_ExpandObjectGroups;

	private Dictionary<string, bool> ObjectGroups = new Dictionary<string, bool>();

	public SPBackupRestoreTreeTextFormatter()
		: this(expandObjectGroups: false)
	{
	}

	public SPBackupRestoreTreeTextFormatter(bool expandObjectGroups)
	{
		m_ExpandObjectGroups = expandObjectGroups;
	}

	public static void AppendSpaces(StringBuilder buffer, int length)
	{
		for (int i = 0; i < length; i++)
		{
			buffer.Append("    ");
		}
	}

	public string Object(SPBackupRestoreObject obj, int depth)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (!m_ExpandObjectGroups && !string.IsNullOrEmpty(obj.Information.ObjectGroup))
		{
			if (ObjectGroups.ContainsKey(obj.Information.ObjectGroup) && ObjectGroups[obj.Information.ObjectGroup])
			{
				return string.Empty;
			}
			ObjectGroups[obj.Information.ObjectGroup] = true;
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

	public string PreObject(SPBackupRestoreObject obj, int depth)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!m_ExpandObjectGroups && !string.IsNullOrEmpty(obj.Information.ObjectGroup))
		{
			if (ObjectGroups.ContainsKey(obj.Information.ObjectGroup))
			{
				return string.Empty;
			}
			ObjectGroups.Add(obj.Information.ObjectGroup, value: false);
		}
		AppendSpaces(stringBuilder, depth);
		return stringBuilder.ToString();
	}

	public string PreChildren(SPBackupRestoreObject obj, int depth)
	{
		ObjectGroups.Clear();
		return string.Empty;
	}

	public string PostObject(SPBackupRestoreObject obj, int depth)
	{
		return string.Empty;
	}

	public string PostChildren(SPBackupRestoreObject obj, int depth)
	{
		return string.Empty;
	}
}
