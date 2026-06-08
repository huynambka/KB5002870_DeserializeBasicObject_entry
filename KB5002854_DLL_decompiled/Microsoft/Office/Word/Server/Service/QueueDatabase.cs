using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("0BE87AF8-A4F6-4750-8FFD-1DBA11C7CC63")]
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
