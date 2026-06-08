using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class NullAssemblyReferenceException : Exception
{
	private string reference;

	public string MissingReference => reference;

	public NullAssemblyReferenceException(string badReference)
	{
		reference = badReference;
	}
}
