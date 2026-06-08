using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "DBBA3CEF-0714-416B-9C32-91CF355F1080", Name = "DraftTask", ExpandoFieldsPropertyName = "ChangedProperties", GetExpandoFieldValueMethodName = "GetExpandoFieldValues", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
public class ChangedTask : ChangedEntity
{
	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public override Guid Id => base.ClientId;

	internal override Uri UrlPath => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')/{2}/{3}('{4}')", "ProjectServer/Projects", base.ProjectId, "Draft", "Tasks", base.ClientId), UriKind.Relative);
}
