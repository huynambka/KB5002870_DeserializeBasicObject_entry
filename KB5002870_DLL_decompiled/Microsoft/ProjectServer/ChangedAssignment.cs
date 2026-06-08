using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "142919fb-92da-4e94-95d6-c179622d417f", Name = "DraftAssignment", ExpandoFieldsPropertyName = "ChangedProperties", GetExpandoFieldValueMethodName = "GetExpandoFieldValues", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
public class ChangedAssignment : ChangedEntity
{
	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public override Guid Id => base.ClientId;

	internal override Uri UrlPath => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')/{2}/{3}('{4}')", "ProjectServer/Projects", base.ProjectId, "Draft", "Assignments", base.ClientId), UriKind.Relative);
}
