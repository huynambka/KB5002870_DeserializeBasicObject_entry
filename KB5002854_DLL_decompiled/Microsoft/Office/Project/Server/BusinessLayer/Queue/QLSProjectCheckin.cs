using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSProjectCheckin : QLSWithLazyBlob<QLSProjectCheckinBlob>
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

	internal bool Force
	{
		get
		{
			return base.QLSBlob.Force;
		}
		set
		{
			base.QLSBlob.Force = value;
		}
	}

	internal byte[] OAuthToken
	{
		get
		{
			return base.QLSBlob.OAuthToken;
		}
		set
		{
			base.QLSBlob.OAuthToken = value;
		}
	}

	internal QLSProjectCheckin(object blob)
		: base(blob)
	{
	}
}
