using System.Collections.Generic;
using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Update", "SPSecureStoreCredentialMapping", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPUpdateSPSecureStoreCredentialMapping : SPCmdlet
{
	private SPSecureStoreApplication privateIdentity;

	private SPClaim privatePrincipal;

	private SecureString[] privateValues;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPSecureStoreApplication Identity
	{
		get
		{
			return privateIdentity;
		}
		set
		{
			privateIdentity = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SPClaim Principal
	{
		get
		{
			return privatePrincipal;
		}
		set
		{
			privatePrincipal = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SecureString[] Values
	{
		get
		{
			return privateValues;
		}
		set
		{
			privateValues = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.ResourceManager.GetString("UpdateSSOCredentialMappingConfirmationMessage")))
		{
			string applicationId = Identity.TargetApplication.ApplicationId;
			IList<TargetApplicationField> applicationFields = Identity.Proxy.GetApplicationFields(applicationId);
			IList<ISecureStoreCredential> list = new List<ISecureStoreCredential>();
			for (int i = 0; i < Values.Length; i++)
			{
				SecureStoreCredential item = new SecureStoreCredential(Values[i], applicationFields[i].CredentialType);
				list.Add((ISecureStoreCredential)(object)item);
			}
			SecureStoreCredentialCollection credentials = new SecureStoreCredentialCollection(list);
			Identity.Proxy.SetUserCredentials(Identity.TargetApplication.ApplicationId, new SecureStoreServiceClaim(Principal), credentials);
		}
	}

	protected override void InternalValidate()
	{
	}
}
