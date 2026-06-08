using System;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EmailAttestation : UnsecuredLayoutsPageBase
{
	private static readonly Guid UseExistingValidEmailIdKillswitchId = new Guid("F3CA84FD-191B-48F2-A80A-DBA7C072613A");

	protected override bool AllowAnonymousAccess => false;

	protected internal override bool DisableDeltaRedirect => true;

	internal override bool IsCurrentListTemplateSharePointAppBannerEnabled => false;

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnPreInit(EventArgs e)
	{
		((DeltaPage)this).SuppressDelta = true;
		((Page)this).EnableViewStateMac = true;
		((Page)this).ViewStateEncryptionMode = ViewStateEncryptionMode.Always;
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
	}
}
