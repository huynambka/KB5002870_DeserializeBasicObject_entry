using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRecycleBinItemCollectionPosition
{
	private static SPRecycleBinItemCollectionPosition m_FirstPage = new SPRecycleBinItemCollectionPosition(null);

	private string m_pagingInfo;

	public static SPRecycleBinItemCollectionPosition FirstPage => m_FirstPage;

	public string PagingInfo => m_pagingInfo;

	public SPRecycleBinItemCollectionPosition(string pagingInfo)
	{
		m_pagingInfo = pagingInfo;
	}
}
