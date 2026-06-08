using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x0200168B RID: 5771
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	internal struct SPOWSVariant
	{
		// Token: 0x04009361 RID: 37729
		[FieldOffset(0)]
		public int int32Val;

		// Token: 0x04009362 RID: 37730
		[FieldOffset(0)]
		public short int16Val;

		// Token: 0x04009363 RID: 37731
		[FieldOffset(0)]
		public byte uint8Val;

		// Token: 0x04009364 RID: 37732
		[FieldOffset(0)]
		public double doubleVal;

		// Token: 0x04009365 RID: 37733
		[FieldOffset(0)]
		public byte boolVal;

		// Token: 0x04009366 RID: 37734
		[FieldOffset(0)]
		public double timeVal;

		// Token: 0x04009367 RID: 37735
		[FieldOffset(0)]
		public unsafe char* pwzVal;

		// Token: 0x04009368 RID: 37736
		[FieldOffset(0)]
		public unsafe sbyte* pszVal;

		// Token: 0x04009369 RID: 37737
		[FieldOffset(0)]
		public unsafe byte* pbVal;

		// Token: 0x0400936A RID: 37738
		[FieldOffset(0)]
		public unsafe Guid* guidVal;

		// Token: 0x0400936B RID: 37739
		[FieldOffset(0)]
		public unsafe char* pwzToken;

		// Token: 0x0400936C RID: 37740
		[FieldOffset(0)]
		public long int64Val;

		// Token: 0x0400936D RID: 37741
		[FieldOffset(0)]
		public IntPtr pvectorVal;

		// Token: 0x0400936E RID: 37742
		[FieldOffset(8)]
		public OWSDBTYPE type;

		// Token: 0x0400936F RID: 37743
		[FieldOffset(12)]
		public uint len;

		// Token: 0x04009370 RID: 37744
		[FieldOffset(16)]
		public uint pos;

		// Token: 0x04009371 RID: 37745
		[FieldOffset(20)]
		public byte bAllocated;
	}
}
