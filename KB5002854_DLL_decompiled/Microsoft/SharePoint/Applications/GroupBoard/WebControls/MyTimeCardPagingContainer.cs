using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyTimeCardPagingContainer : WebControl, INamingContainer
{
	private string imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/";

	private string m_absPath;

	private TimeCardContext m_tcContext;

	private bool m_bRTL;

	private SPRegionalSettings m_regionalSettings;

	public string PrevImage => imageUrl + (m_bRTL ? "prevbuttonrtl.gif" : "prevbutton.gif");

	public string NextImage => imageUrl + (m_bRTL ? "nextbuttonrtl.gif" : "nextbutton.gif");

	public string PrevURL => m_absPath + "?" + m_tcContext.PrevMonthQuery;

	public string NextURL => m_absPath + "?" + m_tcContext.NextMonthQuery;

	public bool PrevMonthVisible => new DateTime(1601, 1, 1).AddMonths(-1) < m_tcContext.PrevMonth;

	public bool NextMonthVisible => new DateTime(8900, 12, 31).AddMonths(1) > m_tcContext.NextMonth;

	public SPRegionalSettings RegionalSettings
	{
		get
		{
			if (m_regionalSettings == null)
			{
				m_regionalSettings = GroupBoardUtility.ContextRegionalSettings();
			}
			return m_regionalSettings;
		}
		set
		{
			m_regionalSettings = value;
		}
	}

	public string HeaderMonth
	{
		get
		{
			DateTime queryDate = m_tcContext.QueryDate();
			SPRegionalSettings regionalSettings = RegionalSettings;
			return GroupBoardUtility.FormatedMonthYear(queryDate, regionalSettings);
		}
	}

	internal MyTimeCardPagingContainer(string absPath, TimeCardContext ctx)
	{
		m_absPath = absPath;
		m_tcContext = ctx;
		m_bRTL = IsRightToLeft();
	}

	private static bool IsRightToLeft()
	{
		return SPContext.Current.RegionalSettings?.IsRightToLeft ?? false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		DataBind();
	}
}
