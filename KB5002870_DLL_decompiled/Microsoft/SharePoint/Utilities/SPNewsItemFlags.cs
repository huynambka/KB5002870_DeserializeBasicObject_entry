using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "NewsItemFlags", ServerTypeId = "{bb51c67d-5374-4806-8aa1-ffd210d580a0}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[Flags]
internal enum SPNewsItemFlags
{
	None = 0,
	DefaultItem = 1
}
