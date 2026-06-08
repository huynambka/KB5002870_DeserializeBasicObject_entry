using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001527 RID: 5415
	internal class SPListTemplateElement : SPElementDefinition, IComparable<SPListTemplateElement>
	{
		// Token: 0x1700442F RID: 17455
		// (get) Token: 0x0600DDCA RID: 56778 RVA: 0x00574724 File Offset: 0x00572924
		public static string RootTag
		{
			get
			{
				return "ListTemplate";
			}
		}

		// Token: 0x17004430 RID: 17456
		// (get) Token: 0x0600DDCB RID: 56779 RVA: 0x0057472B File Offset: 0x0057292B
		public string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17004431 RID: 17457
		// (get) Token: 0x0600DDCC RID: 56780 RVA: 0x00574738 File Offset: 0x00572938
		public string DisplayName
		{
			get
			{
				return base.GetRootAttrVal("DisplayName");
			}
		}

		// Token: 0x17004432 RID: 17458
		// (get) Token: 0x0600DDCD RID: 56781 RVA: 0x00574745 File Offset: 0x00572945
		public string Type
		{
			get
			{
				return base.GetRootAttrVal("Type");
			}
		}

		// Token: 0x17004433 RID: 17459
		// (get) Token: 0x0600DDCE RID: 56782 RVA: 0x00574752 File Offset: 0x00572952
		public string BaseType
		{
			get
			{
				return base.GetRootAttrVal("BaseType");
			}
		}

		// Token: 0x17004434 RID: 17460
		// (get) Token: 0x0600DDCF RID: 56783 RVA: 0x0057475F File Offset: 0x0057295F
		public string OnQuickLaunch
		{
			get
			{
				return base.GetRootAttrVal("OnQuickLaunch");
			}
		}

		// Token: 0x17004435 RID: 17461
		// (get) Token: 0x0600DDD0 RID: 56784 RVA: 0x0057476C File Offset: 0x0057296C
		public string SecurityBits
		{
			get
			{
				return base.GetRootAttrVal("SecurityBits");
			}
		}

		// Token: 0x17004436 RID: 17462
		// (get) Token: 0x0600DDD1 RID: 56785 RVA: 0x00574779 File Offset: 0x00572979
		public int Sequence
		{
			get
			{
				return base.GetRootAttrAsInt32("Sequence", int.MaxValue);
			}
		}

		// Token: 0x17004437 RID: 17463
		// (get) Token: 0x0600DDD2 RID: 56786 RVA: 0x0057478B File Offset: 0x0057298B
		public string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x17004438 RID: 17464
		// (get) Token: 0x0600DDD3 RID: 56787 RVA: 0x00574798 File Offset: 0x00572998
		public string Image
		{
			get
			{
				return base.GetRootAttrVal("Image");
			}
		}

		// Token: 0x17004439 RID: 17465
		// (get) Token: 0x0600DDD4 RID: 56788 RVA: 0x005747A5 File Offset: 0x005729A5
		public string NewPage
		{
			get
			{
				return base.GetRootAttrVal("NewPage");
			}
		}

		// Token: 0x1700443A RID: 17466
		// (get) Token: 0x0600DDD5 RID: 56789 RVA: 0x005747B2 File Offset: 0x005729B2
		public string EditPage
		{
			get
			{
				return base.GetRootAttrVal("EditPage");
			}
		}

		// Token: 0x1700443B RID: 17467
		// (get) Token: 0x0600DDD6 RID: 56790 RVA: 0x005747BF File Offset: 0x005729BF
		public string SyncType
		{
			get
			{
				return base.GetRootAttrVal("SyncType");
			}
		}

		// Token: 0x0600DDD7 RID: 56791 RVA: 0x005747CC File Offset: 0x005729CC
		int IComparable<SPListTemplateElement>.CompareTo(SPListTemplateElement ltplOtherElement)
		{
			int sequence = ltplOtherElement.Sequence;
			return this.Sequence - sequence;
		}
	}
}
