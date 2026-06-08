using System;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class StatusTreeDisplay : IBackupRestoreTreeFormatter
{
	private bool m_IsBackup;

	private SPWeb m_Web;

	public SPWeb Web
	{
		get
		{
			return m_Web;
		}
		set
		{
			m_Web = value;
		}
	}

	public StatusTreeDisplay(SPWeb web, bool isBackup)
	{
		m_Web = web;
		m_IsBackup = isBackup;
	}

	public string PreObject(SPBackupRestoreObject obj, int depth)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("  <tr><td class=\"ms-sectionline\" colspan=\"4\">");
		stringBuilder.Append("<img src=\"" + SPHttpUtility.NoEncode(AdminPageNames.BlankImage) + "\" height=\"1\"  width=\"1\" alt=\"\" />");
		stringBuilder.Append("</td></tr>\n");
		stringBuilder.Append("  <tr>");
		stringBuilder.Append("<td style=\"padding:6px\" class=\"ms-descriptiontext\" valign=\"top\">");
		stringBuilder.Append("<img src=\"" + SPHttpUtility.NoEncode(AdminPageNames.BlankImage) + "\" height=\"1\"  width=\"" + SPHttpUtility.NoEncode((object)(depth * BackupTreeDisplay.PIXEL_WIDTH - BackupTreeDisplay.PIXEL_WIDTH)) + "\" alt=\"\" />");
		return stringBuilder.ToString();
	}

	public string PreChildren(SPBackupRestoreObject obj, int depth)
	{
		return string.Empty;
	}

	public string Object(SPBackupRestoreObject obj, int depth)
	{
		if (obj == null || obj.Information == null || obj.IBackupRestore == null || obj.Children == null)
		{
			throw new ArgumentNullException("obj");
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = (!m_IsBackup || obj.CanBackup) && (m_IsBackup || obj.CanRestore);
		if (!flag)
		{
			stringBuilder.Append("<font color=\"gray\">");
		}
		stringBuilder.Append(SPHttpUtility.HtmlEncode(obj.DisplayName));
		if (flag)
		{
			stringBuilder.Append("</font>");
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td style=\"padding:6px\" class=\"ms-descriptiontext\" valign=\"top\">");
		if (!flag)
		{
			stringBuilder.Append("<font color=\"gray\">");
		}
		stringBuilder.Append(SPHttpUtility.HtmlEncode(obj.Information.CurrentProgress));
		stringBuilder.Append("%");
		if (!flag)
		{
			stringBuilder.Append("</font>");
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td style=\"padding:6px\" class=\"ms-descriptiontext\" valign=\"top\" nowrap=\"nowrap\">");
		if (!flag)
		{
			stringBuilder.Append("<font color=\"gray\">");
		}
		stringBuilder.Append(SPHttpUtility.NoEncode(SPUtility.FormatDate(Web, obj.Information.LastUpdate, (SPDateFormat)0)));
		if (!flag)
		{
			stringBuilder.Append("</font>");
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td style=\"padding:6px\" class=\"ms-descriptiontext\" valign=\"top\">");
		if (obj.Information.IsFailure)
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(obj.Information.FailureMessage));
		}
		return stringBuilder.ToString();
	}

	public string PostObject(SPBackupRestoreObject obj, int depth)
	{
		return "</td></tr>\n";
	}

	public string PostChildren(SPBackupRestoreObject obj, int depth)
	{
		return string.Empty;
	}
}
