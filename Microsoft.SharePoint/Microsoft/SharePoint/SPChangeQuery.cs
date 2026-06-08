using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012E8 RID: 4840
	[ClientCallableType(Name = "ChangeQuery", ServerTypeId = "{887a7218-1232-4cfc-b78f-88d54e9d8ec7}", ValueObject = true)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeQuery
	{
		// Token: 0x17003947 RID: 14663
		// (get) Token: 0x0600BEE0 RID: 48864 RVA: 0x004D364F File Offset: 0x004D184F
		// (set) Token: 0x0600BEE1 RID: 48865 RVA: 0x004D3657 File Offset: 0x004D1857
		internal bool IncludeInternalSecurityPolicyChanges { get; set; }

		// Token: 0x0600BEE2 RID: 48866 RVA: 0x004D3660 File Offset: 0x004D1860
		public SPChangeQuery(bool AllChangeObjectTypes, bool AllChangeTypes)
		{
			if (AllChangeObjectTypes)
			{
				this.m_objectTypeMask = 65535;
			}
			else
			{
				this.m_objectTypeMask = 0;
			}
			if (AllChangeTypes)
			{
				this.m_changeTypeMaskSQL = -4096;
			}
			else
			{
				this.m_changeTypeMaskSQL = 0;
			}
			this.m_changeTokenStart = null;
			this.m_changeTokenEnd = null;
		}

		// Token: 0x0600BEE3 RID: 48867 RVA: 0x004D36BB File Offset: 0x004D18BB
		internal SPChangeQuery()
			: this(false, false)
		{
		}

		// Token: 0x17003948 RID: 14664
		// (get) Token: 0x0600BEE4 RID: 48868 RVA: 0x004D36C5 File Offset: 0x004D18C5
		// (set) Token: 0x0600BEE5 RID: 48869 RVA: 0x004D36CD File Offset: 0x004D18CD
		[ClientCallable]
		[DefaultValue(1000)]
		public long FetchLimit
		{
			get
			{
				return this.m_fetchLimit;
			}
			set
			{
				if (value < 0L || value > 2000L)
				{
					throw SPUtility.GetStandardArgumentException("FetchLimit");
				}
				if (value == 0L)
				{
					this.m_fetchLimit = 1000L;
					return;
				}
				this.m_fetchLimit = value;
			}
		}

		// Token: 0x17003949 RID: 14665
		// (get) Token: 0x0600BEE6 RID: 48870 RVA: 0x004D3701 File Offset: 0x004D1901
		// (set) Token: 0x0600BEE7 RID: 48871 RVA: 0x004D3709 File Offset: 0x004D1909
		internal int ItemId
		{
			get
			{
				return this.m_itemId;
			}
			set
			{
				if (value < 0)
				{
					throw SPUtility.GetStandardArgumentException("ItemId");
				}
				this.m_itemId = value;
			}
		}

		// Token: 0x1700394A RID: 14666
		// (get) Token: 0x0600BEE8 RID: 48872 RVA: 0x004D3721 File Offset: 0x004D1921
		// (set) Token: 0x0600BEE9 RID: 48873 RVA: 0x004D3729 File Offset: 0x004D1929
		internal SPListItem ListItem { get; set; }

		// Token: 0x1700394B RID: 14667
		// (get) Token: 0x0600BEEA RID: 48874 RVA: 0x004D3732 File Offset: 0x004D1932
		// (set) Token: 0x0600BEEB RID: 48875 RVA: 0x004D373A File Offset: 0x004D193A
		internal string PathLike
		{
			get
			{
				return this.m_pathLike;
			}
			set
			{
				this.m_pathLike = value;
			}
		}

		// Token: 0x1700394C RID: 14668
		// (get) Token: 0x0600BEEC RID: 48876 RVA: 0x004D3743 File Offset: 0x004D1943
		// (set) Token: 0x0600BEED RID: 48877 RVA: 0x004D374B File Offset: 0x004D194B
		internal bool ReadOnlyIntent
		{
			get
			{
				return this.m_readOnlyIntent;
			}
			set
			{
				this.m_readOnlyIntent = value;
			}
		}

		// Token: 0x1700394D RID: 14669
		// (get) Token: 0x0600BEEE RID: 48878 RVA: 0x004D3754 File Offset: 0x004D1954
		// (set) Token: 0x0600BEEF RID: 48879 RVA: 0x004D375C File Offset: 0x004D195C
		[ClientCallable]
		public bool RequireSecurityTrim { get; set; }

		// Token: 0x1700394E RID: 14670
		// (get) Token: 0x0600BEF0 RID: 48880 RVA: 0x004D3765 File Offset: 0x004D1965
		// (set) Token: 0x0600BEF1 RID: 48881 RVA: 0x004D376D File Offset: 0x004D196D
		[ClientCallable]
		public bool LatestFirst
		{
			get
			{
				return this.m_bLatestFirst;
			}
			set
			{
				this.m_bLatestFirst = value;
			}
		}

		// Token: 0x1700394F RID: 14671
		// (get) Token: 0x0600BEF2 RID: 48882 RVA: 0x004D3776 File Offset: 0x004D1976
		// (set) Token: 0x0600BEF3 RID: 48883 RVA: 0x004D377E File Offset: 0x004D197E
		[ClientCallable]
		public bool RecursiveAll
		{
			get
			{
				return this.m_bRecursiveAll;
			}
			set
			{
				this.m_bRecursiveAll = value;
			}
		}

		// Token: 0x17003950 RID: 14672
		// (get) Token: 0x0600BEF4 RID: 48884 RVA: 0x004D3787 File Offset: 0x004D1987
		// (set) Token: 0x0600BEF5 RID: 48885 RVA: 0x004D378F File Offset: 0x004D198F
		[ClientCallable]
		public SPChangeToken ChangeTokenStart
		{
			get
			{
				return this.m_changeTokenStart;
			}
			set
			{
				this.m_changeTokenStart = value;
			}
		}

		// Token: 0x17003951 RID: 14673
		// (get) Token: 0x0600BEF6 RID: 48886 RVA: 0x004D3798 File Offset: 0x004D1998
		// (set) Token: 0x0600BEF7 RID: 48887 RVA: 0x004D37A0 File Offset: 0x004D19A0
		[ClientCallable]
		public SPChangeToken ChangeTokenEnd
		{
			get
			{
				return this.m_changeTokenEnd;
			}
			set
			{
				this.m_changeTokenEnd = value;
			}
		}

		// Token: 0x17003952 RID: 14674
		// (get) Token: 0x0600BEF8 RID: 48888 RVA: 0x004D37A9 File Offset: 0x004D19A9
		// (set) Token: 0x0600BEF9 RID: 48889 RVA: 0x004D37B9 File Offset: 0x004D19B9
		[ClientCallable]
		public bool Item
		{
			get
			{
				return (this.m_objectTypeMask & 1) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 1;
					return;
				}
				this.m_objectTypeMask &= -2;
			}
		}

		// Token: 0x17003953 RID: 14675
		// (get) Token: 0x0600BEFA RID: 48890 RVA: 0x004D37DC File Offset: 0x004D19DC
		// (set) Token: 0x0600BEFB RID: 48891 RVA: 0x004D37EC File Offset: 0x004D19EC
		[ClientCallable]
		public bool List
		{
			get
			{
				return (this.m_objectTypeMask & 2) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 2;
					return;
				}
				this.m_objectTypeMask &= -3;
			}
		}

		// Token: 0x17003954 RID: 14676
		// (get) Token: 0x0600BEFC RID: 48892 RVA: 0x004D380F File Offset: 0x004D1A0F
		// (set) Token: 0x0600BEFD RID: 48893 RVA: 0x004D381F File Offset: 0x004D1A1F
		[ClientCallable]
		public bool Web
		{
			get
			{
				return (this.m_objectTypeMask & 4) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 4;
					return;
				}
				this.m_objectTypeMask &= -5;
			}
		}

		// Token: 0x17003955 RID: 14677
		// (get) Token: 0x0600BEFE RID: 48894 RVA: 0x004D3842 File Offset: 0x004D1A42
		// (set) Token: 0x0600BEFF RID: 48895 RVA: 0x004D3852 File Offset: 0x004D1A52
		[ClientCallable]
		public bool Site
		{
			get
			{
				return (this.m_objectTypeMask & 8) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 8;
					return;
				}
				this.m_objectTypeMask &= -9;
			}
		}

		// Token: 0x17003956 RID: 14678
		// (get) Token: 0x0600BF00 RID: 48896 RVA: 0x004D3875 File Offset: 0x004D1A75
		// (set) Token: 0x0600BF01 RID: 48897 RVA: 0x004D3886 File Offset: 0x004D1A86
		[ClientCallable]
		public bool File
		{
			get
			{
				return (this.m_objectTypeMask & 16) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 16;
					return;
				}
				this.m_objectTypeMask &= -17;
			}
		}

		// Token: 0x17003957 RID: 14679
		// (get) Token: 0x0600BF02 RID: 48898 RVA: 0x004D38AA File Offset: 0x004D1AAA
		// (set) Token: 0x0600BF03 RID: 48899 RVA: 0x004D38BB File Offset: 0x004D1ABB
		[ClientCallable]
		public bool Folder
		{
			get
			{
				return (this.m_objectTypeMask & 32) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 32;
					return;
				}
				this.m_objectTypeMask &= -33;
			}
		}

		// Token: 0x17003958 RID: 14680
		// (get) Token: 0x0600BF04 RID: 48900 RVA: 0x004D38DF File Offset: 0x004D1ADF
		// (set) Token: 0x0600BF05 RID: 48901 RVA: 0x004D38F0 File Offset: 0x004D1AF0
		[ClientCallable]
		public bool Alert
		{
			get
			{
				return (this.m_objectTypeMask & 64) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 64;
					return;
				}
				this.m_objectTypeMask &= -65;
			}
		}

		// Token: 0x17003959 RID: 14681
		// (get) Token: 0x0600BF06 RID: 48902 RVA: 0x004D3914 File Offset: 0x004D1B14
		// (set) Token: 0x0600BF07 RID: 48903 RVA: 0x004D3928 File Offset: 0x004D1B28
		[ClientCallable]
		public bool User
		{
			get
			{
				return (this.m_objectTypeMask & 128) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 128;
					return;
				}
				this.m_objectTypeMask &= -129;
			}
		}

		// Token: 0x1700395A RID: 14682
		// (get) Token: 0x0600BF08 RID: 48904 RVA: 0x004D3952 File Offset: 0x004D1B52
		// (set) Token: 0x0600BF09 RID: 48905 RVA: 0x004D3966 File Offset: 0x004D1B66
		[ClientCallable]
		public bool Group
		{
			get
			{
				return (this.m_objectTypeMask & 256) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 256;
					return;
				}
				this.m_objectTypeMask &= -257;
			}
		}

		// Token: 0x1700395B RID: 14683
		// (get) Token: 0x0600BF0A RID: 48906 RVA: 0x004D3990 File Offset: 0x004D1B90
		// (set) Token: 0x0600BF0B RID: 48907 RVA: 0x004D39A4 File Offset: 0x004D1BA4
		[ClientCallable]
		public bool ContentType
		{
			get
			{
				return (this.m_objectTypeMask & 512) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 512;
					return;
				}
				this.m_objectTypeMask &= -513;
			}
		}

		// Token: 0x1700395C RID: 14684
		// (get) Token: 0x0600BF0C RID: 48908 RVA: 0x004D39CE File Offset: 0x004D1BCE
		// (set) Token: 0x0600BF0D RID: 48909 RVA: 0x004D39E2 File Offset: 0x004D1BE2
		[ClientCallable]
		public bool Field
		{
			get
			{
				return (this.m_objectTypeMask & 1024) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 1024;
					return;
				}
				this.m_objectTypeMask &= -1025;
			}
		}

		// Token: 0x1700395D RID: 14685
		// (get) Token: 0x0600BF0E RID: 48910 RVA: 0x004D3A0C File Offset: 0x004D1C0C
		// (set) Token: 0x0600BF0F RID: 48911 RVA: 0x004D3A20 File Offset: 0x004D1C20
		[ClientCallable]
		public bool SecurityPolicy
		{
			get
			{
				return (this.m_objectTypeMask & 2048) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 2048;
					return;
				}
				this.m_objectTypeMask &= -2049;
			}
		}

		// Token: 0x1700395E RID: 14686
		// (get) Token: 0x0600BF10 RID: 48912 RVA: 0x004D3A4A File Offset: 0x004D1C4A
		// (set) Token: 0x0600BF11 RID: 48913 RVA: 0x004D3A5E File Offset: 0x004D1C5E
		[ClientCallable]
		public bool View
		{
			get
			{
				return (this.m_objectTypeMask & 4096) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 4096;
					return;
				}
				this.m_objectTypeMask &= -4097;
			}
		}

		// Token: 0x1700395F RID: 14687
		// (get) Token: 0x0600BF12 RID: 48914 RVA: 0x004D3A88 File Offset: 0x004D1C88
		// (set) Token: 0x0600BF13 RID: 48915 RVA: 0x004D3A9C File Offset: 0x004D1C9C
		internal bool FileFragment
		{
			get
			{
				return (this.m_objectTypeMask & 8192) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 8192;
					return;
				}
				this.m_objectTypeMask &= -8193;
			}
		}

		// Token: 0x17003960 RID: 14688
		// (get) Token: 0x0600BF14 RID: 48916 RVA: 0x004D3AC6 File Offset: 0x004D1CC6
		// (set) Token: 0x0600BF15 RID: 48917 RVA: 0x004D3ADA File Offset: 0x004D1CDA
		internal bool DeletedSite
		{
			get
			{
				return (this.m_objectTypeMask & 32768) != 0;
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMask |= 32768;
					return;
				}
				this.m_objectTypeMask &= -32769;
			}
		}

		// Token: 0x17003961 RID: 14689
		// (get) Token: 0x0600BF16 RID: 48918 RVA: 0x004D3B04 File Offset: 0x004D1D04
		// (set) Token: 0x0600BF17 RID: 48919 RVA: 0x004D3B18 File Offset: 0x004D1D18
		[ClientCallable]
		public bool Add
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 4096) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 4096;
					return;
				}
				this.m_changeTypeMaskSQL &= -4097;
			}
		}

		// Token: 0x17003962 RID: 14690
		// (get) Token: 0x0600BF18 RID: 48920 RVA: 0x004D3B42 File Offset: 0x004D1D42
		// (set) Token: 0x0600BF19 RID: 48921 RVA: 0x004D3B4F File Offset: 0x004D1D4F
		internal bool ListContentTypeAdd
		{
			get
			{
				return this.ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeAdd);
			}
			set
			{
				this.SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeAdd, value);
			}
		}

		// Token: 0x17003963 RID: 14691
		// (get) Token: 0x0600BF1A RID: 48922 RVA: 0x004D3B5D File Offset: 0x004D1D5D
		// (set) Token: 0x0600BF1B RID: 48923 RVA: 0x004D3B6A File Offset: 0x004D1D6A
		internal bool ListContentTypeDelete
		{
			get
			{
				return this.ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeDelete);
			}
			set
			{
				this.SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeDelete, value);
			}
		}

		// Token: 0x17003964 RID: 14692
		// (get) Token: 0x0600BF1C RID: 48924 RVA: 0x004D3B78 File Offset: 0x004D1D78
		// (set) Token: 0x0600BF1D RID: 48925 RVA: 0x004D3B8C File Offset: 0x004D1D8C
		[ClientCallable]
		public bool Update
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 8192) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 8192;
					return;
				}
				this.m_changeTypeMaskSQL &= -8193;
			}
		}

		// Token: 0x17003965 RID: 14693
		// (get) Token: 0x0600BF1E RID: 48926 RVA: 0x004D3BB6 File Offset: 0x004D1DB6
		// (set) Token: 0x0600BF1F RID: 48927 RVA: 0x004D3BCA File Offset: 0x004D1DCA
		[ClientCallable(Name = "DeleteObject")]
		public bool Delete
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 16384) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 16384;
					return;
				}
				this.m_changeTypeMaskSQL &= -16385;
			}
		}

		// Token: 0x17003966 RID: 14694
		// (get) Token: 0x0600BF20 RID: 48928 RVA: 0x004D3BF4 File Offset: 0x004D1DF4
		// (set) Token: 0x0600BF21 RID: 48929 RVA: 0x004D3C08 File Offset: 0x004D1E08
		[ClientCallable]
		public bool Rename
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 32768) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 32768;
					return;
				}
				this.m_changeTypeMaskSQL &= -32769;
			}
		}

		// Token: 0x17003967 RID: 14695
		// (get) Token: 0x0600BF22 RID: 48930 RVA: 0x004D3C32 File Offset: 0x004D1E32
		// (set) Token: 0x0600BF23 RID: 48931 RVA: 0x004D3C46 File Offset: 0x004D1E46
		[ClientCallable]
		public bool Move
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 67174400) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 67174400;
					return;
				}
				this.m_changeTypeMaskSQL &= -67174401;
			}
		}

		// Token: 0x17003968 RID: 14696
		// (get) Token: 0x0600BF24 RID: 48932 RVA: 0x004D3C70 File Offset: 0x004D1E70
		// (set) Token: 0x0600BF25 RID: 48933 RVA: 0x004D3C7D File Offset: 0x004D1E7D
		internal bool MoveInto
		{
			get
			{
				return this.ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.MoveInto);
			}
			set
			{
				this.SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.MoveInto, value);
			}
		}

		// Token: 0x17003969 RID: 14697
		// (get) Token: 0x0600BF26 RID: 48934 RVA: 0x004D3C8B File Offset: 0x004D1E8B
		// (set) Token: 0x0600BF27 RID: 48935 RVA: 0x004D3C98 File Offset: 0x004D1E98
		internal bool MoveAway
		{
			get
			{
				return this.ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.MoveAway);
			}
			set
			{
				this.SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.MoveAway, value);
			}
		}

		// Token: 0x1700396A RID: 14698
		// (get) Token: 0x0600BF28 RID: 48936 RVA: 0x004D3CA6 File Offset: 0x004D1EA6
		// (set) Token: 0x0600BF29 RID: 48937 RVA: 0x004D3CBA File Offset: 0x004D1EBA
		[ClientCallable]
		public bool Restore
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 131072) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 131072;
					return;
				}
				this.m_changeTypeMaskSQL &= -131073;
			}
		}

		// Token: 0x1700396B RID: 14699
		// (get) Token: 0x0600BF2A RID: 48938 RVA: 0x004D3CE4 File Offset: 0x004D1EE4
		// (set) Token: 0x0600BF2B RID: 48939 RVA: 0x004D3CF1 File Offset: 0x004D1EF1
		internal bool ScopeAdd
		{
			get
			{
				return this.ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ScopeAdd);
			}
			set
			{
				this.SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ScopeAdd, value);
			}
		}

		// Token: 0x1700396C RID: 14700
		// (get) Token: 0x0600BF2C RID: 48940 RVA: 0x004D3CFF File Offset: 0x004D1EFF
		// (set) Token: 0x0600BF2D RID: 48941 RVA: 0x004D3D0C File Offset: 0x004D1F0C
		internal bool ScopeDelete
		{
			get
			{
				return this.ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ScopeDelete);
			}
			set
			{
				this.SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ScopeDelete, value);
			}
		}

		// Token: 0x1700396D RID: 14701
		// (get) Token: 0x0600BF2E RID: 48942 RVA: 0x004D3D1A File Offset: 0x004D1F1A
		// (set) Token: 0x0600BF2F RID: 48943 RVA: 0x004D3D2E File Offset: 0x004D1F2E
		[ClientCallable]
		public bool RoleDefinitionAdd
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 262144) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 262144;
					return;
				}
				this.m_changeTypeMaskSQL &= -262145;
			}
		}

		// Token: 0x1700396E RID: 14702
		// (get) Token: 0x0600BF30 RID: 48944 RVA: 0x004D3D58 File Offset: 0x004D1F58
		// (set) Token: 0x0600BF31 RID: 48945 RVA: 0x004D3D6C File Offset: 0x004D1F6C
		[ClientCallable]
		public bool RoleDefinitionDelete
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 8388608) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 8388608;
					return;
				}
				this.m_changeTypeMaskSQL &= -8388609;
			}
		}

		// Token: 0x1700396F RID: 14703
		// (get) Token: 0x0600BF32 RID: 48946 RVA: 0x004D3D96 File Offset: 0x004D1F96
		// (set) Token: 0x0600BF33 RID: 48947 RVA: 0x004D3DAA File Offset: 0x004D1FAA
		[ClientCallable]
		public bool RoleDefinitionUpdate
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 16777216) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 16777216;
					return;
				}
				this.m_changeTypeMaskSQL &= -16777217;
			}
		}

		// Token: 0x17003970 RID: 14704
		// (get) Token: 0x0600BF34 RID: 48948 RVA: 0x004D3DD4 File Offset: 0x004D1FD4
		// (set) Token: 0x0600BF35 RID: 48949 RVA: 0x004D3DE8 File Offset: 0x004D1FE8
		[ClientCallable]
		public bool RoleAssignmentAdd
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 524288) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 524288;
					return;
				}
				this.m_changeTypeMaskSQL &= -524289;
			}
		}

		// Token: 0x17003971 RID: 14705
		// (get) Token: 0x0600BF36 RID: 48950 RVA: 0x004D3E12 File Offset: 0x004D2012
		// (set) Token: 0x0600BF37 RID: 48951 RVA: 0x004D3E26 File Offset: 0x004D2026
		[ClientCallable]
		public bool RoleAssignmentDelete
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 33554432) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 33554432;
					return;
				}
				this.m_changeTypeMaskSQL &= -33554433;
			}
		}

		// Token: 0x17003972 RID: 14706
		// (get) Token: 0x0600BF38 RID: 48952 RVA: 0x004D3E50 File Offset: 0x004D2050
		// (set) Token: 0x0600BF39 RID: 48953 RVA: 0x004D3E64 File Offset: 0x004D2064
		[ClientCallable]
		public bool GroupMembershipAdd
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 2097152) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 2097152;
					return;
				}
				this.m_changeTypeMaskSQL &= -2097153;
			}
		}

		// Token: 0x17003973 RID: 14707
		// (get) Token: 0x0600BF3A RID: 48954 RVA: 0x004D3E8E File Offset: 0x004D208E
		// (set) Token: 0x0600BF3B RID: 48955 RVA: 0x004D3EA2 File Offset: 0x004D20A2
		[ClientCallable]
		public bool GroupMembershipDelete
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 4194304) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 4194304;
					return;
				}
				this.m_changeTypeMaskSQL &= -4194305;
			}
		}

		// Token: 0x17003974 RID: 14708
		// (get) Token: 0x0600BF3C RID: 48956 RVA: 0x004D3ECC File Offset: 0x004D20CC
		// (set) Token: 0x0600BF3D RID: 48957 RVA: 0x004D3EE0 File Offset: 0x004D20E0
		[ClientCallable]
		public bool SystemUpdate
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 1048576) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 1048576;
					return;
				}
				this.m_changeTypeMaskSQL &= -1048577;
			}
		}

		// Token: 0x17003975 RID: 14709
		// (get) Token: 0x0600BF3E RID: 48958 RVA: 0x004D3F0A File Offset: 0x004D210A
		// (set) Token: 0x0600BF3F RID: 48959 RVA: 0x004D3F21 File Offset: 0x004D2121
		[ClientCallable]
		internal bool Activity
		{
			get
			{
				return ((long)this.m_changeTypeMaskSQL & -2147483648L) != 0L;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= int.MinValue;
					return;
				}
				this.m_changeTypeMaskSQL &= int.MaxValue;
			}
		}

		// Token: 0x17003976 RID: 14710
		// (get) Token: 0x0600BF40 RID: 48960 RVA: 0x004D3F4B File Offset: 0x004D214B
		// (set) Token: 0x0600BF41 RID: 48961 RVA: 0x004D3F5F File Offset: 0x004D215F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal bool Dirty
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 1073741824) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 1073741824;
					return;
				}
				this.m_changeTypeMaskSQL &= -1073741825;
			}
		}

		// Token: 0x17003977 RID: 14711
		// (get) Token: 0x0600BF42 RID: 48962 RVA: 0x004D3F89 File Offset: 0x004D2189
		// (set) Token: 0x0600BF43 RID: 48963 RVA: 0x004D3F9D File Offset: 0x004D219D
		[ClientCallable]
		public bool Navigation
		{
			get
			{
				return (this.m_changeTypeMaskSQL & 134217728) != 0;
			}
			set
			{
				if (value)
				{
					this.m_changeTypeMaskSQL |= 134217728;
					return;
				}
				this.m_changeTypeMaskSQL &= -134217729;
			}
		}

		// Token: 0x17003978 RID: 14712
		// (get) Token: 0x0600BF44 RID: 48964 RVA: 0x004D3FC7 File Offset: 0x004D21C7
		// (set) Token: 0x0600BF45 RID: 48965 RVA: 0x004D3FCF File Offset: 0x004D21CF
		internal bool IgnoreStartTokenNotFoundError
		{
			get
			{
				return this.m_ignoreStartTokenNotFoundError;
			}
			set
			{
				this.m_ignoreStartTokenNotFoundError = value;
			}
		}

		// Token: 0x17003979 RID: 14713
		// (get) Token: 0x0600BF46 RID: 48966 RVA: 0x004D3FD8 File Offset: 0x004D21D8
		// (set) Token: 0x0600BF47 RID: 48967 RVA: 0x004D3FE0 File Offset: 0x004D21E0
		internal bool TrackChangeTokenFromFuture { get; set; }

		// Token: 0x1700397A RID: 14714
		// (get) Token: 0x0600BF48 RID: 48968 RVA: 0x004D3FE9 File Offset: 0x004D21E9
		// (set) Token: 0x0600BF49 RID: 48969 RVA: 0x004D3FF1 File Offset: 0x004D21F1
		internal bool IncludeSecurityChangesForRegularUser { get; set; }

		// Token: 0x1700397B RID: 14715
		// (get) Token: 0x0600BF4A RID: 48970 RVA: 0x004D3FFA File Offset: 0x004D21FA
		// (set) Token: 0x0600BF4B RID: 48971 RVA: 0x004D4002 File Offset: 0x004D2202
		internal bool IncludeUserInfo { get; set; }

		// Token: 0x0600BF4C RID: 48972 RVA: 0x004D400B File Offset: 0x004D220B
		private bool ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL type)
		{
			return (this.m_changeTypeMaskSQL & (int)type) != 0;
		}

		// Token: 0x0600BF4D RID: 48973 RVA: 0x004D401B File Offset: 0x004D221B
		private void SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL type, bool value)
		{
			if (value)
			{
				this.m_changeTypeMaskSQL |= (int)type;
				return;
			}
			this.m_changeTypeMaskSQL &= (int)(~(int)type);
		}

		// Token: 0x0600BF4E RID: 48974 RVA: 0x004D4040 File Offset: 0x004D2240
		internal void TurnOffAllSecurityChanges()
		{
			this.GroupMembershipAdd = false;
			this.GroupMembershipDelete = false;
			this.RoleAssignmentAdd = false;
			this.RoleAssignmentDelete = false;
			this.RoleDefinitionAdd = false;
			this.RoleDefinitionDelete = false;
			this.RoleDefinitionUpdate = false;
			this.ScopeAdd = false;
			this.ScopeDelete = false;
			this.SecurityPolicy = false;
			this.Group = false;
			this.User = false;
			this.IncludeInternalSecurityPolicyChanges = false;
		}

		// Token: 0x040070A5 RID: 28837
		internal int m_objectTypeMask;

		// Token: 0x040070A6 RID: 28838
		internal int m_changeTypeMaskSQL;

		// Token: 0x040070A7 RID: 28839
		private SPChangeToken m_changeTokenStart;

		// Token: 0x040070A8 RID: 28840
		private SPChangeToken m_changeTokenEnd;

		// Token: 0x040070A9 RID: 28841
		private long m_fetchLimit = 1000L;

		// Token: 0x040070AA RID: 28842
		private int m_itemId;

		// Token: 0x040070AB RID: 28843
		private string m_pathLike;

		// Token: 0x040070AC RID: 28844
		private bool m_bLatestFirst;

		// Token: 0x040070AD RID: 28845
		private bool m_bRecursiveAll;

		// Token: 0x040070AE RID: 28846
		private bool m_readOnlyIntent;

		// Token: 0x040070AF RID: 28847
		private bool m_ignoreStartTokenNotFoundError;

		// Token: 0x040070B0 RID: 28848
		internal SPList OptimizedSyncQueryList;
	}
}
