using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPUserWrapper : IExternalUser
{
	public SPUser SPUser { get; private set; }

	public string DisplayName => ((SPPrincipal)SPUser).Name;

	public string EmailAddress => SPUser.Email;

	public string Department => string.Empty;

	public string UserAccount => ((SPPrincipal)SPUser).LoginName;

	public string ID => SPUser.ToEncodedClaim();

	public Guid AdGuid => Guid.Empty;

	public string DistinguishedName => string.Empty;

	public SPUserWrapper(SPUser spuser)
	{
		SPUser = spuser;
	}
}
