using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.Security;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AdminCheck : Control
{
	private UserProfileApplicationAdminRights m_upaAdminRequiredRights;

	private bool m_fRequireAllRights = true;

	private bool m_fFederationCheckOnly;

	private bool m_fErrorIfFederated = true;

	private string m_strCallBack = string.Empty;

	public string RequiredRight
	{
		set
		{
			_SetRightsByParsingOrSeparatedStringArray(value);
		}
	}

	public bool RequireAllRights
	{
		get
		{
			return m_fRequireAllRights;
		}
		set
		{
			m_fRequireAllRights = value;
		}
	}

	[Obsolete("This property is obsolete.")]
	public bool FederationCheckOnly
	{
		get
		{
			return m_fFederationCheckOnly;
		}
		set
		{
			m_fFederationCheckOnly = value;
		}
	}

	[Obsolete("This property is obsolete.")]
	public bool ErrorIfFederated
	{
		get
		{
			return m_fErrorIfFederated;
		}
		set
		{
			m_fErrorIfFederated = value;
		}
	}

	[Obsolete("This property is obsolete.")]
	public string CallBack
	{
		get
		{
			return m_strCallBack;
		}
		set
		{
			m_strCallBack = value;
		}
	}

	public static void RedirectToAccessDeniedPage()
	{
		SPUtility.Redirect(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "AccessDenied.aspx"), (SPRedirectFlags)65, HttpContext.Current);
	}

	[Obsolete("This method is obsolete.")]
	public static void RedirectToAccessDeniedFederationPage()
	{
		SPUtility.Redirect(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SiteAdminPageWithSubWeb, "SiteOperationRefuse.aspx"), (SPRedirectFlags)65, HttpContext.Current);
	}

	protected override void OnInit(EventArgs e)
	{
		ULS.SendTraceTag(930116214u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, GetType().ToString() + "! Current user is: " + WindowsIdentity.GetCurrent().Name);
		if (m_strCallBack.Length > 0)
		{
			Page.GetType().BaseType.InvokeMember(m_strCallBack, BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, Page, new object[1] { this }, CultureInfo.CurrentCulture);
		}
		if (m_fFederationCheckOnly)
		{
			throw new NotSupportedException("Invalid federation check.");
		}
		try
		{
			CheckAdminRights(m_upaAdminRequiredRights, RequireAllRights);
		}
		catch (AccessDeniedException)
		{
			RedirectToAccessDeniedPage();
		}
		catch (InvalidMaskException)
		{
			RedirectToAccessDeniedPage();
		}
		catch (SiteIsFederatedException)
		{
			if (m_fErrorIfFederated)
			{
				RedirectToAccessDeniedFederationPage();
			}
		}
		catch (Exception)
		{
			RedirectToAccessDeniedPage();
		}
		base.OnInit(e);
	}

	private static void CheckAdminRights(UserProfileApplicationAdminRights adminRights, bool requireAllRights)
	{
		if (adminRights == UserProfileApplicationAdminRights.None)
		{
			return;
		}
		if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
		{
			if (!ProfileAdminPage.CurrentApplication.CheckAdministrationAccess(adminRights, requireAllRights))
			{
				throw new UnauthorizedAccessException();
			}
		}
		else if (!ProfileAdminPage.CurrentApplicationProxy.CheckAdministrationAccess(adminRights, requireAllRights))
		{
			throw new UnauthorizedAccessException();
		}
	}

	private string[] _ParseToStringArray(string inputStr)
	{
		char[] separator = new char[1] { '|' };
		if (string.IsNullOrEmpty(inputStr))
		{
			return null;
		}
		string[] array = inputStr.Trim().Split(separator);
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = array[i].Trim();
			if (array[i].Equals("ManagePeople", StringComparison.OrdinalIgnoreCase))
			{
				array[i] = "ManageProfiles";
			}
		}
		return array;
	}

	private void _SetRightsByParsingOrSeparatedStringArray(string OrSeparatedRights)
	{
		try
		{
			m_upaAdminRequiredRights = UserProfileApplicationAdminRights.None;
			string[] array = _ParseToStringArray(OrSeparatedRights);
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				m_upaAdminRequiredRights |= (UserProfileApplicationAdminRights)Enum.Parse(typeof(UserProfileApplicationAdminRights), array[i], ignoreCase: true);
			}
		}
		catch (Exception)
		{
			m_upaAdminRequiredRights = UserProfileApplicationAdminRights.All;
		}
	}
}
