using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISharedServiceApplication
{
	Uri Uri { get; }

	IEnumerable<IServiceEndpoint> Endpoints { get; }

	IServiceEndpoint DefaultEndpoint { get; set; }

	bool Shared { get; set; }

	string DisplayName { get; }

	string Comments { get; set; }

	Uri TermsOfServiceUri { get; set; }

	Guid ApplicationClassId { get; }

	Version ApplicationVersion { get; }
}
