using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 32)]
internal struct SPPersistedObjectDependencyRecord
{
	[FieldOffset(0)]
	public Guid ObjectId;

	[FieldOffset(16)]
	public Guid DependantId;

	public SPPersistedObjectDependencyRecord(Guid objectId, Guid dependantId)
	{
		ObjectId = objectId;
		DependantId = dependantId;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "ObjectId={0}, DependantId={1}", new object[2] { ObjectId, DependantId });
	}
}
