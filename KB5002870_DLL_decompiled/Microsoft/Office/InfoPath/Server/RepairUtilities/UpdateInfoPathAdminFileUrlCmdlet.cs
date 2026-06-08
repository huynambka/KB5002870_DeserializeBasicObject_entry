using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.RepairUtilities.Resources;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.RepairUtilities;

[Cmdlet("Update", "SPInfoPathAdminFileUrl", SupportsShouldProcess = true)]
public sealed class UpdateInfoPathAdminFileUrlCmdlet : SPCmdlet
{
	private Uri _find;

	private Uri _replace;

	private SwitchParameter _scan;

	[Parameter(Mandatory = true)]
	public Uri Find
	{
		get
		{
			return _find;
		}
		set
		{
			_find = value;
		}
	}

	[Parameter(Mandatory = true)]
	public Uri Replace
	{
		get
		{
			return _replace;
		}
		set
		{
			_replace = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter Scan
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _scan;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_scan = value;
		}
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		if (!Uri.IsWellFormedUriString(Find.OriginalString, UriKind.Absolute) || !Uri.IsWellFormedUriString(Replace.OriginalString, UriKind.Absolute))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, LinkReplaceResourceManager.GetString(LinkReplaceResourceManager.Ids.LinkReplaceCmdletInvalidUriSyntax, CultureInfo.CurrentUICulture)));
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!FormTemplateCollection.IsAdminServiceRunningOnLocalBox())
		{
			throw new InvalidOperationException(LinkReplaceResourceManager.GetString(LinkReplaceResourceManager.Ids.LinkReplaceCmdletAdminServiceNotRunning, CultureInfo.CurrentUICulture));
		}
		SharePointLinkReplace sharePointLinkReplace = new SharePointLinkReplace(Find, Replace);
		SwitchParameter scan = Scan;
		if (((SwitchParameter)(ref scan)).IsPresent)
		{
			sharePointLinkReplace.Scan = true;
		}
		if (sharePointLinkReplace.Scan || ((Cmdlet)this).ShouldProcess(LinkReplaceResourceManager.GetString(LinkReplaceResourceManager.Ids.LinkReplaceCmdletPrompt, CultureInfo.CurrentUICulture)))
		{
			sharePointLinkReplace.DoIpfsAdminObjectsReplace();
		}
	}
}
