using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("54ab0f21-bdf6-4fdb-b217-bf8e6070c343")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueueDatabase : Microsoft.Office.ConversionServices.Service.QueueDatabase
{
	public QueueDatabase()
	{
	}

	internal QueueDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
	}
}
