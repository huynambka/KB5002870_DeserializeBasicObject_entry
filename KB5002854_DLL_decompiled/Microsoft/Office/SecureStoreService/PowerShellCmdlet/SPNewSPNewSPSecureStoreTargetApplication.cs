using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("New", "SPSecureStoreTargetApplication")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPNewSPNewSPSecureStoreTargetApplication : SPNewCmdletBase<TargetApplication>
{
	private TargetApplicationType privateApplicationType;

	private string privateContactEmail;

	private string privateFriendlyName;

	private string privateName;

	private Uri privateSetCredentialsUri;

	private int privateTimeoutInMinutes = 2;

	[Parameter(Mandatory = true)]
	public TargetApplicationType ApplicationType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return privateApplicationType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			privateApplicationType = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string ContactEmail
	{
		get
		{
			return privateContactEmail;
		}
		set
		{
			privateContactEmail = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string FriendlyName
	{
		get
		{
			return privateFriendlyName;
		}
		set
		{
			privateFriendlyName = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string Name
	{
		get
		{
			return privateName;
		}
		set
		{
			privateName = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateNotNull]
	public Uri SetCredentialsUri
	{
		get
		{
			return privateSetCredentialsUri;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			privateSetCredentialsUri = new Uri(value.ToString(), UriKind.RelativeOrAbsolute);
		}
	}

	[Parameter(Mandatory = false)]
	public int TimeoutInMinutes
	{
		get
		{
			return privateTimeoutInMinutes;
		}
		set
		{
			privateTimeoutInMinutes = value;
		}
	}

	protected override TargetApplication CreateDataObject()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return createTargetApplication(Name, FriendlyName, ContactEmail, privateTimeoutInMinutes, ApplicationType, SetCredentialsUri);
	}

	protected override void InternalValidate()
	{
	}

	private static TargetApplication createTargetApplication(string creationName, string creationFriendlyName, string creationContactEmail, int creationTimeoutInMinutes, TargetApplicationType creationApplicationType, Uri creationSetCredentialsUri)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return new TargetApplication(creationName, creationFriendlyName, creationContactEmail, creationTimeoutInMinutes, creationApplicationType, creationSetCredentialsUri);
	}
}
