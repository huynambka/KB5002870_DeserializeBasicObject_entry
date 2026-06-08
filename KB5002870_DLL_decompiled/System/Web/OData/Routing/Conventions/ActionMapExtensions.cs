using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.OData.Routing.Conventions;

internal static class ActionMapExtensions
{
	public static string FindMatchingAction(this ILookup<string, HttpActionDescriptor> actionMap, params string[] targetActionNames)
	{
		foreach (string text in targetActionNames)
		{
			if (actionMap.Contains(text))
			{
				return text;
			}
		}
		return null;
	}
}
