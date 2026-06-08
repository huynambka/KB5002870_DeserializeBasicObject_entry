using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

public sealed class SiteIdAndUserIds
{
	private readonly Guid siteId;

	private readonly Guid? rootWebId;

	private readonly IReadOnlyList<UserIdAndSid> users;

	public Guid SiteId => siteId;

	public Guid? RootWebId => rootWebId;

	public IReadOnlyList<UserIdAndSid> Users => users;

	public SiteIdAndUserIds(Guid siteId, Guid? rootWebId, IReadOnlyList<UserIdAndSid> users)
	{
		this.siteId = siteId;
		this.rootWebId = rootWebId;
		this.users = users;
	}
}
