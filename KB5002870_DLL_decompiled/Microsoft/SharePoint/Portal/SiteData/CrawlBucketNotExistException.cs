using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CrawlBucketNotExistException : Exception
{
	private long m_bucketid;

	public long bucketid => m_bucketid;

	public CrawlBucketNotExistException(string message, long bucketid, Exception inner)
		: base(message, inner)
	{
		m_bucketid = bucketid;
	}
}
