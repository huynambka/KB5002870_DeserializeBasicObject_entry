using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPInvalidPropertyException : SPException
{
	private string m_PropertyName;

	public string PropertyName => m_PropertyName;

	internal SPInvalidPropertyException(string strMessage, string strPropertyName)
		: base(strMessage)
	{
		m_PropertyName = strPropertyName;
	}
}
