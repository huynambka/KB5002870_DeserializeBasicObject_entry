using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class BackupTreeDisplay : IBackupRestoreTreeFormatter
{
	internal const int HiddenDepth = 3;

	private const string HiddenRow = " style=\"display: None\"";

	internal static int PIXEL_WIDTH = 25;

	private bool m_IsBackup;

	private string m_Select;

	private string m_CollapseImageUrl;

	private string m_CollapseAltMessage;

	private string m_ExpandImageUrl;

	private string m_ExpandAltMessage;

	private Dictionary<string, int> m_ObjectGroups = new Dictionary<string, int>();

	public string BlankImageUrl => AdminPageNames.BlankImage;

	public string CollapseImageUrl
	{
		get
		{
			return m_CollapseImageUrl;
		}
		set
		{
			if (SPUrlUtility.IsProtocolAllowed(value))
			{
				m_CollapseImageUrl = SPHttpUtility.NoEncode(value);
			}
			else
			{
				m_CollapseImageUrl = BlankImageUrl;
			}
		}
	}

	public string CollapseAltMessage
	{
		get
		{
			if (string.IsNullOrEmpty(m_CollapseAltMessage))
			{
				return string.Empty;
			}
			return m_CollapseAltMessage;
		}
		set
		{
			m_CollapseAltMessage = value;
		}
	}

	public string ExpandImageUrl
	{
		get
		{
			return m_ExpandImageUrl;
		}
		set
		{
			if (SPUrlUtility.IsProtocolAllowed(value))
			{
				m_ExpandImageUrl = SPHttpUtility.NoEncode(value);
			}
			else
			{
				m_ExpandImageUrl = BlankImageUrl;
			}
		}
	}

	public string ExpandAltMessage
	{
		get
		{
			if (string.IsNullOrEmpty(m_ExpandAltMessage))
			{
				return string.Empty;
			}
			return m_ExpandAltMessage;
		}
		set
		{
			m_ExpandAltMessage = value;
		}
	}

	public string BackupSelect
	{
		get
		{
			return m_Select;
		}
		set
		{
			m_Select = value;
		}
	}

	protected Dictionary<string, int> ObjectGroups => m_ObjectGroups;

	public BackupTreeDisplay()
	{
		m_IsBackup = true;
	}

	internal string GetHiddenRow(int depth)
	{
		if (depth <= 3)
		{
			return string.Empty;
		}
		return " style=\"display: None\"";
	}

	public virtual string PreObject(SPBackupRestoreObject obj, int depth)
	{
		if (obj == null || obj.Information == null || obj.IBackupRestore == null || obj.Children == null)
		{
			throw new ArgumentNullException("obj");
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(obj.Information.ObjectGroup))
		{
			if (ObjectGroups.ContainsKey(obj.Information.ObjectGroup))
			{
				return string.Empty;
			}
			ObjectGroups.Add(obj.Information.ObjectGroup, 0);
			flag = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag2 = (!m_IsBackup || obj.CanBackup) && (m_IsBackup || obj.CanRestore);
		if (flag)
		{
			flag2 = false;
		}
		stringBuilder.AppendFormat("<tr{0}><td class=\"ms-sectionline\" colspan=\"5\">", GetHiddenRow(depth));
		stringBuilder.AppendFormat("<img src=\"{0}\" height=\"1\"  width=\"1\" alt=\"\" />", SPHttpUtility.NoEncode(BlankImageUrl));
		stringBuilder.Append("</td></tr>");
		string fullPath = obj.FullPath;
		stringBuilder.AppendFormat("<tr id=\"BR{0}\"{1}><td>", SPHttpUtility.HtmlEncode(fullPath), GetHiddenRow(depth));
		IBackupRestore iBackupRestore = obj.IBackupRestore;
		IBackupRestoreConfiguration val = (IBackupRestoreConfiguration)(object)((iBackupRestore is IBackupRestoreConfiguration) ? iBackupRestore : null);
		bool flag3 = false;
		if (val != null && val.CanBackupRestoreAsConfiguration)
		{
			flag3 = true;
		}
		if (flag2 && (!obj.Information.IsBackup || obj.IBackupRestore.CanSelectForBackup) && (obj.Information.IsBackup || obj.IBackupRestore.CanSelectForRestore))
		{
			stringBuilder.Append("<input type=\"checkbox\" name=\"backupselect\"");
			stringBuilder.Append(" onclick=\"HighlightRows('BR" + SPHttpUtility.EcmaScriptStringLiteralEncode(fullPath) + "')\"");
			stringBuilder.Append(" id=\"" + SPHttpUtility.HtmlEncode(fullPath) + "\"");
			stringBuilder.Append(" value=\"" + SPHttpUtility.HtmlEncode(fullPath) + "\" />");
			stringBuilder.AppendFormat("<input name=\"CO{0}\" type=\"hidden\" value=\"{1}\" />", SPHttpUtility.HtmlEncode(fullPath), XmlConvert.ToString(flag3));
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-descriptiontext\" nowrap=\"nowrap\">");
		stringBuilder.Append("<img src=\"" + SPHttpUtility.NoEncode(BlankImageUrl) + "\" height=\"1\"  width=\"" + SPHttpUtility.NoEncode((object)(depth * PIXEL_WIDTH - PIXEL_WIDTH)) + "\" alt=\"\" />");
		return stringBuilder.ToString();
	}

	public string PreChildren(SPBackupRestoreObject obj, int depth)
	{
		if (depth == 0)
		{
			ObjectGroups.Clear();
		}
		return string.Empty;
	}

	public virtual string Object(SPBackupRestoreObject obj, int depth)
	{
		if (obj == null || obj.Information == null || obj.IBackupRestore == null || obj.Children == null)
		{
			throw new ArgumentNullException("obj");
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(obj.Information.ObjectGroup))
		{
			if (ObjectGroups.ContainsKey(obj.Information.ObjectGroup) && ObjectGroups[obj.Information.ObjectGroup] > 0)
			{
				return string.Empty;
			}
			ObjectGroups[obj.Information.ObjectGroup] = depth;
			flag = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (obj.IsRoot)
		{
			stringBuilder.AppendFormat("<input type=\"hidden\" id=\"root\" name=\"{0}\" />", SPHttpUtility.HtmlEncode(obj.Name));
		}
		bool flag2 = (!m_IsBackup || obj.CanBackup) && (m_IsBackup || obj.CanRestore);
		if (obj.Children.Count != 0)
		{
			string fullPath = obj.FullPath;
			stringBuilder.Append("<a href=\"javascript:;\" border=\"0px\" ");
			stringBuilder.AppendFormat("title=\"{0}\" ", (depth >= 3) ? SPHttpUtility.HtmlEncode(ExpandAltMessage) : SPHttpUtility.HtmlEncode(CollapseAltMessage));
			stringBuilder.Append("onclick=\"ShowHideRow('" + SPHttpUtility.EcmaScriptStringLiteralEncode(fullPath) + "')\">");
			stringBuilder.AppendFormat("<img src=\"{0}\"  border=\"0px\" ", (depth >= 3) ? SPHttpUtility.NoEncode(ExpandImageUrl) : SPHttpUtility.NoEncode(CollapseImageUrl));
			stringBuilder.Append("id=\"IMG" + SPHttpUtility.HtmlEncode(fullPath) + "\" ");
			stringBuilder.AppendFormat("alt=\"{0}\"", (depth >= 3) ? SPHttpUtility.HtmlEncode(ExpandAltMessage) : SPHttpUtility.HtmlEncode(CollapseAltMessage));
			stringBuilder.Append(" /></a> ");
		}
		if (!flag2)
		{
			stringBuilder.AppendFormat("<font color=\"gray\">");
		}
		bool flag3 = (obj.Information.IsBackup && !obj.IBackupRestore.CanSelectForBackup) || (!obj.Information.IsBackup && !obj.IBackupRestore.CanSelectForRestore);
		if (!flag3)
		{
			stringBuilder.AppendFormat("<label for=\"{0}\">", SPHttpUtility.HtmlEncode(obj.FullPath));
		}
		if (flag)
		{
			stringBuilder.AppendFormat("[{0}]", SPHttpUtility.HtmlEncode(obj.Information.ObjectGroup));
		}
		else if (obj.IBackupRestore is SPWebApplication)
		{
			stringBuilder.AppendFormat("<a href=\"javascript:;\" onclick=\"javascript:commonShowModalDialog('/_admin/SelectSite.aspx?Mode=NonRedirected&View=List&AllowAdministrationWebApplication=true&WebApplicationId={0}','resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : 640pt; dialogHeight : 400pt;');\">{1}</a>", obj.Id, SPHttpUtility.HtmlEncode(obj.Name));
		}
		else
		{
			stringBuilder.Append(SPHttpUtility.HtmlEncode(obj.Name));
		}
		if (!flag3)
		{
			stringBuilder.Append("</label>");
		}
		if (!flag2)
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
			stringBuilder.Append(SPHttpUtility.HtmlEncode(GetObjectType(obj)));
		}
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td class=\"ms-descriptiontext\">");
		if (flag)
		{
			stringBuilder.Append(SPHttpUtility.NoEncode(SPResource.GetString("BackupObjectGroupDescription", new object[0])));
		}
		else if (obj.Information != null)
		{
			string parameter = obj.Information.GetParameter("SPDescription");
			if (!string.IsNullOrEmpty(parameter))
			{
				stringBuilder.Append(SPHttpUtility.HtmlEncode(parameter));
			}
		}
		return stringBuilder.ToString();
	}

	internal static string GetObjectType(SPBackupRestoreObject obj)
	{
		string parameter = obj.Information.GetParameter("SPTypeName");
		if (!string.IsNullOrEmpty(parameter))
		{
			return parameter;
		}
		IBackupRestore iBackupRestore = obj.IBackupRestore;
		SPPersistedObject val = (SPPersistedObject)(object)((iBackupRestore is SPPersistedObject) ? iBackupRestore : null);
		if (val != (SPPersistedObject)null)
		{
			return val.TypeName;
		}
		return ((object)obj.IBackupRestore).GetType().Name;
	}

	public string PostObject(SPBackupRestoreObject obj, int depth)
	{
		return "</td></tr>\n";
	}

	public string PostChildren(SPBackupRestoreObject obj, int depth)
	{
		ArrayList arrayList = new ArrayList();
		foreach (string key2 in ObjectGroups.Keys)
		{
			if (ObjectGroups[key2] == depth + 1)
			{
				arrayList.Add(key2);
			}
		}
		foreach (string item in arrayList)
		{
			ObjectGroups.Remove(item);
		}
		return string.Empty;
	}
}
