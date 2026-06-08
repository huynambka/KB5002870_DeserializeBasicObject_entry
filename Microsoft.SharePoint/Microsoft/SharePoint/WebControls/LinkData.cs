using System;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200230F RID: 8975
	internal class LinkData
	{
		// Token: 0x17006918 RID: 26904
		// (get) Token: 0x06016072 RID: 90226 RVA: 0x0086C3A8 File Offset: 0x0086A5A8
		// (set) Token: 0x06016073 RID: 90227 RVA: 0x0086C3B0 File Offset: 0x0086A5B0
		public string Id { get; private set; }

		// Token: 0x17006919 RID: 26905
		// (get) Token: 0x06016074 RID: 90228 RVA: 0x0086C3B9 File Offset: 0x0086A5B9
		// (set) Token: 0x06016075 RID: 90229 RVA: 0x0086C3C1 File Offset: 0x0086A5C1
		public int MenuGroupId { get; private set; }

		// Token: 0x1700691A RID: 26906
		// (get) Token: 0x06016076 RID: 90230 RVA: 0x0086C3CA File Offset: 0x0086A5CA
		// (set) Token: 0x06016077 RID: 90231 RVA: 0x0086C3D2 File Offset: 0x0086A5D2
		public int Sequence { get; private set; }

		// Token: 0x1700691B RID: 26907
		// (get) Token: 0x06016078 RID: 90232 RVA: 0x0086C3DB File Offset: 0x0086A5DB
		// (set) Token: 0x06016079 RID: 90233 RVA: 0x0086C3E3 File Offset: 0x0086A5E3
		public long SortKey { get; private set; }

		// Token: 0x1700691C RID: 26908
		// (get) Token: 0x0601607A RID: 90234 RVA: 0x0086C3EC File Offset: 0x0086A5EC
		public string Text
		{
			get
			{
				if (!string.IsNullOrEmpty(this.TextResourceClass))
				{
					return (string)HttpContext.GetGlobalResourceObject(this.TextResourceClass, this.TextResourceId, Thread.CurrentThread.CurrentUICulture);
				}
				return this.TextString;
			}
		}

		// Token: 0x1700691D RID: 26909
		// (get) Token: 0x0601607B RID: 90235 RVA: 0x0086C422 File Offset: 0x0086A622
		// (set) Token: 0x0601607C RID: 90236 RVA: 0x0086C42A File Offset: 0x0086A62A
		private string TextResourceClass { get; set; }

		// Token: 0x1700691E RID: 26910
		// (get) Token: 0x0601607D RID: 90237 RVA: 0x0086C433 File Offset: 0x0086A633
		// (set) Token: 0x0601607E RID: 90238 RVA: 0x0086C43B File Offset: 0x0086A63B
		private string TextResourceId { get; set; }

		// Token: 0x1700691F RID: 26911
		// (get) Token: 0x0601607F RID: 90239 RVA: 0x0086C444 File Offset: 0x0086A644
		// (set) Token: 0x06016080 RID: 90240 RVA: 0x0086C44C File Offset: 0x0086A64C
		private string TextString { get; set; }

		// Token: 0x17006920 RID: 26912
		// (get) Token: 0x06016081 RID: 90241 RVA: 0x0086C455 File Offset: 0x0086A655
		// (set) Token: 0x06016082 RID: 90242 RVA: 0x0086C45D File Offset: 0x0086A65D
		public string Url { get; private set; }

		// Token: 0x06016083 RID: 90243 RVA: 0x0086C466 File Offset: 0x0086A666
		public LinkData(string id, string textResourceClass, string textResourceId, string url, int menuGroupId, int sequence)
		{
			this.LinkDataConstructor(id, textResourceClass, textResourceId, null, url, menuGroupId, sequence);
		}

		// Token: 0x06016084 RID: 90244 RVA: 0x0086C47E File Offset: 0x0086A67E
		public LinkData(string id, string text, string url, int menuGroupId, int sequence)
		{
			this.LinkDataConstructor(id, null, null, text, url, menuGroupId, sequence);
		}

		// Token: 0x06016085 RID: 90245 RVA: 0x0086C498 File Offset: 0x0086A698
		private void LinkDataConstructor(string id, string textResourceClass, string textResourceId, string text, string url, int menuGroupId, int sequence)
		{
			this.Id = id;
			this.TextResourceClass = textResourceClass;
			this.TextResourceId = textResourceId;
			this.TextString = text;
			this.Url = url;
			this.MenuGroupId = menuGroupId;
			this.Sequence = sequence;
			this.SortKey = (long)menuGroupId * 2147483647L + (long)sequence;
		}

		// Token: 0x06016086 RID: 90246 RVA: 0x0086C4F0 File Offset: 0x0086A6F0
		public SerializableLinkData ToSerializableLinkData(SPWeb web)
		{
			string text = this.Url;
			try
			{
				if (!string.IsNullOrEmpty(text) && !SPUtility.StsStartsWith(text, "/") && !SPUtility.StsStartsWith(text, "http:") && !SPUtility.StsStartsWith(text, "https:"))
				{
					text = web.GetServerRelativeUrlFromUrl(this.Url);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19523593U, ULSCat.msoulscat_WSS_General, ex, "ToSerializableLinkData failed for LinkData with Id: {0} and URL: {1}", new object[] { this.Id, this.Url });
				return null;
			}
			return new SerializableLinkData(this.Id, this.Text, text);
		}

		// Token: 0x06016087 RID: 90247 RVA: 0x0086C5A0 File Offset: 0x0086A7A0
		public SerializableLinkData ToSerializableLinkData(string webAbsoluteUrl)
		{
			return new SerializableLinkData(this.Id, this.Text, SPUrlUtility.CombineUrl(webAbsoluteUrl, this.Url));
		}
	}
}
