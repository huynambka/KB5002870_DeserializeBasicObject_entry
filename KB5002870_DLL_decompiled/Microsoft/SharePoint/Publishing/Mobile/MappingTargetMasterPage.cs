using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Mobile;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MappingTargetMasterPage : MappingTargetBase
{
	private ChangeAwareString masterPageUrl;

	public string MasterPageUrl
	{
		get
		{
			return (string)masterPageUrl.Value;
		}
		set
		{
			masterPageUrl.Value = value;
		}
	}

	public bool MasterPageUrlHasChanged => masterPageUrl.HasChanged;

	public override bool IsContentNullOrEmpty => string.IsNullOrEmpty(MasterPageUrl);

	public override bool HasChanged => MasterPageUrlHasChanged;

	public MappingTargetMasterPage()
	{
		masterPageUrl = new ChangeAwareString(string.Empty);
	}

	public MappingTargetMasterPage(string masterPageUrl)
	{
		this.masterPageUrl = new ChangeAwareString(masterPageUrl);
	}

	public override void CopyChangesTo(MappingTargetBase other)
	{
		if (other is MappingTargetMasterPage mappingTargetMasterPage && MasterPageUrlHasChanged)
		{
			mappingTargetMasterPage.MasterPageUrl = MasterPageUrl;
		}
	}
}
