using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-100B-0000-0000-000000000000")]
public struct sListItemWithBlob
{
	[MarshalAs(UnmanagedType.BStr)]
	public string Id;

	[MarshalAs(UnmanagedType.BStr)]
	public string UniqueId;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;

	[MarshalAs(UnmanagedType.BStr)]
	public string FolderURL;

	[MarshalAs(UnmanagedType.BStr)]
	public string DisplayURL;

	[MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
	public byte[] PackedListItem;

	internal void Init(string id, string uniqueId, string lastModified, string folderURL, string displayURL, CListItem listItem)
	{
		Id = id;
		UniqueId = uniqueId;
		LastModified = lastModified;
		FolderURL = folderURL;
		DisplayURL = displayURL;
		PackedListItem = listItem.SerializeListItem();
		if (PackedListItem.Length > 8000)
		{
			PackedListItem = null;
		}
	}
}
