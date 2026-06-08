using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "c3701e6e-d911-4fd0-86e0-b608512299f4", Name = "DraftProjectResource", ExpandoFieldsPropertyName = "ChangedProperties", GetExpandoFieldValueMethodName = "GetExpandoFieldValues", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
public class ChangedProjectResource : ChangedEntity
{
	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public override Guid Id => base.ClientId;

	internal override Uri UrlPath => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')/{2}/{3}('{4}')", "ProjectServer/Projects", base.ProjectId, "Draft", "ProjectResources", base.ClientId), UriKind.Relative);
}
