using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("Set", "SPContentDeploymentPath", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletSetContentDeploymentPath : SPSetCmdletBase<ContentDeploymentPath>
{
	private const string AuthenticationTypeWindows = "NTLM";

	private const string AuthenticationTypeBasic = "Basic";

	private ContentDeploymentPath path;

	private bool needToUpdateAuthentication;

	private string authenticationType;

	private bool needToUpdatePathAccount;

	private string pathUserId;

	private string pathPassWord;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPContentDeploymentPathPipeBind Identity
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPContentDeploymentPathPipeBind>("Identity");
		}
		set
		{
			((SPCmdlet)this).SetProp("Identity", (object)value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
	public string Name
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Name");
		}
		set
		{
			((SPCmdlet)this).SetProp("Name", (object)value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
	public string Description
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Description");
		}
		set
		{
			((SPCmdlet)this).SetProp("Description", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public Uri DestinationCentralAdministrationURL
	{
		get
		{
			return ((SPCmdlet)this).GetProp<Uri>("DestinationCentralAdministrationURL");
		}
		set
		{
			((SPCmdlet)this).SetProp("DestinationCentralAdministrationURL", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public PathAuthenticationOption Authentication
	{
		get
		{
			return ((SPCmdlet)this).GetPropV<PathAuthenticationOption>("Authentication");
		}
		set
		{
			((SPCmdlet)this).SetProp("Authentication", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public PSCredential PathAccount
	{
		get
		{
			return ((SPCmdlet)this).GetProp<PSCredential>("PathAccount");
		}
		set
		{
			((SPCmdlet)this).SetProp("PathAccount", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DeployUserNamesEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("DeployUserNamesEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("DeployUserNamesEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SPIncludeSecurity DeploySecurityInformation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetPropV<SPIncludeSecurity>("DeploySecurityInformation");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("DeploySecurityInformation", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter EventReceiversEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("EventReceiversEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("EventReceiversEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter CompressionEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("CompressionEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("CompressionEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter PathEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("PathEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("PathEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public TemporaryFilesOption KeepTemporaryFilesOptions
	{
		get
		{
			return ((SPCmdlet)this).GetPropV<TemporaryFilesOption>("KeepTemporaryFilesOptions");
		}
		set
		{
			((SPCmdlet)this).SetProp("KeepTemporaryFilesOptions", (object)value);
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		CommonUtilities.ConfirmNotNull(Identity, "Identity");
		path = ((SPCmdletPipeBind<ContentDeploymentPath>)Identity).Read();
		validateAuthentication();
	}

	private void validateAuthentication()
	{
		needToUpdateAuthentication = false;
		needToUpdatePathAccount = false;
		if (((SPCmdlet)this).Fields.Contains("Authentication"))
		{
			if (Authentication != PathAuthenticationOption.Basic && Authentication != PathAuthenticationOption.Windows)
			{
				throw new ArgumentException(Resources.GetString("CmdletParameterAuthenticationErrorMessage"));
			}
			needToUpdateAuthentication = true;
			if (Authentication == PathAuthenticationOption.Basic)
			{
				authenticationType = "Basic";
			}
			else
			{
				authenticationType = "NTLM";
			}
		}
		if (((SPCmdlet)this).Fields.Contains("PathAccount"))
		{
			CommonUtilities.ConfirmNotNull(PathAccount, "PathAccount");
			needToUpdatePathAccount = true;
			pathUserId = PathAccount.UserName;
			pathPassWord = SPSecureString.ToString(PathAccount.Password);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00b1: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (Name != null)
		{
			path.Name = Name;
		}
		if (Description != null)
		{
			path.Description = Description;
		}
		if (DestinationCentralAdministrationURL != null)
		{
			path.DestinationAdminServerUri = DestinationCentralAdministrationURL;
		}
		if (((SPCmdlet)this).Fields.Contains("DeploySecurityInformation"))
		{
			path.IncludeSecurity = DeploySecurityInformation;
		}
		if (((SPCmdlet)this).Fields.Contains("KeepTemporaryFilesOptions"))
		{
			path.KeepTemporaryFiles = KeepTemporaryFilesOptions;
		}
		updateBooleanParameter();
		updateAuthentication();
		try
		{
			path.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPCmdlet)this).WriteError((Exception)(object)ex2, (ErrorCategory)7, (object)path);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	private void updateBooleanParameter()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (((SPCmdlet)this).Fields.Contains("DeployUserNamesEnabled"))
		{
			SwitchParameter deployUserNamesEnabled = DeployUserNamesEnabled;
			if (((SwitchParameter)(ref deployUserNamesEnabled)).IsPresent)
			{
				path.IncludeUserInfoDateTime = (SPImportUserInfoDateTimeOption)2;
			}
			else
			{
				path.IncludeUserInfoDateTime = (SPImportUserInfoDateTimeOption)1;
			}
		}
		if (((SPCmdlet)this).Fields.Contains("EventReceiversEnabled"))
		{
			ContentDeploymentPath contentDeploymentPath = path;
			SwitchParameter eventReceiversEnabled = EventReceiversEnabled;
			contentDeploymentPath.EnableEventReceivers = ((SwitchParameter)(ref eventReceiversEnabled)).IsPresent;
		}
		if (((SPCmdlet)this).Fields.Contains("CompressionEnabled"))
		{
			ContentDeploymentPath contentDeploymentPath2 = path;
			SwitchParameter compressionEnabled = CompressionEnabled;
			contentDeploymentPath2.EnableCompression = ((SwitchParameter)(ref compressionEnabled)).IsPresent;
		}
		if (((SPCmdlet)this).Fields.Contains("PathEnabled"))
		{
			ContentDeploymentPath contentDeploymentPath3 = path;
			SwitchParameter pathEnabled = PathEnabled;
			contentDeploymentPath3.IsPathEnabled = ((SwitchParameter)(ref pathEnabled)).IsPresent;
		}
	}

	private void updateAuthentication()
	{
		if (needToUpdateAuthentication)
		{
			path.AuthenticationType = authenticationType;
		}
		if (needToUpdatePathAccount)
		{
			path.UserId = pathUserId;
			path.Password = pathPassWord;
		}
	}
}
