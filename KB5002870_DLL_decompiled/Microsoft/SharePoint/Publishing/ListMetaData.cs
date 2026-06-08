using System;

namespace Microsoft.SharePoint.Publishing;

internal class ListMetaData
{
	private bool anonymousAccessEnabled;

	private DraftVisibilityType draftVisibility;

	public bool AnonymousAccessEnabled
	{
		get
		{
			return anonymousAccessEnabled;
		}
		set
		{
			anonymousAccessEnabled = value;
		}
	}

	public DraftVisibilityType DraftVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return draftVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			draftVisibility = value;
		}
	}

	public Guid RoleAssignmentId { internal get; set; }
}
