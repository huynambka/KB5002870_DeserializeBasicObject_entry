using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038D4 RID: 14548
	internal abstract class VirtualNavigationWebPart
	{
		// Token: 0x06021B42 RID: 138050 RVA: 0x00BBEB2C File Offset: 0x00BBCD2C
		public static bool ProvisionInstance(string startingNode, Page page, out VirtualNavigationWebPart instance)
		{
			instance = null;
			if (string.IsNullOrEmpty(startingNode) || !startingNode.StartsWith("sid:", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			int num;
			if (!int.TryParse(startingNode.Substring(4), out num))
			{
				return false;
			}
			string text;
			if (!VirtualNavigationWebPart.KeyToIdMapping.TryGetValue(num, out text))
			{
				return false;
			}
			if (page == null)
			{
				return false;
			}
			PageImpressionManager current = PageImpressionManager.GetCurrent(page);
			if (current == null || current.Page == null)
			{
				return false;
			}
			if (num == 1002)
			{
				instance = new TopVirtualNavigationWebPart(current);
			}
			else
			{
				instance = new LeftVirtualNavigationWebPart(current);
			}
			if (instance == null)
			{
				return false;
			}
			PageImpressionWebPart pageImpressionWebPart = current.Page.AddWebPart(instance.Id, instance.GetType().Name);
			instance.RegisterPageImpressionWebPart(pageImpressionWebPart);
			return true;
		}

		// Token: 0x1700A950 RID: 43344
		// (get) Token: 0x06021B43 RID: 138051
		public abstract string Id { get; }

		// Token: 0x1700A951 RID: 43345
		// (get) Token: 0x06021B44 RID: 138052
		public abstract string Name { get; }

		// Token: 0x1700A952 RID: 43346
		// (get) Token: 0x06021B45 RID: 138053
		public abstract VirtualNavigationWebPart.NavigationDirection Direction { get; }

		// Token: 0x1700A953 RID: 43347
		// (get) Token: 0x06021B46 RID: 138054 RVA: 0x00BBEBD9 File Offset: 0x00BBCDD9
		public virtual string ListType
		{
			get
			{
				return this.DefaultListType;
			}
		}

		// Token: 0x1700A954 RID: 43348
		// (get) Token: 0x06021B47 RID: 138055 RVA: 0x00BBEBE1 File Offset: 0x00BBCDE1
		public virtual Guid ListId
		{
			get
			{
				return this.DefaultListId;
			}
		}

		// Token: 0x1700A955 RID: 43349
		// (get) Token: 0x06021B48 RID: 138056 RVA: 0x00BBEBE9 File Offset: 0x00BBCDE9
		// (set) Token: 0x06021B49 RID: 138057 RVA: 0x00BBEBF1 File Offset: 0x00BBCDF1
		public PageImpressionManager PageImpressionManager { get; protected set; }

		// Token: 0x1700A956 RID: 43350
		// (get) Token: 0x06021B4A RID: 138058 RVA: 0x00BBEBFA File Offset: 0x00BBCDFA
		// (set) Token: 0x06021B4B RID: 138059 RVA: 0x00BBEC02 File Offset: 0x00BBCE02
		public PageImpressionWebPart PageImpressionWebPart { get; private set; }

		// Token: 0x06021B4C RID: 138060 RVA: 0x00BBEC0B File Offset: 0x00BBCE0B
		internal bool RegisterPageImpressionWebPart(PageImpressionWebPart pageImpressionWebPart)
		{
			if (pageImpressionWebPart == null)
			{
				return false;
			}
			this.PageImpressionWebPart = pageImpressionWebPart;
			return true;
		}

		// Token: 0x06021B4D RID: 138061 RVA: 0x00BBEC1C File Offset: 0x00BBCE1C
		internal PageImpressionList AddList()
		{
			if (this.PageImpressionWebPart == null)
			{
				return null;
			}
			PageImpressionList pageImpressionList = this.PageImpressionWebPart.AddList(this.ListId, false);
			pageImpressionList.ListType = this.ListType;
			return pageImpressionList;
		}

		// Token: 0x0401B1A2 RID: 111010
		private Guid DefaultListId = new Guid("3CB4AAAB-8799-4c15-99A2-031C672FFC4F");

		// Token: 0x0401B1A3 RID: 111011
		private string DefaultListType = "Menu";

		// Token: 0x0401B1A4 RID: 111012
		protected static readonly string TopNavigationWebPartId = "2AC7AE1A-3395-475a-A73A-1E0ECF21DA50";

		// Token: 0x0401B1A5 RID: 111013
		protected static readonly string LeftNavigationWebPartId = "7B4BAE1E-32F3-4a9c-8240-73F1F6C545E5";

		// Token: 0x0401B1A6 RID: 111014
		private static readonly Dictionary<int, string> KeyToIdMapping = new Dictionary<int, string>
		{
			{
				1002,
				VirtualNavigationWebPart.TopNavigationWebPartId
			},
			{
				1025,
				VirtualNavigationWebPart.LeftNavigationWebPartId
			}
		};

		// Token: 0x020038D5 RID: 14549
		public enum NavigationDirection
		{
			// Token: 0x0401B1AA RID: 111018
			TopNavigation,
			// Token: 0x0401B1AB RID: 111019
			LeftNavigation,
			// Token: 0x0401B1AC RID: 111020
			Other
		}
	}
}
