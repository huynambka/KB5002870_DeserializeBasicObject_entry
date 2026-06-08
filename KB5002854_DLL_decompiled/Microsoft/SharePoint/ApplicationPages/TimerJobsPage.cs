using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TimerJobsPage : OperationsPage
{
	protected WebApplicationSelector WebApplicationSelector;

	protected ServiceSelector ServiceSelector;

	protected ServerSelector ServerSelector;

	protected JobDefinitionSelector JobDefinitionSelector;

	protected Menu MenuViewSelector;

	protected MenuTemplate MenuTemplateView;

	protected HtmlInputHidden HiddenCurrentView;

	private TimerJobSelectionMode? m_currentView = null;

	private static TimerJobSelectionMode[] s_selectionModes = (TimerJobSelectionMode[])(object)new TimerJobSelectionMode[5]
	{
		default(TimerJobSelectionMode),
		(TimerJobSelectionMode)1,
		(TimerJobSelectionMode)2,
		(TimerJobSelectionMode)3,
		(TimerJobSelectionMode)4
	};

	private static string[] s_removeQueryStringParameters = new string[6] { "HistoryId", "HistoryIndex", "HistoryPageForward", "PageIndex", "RunningIndex", "ScheduledIndex" };

	protected virtual TimerJobSelectionMode[] SupportedSelectionModes => s_selectionModes;

	public TimerJobSelectionMode CurrentView
	{
		get
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			if (!m_currentView.HasValue)
			{
				TimerJobSelectionMode? value = SPRequestParameterUtility.GetValue<TimerJobSelectionMode?>(base.Request, "View");
				if (value.HasValue)
				{
					m_currentView = value.Value;
				}
				else
				{
					TimerJobSelectionMode? val = (m_currentView = CookieCurrentMode);
					if (!val.HasValue)
					{
						m_currentView = (TimerJobSelectionMode)0;
					}
				}
				if (Array.IndexOf(SupportedSelectionModes, m_currentView.Value) == -1)
				{
					m_currentView = SupportedSelectionModes[0];
				}
				CookieCurrentMode = m_currentView;
			}
			return m_currentView.Value;
		}
	}

	private static TimerJobSelectionMode? CookieCurrentMode
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return null;
			}
			HttpCookie httpCookie = current.Request.Cookies["TimerJobsPage"];
			if (httpCookie != null)
			{
				return (TimerJobSelectionMode?)Enum.Parse(typeof(TimerJobSelectionMode), httpCookie.Values["CurrentMode"], ignoreCase: true);
			}
			return null;
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			HttpCookie httpCookie = current.Response.Cookies["TimerJobsPage"];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie("TimerJobsPage");
				if (current.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				httpCookie.Expires = DateTime.Now.AddYears(1);
				SPUtility.MarkCookieAsShareable(httpCookie, true);
				current.Response.Cookies.Add(httpCookie);
			}
			httpCookie.Values["CurrentMode"] = value.ToString();
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		((Control)(object)WebApplicationSelector).Visible = (int)CurrentView == 2;
		((Control)(object)ServiceSelector).Visible = (int)CurrentView == 1;
		((Control)(object)ServerSelector).Visible = (int)CurrentView == 3;
		((Control)(object)JobDefinitionSelector).Visible = (int)CurrentView == 4;
		base.Render(writer);
	}

	private void PopulateViewMenu()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected I4, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		TimerJobSelectionMode[] supportedSelectionModes = SupportedSelectionModes;
		foreach (TimerJobSelectionMode val in supportedSelectionModes)
		{
			MenuItemTemplate val2 = new MenuItemTemplate();
			val2.Text = GetViewModeName(val);
			val2.MenuGroupId = 100;
			val2.ClientOnClickNavigateUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(Context.Request.Path, "View", (int)val);
			val2.Sequence = (int)val;
			((Control)(object)MenuTemplateView).Controls.Add((Control)(object)val2);
		}
	}

	private string GetViewModeName(TimerJobSelectionMode mode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		return (int)mode switch
		{
			0 => AdminUtil.GetResource("ServiceRunningJobs_All"), 
			1 => SPResource.GetString("ServiceTypeName", new object[0]), 
			2 => SPResource.GetString("WebApplicationTypeName", new object[0]), 
			3 => SPResource.GetString("ServerTypeName", new object[0]), 
			4 => SPResource.GetString("JobDefinitionTypeName", new object[0]), 
			5 => AdminUtil.GetResource("JobHistory_FailedJobs"), 
			_ => string.Empty, 
		};
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		HiddenCurrentView.Value = ((int)CurrentView).ToString();
		PopulateViewMenu();
		MenuViewSelector.Text = GetViewModeName(CurrentView);
		((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).RemoveQueryStringParameters = s_removeQueryStringParameters;
		((ContextSelector<SPService>)(object)ServiceSelector).RemoveQueryStringParameters = s_removeQueryStringParameters;
		((ContextSelector<SPServer>)(object)ServerSelector).RemoveQueryStringParameters = s_removeQueryStringParameters;
		((ContextSelector<SPJobDefinition>)(object)JobDefinitionSelector).RemoveQueryStringParameters = s_removeQueryStringParameters;
	}

	internal static string LocalizeJobStatus(SPRunningJobStatus status)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		string result = string.Empty;
		switch ((int)status)
		{
		case 1:
			result = AdminUtil.GetResource("TimerRunJobStatus_Initialized");
			break;
		case 2:
			result = AdminUtil.GetResource("TimerRunJobStatus_Succeeded");
			break;
		case 3:
			result = AdminUtil.GetResource("TimerRunJobStatus_Failed");
			break;
		case 4:
			result = AdminUtil.GetResource("TimerRunJobStatus_Retry");
			break;
		case 5:
			result = AdminUtil.GetResource("TimerRunJobStatus_Aborted");
			break;
		case 6:
			result = AdminUtil.GetResource("TimerRunJobStatus_Pausing");
			break;
		case 7:
			result = AdminUtil.GetResource("TimerRunJobStatus_Paused");
			break;
		}
		return result;
	}
}
