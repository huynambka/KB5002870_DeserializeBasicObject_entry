using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 320)]
internal struct SPPersistedObjectContainerFields
{
	private const int s_maxNameChars = 130;

	[FieldOffset(0)]
	public Guid Id;

	[FieldOffset(16)]
	public Guid ParentId;

	[FieldOffset(32)]
	public Guid ClassId;

	[FieldOffset(48)]
	public long Version;

	[FieldOffset(56)]
	public SPObjectStatus Status;

	[FieldOffset(60)]
	public unsafe fixed char Name[130];

	public unsafe string NameAsString
	{
		get
		{
			fixed (char* name = Name)
			{
				if (*name == '\0')
				{
					return string.Empty;
				}
				return new string(name);
			}
		}
	}

	public SPPersistedObjectContainerFields(SPPersistedObject obj)
		: this(obj.Id, obj.ParentId, obj.GetType().GUID, obj.Status, obj.Version, obj.Name)
	{
	}

	public unsafe SPPersistedObjectContainerFields(Guid id, Guid parentId, Guid classId, SPObjectStatus status, long version, string name)
	{
		Id = id;
		ParentId = parentId;
		ClassId = classId;
		Status = status;
		Version = version;
		fixed (char* name2 = Name)
		{
			fixed (char* src = name)
			{
				SPChunkedStringBuffer.Vmemcpystr(name2, src, name.Length);
				for (int i = name.Length; i < 130; i++)
				{
					name2[i] = '\0';
				}
			}
		}
	}

	public override string ToString()
	{
		Type type = SPTypeSerializer.s_TypeGuidMap[ClassId];
		return string.Format(CultureInfo.InvariantCulture, "[Name=[{0}], Id=[{1}], ParentId=[{2}], ClassId=[{3}] [{4}], Status=[{5}], Version=[{6}]]", NameAsString, Id, ParentId, ClassId, (type == null) ? string.Empty : type.FullName, Status, Version);
	}
}
