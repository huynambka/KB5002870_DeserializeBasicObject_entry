using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridError
{
	private string _badval;

	private string _errmsg;

	public string BadValue => _badval;

	public string ErrMsg => PJUtility.FormatString(_errmsg, _badval);

	public XmlGridError(string badval, string errmsg)
	{
		_badval = badval;
		_errmsg = errmsg;
	}
}
