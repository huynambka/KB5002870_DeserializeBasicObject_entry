using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseSchemaVersionList : Control
{
	private SPDatabase m_database;

	public SPDatabase Database
	{
		get
		{
			return m_database;
		}
		set
		{
			m_database = value;
		}
	}

	internal static string Status(SPDatabase database, bool bNeedsUpgrade, bool bChildrenNeedsUpgrade, TriState tIsBackwardsCompatible)
	{
		if (SPManager.FindActiveSessionByObject(database) != null || database.Status == SPObjectStatus.Upgrading)
		{
			return string.Format(CultureInfo.InvariantCulture, "<a id=\"upgstatus_{0}\" href=\"UpgradeStatus.aspx\">{1}</a>", new object[2]
			{
				database.Name,
				SPResource.GetString("DatabaseStatusUpgradeInProcess")
			});
		}
		if (tIsBackwardsCompatible == TriState.NA)
		{
			return SPResource.GetString("DatabaseStatusUpgradeNotSupported");
		}
		if (bNeedsUpgrade)
		{
			if (tIsBackwardsCompatible == TriState.True)
			{
				return SPResource.GetString("DatabaseStatusUpgradeCompatible");
			}
			return SPResource.GetString("DatabaseStatusUpgradeIncompatible");
		}
		if (bChildrenNeedsUpgrade)
		{
			return SPResource.GetString("DatabaseStatusPartiallyUpgraded");
		}
		return SPResource.GetString("DatabaseStatusNoAction");
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!(Database != null))
		{
			return;
		}
		bool flag = false;
		SPManager instance = SPManager.Instance;
		List<Type> list = new List<Type>();
		List<Version> list2 = new List<Version>();
		List<Version> list3 = new List<Version>();
		try
		{
			instance.GetObjectSchemaVersions(Database, list, list2, list3);
		}
		catch (SqlException)
		{
			flag = true;
		}
		List<string> list4 = new List<string>();
		if (flag)
		{
			list4.Add(SPResource.GetString("DatabaseNotResponding"));
		}
		else if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list4.Add(SPResource.GetString("SequenceSchemaVersion", list[i].ToString(), (list2[i] == null) ? string.Empty : list2[i].ToString(), list3[i].ToString()));
			}
		}
		else
		{
			list4.Add(SPResource.GetString("SequenceNoSchemaVersion"));
		}
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		if (list4 != null)
		{
			foreach (string item in list4)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write(item);
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}
		output.RenderEndTag();
	}
}
