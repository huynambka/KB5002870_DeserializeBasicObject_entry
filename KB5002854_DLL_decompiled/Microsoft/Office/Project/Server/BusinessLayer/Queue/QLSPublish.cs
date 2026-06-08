using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSPublish : QLSWithLazyBlob<QLSPublishBlob>
{
	public bool FullPublish
	{
		get
		{
			return base.QLSBlob.FullPublish;
		}
		set
		{
			base.QLSBlob.FullPublish = value;
		}
	}

	public Guid ProjectUID
	{
		get
		{
			return base.QLSBlob.ProjectUID;
		}
		set
		{
			base.QLSBlob.ProjectUID = value;
		}
	}

	public int LastPubRev
	{
		get
		{
			return base.QLSBlob.LastPubRev;
		}
		set
		{
			base.QLSBlob.LastPubRev = value;
		}
	}

	public int LastPubSum
	{
		get
		{
			return base.QLSBlob.LastPubSum;
		}
		set
		{
			base.QLSBlob.LastPubSum = value;
		}
	}

	public bool WssSiteExists
	{
		get
		{
			return base.QLSBlob.WssSiteExists;
		}
		set
		{
			base.QLSBlob.WssSiteExists = value;
		}
	}

	public bool WSSSiteCreationQueued
	{
		get
		{
			return base.QLSBlob.WssSiteCreationQueued;
		}
		set
		{
			base.QLSBlob.WssSiteCreationQueued = value;
		}
	}

	public bool ExistsInPublishedStore
	{
		get
		{
			return base.QLSBlob.ExistsInPublishedStore;
		}
		set
		{
			base.QLSBlob.ExistsInPublishedStore = value;
		}
	}

	public int LockWaitCount
	{
		get
		{
			return base.QLSBlob.LockWaitCount;
		}
		set
		{
			base.QLSBlob.LockWaitCount = value;
		}
	}

	public string WssURL
	{
		get
		{
			return base.QLSBlob.WssURL;
		}
		set
		{
			base.QLSBlob.WssURL = value;
		}
	}

	public Guid ProjectSiteModeFeatureUID
	{
		get
		{
			return base.QLSBlob.ProjectSiteModeFeatureUID;
		}
		set
		{
			base.QLSBlob.ProjectSiteModeFeatureUID = value;
		}
	}

	public int InitialPublishStatus
	{
		get
		{
			return base.QLSBlob.InitialPublishStatus;
		}
		set
		{
			base.QLSBlob.InitialPublishStatus = value;
		}
	}

	public bool GotWriteLock
	{
		get
		{
			return base.QLSBlob.GotWriteLock;
		}
		set
		{
			base.QLSBlob.GotWriteLock = value;
		}
	}

	public QLSPublish(object blob)
		: base(blob)
	{
	}
}
