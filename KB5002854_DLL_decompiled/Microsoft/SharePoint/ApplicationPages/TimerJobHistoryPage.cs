using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TimerJobHistoryPage : TimerJobsPage
{
	protected PlaceHolder PageSizePlaceHolder;

	protected DropDownList DdlPageSize;

	protected DetailsView DvJobHistory;

	protected TimerJobsControl JobHistory;

	private static TimerJobSelectionMode[] s_supportedModes = (TimerJobSelectionMode[])(object)new TimerJobSelectionMode[6]
	{
		default(TimerJobSelectionMode),
		(TimerJobSelectionMode)1,
		(TimerJobSelectionMode)2,
		(TimerJobSelectionMode)3,
		(TimerJobSelectionMode)4,
		(TimerJobSelectionMode)5
	};

	protected override TimerJobSelectionMode[] SupportedSelectionModes => s_supportedModes;

	private static string CookiePageSize
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				HttpCookie httpCookie = current.Request.Cookies["TimerJobHistoryPage"];
				if (httpCookie != null)
				{
					string text = httpCookie.Values["PageSize"];
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
			}
			return "100";
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			HttpCookie httpCookie = current.Response.Cookies["TimerJobHistoryPage"];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie("TimerJobHistoryPage");
				if (current.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				httpCookie.Expires = DateTime.Now.AddYears(1);
				SPUtility.MarkCookieAsShareable(httpCookie, true);
				current.Response.Cookies.Add(httpCookie);
			}
			httpCookie.Values["PageSize"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		DdlPageSize.SelectedIndexChanged += OnPageSizeChanged;
	}

	protected override void OnLoad(EventArgs e)
	{
		PageSizePlaceHolder.Visible = true;
		if (!Page.IsPostBack)
		{
			DdlPageSize.SelectedValue = CookiePageSize;
			JobHistory.PageSize = int.Parse(DdlPageSize.SelectedValue, NumberFormatInfo.InvariantInfo);
		}
		base.OnLoad(e);
	}

	protected void OnPageSizeChanged(object sender, EventArgs e)
	{
		CookiePageSize = DdlPageSize.SelectedValue;
		JobHistory.PageSize = int.Parse(DdlPageSize.SelectedValue, NumberFormatInfo.InvariantInfo);
	}
}
