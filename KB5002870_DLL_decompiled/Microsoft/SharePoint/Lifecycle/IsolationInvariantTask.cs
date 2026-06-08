using System;

namespace Microsoft.SharePoint.Lifecycle;

internal abstract class IsolationInvariantTask : Task
{
	internal override Guid GenerateIsolationKey()
	{
		return new Guid("c52a8fe4-f8f6-4713-a736-9eed53fc0003");
	}
}
