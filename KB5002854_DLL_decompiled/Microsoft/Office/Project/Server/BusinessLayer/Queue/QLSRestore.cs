using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSRestore : QLSWithLazyBlob<QLSRestoreBlob>
{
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

	public Guid VersionUID
	{
		get
		{
			return base.QLSBlob.VersionUID;
		}
		set
		{
			base.QLSBlob.VersionUID = value;
		}
	}

	public int RevNextSeed
	{
		get
		{
			return base.QLSBlob.RevNextSeed;
		}
		set
		{
			base.QLSBlob.RevNextSeed = value;
		}
	}

	public int RevRank
	{
		get
		{
			return base.QLSBlob.RevRank;
		}
		set
		{
			base.QLSBlob.RevRank = value;
		}
	}

	public QLSRestore(object blob)
		: base(blob)
	{
	}
}
