using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IExternalUser
{
	string DisplayName { get; }

	string EmailAddress { get; }

	string Department { get; }

	string UserAccount { get; }

	string ID { get; }

	Guid AdGuid { get; }

	string DistinguishedName { get; }
}
