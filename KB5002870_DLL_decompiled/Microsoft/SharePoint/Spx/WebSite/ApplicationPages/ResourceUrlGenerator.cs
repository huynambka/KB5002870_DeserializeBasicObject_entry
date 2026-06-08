using System;
using System.Reflection;
using System.Web.Handlers;
using System.Web.UI;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public sealed class ResourceUrlGenerator : IResourceUrlGenerator
{
	public string GetResourceUrl(Type type, string resourceName)
	{
		MethodInfo method = typeof(AssemblyResourceLoader).GetMethod("GetWebResourceUrl", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[2]
		{
			typeof(Type),
			typeof(string)
		}, null);
		return (string)method.Invoke(null, new object[2] { type, resourceName });
	}
}
