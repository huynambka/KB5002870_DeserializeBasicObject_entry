using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ExternalDataWrapper
{
	private string unattendedServiceAccountApplicationID;

	public string UnattendedServiceAccountApplicationID => unattendedServiceAccountApplicationID;

	public ExternalDataWrapper(string targetApplicationId)
	{
		unattendedServiceAccountApplicationID = targetApplicationId;
	}
}
