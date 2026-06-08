using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSActiveCacheSave : QLSWithLazyBlob<QLSActiveCacheSaveBlob>
{
	internal bool WriteLockAcquired
	{
		get
		{
			return base.QLSBlob.WriteLockAcquired;
		}
		set
		{
			base.QLSBlob.WriteLockAcquired = value;
		}
	}

	internal Guid ProjectGuid
	{
		get
		{
			return base.QLSBlob.ProjectGuid;
		}
		set
		{
			base.QLSBlob.ProjectGuid = value;
		}
	}

	internal Guid UserGuid
	{
		get
		{
			return base.QLSBlob.UserGuid;
		}
		set
		{
			base.QLSBlob.UserGuid = value;
		}
	}

	internal Guid SessionGuid
	{
		get
		{
			return base.QLSBlob.SessionGuid;
		}
		set
		{
			base.QLSBlob.SessionGuid = value;
		}
	}

	internal DataStoreEnum Store
	{
		get
		{
			return base.QLSBlob.Store;
		}
		set
		{
			base.QLSBlob.Store = value;
		}
	}

	internal bool IgnoreCheckOutSession
	{
		get
		{
			return base.QLSBlob.IgnoreCheckOutSession;
		}
		set
		{
			base.QLSBlob.IgnoreCheckOutSession = value;
		}
	}

	internal QLSActiveCacheSave(object blob)
		: base(blob)
	{
	}
}
