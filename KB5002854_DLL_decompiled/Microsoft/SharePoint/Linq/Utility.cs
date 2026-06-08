using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class Utility
{
	public static string ConvertListTitleToEntitySetName(SPWeb web, string listTitle)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(listTitle))
		{
			throw new ArgumentException(Resources.GetString("ArgumentCannotBeNullOrEmpty", "listTitle"));
		}
		IEnumerable<SPDataList> lists = Util.GetLists(web);
		if (lists == null)
		{
			throw new ArgumentException(Resources.GetString("ResourceNotFound"), "listTitle");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("65D086F8-7D5C-404A-A6CF-12D869A59AF1", "Attachments");
		foreach (SPDataList item in lists)
		{
			if (!item.IsVirtual)
			{
				string uniqueName = Util.GetUniqueName(Util.GetFriendlyName(item.Name), dictionary.Values);
				if (string.Equals(listTitle, item.Name, StringComparison.CurrentCultureIgnoreCase))
				{
					return uniqueName;
				}
				dictionary.Add(item.Name, uniqueName);
			}
		}
		ULS.SendTraceTag(6877218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List '{0}' not found", new object[1] { listTitle });
		throw new ArgumentException(Resources.GetString("ResourceNotFound"), "listTitle");
	}
}
