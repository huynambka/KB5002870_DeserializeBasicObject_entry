using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Get", "SPAccessServicesDatabaseServerGroupMapping", SupportsShouldProcess = true)]
internal sealed class GetSPAccessServicesDatabaseServerGroupMapping : SPGetCmdletBase<PackageSourceMapping>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	protected override IEnumerable<PackageSourceMapping> RetrieveDataObjects()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		try
		{
			SPServiceContext val = ServiceContext.Resolve();
			if ((SPServiceContext)null == val)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
				return null;
			}
			List<PackageSourceMapping> list = new List<PackageSourceMapping>();
			SPServiceContextScope val2 = new SPServiceContextScope(val);
			try
			{
				AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.Local;
				foreach (PackageSource value in Enum.GetValues(typeof(PackageSource)))
				{
					if (value != PackageSource.InvalidSource)
					{
						Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup sourceDatabaseGroupMapping = local.GetSourceDatabaseGroupMapping(value);
						list.Add(new PackageSourceMapping(value, new AccessServicesDatabaseServerGroup(val, sourceDatabaseGroupMapping)));
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return list;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1640141u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
	}
}
