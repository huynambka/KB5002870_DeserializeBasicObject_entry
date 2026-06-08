using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PJWebMasterPage : MasterPage
{
	protected Literal idPageBrowserTitle;

	protected Literal idPageTitle;

	protected Literal idPageDescription;

	protected ErrorInfo idPageErrorInfo;

	protected HtmlContainerControl idPageQuickLaunchContainer;

	public HtmlContainerControl PageQuickLaunchContainer => idPageQuickLaunchContainer;

	public string PageTitle
	{
		get
		{
			if (idPageTitle != null)
			{
				return SPHttpUtility.HtmlDecode(idPageTitle.Text);
			}
			return string.Empty;
		}
		set
		{
			if (idPageTitle != null && !string.IsNullOrWhiteSpace(value))
			{
				idPageTitle.Text = SPHttpUtility.HtmlEncode(value);
				if (idPageBrowserTitle != null)
				{
					idPageBrowserTitle.Text = idPageTitle.Text;
				}
			}
		}
	}

	public string PageBrowserTitle
	{
		get
		{
			if (idPageBrowserTitle != null)
			{
				return SPHttpUtility.HtmlDecode(idPageBrowserTitle.Text);
			}
			return string.Empty;
		}
		set
		{
			if (idPageBrowserTitle != null && !string.IsNullOrWhiteSpace(value))
			{
				idPageBrowserTitle.Text = SPHttpUtility.HtmlEncode(value);
			}
		}
	}

	public ErrorInfo PageErrorInfo => idPageErrorInfo;

	public string PageDescription
	{
		get
		{
			if (idPageDescription != null)
			{
				return SPHttpUtility.HtmlDecode(idPageDescription.Text);
			}
			return string.Empty;
		}
		set
		{
			if (idPageDescription != null && !string.IsNullOrEmpty(value))
			{
				idPageDescription.Text = SPHttpUtility.HtmlEncode(value);
			}
		}
	}

	public void OverrideError(PSErrorID errorid, string errmsg)
	{
		if (idPageErrorInfo != null)
		{
			idPageErrorInfo.OverrideErrorText(errorid, errmsg);
		}
	}

	public void SetErrorHeader(string errheader)
	{
		if (idPageErrorInfo != null)
		{
			idPageErrorInfo.Header = errheader;
		}
	}

	public void AddPageError(PSErrorInfo err)
	{
		if (idPageErrorInfo != null)
		{
			idPageErrorInfo.AddError(err);
		}
	}

	public void AddPageError(PSClientError err)
	{
		if (idPageErrorInfo != null)
		{
			idPageErrorInfo.AddError(err);
		}
	}

	public void AddPageError(string errmsg)
	{
		if (idPageErrorInfo != null)
		{
			idPageErrorInfo.AddError(errmsg);
		}
	}

	public void SetAllowDuplicateErrors(bool allowDuplicates)
	{
		if (idPageErrorInfo != null)
		{
			idPageErrorInfo.AllowDuplicateErrors = allowDuplicates;
		}
	}
}
