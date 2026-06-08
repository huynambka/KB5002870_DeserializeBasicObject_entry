using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSArchiveRestoreBlob
{
	private int _eGlobalRank;

	private int _eGlobalCounter;

	public int EGlobalRank
	{
		get
		{
			return _eGlobalRank;
		}
		set
		{
			_eGlobalRank = value;
		}
	}

	public int EGlobalCounter
	{
		get
		{
			return _eGlobalCounter;
		}
		set
		{
			_eGlobalCounter = value;
		}
	}
}
