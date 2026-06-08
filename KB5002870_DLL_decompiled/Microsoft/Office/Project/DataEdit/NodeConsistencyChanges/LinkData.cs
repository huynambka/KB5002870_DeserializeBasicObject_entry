using System;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class LinkData
{
	public Guid Uid { get; set; }

	public Guid PredTaskUid { get; set; }

	public Guid SuccTaskUid { get; set; }

	public int Type { get; set; }

	public int Lag { get; set; }

	public short LagFormat { get; set; }

	public override bool Equals(object obj)
	{
		if (obj is LinkData linkData)
		{
			return linkData.Uid == Uid;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Uid.GetHashCode();
	}
}
