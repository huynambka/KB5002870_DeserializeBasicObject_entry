using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class TasksAndToolsRuntime
{
	public TasksAndToolsRuntime(TasksAndToolsWebPart wp)
	{
		if (wp == null)
		{
			throw new ArgumentNullException("wp");
		}
	}

	public static string EnsureIsAllowedProtocol(string urlToCheck)
	{
		if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
		{
			return urlToCheck;
		}
		return string.Empty;
	}
}
