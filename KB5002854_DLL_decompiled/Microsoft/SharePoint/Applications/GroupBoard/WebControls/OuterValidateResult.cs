using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OuterValidateResult
{
	private string m_errorMessage;

	private bool m_valid;

	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			m_errorMessage = value;
		}
	}

	public bool IsValid
	{
		get
		{
			return m_valid;
		}
		set
		{
			m_valid = value;
		}
	}

	public static OuterValidateResult Success => new OuterValidateResult(isValid: true, string.Empty);

	public OuterValidateResult(bool isValid, string errorMsg)
	{
		ErrorMessage = errorMsg;
		IsValid = isValid;
	}

	public static OuterValidateResult Fail(string errorMsg)
	{
		return new OuterValidateResult(isValid: false, errorMsg);
	}
}
