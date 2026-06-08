using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200096C RID: 2412
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 320)]
	internal struct SPPersistedObjectContainerFields
	{
		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x060063CD RID: 25549 RVA: 0x002EF22C File Offset: 0x002ED42C
		public unsafe string NameAsString
		{
			get
			{
				fixed (char* ptr = &this.Name.FixedElementField)
				{
					string text;
					if (*ptr == '\0')
					{
						text = string.Empty;
					}
					else
					{
						text = new string(ptr);
					}
					return text;
				}
			}
		}

		// Token: 0x060063CE RID: 25550 RVA: 0x002EF25D File Offset: 0x002ED45D
		public SPPersistedObjectContainerFields(SPPersistedObject obj)
		{
			this = new SPPersistedObjectContainerFields(obj.Id, obj.ParentId, obj.GetType().GUID, obj.Status, obj.Version, obj.Name);
		}

		// Token: 0x060063CF RID: 25551 RVA: 0x002EF290 File Offset: 0x002ED490
		public unsafe SPPersistedObjectContainerFields(Guid id, Guid parentId, Guid classId, SPObjectStatus status, long version, string name)
		{
			this.Id = id;
			this.ParentId = parentId;
			this.ClassId = classId;
			this.Status = status;
			this.Version = version;
			fixed (char* ptr = &this.Name.FixedElementField)
			{
				fixed (char* ptr2 = name)
				{
					SPChunkedStringBuffer.Vmemcpystr(ptr, ptr2, name.Length);
					for (int i = name.Length; i < 130; i++)
					{
						ptr[i] = '\0';
					}
				}
			}
		}

		// Token: 0x060063D0 RID: 25552 RVA: 0x002EF310 File Offset: 0x002ED510
		public override string ToString()
		{
			Type type = SPTypeSerializer.s_TypeGuidMap[this.ClassId];
			return string.Format(CultureInfo.InvariantCulture, "[Name=[{0}], Id=[{1}], ParentId=[{2}], ClassId=[{3}] [{4}], Status=[{5}], Version=[{6}]]", new object[]
			{
				this.NameAsString,
				this.Id,
				this.ParentId,
				this.ClassId,
				(type == null) ? string.Empty : type.FullName,
				this.Status,
				this.Version
			});
		}

		// Token: 0x04003B8D RID: 15245
		private const int s_maxNameChars = 130;

		// Token: 0x04003B8E RID: 15246
		[FieldOffset(0)]
		public Guid Id;

		// Token: 0x04003B8F RID: 15247
		[FieldOffset(16)]
		public Guid ParentId;

		// Token: 0x04003B90 RID: 15248
		[FieldOffset(32)]
		public Guid ClassId;

		// Token: 0x04003B91 RID: 15249
		[FieldOffset(48)]
		public long Version;

		// Token: 0x04003B92 RID: 15250
		[FieldOffset(56)]
		public SPObjectStatus Status;

		// Token: 0x04003B93 RID: 15251
		[FixedBuffer(typeof(char), 130)]
		[FieldOffset(60)]
		public SPPersistedObjectContainerFields.<Name>e__FixedBuffer0 Name;

		// Token: 0x0200096D RID: 2413
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Size = 260)]
		public struct <Name>e__FixedBuffer0
		{
			// Token: 0x04003B94 RID: 15252
			public char FixedElementField;
		}
	}
}
