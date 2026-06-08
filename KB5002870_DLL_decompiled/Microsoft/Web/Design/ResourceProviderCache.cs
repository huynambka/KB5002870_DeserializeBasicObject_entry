using System;
using System.Web.Compilation;

namespace Microsoft.Web.Design;

internal class ResourceProviderCache
{
	public IResourceProvider resourceProvider;

	public DateTime modifiedTime = DateTime.MinValue;
}
