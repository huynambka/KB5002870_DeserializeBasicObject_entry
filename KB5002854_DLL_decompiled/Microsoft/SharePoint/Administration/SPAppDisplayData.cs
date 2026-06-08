using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppDisplayData
{
	private const string TagThumbnailUrl = "ThumbnailUrl";

	private const string TagLaunchUrl = "LaunchUrl";

	private Uri thumbnailUrl;

	private Uri launchUrl;

	private XmlNode appDisplayDataDef;

	private bool appDisplayDataInitialized;

	public Uri ThumbnailUrl
	{
		get
		{
			EnsureAppDisplayData();
			return thumbnailUrl;
		}
	}

	public Uri LaunchUrl
	{
		get
		{
			EnsureAppDisplayData();
			return launchUrl;
		}
	}

	public bool ShowInStoreFront => appDisplayDataDef != null;

	internal SPAppDisplayData(XmlNode appDisplayDataDef)
	{
		this.appDisplayDataDef = appDisplayDataDef;
	}

	private void EnsureAppDisplayData()
	{
		if (!appDisplayDataInitialized && appDisplayDataDef != null)
		{
			appDisplayDataInitialized = true;
			string uriString = SPUtility.XmlGetAttrVal(appDisplayDataDef, "ThumbnailUrl");
			if (!Uri.TryCreate(uriString, UriKind.RelativeOrAbsolute, out thumbnailUrl))
			{
				thumbnailUrl = null;
			}
			string uriString2 = SPUtility.XmlGetAttrVal(appDisplayDataDef, "LaunchUrl");
			if (!Uri.TryCreate(uriString2, UriKind.RelativeOrAbsolute, out launchUrl))
			{
				launchUrl = null;
			}
		}
	}
}
