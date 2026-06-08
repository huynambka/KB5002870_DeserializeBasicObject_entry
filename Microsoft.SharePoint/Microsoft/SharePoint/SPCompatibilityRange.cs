using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02003064 RID: 12388
	[SubsetCallableType]
	[ClientCallableType(Name = "CompatibilityRange", ServerTypeId = "{3a64e199-fbe8-4277-960b-9067471cf64b}")]
	public class SPCompatibilityRange
	{
		// Token: 0x0601DF82 RID: 122754 RVA: 0x00A59180 File Offset: 0x00A57380
		public SPCompatibilityRange(int minCompat, int maxCompat)
		{
			this.Initialize(minCompat, maxCompat);
		}

		// Token: 0x0601DF83 RID: 122755 RVA: 0x00A59190 File Offset: 0x00A57390
		public SPCompatibilityRange(string serialization)
		{
			string[] array = serialization.Split(new char[] { ',' });
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (array.Length == 2 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2))
			{
				this.Initialize(num, num2);
				return;
			}
			if (array.Length != 1)
			{
				throw new SPException("Invalid Compatibility Range serialization");
			}
			string text = array[0].Trim().ToLower();
			if (int.TryParse(text, out num3))
			{
				this.Initialize(num3, num3);
				return;
			}
			if (text == "allversions" || text == "all")
			{
				this.Initialize(SPCompatibilityRange.AllVersions.MinCompatibilityLevel, SPCompatibilityRange.AllVersions.MaxCompatibilityLevel);
				return;
			}
			if (text == "oldversions" || text == "old")
			{
				this.Initialize(SPCompatibilityRange.OldVersions.MinCompatibilityLevel, SPCompatibilityRange.OldVersions.MaxCompatibilityLevel);
				return;
			}
			if (text == "newversion" || text == "new")
			{
				this.Initialize(SPCompatibilityRange.NewVersion.MinCompatibilityLevel, SPCompatibilityRange.NewVersion.MaxCompatibilityLevel);
				return;
			}
			throw new SPException("Invalid Compatibility Range serialization");
		}

		// Token: 0x0601DF84 RID: 122756 RVA: 0x00A592CD File Offset: 0x00A574CD
		private void Initialize(int minCompat, int maxCompat)
		{
			if (minCompat > maxCompat || minCompat < 0 || maxCompat < 0)
			{
				throw new SPException("Invalid Compatibility Range. 0 <= Min <= Max");
			}
			this.m_minCompatibilityLevel = minCompat;
			this.m_maxCompatibilityLevel = maxCompat;
		}

		// Token: 0x0601DF85 RID: 122757 RVA: 0x00A592F4 File Offset: 0x00A574F4
		public string Serialize()
		{
			return this.MinCompatibilityLevel + ','.ToString() + this.MaxCompatibilityLevel;
		}

		// Token: 0x0601DF86 RID: 122758 RVA: 0x00A59326 File Offset: 0x00A57526
		public bool Equals(SPCompatibilityRange otherRange)
		{
			return otherRange != null && this.MinCompatibilityLevel == otherRange.MinCompatibilityLevel && this.MaxCompatibilityLevel == otherRange.MaxCompatibilityLevel;
		}

		// Token: 0x17009A3E RID: 39486
		// (get) Token: 0x0601DF87 RID: 122759 RVA: 0x00A5934B File Offset: 0x00A5754B
		public static SPCompatibilityRange DefaultCompatibilityRange
		{
			get
			{
				return SPCompatibilityRange.NewVersion;
			}
		}

		// Token: 0x17009A3F RID: 39487
		// (get) Token: 0x0601DF88 RID: 122760 RVA: 0x00A59352 File Offset: 0x00A57552
		public static SPCompatibilityRange OldVersions
		{
			get
			{
				return new SPCompatibilityRange(14, 14);
			}
		}

		// Token: 0x17009A40 RID: 39488
		// (get) Token: 0x0601DF89 RID: 122761 RVA: 0x00A5935D File Offset: 0x00A5755D
		public static SPCompatibilityRange NewVersion
		{
			get
			{
				return new SPCompatibilityRange(15, 15);
			}
		}

		// Token: 0x17009A41 RID: 39489
		// (get) Token: 0x0601DF8A RID: 122762 RVA: 0x00A59368 File Offset: 0x00A57568
		public static SPCompatibilityRange AllVersions
		{
			get
			{
				return new SPCompatibilityRange(14, 15);
			}
		}

		// Token: 0x17009A42 RID: 39490
		// (get) Token: 0x0601DF8B RID: 122763 RVA: 0x00A59373 File Offset: 0x00A57573
		// (set) Token: 0x0601DF8C RID: 122764 RVA: 0x00A5937B File Offset: 0x00A5757B
		public int MaxCompatibilityLevel
		{
			get
			{
				return this.m_maxCompatibilityLevel;
			}
			set
			{
				this.m_maxCompatibilityLevel = value;
			}
		}

		// Token: 0x17009A43 RID: 39491
		// (get) Token: 0x0601DF8D RID: 122765 RVA: 0x00A59384 File Offset: 0x00A57584
		// (set) Token: 0x0601DF8E RID: 122766 RVA: 0x00A5938C File Offset: 0x00A5758C
		public int MinCompatibilityLevel
		{
			get
			{
				return this.m_minCompatibilityLevel;
			}
			set
			{
				this.m_minCompatibilityLevel = value;
			}
		}

		// Token: 0x17009A44 RID: 39492
		// (get) Token: 0x0601DF8F RID: 122767 RVA: 0x00A59395 File Offset: 0x00A57595
		public int DefaultCompatibilityLevel
		{
			get
			{
				return Math.Min(15, this.MaxCompatibilityLevel);
			}
		}

		// Token: 0x0601DF90 RID: 122768 RVA: 0x00A593A4 File Offset: 0x00A575A4
		public bool IsValid(int CompatibilityLevel)
		{
			return this.MinCompatibilityLevel <= CompatibilityLevel && CompatibilityLevel <= this.MaxCompatibilityLevel;
		}

		// Token: 0x0601DF91 RID: 122769 RVA: 0x00A593C0 File Offset: 0x00A575C0
		internal void Validate(int CompatibilityLevel)
		{
			if (!this.IsValid(CompatibilityLevel))
			{
				throw new SPException(string.Concat(new object[]
				{
					"Compatibility Level ",
					CompatibilityLevel,
					" out of CompatibilityRange ",
					this.Serialize()
				}));
			}
		}

		// Token: 0x17009A45 RID: 39493
		// (get) Token: 0x0601DF92 RID: 122770 RVA: 0x00A5940B File Offset: 0x00A5760B
		public bool Singular
		{
			get
			{
				return this.Length == 1;
			}
		}

		// Token: 0x17009A46 RID: 39494
		// (get) Token: 0x0601DF93 RID: 122771 RVA: 0x00A59416 File Offset: 0x00A57616
		internal int Length
		{
			get
			{
				return 1 + (this.MaxCompatibilityLevel - this.MinCompatibilityLevel);
			}
		}

		// Token: 0x17009A47 RID: 39495
		// (get) Token: 0x0601DF94 RID: 122772 RVA: 0x00A59428 File Offset: 0x00A57628
		internal int[] CompatibilityLevels
		{
			get
			{
				int[] array = new int[this.Length];
				for (int i = this.MinCompatibilityLevel; i <= this.MaxCompatibilityLevel; i++)
				{
					array[i - this.MinCompatibilityLevel] = i;
				}
				return array;
			}
		}

		// Token: 0x0601DF95 RID: 122773 RVA: 0x00A59463 File Offset: 0x00A57663
		public SPCompatibilityRange ConstrainByRange(SPCompatibilityRange CompatibilityRange)
		{
			return CompatibilityRange.ImposeOnRange(this);
		}

		// Token: 0x0601DF96 RID: 122774 RVA: 0x00A5946C File Offset: 0x00A5766C
		public SPCompatibilityRange ImposeOnRange(SPCompatibilityRange CompatibilityRange)
		{
			return new SPCompatibilityRange(this.ImposeOnLevel(CompatibilityRange.MinCompatibilityLevel), this.ImposeOnLevel(CompatibilityRange.MaxCompatibilityLevel));
		}

		// Token: 0x0601DF97 RID: 122775 RVA: 0x00A5948C File Offset: 0x00A5768C
		public int ImposeOnLevel(int CompatibilityLevel)
		{
			int num = Math.Min(CompatibilityLevel, this.MaxCompatibilityLevel);
			return Math.Max(num, this.MinCompatibilityLevel);
		}

		// Token: 0x040190A5 RID: 102565
		private const char separator = ',';

		// Token: 0x040190A6 RID: 102566
		private int m_maxCompatibilityLevel;

		// Token: 0x040190A7 RID: 102567
		private int m_minCompatibilityLevel;
	}
}
