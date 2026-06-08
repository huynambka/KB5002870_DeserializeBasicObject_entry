using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListPage : LayoutsPageBase
{
	protected SPWeb Web;

	private SPList m_list;

	protected SPList List
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (m_list == null)
			{
				throw new SPException(GetLocString("ListPage_InvalidURL"));
			}
			return m_list;
		}
		set
		{
			m_list = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		Web = SPContext.Current.Web;
		List = SPContext.Current.List;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (List != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
		}
	}

	protected static string SimpleNameFromItem(SPListItem item)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		string text = item.Name;
		if ((int)item.ParentList.BaseType == 1)
		{
			text = Path.GetFileNameWithoutExtension(text);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("NoTitle", new object[0]);
		}
		return text;
	}

	protected string GetLocString(string strName)
	{
		return (string)((TemplateControl)this).GetGlobalResourceObject("dlc", strName);
	}
}
