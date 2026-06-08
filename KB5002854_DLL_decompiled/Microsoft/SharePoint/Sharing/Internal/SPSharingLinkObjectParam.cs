using System;

namespace Microsoft.SharePoint.Sharing.Internal;

internal class SPSharingLinkObjectParam : IEquatable<SPSharingLinkObjectParam>
{
	internal bool IsFolder => Type == SPSharedObjectType.Folder;

	internal Guid UniqueId { get; set; }

	internal SPSharedObjectType Type { get; set; }

	internal SPSharingLinkObjectParam(SPSharedObjectType type, Guid uniqueId)
	{
		Type = type;
		UniqueId = uniqueId;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as SPSharingLinkObjectParam);
	}

	public override int GetHashCode()
	{
		return UniqueId.GetHashCode() ^ Type.GetHashCode();
	}

	public bool Equals(SPSharingLinkObjectParam other)
	{
		if (other != null && UniqueId == other.UniqueId)
		{
			return Type == other.Type;
		}
		return false;
	}
}
