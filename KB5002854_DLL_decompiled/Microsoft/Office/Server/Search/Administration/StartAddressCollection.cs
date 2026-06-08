using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class StartAddressCollection : IEnumerable
{
	private List<StartAddress> addresses;

	private ContentSource parent;

	private static Dictionary<Uri, ContentSource> existingStartAddresses;

	private static object existingStartAddressesLock;

	internal bool HasStartAddressesWithPath
	{
		get
		{
			bool result = false;
			foreach (StartAddress address in addresses)
			{
				if (address != null && address.PathAndQuery != "/")
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	private static Dictionary<Uri, ContentSource> ExistingStartAddresses
	{
		get
		{
			if (existingStartAddresses == null)
			{
				existingStartAddresses = new Dictionary<Uri, ContentSource>();
			}
			return existingStartAddresses;
		}
	}

	private static object ExistingStartAddressesLock
	{
		get
		{
			if (existingStartAddressesLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref existingStartAddressesLock, value, null);
			}
			return existingStartAddressesLock;
		}
	}

	public int Count => addresses.Count;

	public Uri this[int index] => addresses[index];

	internal StartAddressCollection(ContentSource parent)
	{
		addresses = new List<StartAddress>();
		this.parent = parent;
	}

	internal void RestoreState(StartAddressInternal[] startSeeds)
	{
		ClearStartAddresses();
		if (startSeeds.Length <= 0)
		{
			return;
		}
		lock (ExistingStartAddressesLock)
		{
			foreach (StartAddressInternal startAddressInternal in startSeeds)
			{
				StartAddress startAddress = new StartAddress(startAddressInternal.uri);
				startAddress.CrawlTarget = startAddressInternal.crawlTarget;
				startAddress.UseSSLWithCT = startAddressInternal.useSSLWithCT;
				startAddress.UseCTForIntranet = startAddressInternal.useCTForIntranet;
				try
				{
					ExistingStartAddresses.Add(startAddress, parent);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(4071826u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Duplicate start address '{0}' ignored.", startAddressInternal.uri);
					continue;
				}
				addresses.Add(startAddress);
			}
		}
	}

	internal StartAddressInternal[] GetStartSeeds()
	{
		StartAddressInternal[] array = new StartAddressInternal[addresses.Count];
		int num = 0;
		foreach (StartAddress address in addresses)
		{
			array[num] = new StartAddressInternal
			{
				uri = address.AbsoluteUri,
				crawlTarget = address.CrawlTarget,
				useSSLWithCT = address.UseSSLWithCT,
				useCTForIntranet = address.UseCTForIntranet
			};
			num++;
		}
		return array;
	}

	internal static void ClearExistingStartAddresses()
	{
		lock (ExistingStartAddressesLock)
		{
			ExistingStartAddresses.Clear();
		}
	}

	private void AddAddressHelper(StartAddress address)
	{
		if (parent.AllowedProtocols != null)
		{
			bool flag = false;
			string[] allowedProtocols = parent.AllowedProtocols;
			foreach (string text in allowedProtocols)
			{
				if (address.Scheme == text)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(4071827u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Start address {0} doesn't match one of allowed protocols.", address.ToString());
				throw new ArgumentOutOfRangeException("address", address, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidProtocol), new object[1] { address.ToString() }));
			}
		}
		if (parent is SharePointContentSource sharePointContentSource)
		{
			if (sharePointContentSource.SharePointCrawlBehavior == SharePointCrawlBehavior.CrawlVirtualServers && address.Scheme != "sts4" && address.Scheme != "sts4s" && address.Scheme != "topicpages" && address.Scheme != "topicpagess" && address.PathAndQuery != "/")
			{
				ULS.SendTraceTag(4071828u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Start address {0} should only be a virtual server.", address.ToString());
				throw new ArgumentOutOfRangeException("address", address, StringResourceManager.GetString(LocStringId.OnlyVirtualServersAllowed));
			}
			if (sharePointContentSource.SharePointCrawlBehavior == SharePointCrawlBehavior.CrawlSites)
			{
				Uri key = UriToLower(new Uri(address.Scheme + Uri.SchemeDelimiter + address.Authority));
				lock (ExistingStartAddressesLock)
				{
					if (ExistingStartAddresses.ContainsKey(key) && ExistingStartAddresses[key] is SharePointContentSource { SharePointCrawlBehavior: SharePointCrawlBehavior.CrawlVirtualServers })
					{
						ULS.SendTraceTag(4071829u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "A start address for the virtual server of '{0}' already exists in a content source of this ssp.", address.ToString());
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectAlreadyExistsExceptionMessage), new object[1] { address.ToString() }), address.ToString());
					}
				}
			}
		}
		lock (ExistingStartAddressesLock)
		{
			if (ExistingStartAddresses.ContainsKey(address))
			{
				ULS.SendTraceTag(4071830u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Start address {0} already exists in a content source of this ssp.", address.ToString());
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectAlreadyExistsExceptionMessage), new object[1] { address.ToString() }), address.ToString());
			}
		}
		ExistingStartAddresses.Add(address, parent);
		addresses.Add(address);
	}

	private void VerifyStartAddresses(Uri[] addresses)
	{
		foreach (Uri uri in addresses)
		{
			if (uri.Host.Length > 255)
			{
				throw new UriFormatException(uri.ToString());
			}
			if (uri.AbsolutePath.Contains("//"))
			{
				throw new UriFormatException(uri.ToString());
			}
		}
	}

	internal void ClearStartAddresses()
	{
		if (addresses.Count <= 0)
		{
			return;
		}
		lock (ExistingStartAddressesLock)
		{
			foreach (StartAddress address in addresses)
			{
				ExistingStartAddresses.Remove(address);
			}
		}
		addresses.Clear();
	}

	private static Uri UriToLower(Uri url)
	{
		return new Uri(url.ToString().ToLower(CultureInfo.InvariantCulture));
	}

	public IEnumerator GetEnumerator()
	{
		return addresses.GetEnumerator();
	}

	public bool Exists(Uri address)
	{
		DataVerification.ThrowIfNull(address, "address");
		return addresses.Exists((StartAddress current) => 0 == string.Compare(current.ToString(), address.ToString(), StringComparison.OrdinalIgnoreCase));
	}

	public void Add(Uri address)
	{
		if (address == null)
		{
			throw new ArgumentNullException("address");
		}
		VerifyStartAddresses(new Uri[1] { address });
		StartAddress startAddress = address as StartAddress;
		if (startAddress == null)
		{
			startAddress = new StartAddress(address.AbsoluteUri);
		}
		AddAddressHelper(startAddress);
		parent.Update();
	}

	public void Remove(Uri address)
	{
		if (parent.CrawlStatus != CrawlStatus.Idle && (!parent.Parent.Parent.SearchApplication.SearchApi.IsSearchApplicationPaused() || (parent.Parent.Parent.SearchApplication.SearchApi.GetPauseCrawlsReasons() & 0x80) == 0))
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ModifyCrawlingContentSource));
		}
		DataVerification.ThrowIfNull(address, "address");
		ULS.SendTraceTag(4071831u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Removing start address '{0}'.", address.ToString());
		StartAddress startAddress = addresses.FirstOrDefault((StartAddress a) => address == a);
		bool flag = startAddress != null;
		if (startAddress != null)
		{
			addresses.Remove(startAddress);
		}
		lock (ExistingStartAddressesLock)
		{
			ExistingStartAddresses.Remove(address);
		}
		if (!flag)
		{
			ULS.SendTraceTag(4071832u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Start address {0} not found.", address.ToString());
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { address.ToString() }));
		}
		parent.Update();
	}

	public void Remove(Uri[] addresses)
	{
		if (parent.CrawlStatus != CrawlStatus.Idle && (!parent.Parent.Parent.SearchApplication.SearchApi.IsSearchApplicationPaused() || (parent.Parent.Parent.SearchApplication.SearchApi.GetPauseCrawlsReasons() & 0x80) == 0))
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ModifyCrawlingContentSource));
		}
		DataVerification.ThrowIfNull(addresses, "addresses");
		string text = string.Empty;
		foreach (Uri uri in addresses)
		{
			text = text + uri.ToString() + ';';
		}
		ULS.SendTraceTag(4286111u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Removing start addresses '{0}'.", text);
		bool flag = true;
		string text2 = string.Empty;
		lock (ExistingStartAddressesLock)
		{
			foreach (Uri address in addresses)
			{
				List<StartAddress> source = this.addresses;
				Func<StartAddress, bool> predicate = (StartAddress a) => address == a;
				StartAddress item = source.FirstOrDefault(predicate);
				if (!this.addresses.Remove(item))
				{
					flag = false;
					text2 = text2 + address.ToString() + ";";
				}
				ExistingStartAddresses.Remove(address);
			}
		}
		parent.Update();
		if (!flag)
		{
			ULS.SendTraceTag(4286112u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Start address {0} not found.", text2);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { text2 }));
		}
	}

	public void Set(Uri[] startAddresses)
	{
		VerifyStartAddresses(startAddresses);
		if (parent.CrawlStatus != CrawlStatus.Idle)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (Uri uri in startAddresses)
			{
				if (uri != null)
				{
					dictionary.Add(uri.ToString(), 0);
				}
			}
			foreach (StartAddress address in addresses)
			{
				if (!dictionary.ContainsKey(address.ToString()))
				{
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ModifyCrawlingContentSource));
				}
			}
		}
		ClearStartAddresses();
		foreach (Uri uri2 in startAddresses)
		{
			AddAddressHelper(new StartAddress(uri2.AbsoluteUri));
		}
		parent.Update();
	}

	public void Clear()
	{
		ClearStartAddresses();
		parent.Update();
	}
}
