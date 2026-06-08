using System;
using System.IO;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Export", "SPAccessServicesDatabase")]
internal sealed class ExportSPAccessServicesDatabase : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNullOrEmpty]
	public string DatabaseName { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNullOrEmpty]
	public Guid ServerReferenceId { get; set; }

	protected override void InternalProcessRecord()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ULS.SendTraceTag(4289348u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportSPAccessServicesDatabase: DatabaseName='{0}'; ServerReferenceId='{1}'. Start.", DatabaseName, ServerReferenceId);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			SPServiceContextScope val = new SPServiceContextScope(context);
			try
			{
				using (new RequestCache())
				{
					using MemoryStream memoryStream = new MemoryStream();
					IDatabaseServerConfiguration serverConfiguration = new DatabaseServerConfiguration(ServerReferenceId);
					IDatabaseConfiguration databaseConfiguration = new DatabaseConfiguration(serverConfiguration, DatabaseName, 0);
					DacManager dacManager = new DacManager(databaseConfiguration);
					dacManager.ExportBacpac(memoryStream);
					((SPCmdlet)this).WriteResult((object)memoryStream.ToArray());
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4289349u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
		ULS.SendTraceTag(4289350u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportSPAccessServicesDatabase: DatabaseName='{0}'; ServerReferenceId='{1}'. End.", DatabaseName, ServerReferenceId);
	}
}
