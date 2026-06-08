using System;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class LinkData : ILinkData
{
	public Guid linkGuid { get; set; }

	public Guid predecessorTaskGuid { get; set; }

	public Guid successorTaskGuid { get; set; }

	public short linkType { get; set; }

	public int linkLag { get; set; }

	public short linkLagFormat { get; set; }
}
