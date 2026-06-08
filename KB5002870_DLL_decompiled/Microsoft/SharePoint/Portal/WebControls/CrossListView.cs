using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CrossListView : PlaceHolder
{
	private string m_Title;

	private bool? m_ShouldRenderTasks;

	private bool m_RenderTasks;

	private SPWeb m_web;

	private string m_AccountName;

	private string m_HideFileTypes;

	private bool m_IsMySiteViewer;

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	internal bool ShouldRenderTasks
	{
		get
		{
			if (!m_ShouldRenderTasks.HasValue)
			{
				m_ShouldRenderTasks = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ShowTasks") == "1";
			}
			return m_ShouldRenderTasks.Value;
		}
		set
		{
			m_ShouldRenderTasks = value;
		}
	}

	public bool RenderTasks
	{
		get
		{
			return m_RenderTasks;
		}
		set
		{
			m_RenderTasks = value;
		}
	}

	internal SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(Context);
			}
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	internal string AccountName
	{
		get
		{
			if (m_AccountName == null)
			{
				m_AccountName = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "AccountName");
				if (!string.IsNullOrEmpty(m_AccountName) && Web.Site.WebApplication.UseClaimsAuthentication && !SPClaimProviderManager.IsEncodedClaim(m_AccountName))
				{
					SPClaim val = SPActiveDirectoryClaimProvider.CreateUserClaim(m_AccountName);
					if (val != null)
					{
						m_AccountName = val.ToEncodedString();
					}
				}
			}
			return m_AccountName;
		}
		set
		{
			m_AccountName = value;
		}
	}

	public string HideFileTypes
	{
		get
		{
			return m_HideFileTypes;
		}
		set
		{
			m_HideFileTypes = value;
		}
	}

	internal bool IsMySiteViewer
	{
		get
		{
			return m_IsMySiteViewer;
		}
		set
		{
			m_IsMySiteViewer = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (!ShouldRenderTasks && RenderTasks)
		{
			Visible = false;
			return;
		}
		SPUser val = null;
		if (!string.IsNullOrEmpty(AccountName))
		{
			try
			{
				val = Web.SiteUsers[AccountName];
			}
			catch (SPException)
			{
			}
		}
		else
		{
			val = Web.CurrentUser;
		}
		if (val == null)
		{
			Visible = false;
			return;
		}
		AggregationWebPart val2;
		if (RenderTasks)
		{
			val2 = (AggregationWebPart)new UserTasksWebPart();
		}
		else
		{
			UserDocsWebPart val3 = new UserDocsWebPart();
			val3.HideFileTypes = m_HideFileTypes;
			if (IsMySiteViewer)
			{
				val3.QueryLastModifiedBy = true;
				val3.QueryCreatedBy = false;
				val3.QueryCheckedOutBy = false;
			}
			val2 = (AggregationWebPart)(object)val3;
		}
		val2.FramedPart = true;
		val2.UserId = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
		((Part)(object)val2).Title = Title;
		val2.Web = Web;
		if (!ShouldRenderTasks)
		{
			((Part)(object)val2).ChromeType = PartChromeType.None;
		}
		else
		{
			((Part)(object)val2).ChromeType = PartChromeType.TitleOnly;
		}
		Controls.Add(new LiteralControl("<tr><td>"));
		Controls.Add((Control)(object)val2);
		Controls.Add(new LiteralControl("</td></tr><tr><td><div class=\"ms-PartSpacingVertical\"></div></td></tr>"));
	}
}
