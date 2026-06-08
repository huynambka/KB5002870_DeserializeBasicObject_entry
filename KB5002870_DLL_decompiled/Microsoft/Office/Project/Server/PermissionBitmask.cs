using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server;

[Serializable]
internal sealed class PermissionBitmask : IEnumerable<Guid>, IEnumerable
{
	[NonSerialized]
	private PermissionMetadata.PermissionType _permissionType;

	private BitArray _bitArray;

	public bool this[Guid permissionUid]
	{
		get
		{
			int permissionBitIndex = PermissionMetadata.GetPermissionBitIndex(permissionUid, _permissionType);
			if (permissionBitIndex < _bitArray.Length)
			{
				return _bitArray[permissionBitIndex];
			}
			return false;
		}
	}

	public PermissionBitmask(PermissionMetadata.PermissionType permissionType, IEnumerable<Guid> permissionUids)
	{
		_permissionType = permissionType;
		List<int> list = new List<int>();
		foreach (Guid permissionUid in permissionUids)
		{
			list.Add(PermissionMetadata.GetPermissionBitIndex(permissionUid, _permissionType));
		}
		_bitArray = new BitArray((!list.Any()) ? 1 : (list.Max() + 1), defaultValue: false);
		foreach (int item in list)
		{
			_bitArray.Set(item, value: true);
		}
	}

	public IEnumerator<Guid> GetEnumerator()
	{
		for (int i = 0; i < _bitArray.Length; i++)
		{
			if (_bitArray[i])
			{
				yield return PermissionMetadata.GetPermissionUidFromBitIndex(i, _permissionType);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
