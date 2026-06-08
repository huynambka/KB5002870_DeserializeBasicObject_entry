using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.SharepointWrappers;

public interface ISPGroup
{
	IReadOnlyList<ISPUser> Users { get; }

	string Name { get; }

	void AddUserCollection(IEnumerable<SPUserInfo> newUsers);

	void AddUser(string loginName, string email, string name, string notes);

	void RemoveUserCollection(IEnumerable<string> userLogins);
}
