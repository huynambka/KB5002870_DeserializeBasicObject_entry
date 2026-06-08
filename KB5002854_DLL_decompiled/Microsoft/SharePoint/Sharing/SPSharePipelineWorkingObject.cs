using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing;

internal class SPSharePipelineWorkingObject
{
	public SPSharingManager SharingManager;

	public SPShare Share;

	public SPWeb SystemWeb;

	public ISPShareableByLinkObject SharedObject;

	public SPShareSettings Settings;

	public List<Invitee> InviteesRemoved;

	public List<SPUser> UsersRemovedFromGroup;
}
