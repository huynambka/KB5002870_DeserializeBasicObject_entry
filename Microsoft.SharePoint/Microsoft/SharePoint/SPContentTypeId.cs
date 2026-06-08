using System;
using System.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001316 RID: 4886
	[SubsetCallableTreatAsExternalType]
	[ClientCallableType(Name = "ContentTypeId", ValueObject = true, ServerTypeId = "{DA0F1E90-296F-480e-BC27-CEFE51EFF241}")]
	[Serializable]
	public struct SPContentTypeId : IComparable
	{
		// Token: 0x0600C2BC RID: 49852 RVA: 0x004ECE1A File Offset: 0x004EB01A
		internal SPContentTypeId(byte[] rgb)
		{
			this.m_rgb = rgb;
			this.m_iHash = SPUtility.HexStringFromBytes(this.m_rgb).GetHashCode();
		}

		// Token: 0x0600C2BD RID: 49853 RVA: 0x004ECE3C File Offset: 0x004EB03C
		public SPContentTypeId(string id)
		{
			if (id == null)
			{
				throw new ArgumentException();
			}
			if (id.Length % 2 != 0)
			{
				throw new ArgumentException();
			}
			char[] array = id.ToCharArray();
			if (array.Length < 2 || array[0] != '0' || array[1] != 'x')
			{
				throw new ArgumentException();
			}
			int num = 2;
			int num2 = (array.Length - num) / 2;
			byte[] array2;
			if (num2 > 0)
			{
				int num3 = 0;
				array2 = new byte[num2];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (byte)(((int)SPUtility.Hex(array[num]) << 4) | (int)SPUtility.Hex(array[num + 1]));
					num += 2;
					if (num3 > 0)
					{
						num3--;
					}
					else if (array2[i] == 0)
					{
						num3 = 16;
					}
				}
				if (num3 > 0)
				{
					throw new ArgumentException();
				}
			}
			else
			{
				array2 = new byte[0];
			}
			this.m_rgb = array2;
			this.m_iHash = SPUtility.HexStringFromBytes(this.m_rgb).GetHashCode();
		}

		// Token: 0x17003A47 RID: 14919
		// (get) Token: 0x0600C2BE RID: 49854 RVA: 0x004ECF13 File Offset: 0x004EB113
		public static SPContentTypeId Empty
		{
			get
			{
				return SPContentTypeId.m_emptyId;
			}
		}

		// Token: 0x17003A48 RID: 14920
		// (get) Token: 0x0600C2BF RID: 49855 RVA: 0x004ECF1A File Offset: 0x004EB11A
		internal static SPContentTypeId Root
		{
			get
			{
				return SPContentTypeId.m_rootId;
			}
		}

		// Token: 0x0600C2C0 RID: 49856 RVA: 0x004ECF24 File Offset: 0x004EB124
		internal SPContentTypeId CreateChild(byte b)
		{
			if (b == 0)
			{
				return this.CreateChildFromGuid(Guid.NewGuid());
			}
			byte[] array = new byte[this.Length + 1];
			if (this.m_rgb != null)
			{
				Array.Copy(this.m_rgb, array, this.Length);
			}
			array[this.Length] = b;
			return new SPContentTypeId(array);
		}

		// Token: 0x0600C2C1 RID: 49857 RVA: 0x004ECF78 File Offset: 0x004EB178
		internal SPContentTypeId CreateChildFromGuid(Guid g)
		{
			byte[] array = new byte[this.Length + 1 + 16];
			if (this.m_rgb != null)
			{
				Array.Copy(this.m_rgb, array, this.Length);
			}
			array[this.Length] = 0;
			Array.Copy(g.ToByteArray(), 0, array, this.Length + 1, 16);
			return new SPContentTypeId(array);
		}

		// Token: 0x17003A49 RID: 14921
		// (get) Token: 0x0600C2C2 RID: 49858 RVA: 0x004ECFD8 File Offset: 0x004EB1D8
		public SPContentTypeId Parent
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.Length; i++)
				{
					num = i;
					if (this.m_rgb[i] == 0)
					{
						i += 16;
					}
				}
				byte[] array = null;
				if (num > 0)
				{
					array = new byte[num];
					Array.Copy(this.m_rgb, array, num);
				}
				return new SPContentTypeId(array);
			}
		}

		// Token: 0x0600C2C3 RID: 49859 RVA: 0x004ED02C File Offset: 0x004EB22C
		public bool IsChildOf(SPContentTypeId id)
		{
			if (this.Length < id.Length)
			{
				return false;
			}
			for (int i = 0; i < id.Length; i++)
			{
				if (id.m_rgb[i] != this.m_rgb[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600C2C4 RID: 49860 RVA: 0x004ED072 File Offset: 0x004EB272
		public bool IsParentOf(SPContentTypeId id)
		{
			return id.IsChildOf(this);
		}

		// Token: 0x0600C2C5 RID: 49861 RVA: 0x004ED084 File Offset: 0x004EB284
		public static SPContentTypeId FindCommonParent(SPContentTypeId id1, SPContentTypeId id2)
		{
			int num = Math.Min(id1.Length, id2.Length);
			for (int i = 0; i < num; i++)
			{
				if (id1.m_rgb[i] != id2.m_rgb[i])
				{
					num = i;
					break;
				}
				if (id1.m_rgb[i] == 0)
				{
					int num2 = Math.Min(i + 16 + 1, num);
					for (int j = i + 1; j < num2; j++)
					{
						if (id1.m_rgb[j] != id2.m_rgb[j])
						{
							num = i;
							break;
						}
					}
					i += 16;
				}
			}
			byte[] array = null;
			if (num > 0)
			{
				array = new byte[num];
				Array.Copy(id1.m_rgb, array, num);
			}
			return new SPContentTypeId(array);
		}

		// Token: 0x17003A4A RID: 14922
		// (get) Token: 0x0600C2C6 RID: 49862 RVA: 0x004ED131 File Offset: 0x004EB331
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty]
		internal string StringValue
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x0600C2C7 RID: 49863 RVA: 0x004ED13F File Offset: 0x004EB33F
		public override string ToString()
		{
			return SPUtility.HexStringFromBytes(this.m_rgb);
		}

		// Token: 0x0600C2C8 RID: 49864 RVA: 0x004ED14C File Offset: 0x004EB34C
		public override int GetHashCode()
		{
			return this.m_iHash;
		}

		// Token: 0x0600C2C9 RID: 49865 RVA: 0x004ED154 File Offset: 0x004EB354
		public int CompareTo(SPContentTypeId id)
		{
			if (object.ReferenceEquals(null, id))
			{
				return 1;
			}
			int num = Math.Min(this.Length, id.Length);
			for (int i = 0; i < num; i++)
			{
				int num2 = (int)(this.m_rgb[i] - id.m_rgb[i]);
				if (num2 != 0)
				{
					return num2;
				}
			}
			return this.Length - id.Length;
		}

		// Token: 0x0600C2CA RID: 49866 RVA: 0x004ED1B6 File Offset: 0x004EB3B6
		public override bool Equals(object o)
		{
			return o != null && o is SPContentTypeId && this.CompareTo((SPContentTypeId)o) == 0;
		}

		// Token: 0x0600C2CB RID: 49867 RVA: 0x004ED1D6 File Offset: 0x004EB3D6
		int IComparable.CompareTo(object o)
		{
			if (!(o is SPContentTypeId))
			{
				throw new ArgumentException();
			}
			return this.CompareTo((SPContentTypeId)o);
		}

		// Token: 0x0600C2CC RID: 49868 RVA: 0x004ED1F2 File Offset: 0x004EB3F2
		public static bool operator ==(SPContentTypeId id1, SPContentTypeId id2)
		{
			if (object.ReferenceEquals(null, id1))
			{
				return object.ReferenceEquals(null, id2);
			}
			return id1.CompareTo(id2) == 0;
		}

		// Token: 0x0600C2CD RID: 49869 RVA: 0x004ED21A File Offset: 0x004EB41A
		public static bool operator <=(SPContentTypeId id1, SPContentTypeId id2)
		{
			return object.ReferenceEquals(null, id1) || id1.CompareTo(id2) <= 0;
		}

		// Token: 0x0600C2CE RID: 49870 RVA: 0x004ED23A File Offset: 0x004EB43A
		public static bool operator >=(SPContentTypeId id1, SPContentTypeId id2)
		{
			if (object.ReferenceEquals(null, id1))
			{
				return object.ReferenceEquals(null, id2);
			}
			return id1.CompareTo(id2) >= 0;
		}

		// Token: 0x0600C2CF RID: 49871 RVA: 0x004ED265 File Offset: 0x004EB465
		public static bool operator !=(SPContentTypeId id1, SPContentTypeId id2)
		{
			return !(id1 == id2);
		}

		// Token: 0x0600C2D0 RID: 49872 RVA: 0x004ED271 File Offset: 0x004EB471
		public static bool operator <(SPContentTypeId id1, SPContentTypeId id2)
		{
			return !(id1 >= id2);
		}

		// Token: 0x0600C2D1 RID: 49873 RVA: 0x004ED27D File Offset: 0x004EB47D
		public static bool operator >(SPContentTypeId id1, SPContentTypeId id2)
		{
			return !(id1 <= id2);
		}

		// Token: 0x17003A4B RID: 14923
		// (get) Token: 0x0600C2D2 RID: 49874 RVA: 0x004ED289 File Offset: 0x004EB489
		internal int Length
		{
			get
			{
				if (this.m_rgb != null)
				{
					return this.m_rgb.Length;
				}
				return 0;
			}
		}

		// Token: 0x17003A4C RID: 14924
		// (get) Token: 0x0600C2D3 RID: 49875 RVA: 0x004ED2A0 File Offset: 0x004EB4A0
		internal int Generations
		{
			get
			{
				if (this.m_rgb == null)
				{
					return 0;
				}
				int i = 0;
				int num = 0;
				while (i < this.m_rgb.Length)
				{
					if (this.m_rgb[i] != 0)
					{
						i++;
					}
					else
					{
						i += 17;
					}
					num++;
				}
				return num;
			}
		}

		// Token: 0x0600C2D4 RID: 49876 RVA: 0x004ED2E2 File Offset: 0x004EB4E2
		internal byte[] ToByteArray()
		{
			return this.m_rgb;
		}

		// Token: 0x0600C2D5 RID: 49877 RVA: 0x004ED2EC File Offset: 0x004EB4EC
		internal int CountCommonBytes(SPContentTypeId id)
		{
			byte[] rgb = this.m_rgb;
			byte[] rgb2 = id.m_rgb;
			int num = 0;
			while (num < this.Length && num < id.Length && rgb[num] == rgb2[num])
			{
				num++;
			}
			return num;
		}

		// Token: 0x17003A4D RID: 14925
		// (get) Token: 0x0600C2D6 RID: 49878 RVA: 0x004ED32C File Offset: 0x004EB52C
		internal bool IsFile
		{
			get
			{
				return this.IsChildOf(SPBuiltInContentTypeId.Document);
			}
		}

		// Token: 0x17003A4E RID: 14926
		// (get) Token: 0x0600C2D7 RID: 49879 RVA: 0x004ED339 File Offset: 0x004EB539
		internal bool IsFolder
		{
			get
			{
				return this.IsChildOf(SPBuiltInContentTypeId.Folder);
			}
		}

		// Token: 0x17003A4F RID: 14927
		// (get) Token: 0x0600C2D8 RID: 49880 RVA: 0x004ED346 File Offset: 0x004EB546
		internal bool IsNonDiscussionFolder
		{
			get
			{
				return this.IsFolder && !this.IsChildOf(SPBuiltInContentTypeId.Discussion);
			}
		}

		// Token: 0x17003A50 RID: 14928
		// (get) Token: 0x0600C2D9 RID: 49881 RVA: 0x004ED360 File Offset: 0x004EB560
		internal bool IsItem
		{
			get
			{
				return !this.IsFile && !this.IsFolder;
			}
		}

		// Token: 0x17003A51 RID: 14929
		// (get) Token: 0x0600C2DA RID: 49882 RVA: 0x004ED378 File Offset: 0x004EB578
		internal bool CanBeFileOrFolder
		{
			get
			{
				int length = this.Parent.Length;
				return length == 0 || this.IsChildOf(SPBuiltInContentTypeId.Document) || this.IsChildOf(SPBuiltInContentTypeId.Folder) || (length % 17 == 0 && this.Parent.CanBeFileOrFolder);
			}
		}

		// Token: 0x0600C2DB RID: 49883 RVA: 0x004ED3CC File Offset: 0x004EB5CC
		public static SPContentTypeId BestMatch(SPContentTypeId contentTypeId, IEnumerable contentTypeIdCollection)
		{
			SPContentTypeId spcontentTypeId = SPContentTypeId.Root;
			int num = 0;
			foreach (object obj in contentTypeIdCollection)
			{
				SPContentTypeId spcontentTypeId2 = (SPContentTypeId)obj;
				int num2 = spcontentTypeId2.CountCommonBytes(contentTypeId);
				if (num2 > num)
				{
					spcontentTypeId = spcontentTypeId2;
					num = num2;
				}
				else if (num2 == num && spcontentTypeId2.Length < spcontentTypeId.Length)
				{
					spcontentTypeId = spcontentTypeId2;
				}
			}
			return spcontentTypeId;
		}

		// Token: 0x0400725D RID: 29277
		private const int c_cbGuid = 16;

		// Token: 0x0400725E RID: 29278
		private static readonly SPContentTypeId m_emptyId = new SPContentTypeId("0x00C2208B8CE6E1422CADC1C521EAB2A68B");

		// Token: 0x0400725F RID: 29279
		private static readonly byte[] m_nullByteArray = null;

		// Token: 0x04007260 RID: 29280
		private static readonly SPContentTypeId m_rootId = new SPContentTypeId(SPContentTypeId.m_nullByteArray);

		// Token: 0x04007261 RID: 29281
		private byte[] m_rgb;

		// Token: 0x04007262 RID: 29282
		private int m_iHash;
	}
}
