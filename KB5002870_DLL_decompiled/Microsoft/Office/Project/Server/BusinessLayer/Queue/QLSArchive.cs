using System;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSArchive : QLSWithLazyBlob<QLSArchiveBlob>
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

	public Guid ArchiveUID
	{
		get
		{
			return base.QLSBlob.ArchiveUID;
		}
		set
		{
			base.QLSBlob.ArchiveUID = value;
		}
	}

	public int RetentionPolicy
	{
		get
		{
			return base.QLSBlob.RetentionPolicy;
		}
		set
		{
			base.QLSBlob.RetentionPolicy = value;
		}
	}

	public QLSArchive(object blob)
		: base(blob)
	{
	}
}
