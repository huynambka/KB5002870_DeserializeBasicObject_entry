using System;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Design;

internal static class AssemblyFullNames
{
	private static string sharePointDll = null;

	private static string publishingDll = null;

	private static string searchDll = null;

	private static object lockObject = new object();

	internal static string SharePointDll
	{
		get
		{
			if (sharePointDll == null)
			{
				Initialize();
			}
			return sharePointDll;
		}
	}

	internal static string PublishingDll
	{
		get
		{
			if (publishingDll == null)
			{
				Initialize();
			}
			return publishingDll;
		}
	}

	internal static string SearchDll
	{
		get
		{
			if (searchDll == null)
			{
				Initialize();
			}
			return searchDll;
		}
	}

	private static void Initialize()
	{
		lock (lockObject)
		{
			if (sharePointDll == null || publishingDll == null || searchDll == null)
			{
				Type typeFromHandle = typeof(DelegateControl);
				sharePointDll = typeFromHandle.Assembly.FullName;
				Type typeFromHandle2 = typeof(DeviceChannel);
				publishingDll = typeFromHandle2.Assembly.FullName;
				Type typeFromHandle3 = typeof(SearchBoxScriptWebPart);
				searchDll = typeFromHandle3.Assembly.FullName;
			}
		}
	}
}
