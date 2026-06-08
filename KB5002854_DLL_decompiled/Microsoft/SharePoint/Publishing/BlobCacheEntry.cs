using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
internal class BlobCacheEntry
{
	public enum TransferStatus
	{
		NoPublishedVersionExists,
		FileNotYetTransferred,
		FilePresent,
		FileTransferInProgress
	}

	public class SortByUsageCount : IComparer
	{
		public int Compare(object obj1, object obj2)
		{
			KeyValuePair<string, BlobCacheEntry> keyValuePair = (KeyValuePair<string, BlobCacheEntry>)obj1;
			KeyValuePair<string, BlobCacheEntry> keyValuePair2 = (KeyValuePair<string, BlobCacheEntry>)obj2;
			int result = 0;
			if (keyValuePair.Value != null && keyValuePair2.Value != null && keyValuePair.Value.HitCount > keyValuePair2.Value.HitCount)
			{
				result = 1;
			}
			else if (keyValuePair.Value != null && keyValuePair2.Value != null && keyValuePair.Value.HitCount < keyValuePair2.Value.HitCount)
			{
				result = -1;
			}
			else if (keyValuePair.Value != null && keyValuePair2.Value == null)
			{
				result = 1;
			}
			else if (keyValuePair.Value == null && keyValuePair2.Value != null)
			{
				result = -1;
			}
			return result;
		}
	}

	private const int BlobCacheVersion = 5;

	[NonSerialized]
	private InTransferInfo inTransferInfo;

	private TransferStatus transferStatus = TransferStatus.FileNotYetTransferred;

	private bool anonymousVisibile;

	private DraftVisibilityType draftVisibility;

	private string etag;

	private DateTime timeLastModified;

	private string localPath;

	private string serverRelativePath;

	private string checkedInPath;

	private bool cacheable;

	private Guid webId;

	private Guid siteId;

	private Guid listId;

	private int itemId = -1;

	private Guid acl;

	private long size;

	private int hitCount;

	private int checkedOutUserId;

	private int draftOwnerId;

	private bool isPublished;

	private bool isHostHeaderMode;

	private Guid listItemUniqueId;

	private string siteUrl;

	private int webTemplateId;

	private string farmLabel;

	private Guid contentDbId;

	private int fileUIVersion;

	public InTransferInfo InTransferInfo
	{
		get
		{
			return inTransferInfo;
		}
		set
		{
			inTransferInfo = value;
		}
	}

	public TransferStatus Status
	{
		get
		{
			return transferStatus;
		}
		set
		{
			transferStatus = value;
		}
	}

	public bool AnonymousVisible
	{
		get
		{
			return anonymousVisibile;
		}
		set
		{
			anonymousVisibile = value;
		}
	}

