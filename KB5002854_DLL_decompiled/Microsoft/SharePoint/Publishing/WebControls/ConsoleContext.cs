using System;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal static class ConsoleContext
{
	private static string prevVersion = "ConsoleContext_PreviousAuthoringItemVersion";

	private static string prevUser = "ConsoleContext_PreviousAuthoringItemUser";

	internal static bool VersionConflictExists => AuthoringItemVersion != CurrentItemVersion;

	internal static bool OwnerConflictExists => AuthoringItemCheckoutOwnerId != CurrentItemCheckoutOwnerId;

	internal static string AuthoringItemVersion
	{
		get
		{
			if (HttpContext.Current.Items[prevVersion] != null)
			{
				string text = HttpContext.Current.Items[prevVersion].ToString();
				ULS.SendTraceTag(913274161u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got Authoring Item Version = {0}", text);
				return text;
			}
			return string.Empty;
		}
		set
		{
			HttpContext.Current.Items[prevVersion] = value;
			ULS.SendTraceTag(913274162u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Set Authoring Item Version = {0}", value);
		}
	}

	internal static string CurrentItemVersion => ConsoleUtilities.GetListItemVersion(ConsoleUtilities.ContextualListItemCached);

	internal static string AuthoringItemCheckoutOwnerId
	{
		get
		{
			if (HttpContext.Current.Items[prevUser] != null)
			{
				return HttpContext.Current.Items[prevUser].ToString();
			}
			return string.Empty;
		}
		set
		{
			HttpContext.Current.Items[prevUser] = value;
		}
	}

	internal static string CurrentItemCheckoutOwnerId
	{
		get
		{
			string result = string.Empty;
			if (ConsoleUtilities.ContextualListItemCached != null)
			{
				string text = ConsoleUtilities.ContextualListItemCached["CheckedOutUserId"] as string;
				if (!string.IsNullOrEmpty(text) && text.IndexOf(";", StringComparison.OrdinalIgnoreCase) > 0)
				{
					result = text.Substring(0, text.IndexOf(";", StringComparison.OrdinalIgnoreCase));
				}
			}
			return result;
		}
	}
}
