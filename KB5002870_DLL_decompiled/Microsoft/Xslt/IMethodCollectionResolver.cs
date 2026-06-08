using System;

namespace Microsoft.Xslt;

internal interface IMethodCollectionResolver
{
	MethodCollection ResolveGuid(Guid guid);
}