	public DraftVisibilityType DraftVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return draftVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			draftVisibility = value;
		}
	}

	public string Etag
	{
		get
		{
			return etag;
		}
		set
		{
			etag = value;
		}
	}

	public DateTime TimeLastModified
	{
		get
		{
			return timeLastModified;
		}
		set
		{
			timeLastModified = value;
		}
	}

	public string LocalPath
	{
		get
		{
			if (IsHostHeaderMode)
			{
				return BlobCache.HostNamedSites.GetNewLocalPath(SiteId, localPath);
			}
			return localPath;
		}
		set
		{
			localPath = value;
		}
	}

	public string ServerRelativePath
	{
		get
		{
			return serverRelativePath;
		}
		set
		{
			serverRelativePath = value;
		}
	}

	public string CheckedInPath
	{
		get
		{
			return checkedInPath;
		}
		set
		{
			checkedInPath = value;
		}
	}

	public bool Cacheable
	{
		get
		{
			return cacheable;
		}
		set
		{
			cacheable = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	public Guid ListId
	{
		get
		{
			return listId;
		}
		set
		{
			listId = value;
		}
	}

	public int ItemId
	{
		get
		{
			return itemId;
		}
		set
		{
			itemId = value;
		}
	}

	public Guid Acl
	{
		get
		{
			return acl;
		}
		set
		{
			acl = value;
		}
	}

	public long Size
	{
		get
		{
			return size;
		}
		set
		{
			size = value;
		}
	}

	public int HitCount
	{
		get
		{
			return hitCount;
		}
		set
		{
			hitCount = value;
		}
	}

	public int CheckedOutUserId
	{
		get
		{
			return checkedOutUserId;
		}
		set
		{
			checkedOutUserId = value;
		}
	}

	public int DraftOwnerId
	{
		get
		{
			return draftOwnerId;
		}
		set
		{
			draftOwnerId = value;
		}
	}

	public bool IsPublished
	{
		get
		{
			return isPublished;
		}
		set
		{
			isPublished = value;
		}
	}

	public bool IsHostHeaderMode
	{
		get
		{
			return isHostHeaderMode;
		}
		set
		{
			isHostHeaderMode = value;
		}
	}

	public Guid ListItemUniqueId
	{
		get
		{
			return listItemUniqueId;
		}
		set
		{
			listItemUniqueId = value;
		}
	}

	public string SiteUrl
	{
		get
		{
			return siteUrl;
		}
		set
		{
			siteUrl = value;
		}
	}

	public int WebTemplateId
	{
		get
		{
			return webTemplateId;
		}
		set
		{
			webTemplateId = value;
		}
	}

	public string FarmLabel
	{
		get
		{
			return farmLabel;
		}
		set
		{
			farmLabel = value;
		}
	}

	public Guid ContentDbId
	{
		get
		{
			return contentDbId;
		}
		set
		{
			contentDbId = value;
		}
	}

	public int FileUIVersion
	{
		get
		{
			return fileUIVersion;
		}
		set
		{
			fileUIVersion = value;
		}
	}

	public static BlobCacheEntry CreateCacheEntry(string localPath, SPListItem item, SPFile file, BlobCache cache, bool isHostNamedSite, BlobGeneratedInfo generatedInfo)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		BlobCacheEntry blobCacheEntry = new BlobCacheEntry();
		SPList list = item.ListItems.List;
		SPWeb web = item.Web;
		blobCacheEntry.SiteId = item.Web.Site.ID;
		blobCacheEntry.WebId = web.ID;
		blobCacheEntry.ListId = list.ID;
		blobCacheEntry.Acl = ((SPSecurableObject)item).RoleAssignments.Id;
		blobCacheEntry.Cacheable = true;
		blobCacheEntry.TimeLastModified = DateTime.Now;
		blobCacheEntry.ItemId = ((SPItem)item).ID;
		blobCacheEntry.LocalPath = localPath;
		if (generatedInfo != null)
		{
			blobCacheEntry.ServerRelativePath = generatedInfo.GetObjectUrl(CommonUtilities.CurrentUri);
		}
		else
		{
			blobCacheEntry.ServerRelativePath = localPath;
		}
		if (file != null)
		{
			blobCacheEntry.Etag = GetFileETag(file);
		}
		else
		{
			blobCacheEntry.Etag = GetFileETag(item.File);
		}
		blobCacheEntry.IsHostHeaderMode = isHostNamedSite;
		if ((int)item.File.CheckOutType != 2)
		{
			try
			{
				blobCacheEntry.CheckedOutUserId = ((SPMember)item.File.CheckedOutBy).ID;
			}
			catch (SPException)
			{
				blobCacheEntry.CheckedOutUserId = 0;
			}
		}
		else
		{
			blobCacheEntry.CheckedOutUserId = 0;
		}
		if (item.File.Properties["vti_draftOwnerId"] != null)
		{
			blobCacheEntry.DraftOwnerId = (int)item.File.Properties["vti_draftOwnerId"];
		}
		else
		{
			blobCacheEntry.DraftOwnerId = 0;
		}
		if (file != null && (int)file.Level == 1)
		{
			blobCacheEntry.IsPublished = true;
		}
		else if ((int)item.File.Level == 1)
		{
			blobCacheEntry.IsPublished = true;
		}
		else
		{
			blobCacheEntry.Status = TransferStatus.NoPublishedVersionExists;
		}
		ListMetaData listMetaData = cache.GetListMetaData(list);
		if (listMetaData.AnonymousAccessEnabled && blobCacheEntry.Acl == listMetaData.RoleAssignmentId)
		{
			blobCacheEntry.AnonymousVisible = true;
		}
		blobCacheEntry.DraftVisibility = listMetaData.DraftVisibility;
		blobCacheEntry.Cacheable = blobCacheEntry.IsPublished;
		blobCacheEntry.SiteUrl = item.Web.Site.Url;
		blobCacheEntry.ContentDbId = item.Web.Site.ContentDatabaseId;
		blobCacheEntry.WebTemplateId = web.WebTemplateId;
		blobCacheEntry.ListItemUniqueId = item.UniqueId;
		if (file != null)
		{
			blobCacheEntry.FileUIVersion = file.UIVersion;
		}
		if (SPFarm.IsSPO && (SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
		{
			string value = string.Empty;
			((Dictionary<string, string>)(object)SPFarm.Local.InitializationSettings).TryGetValue("GridFarmLabel", out value);
			if (!string.IsNullOrWhiteSpace(value))
			{
				blobCacheEntry.FarmLabel = value;
			}
		}
		return blobCacheEntry;
	}

	internal static string GetFileETag(SPFile file)
	{
		string text = file.Properties["vti_etag"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Substring(0, checked(text.Length - 1)) + "pub\"";
		}
		return text;
	}

	public static BlobCacheEntry CreateInvalidCacheEntry(string localPath)
	{
		BlobCacheEntry blobCacheEntry = new BlobCacheEntry();
		blobCacheEntry.Cacheable = false;
		blobCacheEntry.localPath = localPath;
		return blobCacheEntry;
	}

	public void DecrementHitCount()
	{
		double num = 0.33;
		hitCount = checked((int)((double)hitCount * num));
	}

	public void Delete()
	{
		InTransferInfo inTransferInfo = InTransferInfo;
		if (inTransferInfo != null)
		{
			inTransferInfo.Deleted = true;
		}
	}

	internal void Serialize(BinaryWriter bw)
	{
		bw.Write(5);
		string str = Status.ToString();
		WriteString(bw, str);
		bw.Write(AnonymousVisible);
		WriteString(bw, Etag);
		bw.Write(TimeLastModified.Ticks);
		WriteString(bw, localPath);
		WriteString(bw, CheckedInPath);
		bw.Write(Cacheable);
		WriteBytes(bw, WebId.ToByteArray());
		WriteBytes(bw, SiteId.ToByteArray());
		WriteBytes(bw, ListId.ToByteArray());
		bw.Write(ItemId);
		WriteBytes(bw, Acl.ToByteArray());
		bw.Write(Size);
		bw.Write(HitCount);
		bw.Write(CheckedOutUserId);
		bw.Write(DraftOwnerId);
		bw.Write(IsPublished);
		bw.Write(IsHostHeaderMode);
		WriteBytes(bw, ListItemUniqueId.ToByteArray());
		WriteString(bw, SiteUrl);
		bw.Write(WebTemplateId);
		WriteString(bw, FarmLabel);
		WriteBytes(bw, ContentDbId.ToByteArray());
		bw.Write(FileUIVersion);
		WriteString(bw, serverRelativePath);
	}

	internal static BlobCacheEntry Deserialize(BinaryReader br)
	{
		BlobCacheEntry blobCacheEntry = new BlobCacheEntry();
		bool flag = false;
		bool flag2 = false;
		try
		{
			int num = br.ReadInt32();
			flag2 = true;
			if (num == 5)
			{
				blobCacheEntry.Status = (TransferStatus)Enum.Parse(typeof(TransferStatus), ReadString(br));
				blobCacheEntry.AnonymousVisible = br.ReadBoolean();
				blobCacheEntry.Etag = ReadString(br);
				long ticks = br.ReadInt64();
				blobCacheEntry.TimeLastModified = new DateTime(ticks);
				blobCacheEntry.LocalPath = ReadString(br);
				blobCacheEntry.CheckedInPath = ReadString(br);
				blobCacheEntry.Cacheable = br.ReadBoolean();
				blobCacheEntry.WebId = new Guid(ReadBytes(br));
				blobCacheEntry.SiteId = new Guid(ReadBytes(br));
				blobCacheEntry.ListId = new Guid(ReadBytes(br));
				blobCacheEntry.ItemId = br.ReadInt32();
				blobCacheEntry.Acl = new Guid(ReadBytes(br));
				blobCacheEntry.Size = br.ReadInt64();
				blobCacheEntry.HitCount = br.ReadInt32();
				blobCacheEntry.CheckedOutUserId = br.ReadInt32();
				blobCacheEntry.DraftOwnerId = br.ReadInt32();
				blobCacheEntry.IsPublished = br.ReadBoolean();
				blobCacheEntry.IsHostHeaderMode = br.ReadBoolean();
				blobCacheEntry.ListItemUniqueId = new Guid(ReadBytes(br));
				blobCacheEntry.SiteUrl = ReadString(br);
				blobCacheEntry.WebTemplateId = br.ReadInt32();
				blobCacheEntry.FarmLabel = ReadString(br);
				blobCacheEntry.ContentDbId = new Guid(ReadBytes(br));
				blobCacheEntry.FileUIVersion = br.ReadInt32();
				blobCacheEntry.ServerRelativePath = ReadString(br);
				flag = true;
			}
		}
		catch (EndOfStreamException)
		{
			blobCacheEntry = null;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1701475385u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Failed to deserialize cache due to exception {0}", ex2.ToString());
			throw new SerializationException();
		}
		if (flag2 && !flag)
		{
			ULS.SendTraceTag(1701475632u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Failed to deserialize cache");
			throw new SerializationException();
		}
		return blobCacheEntry;
	}

	private static string ReadString(BinaryReader br)
	{
		string result = string.Empty;
		int num = br.ReadInt32();
		if (num > 0)
		{
			char[] value = br.ReadChars(num);
			result = new string(value);
		}
		return result;
	}

	private static void WriteString(BinaryWriter bw, string str)
	{
		if (str == null)
		{
			str = string.Empty;
		}
		bw.Write(str.Length);
		bw.Write(str.ToCharArray());
	}

	private static byte[] ReadBytes(BinaryReader br)
	{
		int count = br.ReadInt32();
		return br.ReadBytes(count);
	}

	private static void WriteBytes(BinaryWriter bw, byte[] bytes)
	{
		bw.Write(bytes.Length);
		bw.Write(bytes);
	}
}
