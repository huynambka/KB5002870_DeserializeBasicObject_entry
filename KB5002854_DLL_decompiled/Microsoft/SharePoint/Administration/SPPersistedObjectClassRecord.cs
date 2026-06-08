using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 32)]
internal struct SPPersistedObjectClassRecord
{
	[FieldOffset(0)]
	public Guid Id;

	[FieldOffset(16)]
	public Guid BaseClassId;

	public SPPersistedObjectClassRecord(Guid id, Guid baseClassId)
	{
		Id = id;
		BaseClassId = baseClassId;
	}

	public override string ToString()
	{
		Type type = SPTypeSerializer.s_TypeGuidMap[BaseClassId];
		return string.Format(CultureInfo.InvariantCulture, "Id={0}, BaseClassId={1} [{2}]", new object[3]
		{
			Id,
			BaseClassId,
			(type == null) ? string.Empty : type.FullName
		});
	}
}
