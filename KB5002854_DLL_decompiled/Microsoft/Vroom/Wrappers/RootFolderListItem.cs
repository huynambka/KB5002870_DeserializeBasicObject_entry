using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

internal class RootFolderListItem : ISPListItem, IHaveCTag, IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	private readonly ISPFolder rootFolder;

	private readonly IFeatureHelper featureHelper;

	private static readonly Guid LastModifiedDateTimeForRootKillSwitch = Guid.Parse("FE705D67-A1CB-4C74-A5C0-769AF27726F1");

	public int ChildCount => rootFolder.ItemCount;

	public ISPUser CreatedBy => null;

	public DateTimeOffset? CreatedDateTime => rootFolder.ParentList.Created;

	public string CTag => null;

	public DateTimeOffset? DatePictureTaken => null;

	public bool IsDeleted => false;

	public string Description => null;

	public string ETag => null;

	public int Id => 0;

	public bool IsFile => false;

	public bool IsFolder => true;

	public ISPUser LastModifiedBy => null;

	public DateTimeOffset? LastModifiedDateTime
	{
		get
		{
			if (featureHelper.IsKilled(LastModifiedDateTimeForRootKillSwitch, "02/28/2018", "LastModifiedDateTimeForRootKillSwitch"))
			{
				return rootFolder.ParentList.Modified;
			}
			return rootFolder.ParentList.LastItemModifiedDate;
		}
	}

	public string Name => "root";

	public ISPList ParentList
	{
		get
		{
			return rootFolder.ParentList;
		}
		set
		{
			rootFolder.ParentList = value;
		}
	}

	public string ParentUrl => null;

	public Guid ParentUniqueId => Guid.Empty;

	public Hashtable Properties => rootFolder.Properties;

	public string ProgId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string ServerRedirectedUrl => null;

	public long Size => rootFolder.StorageMetrics.TotalFileStreamSize;

	public Guid UniqueId => rootFolder.UniqueId;

	public string Url => rootFolder.Url;

	public string WebDavUrl => WebUrl;

	public string WebUrl
	{
		get
		{
			if (featureHelper.IsKilled(VroomSPConstants.KillSwitches.UseSPResourcePathForUrls, "20180321", "UseSPResourcePathForUrls"))
			{
				return SPUrlUtility.CombineUrl(rootFolder.ParentList.Web.Url, rootFolder.Url);
			}
			return SPUrlUtility.CombineUrl(rootFolder.ParentList.Web.Path.ToUri().AbsoluteUri, rootFolder.Url);
		}
	}

	public byte[] XorHash => null;

	public object this[string fieldName] => null;

	public RootFolderListItem(ISPFolder underlying, IFeatureHelper featureHelper)
	{
		if (underlying.ParentList.RootFolderUniqueId != underlying.UniqueId)
		{
			throw new ArgumentException("Provided argument is not a root folder", "underlying");
		}
		this.featureHelper = featureHelper;
		rootFolder = underlying;
	}

	public DateTime GetValueAsDateTime(string name, bool shouldThrowIfMissing = true)
	{
		throw new NotImplementedException();
	}

	public object GetValueAsObject(string name, bool shouldThrowIfMissing)
	{
		throw new NotImplementedException();
	}

	public string GetValueAsString(string name, bool shouldThrowIfMissing)
	{
		throw new NotImplementedException();
	}

	public void UpdateItem()
	{
		rootFolder.UpdateFolder();
	}
}
