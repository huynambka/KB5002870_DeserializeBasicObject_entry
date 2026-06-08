using System;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldLinkWrapper
{
	Guid Id { get; }

	string Name { get; }
}
