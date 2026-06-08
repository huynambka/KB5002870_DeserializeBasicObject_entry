using System;
using System.Web;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages;

internal static class LoadViewStateHelper
{
	internal static object LoadViewStateOrNull(Func<object> loadPageStateFunc)
	{
		try
		{
			return loadPageStateFunc();
		}
		catch (ViewStateException)
		{
			return null;
		}
		catch (HttpException ex2)
		{
			if (ex2.InnerException is ViewStateException)
			{
				return null;
			}
			throw;
		}
	}
}
