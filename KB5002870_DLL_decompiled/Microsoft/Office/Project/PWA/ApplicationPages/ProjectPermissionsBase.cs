using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ProjectPermissionsBase : PJWebPage
{
	public enum EditMode
	{
		Create = 1,
		Modify,
		Delete
	}

	protected const string VALUE = "VALUE";

	protected const string NAME = "NAME";

	protected const string GROUP_NAME_PREFIX = "*";

	protected const string USER_NAME_PREFIX = "";

	protected const string PROJECT_UID_QS = "ProjectUID";

	protected Guid? _projectUID;

	protected HtmlInputHidden _hiddenProjectUID;

	protected HtmlInputHidden _hiddenReturnLocation;

	protected SecurityGroupsDataSet _securityGroupsDS;

	protected List<Guid> _groups = new List<Guid>();

	private static string _PageTitleToken;

	protected static string PageTitleToken
	{
		get
		{
			return _PageTitleToken;
		}
		set
		{
			_PageTitleToken = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (string.IsNullOrEmpty(PageTitleToken))
		{
			throw new Exception("PageTitleToken is null");
		}
		if (((Control)(object)this).Page is PJBasePage page && _projectUID.HasValue)
		{
			SetPageTitle(page, PageTitleToken);
		}
		else
		{
			ThrowInvalidFormDataSPException();
		}
		base.OnPreRender(e);
	}

	protected static void ThrowInvalidFormDataSPException()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_INVALID_FORM_DATA"));
	}

	protected static Guid? GetProjectUIDFromRequest(HttpRequest request)
	{
		return GetProjectUIDFromRequest(request, "ProjectUID");
	}

	protected static Guid? GetProjectUIDFromRequest(HttpRequest request, string propertyName)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		Guid? guid = null;
		string empty = string.Empty;
		empty = ((!(request.HttpMethod.ToUpper() == "POST")) ? PJUtility.GetQS(request, propertyName) : PJUtility.GetForm(request, propertyName));
		if (!string.IsNullOrEmpty(empty))
		{
			try
			{
				guid = new Guid(empty);
			}
			catch (FormatException)
			{
			}
			catch (ArgumentNullException)
			{
			}
		}
		return (guid == Guid.Empty) ? ((Guid?)null) : guid;
	}

	protected static byte GetReturnLocationFromRequest(HttpRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		byte result = 0;
		string empty = string.Empty;
		empty = ((!(request.HttpMethod.ToUpper(CultureInfo.InvariantCulture) == "POST")) ? PJUtility.GetQS(request, "ret") : PJUtility.GetForm(request, "_hiddenReturnLocation"));
		if (!string.IsNullOrEmpty(empty))
		{
			byte.TryParse(empty, out result);
		}
		return result;
	}

	protected void ProcessError(string header, PSClientError psError)
	{
		if (header != null)
		{
			SetPageErrorHeader(header);
		}
		if (psError.HasErrors)
		{
			AddPageError(psError);
			PSErrorInfo[] allErrors = psError.GetAllErrors();
			for (int i = 0; i < allErrors.Length; i++)
			{
			}
		}
	}

	protected void SetPageTitle(PJBasePage page, string titleToken)
	{
		string text = null;
		try
		{
			text = base.PjContext.PSI.PWAWebService.ProjectGetProjectNameFromProjectUid(_projectUID.Value, DataStoreEnum.PublishedStore);
		}
		catch (Exception)
		{
			text = null;
		}
		if (text != null)
		{
			page.PageTitle = PJUtility.FormatString(PJUtility.GetLocalizedString(titleToken), text);
			page.LockPageProperties();
		}
	}
}
