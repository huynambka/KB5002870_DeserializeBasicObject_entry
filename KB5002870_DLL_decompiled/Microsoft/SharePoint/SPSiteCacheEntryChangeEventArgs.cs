using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSiteCacheEntryChangeEventArgs : EventArgs
{
	private SPFarm m_Farm;

	private Type m_SubCacheType;

	private object[] m_LookupKey;

	private SPSiteCacheEntryChangeEvent m_ChangeEvent;

	internal SPFarm Farm => m_Farm;

	internal Type SubCacheType => m_SubCacheType;

	internal object[] LookupKey => m_LookupKey;

	internal SPSiteCacheEntryChangeEvent ChangeEvent => m_ChangeEvent;

	internal SPSiteCacheEntryChangeEventArgs(SPFarm farm, string fullPath, SPSiteCacheEntryChangeEvent changeEvent)
	{
		m_Farm = farm;
		SPSiteFileSystemCacheHelper.ParseSubCacheTypeAndKeyFromCacheFilename(fullPath, out m_SubCacheType, out m_LookupKey);
		m_ChangeEvent = changeEvent;
	}
}
