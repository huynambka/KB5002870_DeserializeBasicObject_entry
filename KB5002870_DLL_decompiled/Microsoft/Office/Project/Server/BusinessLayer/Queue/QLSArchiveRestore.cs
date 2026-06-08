using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSArchiveRestore : QLSWithLazyBlob<QLSArchiveRestoreBlob>
{
	public int EGlobalRank
	{
		get
		{
			return base.QLSBlob.EGlobalRank;
		}
		set
		{
			base.QLSBlob.EGlobalRank = value;
		}
	}

	public int EGlobalCounter
	{
		get
		{
			return base.QLSBlob.EGlobalCounter;
		}
		set
		{
			base.QLSBlob.EGlobalCounter = value;
		}
	}

	public QLSArchiveRestore(object blob)
		: base(blob)
	{
	}
}
