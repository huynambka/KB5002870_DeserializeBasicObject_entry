using System;
using System.Collections;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPListItem))]
internal class SPListItemWrapper : SPWrapperBase<SPListItem>, ISPListItem, IHaveCTag, IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	private ISelma selma;

	public int ChildCount => Get((SPListItem item) => item.GetValueAsInt32("ItemChildCount") + item.GetValueAsInt32("FolderChildCount"), "ChildCount");

	public ISPUser CreatedBy => GetExpensive((SPListItem item) => ParentList.Web.GetUserFromLookupFieldValue(item.GetValueAsString("Author")), 1, "CreatedBy");

	public DateTimeOffset? CreatedDateTime => Get((SPListItem item) => item.GetValueAsDateTime("Created"), "CreatedDateTime");

	public string CTag => Get((SPListItem item) => string.Format("\"c:{{{0}}},{1}\"", item.UniqueId, item.GetValueAsString("ContentVersion")), "CTag");

	public string Description => Get((SPListItem item) => item.GetValueAsString("Description", shouldThrowIfMissing: false), "Description");

	public string ETag => Get<string>(null, "ETag");

	public int Id => Get((SPListItem item) => ((SPItem)item).ID, "Id");

	public bool IsFile => Get((SPListItem item) => (int)item.FileSystemObjectType == 0, "IsFile");

	public bool IsFolder => Get((SPListItem item) => (int)item.FileSystemObjectType == 1, "IsFolder");

	public ISPUser LastModifiedBy => GetExpensive((SPListItem item) => ParentList.Web.GetUserFromLookupFieldValue(item.GetValueAsString("Editor")), 1, "LastModifiedBy");

	public DateTimeOffset? LastModifiedDateTime => Get((SPListItem item) => item.GetValueAsDateTime("Modified"), "LastModifiedDateTime");

	public string Name => Get<string>(null, "Name");

	public ISPList ParentList
	{
		get
		{
			return GetWrapper<ISPList, SPList>(null, null, "ParentList");
		}
		set
		{
			SetWrapper<ISPList, SPList>(value, null, null, "ParentList");
		}
	}

	public string ParentUrl => Get(delegate
	{
		string url = Url;
		int num = url.LastIndexOf('/');
		return (num <= 0) ? null : url.Substring(0, num);
	}, "ParentUrl");

	public Guid ParentUniqueId => Get<Guid>(null, "ParentUniqueId");

	public string ProgId
	{
		get
		{
			return Get<string>(null, "ProgId");
		}
		set
		{
			Set(value, null, "ProgId");
		}
	}

	public Hashtable Properties => Get<Hashtable>(null, "Properties");

	public string ServerRedirectedUrl => Get<string>(null, "ServerRedirectedUrl");

	public long Size
	{
		get
		{
			if (!selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.SameSizeFieldForFoldersAndFiles, "02/21/2018", "SameSizeFieldForFoldersAndFiles"))
			{
				return Get((SPListItem item) => item.GetValueAsInt64("SMTotalFileStreamSize"), "Size");
			}
			return Get((SPListItem item) => (!IsFolder) ? item.GetValueAsInt64("File_x0020_Size") : item.GetValueAsInt64("SMTotalFileStreamSize"), "Size");
		}
	}

	public Guid UniqueId => Get<Guid>(null, "UniqueId");

	public string Url => Get<string>(null, "Url");

	public string WebDavUrl => Get(delegate(SPListItem listItem)
	{
		string text = SPUrlUtility.CombineUrl(listItem.Web.Url, listItem.Url);
		return SPHttpUtility.UrlPathEncode(text, false, true, true);
	}, "WebDavUrl");

	public string WebUrl => Get(delegate(SPListItem listItem)
	{
		if (string.IsNullOrEmpty(listItem.ServerRedirectedUrl))
		{
			string text = SPUrlUtility.CombineUrl(listItem.Web.Url, listItem.Url);
			return SPHttpUtility.UrlPathEncode(text, false, true, true);
		}
		return listItem.ServerRedirectedUrl;
	}, "WebUrl");

	public byte[] XorHash => Get<byte[]>(null, "XorHash");

	public DateTimeOffset? DatePictureTaken
	{
		get
		{
			if (!Properties.ContainsKey("vti_exif_DatePictureTaken"))
			{
				return null;
			}
			return DateTimeExtensions.EnsureKind((DateTime)Properties["vti_exif_DatePictureTaken"], DateTimeKind.Utc);
		}
	}

	public bool IsDeleted => false;

	public object this[string fieldName] => ((SPItem)base.Underlying)[fieldName];

	public SPListItemWrapper(SPListItem underlying, ISelma selma)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public DateTime GetValueAsDateTime(string name, bool shouldThrowIfMissing = true)
	{
		return base.Underlying.GetValueAsDateTime(name, shouldThrowIfMissing);
	}

	public object GetValueAsObject(string name, bool shouldThrowIfMissing)
	{
		return base.Underlying.GetValueAsObject(name, shouldThrowIfMissing);
	}

	public string GetValueAsString(string name, bool shouldThrowIfMissing)
	{
		return base.Underlying.GetValueAsString(name, shouldThrowIfMissing);
	}

	public void UpdateItem()
	{
		((SPItem)base.Underlying).Update();
		Update();
	}
}
