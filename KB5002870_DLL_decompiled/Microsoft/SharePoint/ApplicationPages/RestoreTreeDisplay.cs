using System;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class RestoreTreeDisplay : BackupTreeDisplay
{
	public override string PreObject(SPBackupRestoreObject obj, int depth)
	{
		if (obj == null || obj.Information == null || obj.IBackupRestore == null)
		{
			throw new ArgumentNullException("obj");
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(obj.Information.ObjectGroup))
		{
			if (base.ObjectGroups.ContainsKey(obj.Information.ObjectGroup))
			{
				return string.Empty;
			}
			base.ObjectGroups.Add(obj.Information.ObjectGroup, 0);
			flag = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string fullPath = obj.FullPath;
		stringBuilder.AppendFormat("<tr{0}><td class=\"ms-sectionline\" colspan=\"5\">", GetHiddenRow(depth));
		stringBuilder.AppendFormat("<img src=\"{0}\" height=\"1\"  width=\"1\" alt=\"\" />", SPHttpUtility.NoEncode(base.BlankImageUrl));
		stringBuilder.Append("</td></tr>");
		stringBuilder.AppendFormat("<tr id=\"BR{0}\"{1}><td>", SPHttpUtility.HtmlEncode(fullPath), GetHiddenRow(depth));
		IBackupRestore iBackupRestore = obj.IBackupRestore;
		IBackupRestoreConfiguration val = (IBackupRestoreConfiguration)(object)((iBackupRestore is IBackupRestoreConfiguration) ? iBackupRestore : null);
		bool flag2 = false;
		if (val != null && val.CanBackupRestoreAsConfiguration)
		{
			flag2 = true;
		}
		if (obj.CanRestore && !flag && (!obj.Information.IsBackup || obj.IBackupRestore.CanSelectForBackup) && (obj.Information.IsBackup || obj.IBackupRestore.CanSelectForRestore))
		{
			stringBuilder.Append("<input type=\"checkbox\" name=\"backupselect\"");
			stringBuilder.Append(" id=\"BR" + SPHttpUtility.HtmlEncode(fullPath) + "\"");
			stringBuilder.Append(" onclick=\"HighlightRows('BR" + SPHttpUtility.EcmaScriptStringLiteralEncode(fullPath) + "')\"");
			stringBuilder.Append(" value=\"" + SPHttpUtility.HtmlEncode(fullPath) + "\" />");
			stringBuilder.AppendFormat("<input name=\"CO{0}\" type=\"hidden\" value=\"{1}\"/>", SPHttpUtility.HtmlEncode(fullPath), XmlConvert.ToString(flag2));
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-descriptiontext\" nowrap=\"nowrap\">");
		stringBuilder.Append("<img src=\"" + SPHttpUtility.NoEncode(base.BlankImageUrl) + "\" height=\"1\"  width=\"" + SPHttpUtility.NoEncode((object)(depth * BackupTreeDisplay.PIXEL_WIDTH - BackupTreeDisplay.PIXEL_WIDTH)) + "\" alt=\"\" />");
		return stringBuilder.ToString();
	}

	public override string Object(SPBackupRestoreObject obj, int depth)
	{
		if (obj == null || obj.Information == null || obj.IBackupRestore == null || obj.Children == null)
		{
			throw new ArgumentNullException("obj");
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(obj.Information.ObjectGroup))
		{
			if (base.ObjectGroups.ContainsKey(obj.Information.ObjectGroup) && base.ObjectGroups[obj.Information.ObjectGroup] > 0)
			{
				return string.Empty;
			}
			base.ObjectGroups[obj.Information.ObjectGroup] = depth;
			flag = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (obj.IsRoot)
		{
			stringBuilder.AppendFormat("<input type=\"hidden\" id=\"root\" name=\"{0}\" />", SPHttpUtility.HtmlEncode(obj.Name));
		}
		if (obj.Children.Count != 0)
		{
			string fullPath = obj.FullPath;
			stringBuilder.Append("<a href=\"javascript:;\" border=\"0px\" ");
			stringBuilder.AppendFormat("title=\"{0}\" ", (depth >= 3) ? SPHttpUtility.HtmlEncode(base.ExpandAltMessage) : SPHttpUtility.HtmlEncode(base.CollapseAltMessage));
			stringBuilder.Append("onclick=\"ShowHideRow('" + SPHttpUtility.EcmaScriptStringLiteralEncode(fullPath) + "')\">");
			stringBuilder.AppendFormat("<img src=\"{0}\"  border=\"0px\" ", (depth >= 3) ? SPHttpUtility.NoEncode(base.ExpandImageUrl) : SPHttpUtility.NoEncode(base.CollapseImageUrl));
			stringBuilder.Append("id=\"IMG" + SPHttpUtility.HtmlEncode(fullPath) + "\" ");
			stringBuilder.AppendFormat("alt=\"{0}\"", (depth >= 3) ? SPHttpUtility.HtmlEncode(base.ExpandAltMessage) : SPHttpUtility.HtmlEncode(base.CollapseAltMessage));
			stringBuilder.Append(" /></a> ");
		}
		if (!obj.CanRestore)
		{
			stringBuilder.Append("<font color=\"gray\">");
		}
		bool flag2 = !flag || ((!obj.Information.IsBackup || obj.IBackupRestore.CanSelectForBackup) && (obj.Information.IsBackup || obj.IBackupRestore.CanSelectForRestore));
		if (flag2)
		{
			stringBuilder.AppendFormat("<label for=\"{0}\">", SPHttpUtility.HtmlEncode(obj.FullPath));
		}
		if (flag)
		{
			stringBuilder.AppendFormat("[{0}]", SPHttpUtility.HtmlEncode(obj.Information.ObjectGroup));
		}
		else
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(obj.Name));
		}
		if (flag2)
		{
			stringBuilder.Append("</label>");
		}
		if (!obj.CanRestore)
		{
			stringBuilder.Append("</font>");
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-descriptiontext\">");
		if (flag)
		{
			stringBuilder.Append(SPHttpUtility.NoEncode(SPResource.GetString("BackupObjectGroupType", new object[0])));
		}
		else
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(BackupTreeDisplay.GetObjectType(obj)));
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-descriptiontext\">");
		if (obj.Information != null && obj.Information.IsFailure)
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(obj.Information.FailureMessage));
		}
		stringBuilder.Append("</td></tr>\n");
		return stringBuilder.ToString();
	}
}
