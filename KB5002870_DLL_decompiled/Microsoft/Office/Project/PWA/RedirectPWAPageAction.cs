using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RedirectPWAPageAction : ICallbackAction
{
	private string _RedirectUrl;

	private string _ExitScript;

	private bool _IsWebpartPage;

	public string RedirectUrl
	{
		get
		{
			return _RedirectUrl;
		}
		set
		{
			_RedirectUrl = value;
		}
	}

	public string ExitScript
	{
		get
		{
			return _ExitScript;
		}
		set
		{
			_ExitScript = value;
		}
	}

	public bool IsWebpartPage
	{
		get
		{
			return _IsWebpartPage;
		}
		set
		{
			_IsWebpartPage = value;
		}
	}

	public RedirectPWAPageAction(string redirectUrl)
	{
		_RedirectUrl = redirectUrl;
		_ExitScript = string.Empty;
		_IsWebpartPage = false;
	}

	public string GetScript()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0};\nwindow.location = unescape(\"{1}\");", new object[2]
		{
			_ExitScript,
			PJUtility.PJEscape(_IsWebpartPage ? PJContext.Current.GetWebPartPageUrl(_RedirectUrl) : PJContext.Current.GetPWAPageUrl(_RedirectUrl))
		});
	}
}
