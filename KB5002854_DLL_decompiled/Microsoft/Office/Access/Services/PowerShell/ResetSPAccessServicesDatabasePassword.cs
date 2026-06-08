using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Access.Services.OM;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Reset", "SPAccessServicesDatabasePassword", SupportsShouldProcess = true, DefaultParameterSetName = "ResetAllApps")]
internal sealed class ResetSPAccessServicesDatabasePassword : SPSetCmdletBase<AccessServicesDatabase>
{
	private const string ResetAllAppsParameterSetName = "ResetAllApps";

	private const string ResetSingleAppParameterSetName = "ResetSingleApp";

	[Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "ResetSingleApp")]
	public AccessServicesDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "ResetAllApps")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "ResetSingleApp")]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	protected override void UpdateDataObject()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		SPServiceContext val = ServiceContext.Resolve();
		if (val == (SPServiceContext)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		switch (((PSCmdlet)this).ParameterSetName)
		{
		case "ResetAllApps":
		{
			SharePointHelperMethods.AppOperation operation = delegate(SafeSPWeb web, RequestApplication requestApplication)
			{
				Application application = new Application(requestApplication);
				UpdatePassword(application);
			};
			SharePointHelperMethods.ErrorHandler errorHandler = delegate(Exception exception, string errorObject)
			{
				((SPCmdlet)this).WriteError(exception, (ErrorCategory)7, (object)errorObject);
			};
			SharePointHelperMethods.ExecuteForAllApps(operation, errorHandler);
			break;
		}
		case "ResetSingleApp":
		{
			SPServiceContextScope val2 = new SPServiceContextScope(val);
			try
			{
				AccessServicesDatabase accessServicesDatabase = ((SPCmdletPipeBind<AccessServicesDatabase>)Database).Read();
				if (accessServicesDatabase == null)
				{
					((SPCmdlet)this).SkipProcessCurrentRecord();
					break;
				}
				using (new RequestCache())
				{
					UpdatePassword(accessServicesDatabase.Application);
					break;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		}
	}

	private void UpdatePassword(Application application)
	{
		string text = StringManager.GetString(StringManager.StringId.Powershell_ResetSPAccessServicesDatabasePassword_UpdatingPasswordProgress, application.Url);
		((SPCmdlet)this).WriteProgress(text, StringManager.GetString(StringManager.StringId.Powershell_ResetSPAccessServicesDatabasePassword_UpdatingPasswordStatusUpdating));
		application.ResetPassword();
		((SPCmdlet)this).WriteProgress(text, StringManager.GetString(StringManager.StringId.Powershell_ResetSPAccessServicesDatabasePassword_UpdatingPasswordStatusUpdated));
	}
}
