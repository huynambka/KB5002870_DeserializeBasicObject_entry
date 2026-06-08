using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ConsoleXmlFileNotFoundException : Exception
{
	private string filename;

	public string FileName => filename;

	public ConsoleXmlFileNotFoundException(string failedFilename)
	{
		filename = failedFilename;
	}
}
