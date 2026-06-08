using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPMobileGroupBoardEventListDateRangeContainer : MobileControl, INamingContainer
{
	private string m_StartDateStr = string.Empty;

	private string m_StartTimeStr = string.Empty;

	private string m_EndDateStr = string.Empty;

	private string m_EndTimeStr = string.Empty;

	public virtual string StartDateStr
	{
		get
		{
			return m_StartDateStr;
		}
		set
		{
			m_StartDateStr = value;
		}
	}

	public virtual string StartTimeStr
	{
		get
		{
			return m_StartTimeStr;
		}
		set
		{
			m_StartTimeStr = value;
		}
	}

	public virtual string EndDateStr
	{
		get
		{
			return m_EndDateStr;
		}
		set
		{
			m_EndDateStr = value;
		}
	}

	public virtual string EndTimeStr
	{
		get
		{
			return m_EndTimeStr;
		}
		set
		{
			m_EndTimeStr = value;
		}
	}

	public abstract string FormatString { get; }

	public abstract string Text { get; }
}
