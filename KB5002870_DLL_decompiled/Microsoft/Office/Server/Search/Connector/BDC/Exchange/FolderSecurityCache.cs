using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Threading;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class FolderSecurityCache
{
	private static Dictionary<string, FolderSecurityCache> exchangeFolderSecurities;

	private Timer cacheCleanupTimer;

	private static Timer globalTimer;

	private Dictionary<string, SecurityDescriptorCacheEntry> folderSecurities;

	static FolderSecurityCache()
	{
		exchangeFolderSecurities = new Dictionary<string, FolderSecurityCache>();
		globalTimer = new Timer(CleanupUnusedServers, null, 0, 60000);
	}

	private FolderSecurityCache()
	{
		folderSecurities = new Dictionary<string, SecurityDescriptorCacheEntry>();
		cacheCleanupTimer = new Timer(CleanupUnusedSDEntires, null, 0, 60000);
	}

	internal static void CacheFolderSecurity(string exchangeServerUri, string folderId, byte[] sd)
	{
		Util.EnsureNotNullOrEmpty("exchangeServerUri", exchangeServerUri);
		Util.EnsureNotNullOrEmpty("folderId", folderId);
		Util.EnsureNotNull("sd", sd);
		lock (exchangeFolderSecurities)
		{
			if (!exchangeFolderSecurities.ContainsKey(exchangeServerUri))
			{
				exchangeFolderSecurities[exchangeServerUri] = new FolderSecurityCache();
			}
		}
		FolderSecurityCache folderSecurityCache = exchangeFolderSecurities[exchangeServerUri];
		lock (folderSecurityCache)
		{
			if (!folderSecurityCache.folderSecurities.ContainsKey(folderId))
			{
				folderSecurityCache.folderSecurities[folderId] = new SecurityDescriptorCacheEntry();
			}
			folderSecurityCache.folderSecurities[folderId].SecurityDescriptor = sd;
			folderSecurityCache.folderSecurities[folderId].MailItemSecurityDescriptor = GetMailItemSecurityFromFolderSD(sd);
		}
	}

	internal static byte[] GetFolderSecurity(string exchangeServerUri, string folderId)
	{
		Util.EnsureNotNullOrEmpty("exchangeServerUri", exchangeServerUri);
		Util.EnsureNotNullOrEmpty("folderId", folderId);
		if (exchangeFolderSecurities.ContainsKey(exchangeServerUri))
		{
			FolderSecurityCache folderSecurityCache = exchangeFolderSecurities[exchangeServerUri];
			if (folderSecurityCache.folderSecurities.ContainsKey(folderId))
			{
				return folderSecurityCache.folderSecurities[folderId].SecurityDescriptor;
			}
		}
		return null;
	}

	internal static byte[] GetMailItemSecurity(string exchangeServerUri, string parentFolderId)
	{
		Util.EnsureNotNullOrEmpty("exchangeServerUri", exchangeServerUri);
		Util.EnsureNotNullOrEmpty("parentFolderId", parentFolderId);
		if (exchangeFolderSecurities.ContainsKey(exchangeServerUri))
		{
			FolderSecurityCache folderSecurityCache = exchangeFolderSecurities[exchangeServerUri];
			if (folderSecurityCache.folderSecurities.ContainsKey(parentFolderId))
			{
				return folderSecurityCache.folderSecurities[parentFolderId].MailItemSecurityDescriptor;
			}
		}
		return null;
	}

	private static byte[] GetMailItemSecurityFromFolderSD(byte[] folderSD)
	{
		RawSecurityDescriptor rawSecurityDescriptor = new RawSecurityDescriptor(folderSD, 0);
		DiscretionaryAcl discretionaryAcl = new DiscretionaryAcl(isContainer: true, isDS: true, rawSecurityDescriptor.DiscretionaryAcl);
		RawAcl rawAcl = new RawAcl(discretionaryAcl.Revision, 0);
		int num = 0;
		AceEnumerator enumerator = discretionaryAcl.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CommonAce commonAce = (CommonAce)enumerator.Current;
			bool flag = (commonAce.PropagationFlags & PropagationFlags.NoPropagateInherit) != PropagationFlags.NoPropagateInherit;
			bool flag2 = (commonAce.InheritanceFlags & InheritanceFlags.ObjectInherit) == InheritanceFlags.ObjectInherit;
			if (flag && flag2)
			{
				byte[] array = new byte[commonAce.BinaryLength];
				commonAce.GetBinaryForm(array, 0);
				AceFlags flags = (AceFlags)(byte)commonAce.AuditFlags;
				GenericAce ace = new CommonAce(flags, commonAce.AceQualifier, commonAce.AccessMask, commonAce.SecurityIdentifier, commonAce.IsCallback, array);
				rawAcl.InsertAce(num, ace);
				num++;
			}
		}
		RawSecurityDescriptor rawSecurityDescriptor2 = new RawSecurityDescriptor(rawSecurityDescriptor.ControlFlags, rawSecurityDescriptor.Owner, rawSecurityDescriptor.Group, rawSecurityDescriptor.SystemAcl, rawAcl);
		byte[] array2 = new byte[rawSecurityDescriptor2.BinaryLength];
		rawSecurityDescriptor2.GetBinaryForm(array2, 0);
		return array2;
	}

	private static void CleanupUnusedServers(object state)
	{
		lock (exchangeFolderSecurities)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, FolderSecurityCache> exchangeFolderSecurity in exchangeFolderSecurities)
			{
				if (exchangeFolderSecurity.Value.folderSecurities.Count == 0)
				{
					list.Add(exchangeFolderSecurity.Key);
				}
			}
			foreach (string item in list)
			{
				exchangeFolderSecurities.Remove(item);
			}
		}
	}

	private void CleanupUnusedSDEntires(object state)
	{
		lock (folderSecurities)
		{
			DateTime dateTime = DateTime.Now.Subtract(new TimeSpan(0, 10, 0));
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, SecurityDescriptorCacheEntry> folderSecurity in folderSecurities)
			{
				if (folderSecurity.Value.LastAccessedTime < dateTime)
				{
					list.Add(folderSecurity.Key);
				}
			}
			foreach (string item in list)
			{
				folderSecurities.Remove(item);
			}
		}
	}
}
