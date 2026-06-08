using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001334 RID: 4916
	internal class SPCustomViewElement : SPElementDefinition, IComparable<SPCustomViewElement>
	{
		// Token: 0x17003B2F RID: 15151
		// (get) Token: 0x0600C4C6 RID: 50374 RVA: 0x004F75C6 File Offset: 0x004F57C6
		public static string RootTag
		{
			get
			{
				return "CustomView";
			}
		}

		// Token: 0x17003B30 RID: 15152
		// (get) Token: 0x0600C4C7 RID: 50375 RVA: 0x004F75CD File Offset: 0x004F57CD
		public string ListType
		{
			get
			{
				return base.GetRootAttrVal("ListType");
			}
		}

		// Token: 0x17003B31 RID: 15153
		// (get) Token: 0x0600C4C8 RID: 50376 RVA: 0x004F75DA File Offset: 0x004F57DA
		public string ListViewType
		{
			get
			{
				return base.GetRootAttrVal("ListViewType");
			}
		}

		// Token: 0x17003B32 RID: 15154
		// (get) Token: 0x0600C4C9 RID: 50377 RVA: 0x004F75E7 File Offset: 0x004F57E7
		public int Sequence
		{
			get
			{
				return base.GetRootAttrAsInt32("Sequence", int.MaxValue);
			}
		}

		// Token: 0x17003B33 RID: 15155
		// (get) Token: 0x0600C4CA RID: 50378 RVA: 0x004F75F9 File Offset: 0x004F57F9
		public string Title
		{
			get
			{
				return base.GetRootAttrVal("Title");
			}
		}

		// Token: 0x17003B34 RID: 15156
		// (get) Token: 0x0600C4CB RID: 50379 RVA: 0x004F7606 File Offset: 0x004F5806
		public string Type
		{
			get
			{
				return base.GetRootAttrVal("Type");
			}
		}

		// Token: 0x17003B35 RID: 15157
		// (get) Token: 0x0600C4CC RID: 50380 RVA: 0x004F7613 File Offset: 0x004F5813
		public string ViewChromeTemplateId
		{
			get
			{
				return base.GetRootAttrVal("ViewChromeTemplateId");
			}
		}

		// Token: 0x17003B36 RID: 15158
		// (get) Token: 0x0600C4CD RID: 50381 RVA: 0x004F7620 File Offset: 0x004F5820
		public string AccessKey
		{
			get
			{
				return base.GetRootAttrVal("AccessKey");
			}
		}

		// Token: 0x17003B37 RID: 15159
		// (get) Token: 0x0600C4CE RID: 50382 RVA: 0x004F762D File Offset: 0x004F582D
		public string ImageName
		{
			get
			{
				return base.GetRootAttrVal("ImageName");
			}
		}

		// Token: 0x17003B38 RID: 15160
		// (get) Token: 0x0600C4CF RID: 50383 RVA: 0x004F763A File Offset: 0x004F583A
		public int ImageWidth
		{
			get
			{
				return base.GetRootAttrAsInt32("ImageWidth", int.MaxValue);
			}
		}

		// Token: 0x17003B39 RID: 15161
		// (get) Token: 0x0600C4D0 RID: 50384 RVA: 0x004F764C File Offset: 0x004F584C
		public int ImageHeight
		{
			get
			{
				return base.GetRootAttrAsInt32("ImageHeight", int.MaxValue);
			}
		}

		// Token: 0x0600C4D1 RID: 50385 RVA: 0x004F7660 File Offset: 0x004F5860
		int IComparable<SPCustomViewElement>.CompareTo(SPCustomViewElement cvwOtherView)
		{
			int sequence = cvwOtherView.Sequence;
			return this.Sequence - sequence;
		}

		// Token: 0x040073AC RID: 29612
		internal const string c_tagCustomView = "CustomView";

		// Token: 0x040073AD RID: 29613
		internal const string c_attrListType = "ListType";

		// Token: 0x040073AE RID: 29614
		internal const string c_attrListViewType = "ListViewType";

		// Token: 0x040073AF RID: 29615
		internal const string c_attrSequence = "Sequence";

		// Token: 0x040073B0 RID: 29616
		internal const string c_attrTitle = "Title";

		// Token: 0x040073B1 RID: 29617
		internal const string c_attrType = "Type";

		// Token: 0x040073B2 RID: 29618
		internal const string c_attrViewChromeTemplateId = "ViewChromeTemplateId";

		// Token: 0x040073B3 RID: 29619
		internal const string c_attrAccessKey = "AccessKey";

		// Token: 0x040073B4 RID: 29620
		internal const string c_attrImageName = "ImageName";

		// Token: 0x040073B5 RID: 29621
		internal const string c_attrImageWidth = "ImageWidth";

		// Token: 0x040073B6 RID: 29622
		internal const string c_attrImageHeight = "ImageHeight";
	}
}
