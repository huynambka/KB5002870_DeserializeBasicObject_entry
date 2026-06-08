using System;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class SecurityDescriptorCacheEntry
{
	private object syncRoot = 1;

	private DateTime lastAccessedTime;

	private byte[] securityDescriptor;

	private byte[] mailItemSecurityDescriptor;

	internal DateTime LastAccessedTime
	{
		get
		{
			lock (syncRoot)
			{
				return lastAccessedTime;
			}
		}
	}

	internal byte[] SecurityDescriptor
	{
		get
		{
			lock (syncRoot)
			{
				lastAccessedTime = DateTime.Now;
				return securityDescriptor;
			}
		}
		set
		{
			lock (syncRoot)
			{
				lastAccessedTime = DateTime.Now;
				securityDescriptor = value;
			}
		}
	}

	internal byte[] MailItemSecurityDescriptor
	{
		get
		{
			lock (syncRoot)
			{
				lastAccessedTime = DateTime.Now;
				return mailItemSecurityDescriptor;
			}
		}
		set
		{
			lock (syncRoot)
			{
				lastAccessedTime = DateTime.Now;
				mailItemSecurityDescriptor = value;
			}
		}
	}

	internal SecurityDescriptorCacheEntry()
	{
	}
}
