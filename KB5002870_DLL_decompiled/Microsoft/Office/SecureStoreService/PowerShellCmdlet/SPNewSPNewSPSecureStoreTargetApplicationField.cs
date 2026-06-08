using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("New", "SPSecureStoreApplicationField")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPNewSPNewSPSecureStoreTargetApplicationField : SPNewCmdletBase<TargetApplicationField>
{
	private bool isMasked;

	private bool maskedIsPresent;

	private SwitchParameter privateMasked;

	private string privateName;

	private SecureStoreCredentialType privateType;

	[Parameter(Mandatory = true)]
	public SwitchParameter Masked
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return privateMasked;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			privateMasked = value;
			maskedIsPresent = true;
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

	[Parameter(Mandatory = true)]
	public SecureStoreCredentialType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return privateType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			privateType = value;
		}
	}

	protected override TargetApplicationField CreateDataObject()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return new TargetApplicationField(Name, isMasked, Type);
	}

	protected override void InternalValidate()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SwitchParameter masked = Masked;
		isMasked = ((SwitchParameter)(ref masked)).ToBool();
	}
}
