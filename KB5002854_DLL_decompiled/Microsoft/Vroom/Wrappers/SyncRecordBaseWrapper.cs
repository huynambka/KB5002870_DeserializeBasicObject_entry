using System;
using System.Collections;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Models;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Wrappers;

internal class SyncRecordBaseWrapper : SPWrapperBase<SyncRecordBase>, ISPListItem, IHaveCTag, IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	private ISPList list;

	public Hashtable Properties => null;

	public string ServerRedirectedUrl => null;

	public string Url => Get(delegate(SyncRecordBase syncRecordBase)
	{
		string text = (string)syncRecordBase[(SyncRecordField)14];
		if (string.IsNullOrEmpty(text))
		{
			return (string)null;
		}
		text = (text.StartsWith("/") ? text.Substring(1) : text);
		if (text.StartsWith("RootFolder", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(10);
		}
		return text;
	}, "Url");

	public int Id => Get((SyncRecordBase syncRecordBase) => syncRecordBase.InternalID, "Id");

	public string CTag => null;

	public string ETag => Get((SyncRecordBase syncRecordBase) => syncRecordBase.ETag, "ETag");

	public long Size => Get((SyncRecordBase syncRecordBase) => (!string.IsNullOrWhiteSpace(syncRecordBase.TotalSize)) ? long.Parse(syncRecordBase.TotalSize) : 0, "Size");

	public Guid UniqueId => Get((SyncRecordBase syncRecordBase) => Guid.ParseExact(syncRecordBase.UniqueKey, "n"), "UniqueId");

	public Guid ParentUniqueId => Get((SyncRecordBase syncRecordBase) => Guid.Parse(syncRecordBase.ParentKey), "ParentUniqueId");

	public ISPList ParentList
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public object this[string fieldName] => null;

	public bool IsRoot => Get((SyncRecordBase syncRecordBase) => VroomSPConstants.DeltaRootFolderName.Equals(SPResourcePath.GetDecodedUrlOrDefault(syncRecordBase.RelationshipName), StringComparison.OrdinalIgnoreCase), "IsRoot");

	public bool IsDeleted => Get((SyncRecordBase syncRecordBase) => syncRecordBase.IsDeleted, "IsDeleted");

	public byte[] XorHash => Get((SyncRecordBase syncRecordBase) => syncRecordBase.Hash, "XorHash");

	public int ChildCount => Get(delegate(SyncRecordBase syncRecordBase)
	{
		int result = 0;
		if (syncRecordBase.InternalFolderChildCount != -1 && syncRecordBase.InternalItemChildCount != -1)
		{
			result = syncRecordBase.InternalFolderChildCount + syncRecordBase.InternalItemChildCount;
		}
		else if (IsRoot)
		{
			result = ParentList.RootFolder.ItemCount;
		}
		return result;
	}, "ChildCount");

	public string ProgId
	{
		get
		{
			return Get(delegate(SyncRecordBase syncRecordBase)
			{
				SyncRecord val = (SyncRecord)(object)((syncRecordBase is SyncRecord) ? syncRecordBase : null);
				return (val != null) ? val.ProgId : null;
			}, "ProgId");
		}
		set
		{
		}
	}

	public string Description => null;

	public DateTimeOffset? DatePictureTaken => Get((Func<SyncRecordBase, DateTimeOffset?>)((SyncRecordBase syncRecordBase) => (syncRecordBase.DatePictureTaken == DateTime.MinValue) ? ((DateTime?)null) : new DateTime?(DateTimeExtensions.EnsureKind(syncRecordBase.DatePictureTaken, DateTimeKind.Utc))), "DatePictureTaken");

	public string WebDavUrl => WebUrl;

	public string WebUrl
	{
		get
		{
			string url = Url;
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			string text = SPUrlUtility.CombineUrl(ParentList.Web.Path.ToUri().AbsoluteUri, ParentList.RootFolder.Url);
			return SPHttpUtility.UrlPathEncode(FileServiceHelper.GetUrlForSyncRecord(url, text), false, true, true);
		}
	}

	public DateTimeOffset? LastModifiedDateTime
	{
		get
		{
			if (IsDeleted)
			{
				return null;
			}
			return Get((SyncRecordBase syncRecordBase) => DateTimeExtensions.EnsureKind((DateTime)syncRecordBase[(SyncRecordField)5], DateTimeKind.Utc), "LastModifiedDateTime");
		}
	}

	public DateTimeOffset? CreatedDateTime
	{
		get
		{
			if (IsDeleted)
			{
				return null;
			}
			return Get((SyncRecordBase syncRecordBase) => DateTimeExtensions.EnsureKind((DateTime)syncRecordBase[(SyncRecordField)4], DateTimeKind.Utc), "CreatedDateTime");
		}
	}

	public string Name => Get((SyncRecordBase syncRecordBase) => SPResourcePath.GetDecodedUrlOrDefault(syncRecordBase.RelationshipName), "Name");

	public ISPUser CreatedBy => GetExpensive((SyncRecordBase syncRecordBase) => ParentList.Web.GetUserFromLookupFieldValue(syncRecordBase.Author), 1, "CreatedBy");

	public ISPUser LastModifiedBy => null;

	public string ParentUrl => Get(delegate
	{
		string url = Url;
		if (url == null)
		{
			return (string)null;
		}
		url = SPUrlUtility.CombineUrl(ParentList.RootFolder.Url, url);
		int num = url.LastIndexOf('/');
		return (num <= 0) ? null : url.Substring(0, num);
	}, "ParentUrl");

	public bool IsFolder => Get((SyncRecordBase syncRecordBase) => (int)syncRecordBase.ItemType == 2, "IsFolder");

	public bool IsFile => Get((SyncRecordBase syncRecordBase) => (int)syncRecordBase.ItemType == 1, "IsFile");

	public SyncRecordBaseWrapper(SyncRecordBase underlying, ISPList list, ISelma selma)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		this.list = list;
	}

	public DateTime GetValueAsDateTime(string name, bool shouldThrowIfMissing = true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		throw new NotSupportedVroomException((ErrorType)0, "GetValueAsDateTime isnt supported on SyncRecordBase");
	}

	public object GetValueAsObject(string name, bool shouldThrowIfMissing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		throw new NotSupportedVroomException((ErrorType)0, "GetValueAsObject isnt supported on SyncRecordBase");
	}

	public string GetValueAsString(string name, bool shouldThrowIfMissing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		throw new NotSupportedVroomException((ErrorType)0, "GetValueAsString isnt supported on SyncRecordBase");
	}

	public void UpdateItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		throw new NotSupportedVroomException((ErrorType)0, "UpdateItem isnt supported on SyncRecordBase");
	}
}
