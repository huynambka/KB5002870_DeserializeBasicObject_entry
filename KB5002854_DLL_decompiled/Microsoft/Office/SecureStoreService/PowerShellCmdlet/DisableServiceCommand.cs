using System;
using System.Management;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Disable", "SPSingleSignOn", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class DisableServiceCommand : SPCmdlet
{
	private string _serverName;

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string ServerName
	{
		get
		{
			return _serverName;
		}
		set
		{
			_serverName = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.GetResourceString("DisableSSOConfirm")))
		{
			((Cmdlet)this).WriteVerbose(Resources.GetResourceString("DisablingService"));
			ErrorRecord val = null;
			ManagementObject managementObject = Utility.GetManagementObject(_serverName, "root\\cimv2", "Win32_Service.Name='SSOSrv'");
			object obj = managementObject.InvokeMethod("StopService", null);
			val = ProcessReturnCode((uint)obj);
			if (val == null)
			{
				obj = managementObject.InvokeMethod("ChangeStartMode", new object[1] { "Disabled" });
				val = ProcessReturnCode((uint)obj);
			}
			if (val != null)
			{
				((SPCmdlet)this).ThrowTerminatingError(val.Exception, val.CategoryInfo.Category, val.TargetObject);
			}
			else
			{
				((Cmdlet)this).WriteVerbose(Resources.GetResourceString("Done"));
			}
		}
	}

	private static ErrorRecord ProcessReturnCode(uint returnCode)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		return (ErrorRecord)(returnCode switch
		{
			2u => (object)new ErrorRecord((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("AccessDeniedError")), string.Empty, (ErrorCategory)18, (object)null), 
			1u => (object)new ErrorRecord((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("NotSupportedError")), string.Empty, (ErrorCategory)0, (object)null), 
			9u => (object)new ErrorRecord((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("PathNotFoundError")), string.Empty, (ErrorCategory)13, (object)null), 
			15u => (object)new ErrorRecord((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("LogonFailure")), string.Empty, (ErrorCategory)25, (object)null), 
			7u => (object)new ErrorRecord((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("RequestTimeoutError")), string.Empty, (ErrorCategory)15, (object)null), 
			8u => (object)new ErrorRecord((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("UnknownFailure")), string.Empty, (ErrorCategory)0, (object)null), 
			_ => null, 
		});
	}
}
