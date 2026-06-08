using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019E4 RID: 6628
	internal class SqlObjectInfo
	{
		// Token: 0x06010B64 RID: 68452 RVA: 0x0067693D File Offset: 0x00674B3D
		internal SqlObjectInfo(int databaseID, int objectID, int indexID)
		{
			this.databaseID = databaseID;
			this.objectID = objectID;
			this.indexID = indexID;
		}

		// Token: 0x170052E0 RID: 21216
		// (get) Token: 0x06010B65 RID: 68453 RVA: 0x0067695A File Offset: 0x00674B5A
		internal int DatabaseID
		{
			get
			{
				return this.databaseID;
			}
		}

		// Token: 0x170052E1 RID: 21217
		// (get) Token: 0x06010B66 RID: 68454 RVA: 0x00676962 File Offset: 0x00674B62
		internal int ObjectID
		{
			get
			{
				return this.objectID;
			}
		}

		// Token: 0x170052E2 RID: 21218
		// (get) Token: 0x06010B67 RID: 68455 RVA: 0x0067696A File Offset: 0x00674B6A
		internal int IndexID
		{
			get
			{
				return this.indexID;
			}
		}

		// Token: 0x06010B68 RID: 68456 RVA: 0x00676974 File Offset: 0x00674B74
		internal bool Equals(SqlObjectInfo other)
		{
			return other != null && this.databaseID == other.databaseID && this.objectID == other.objectID && this.indexID == other.indexID && base.GetType() == other.GetType();
		}

		// Token: 0x06010B69 RID: 68457 RVA: 0x006769C7 File Offset: 0x00674BC7
		public override bool Equals(object o)
		{
			return this.Equals(o as SqlObjectInfo);
		}

		// Token: 0x06010B6A RID: 68458 RVA: 0x006769D5 File Offset: 0x00674BD5
		public override int GetHashCode()
		{
			return this.databaseID ^ this.objectID ^ this.indexID;
		}

		// Token: 0x06010B6B RID: 68459 RVA: 0x006769EB File Offset: 0x00674BEB
		public static bool operator ==(SqlObjectInfo a, SqlObjectInfo b)
		{
			return object.ReferenceEquals(a, b) || a.Equals(b);
		}

		// Token: 0x06010B6C RID: 68460 RVA: 0x006769FF File Offset: 0x00674BFF
		public static bool operator !=(SqlObjectInfo a, SqlObjectInfo b)
		{
			return !(a == b);
		}

		// Token: 0x06010B6D RID: 68461 RVA: 0x00676A0B File Offset: 0x00674C0B
		public override string ToString()
		{
			return string.Format("[{0}:{1}:{2}]", this.databaseID, this.objectID, this.indexID);
		}

		// Token: 0x0400AB7C RID: 43900
		private int databaseID;

		// Token: 0x0400AB7D RID: 43901
		private int objectID;

		// Token: 0x0400AB7E RID: 43902
		private int indexID;
	}
}
