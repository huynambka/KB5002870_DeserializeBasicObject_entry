using System;
using System.Management.Automation;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Add", "SPServerScaleOutDatabase", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletAddScaleOutDatabase : SPCmdlet
{
	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string DatabaseName { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public string DatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public string DatabaseFailoverServer { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNull]
	public PSCredential DatabaseCredentials { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter DeferUpgradeActions { get; set; }

	protected override void InternalValidate()
	{
		SPServiceApplication val = ServiceApplication.Read();
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseServiceApplicationNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		else
		{
			SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = val as SPScaleOutDatabaseServiceApplicationBase;
			if ((SPPersistedObject)(object)sPScaleOutDatabaseServiceApplicationBase == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseServiceApplication")), (ErrorCategory)5, (object)ServiceApplication);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		if (string.IsNullOrEmpty(DatabaseServer))
		{
			DatabaseServer = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = ServiceApplication.Read() as SPScaleOutDatabaseServiceApplicationBase;
		SPDatabase val = null;
		string text = null;
		string text2 = null;
		if (DatabaseCredentials != null)
		{
			text = (DatabaseCredentials.UserName.Contains("@") ? DatabaseCredentials.UserName : DatabaseCredentials.GetNetworkCredential().UserName);
			text2 = GetPlainPasswordString(DatabaseCredentials);
		}
		SPDatabaseParameters parameters = SPDatabaseParameters.CreateParameters(DatabaseName, DatabaseServer, text, text2, DatabaseFailoverServer, (SPDatabaseParameterOptions)0);
		SwitchParameter deferUpgradeActions = DeferUpgradeActions;
		val = (SPDatabase)(object)sPScaleOutDatabaseServiceApplicationBase.AddDatabase(parameters, ((SwitchParameter)(ref deferUpgradeActions)).ToBool());
		((Cmdlet)this).WriteObject((object)val);
	}

	internal static string GetPlainPasswordString(PSCredential credentials)
	{
		if (credentials.Password == null)
		{
			return null;
		}
		IntPtr intPtr = Marshal.SecureStringToBSTR(credentials.Password);
		string result = Marshal.PtrToStringBSTR(intPtr);
		Marshal.ZeroFreeBSTR(intPtr);
		return result;
	}
}
