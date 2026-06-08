using System;
using System.Globalization;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x020006A7 RID: 1703
	internal class AppStateAssetInfo
	{
		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x0600430E RID: 17166 RVA: 0x002131E3 File Offset: 0x002113E3
		// (set) Token: 0x0600430F RID: 17167 RVA: 0x002131EB File Offset: 0x002113EB
		public string Id { get; set; }

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06004310 RID: 17168 RVA: 0x002131F4 File Offset: 0x002113F4
		// (set) Token: 0x06004311 RID: 17169 RVA: 0x002131FC File Offset: 0x002113FC
		public string Title { get; set; }

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06004312 RID: 17170 RVA: 0x00213205 File Offset: 0x00211405
		// (set) Token: 0x06004313 RID: 17171 RVA: 0x0021320D File Offset: 0x0021140D
		public string ProductId { get; set; }

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06004314 RID: 17172 RVA: 0x00213216 File Offset: 0x00211416
		// (set) Token: 0x06004315 RID: 17173 RVA: 0x0021321E File Offset: 0x0021141E
		public Version Version { get; set; }

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06004316 RID: 17174 RVA: 0x00213227 File Offset: 0x00211427
		// (set) Token: 0x06004317 RID: 17175 RVA: 0x0021322F File Offset: 0x0021142F
		public AppState State { get; set; }

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06004318 RID: 17176 RVA: 0x00213238 File Offset: 0x00211438
		// (set) Token: 0x06004319 RID: 17177 RVA: 0x00213240 File Offset: 0x00211440
		public Version UnsafeVersion { get; set; }

		// Token: 0x0600431A RID: 17178 RVA: 0x00213249 File Offset: 0x00211449
		public AppStateAssetInfo()
		{
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x00213251 File Offset: 0x00211451
		private AppStateAssetInfo(string assetId, string title, string productId, Version version, Version unsafeVersion, AppState state)
		{
			this.Id = assetId;
			this.Title = title;
			this.ProductId = productId;
			this.Version = version;
			this.UnsafeVersion = unsafeVersion;
			this.State = state;
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x00213288 File Offset: 0x00211488
		private static AppStateAssetInfo Create(XElement element, AppState? forceState)
		{
			bool flag = true;
			string text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "assetid");
			string text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "title");
			string text3 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "prodid");
			Version version = null;
			Version version2 = null;
			string text4 = null;
			string text5 = null;
			bool flag2 = AssetInfo.TryParseVersion(element, "ver", out version, out text4);
			bool flag3 = AssetInfo.TryParseVersion(element, "upv", out version2, out text5);
			AppState appState = AppState.OK;
			string text6;
			if (forceState != null)
			{
				text6 = forceState.Value.ToString();
				appState = forceState.Value;
			}
			else
			{
				text6 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "state");
				int num;
				if (!string.IsNullOrEmpty(text6) && int.TryParse(text6, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) && Enum.IsDefined(typeof(AppState), num))
				{
					appState = (AppState)num;
				}
				else
				{
					flag = false;
				}
			}
			if (string.IsNullOrEmpty(text) || !flag2 || !flag3)
			{
				flag = false;
			}
			AppStateAssetInfo appStateAssetInfo = null;
			if (flag)
			{
				appStateAssetInfo = new AppStateAssetInfo(text, text2, text3, version, version2, appState);
			}
			else
			{
				ULS.SendTraceTag(2425675U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Encountered invalid app state information from SharePoint Store. Asset Id:{0}, Product Id:{1}, State:{2}, Version:{3}, Unsafe Version:{4}", new object[]
				{
					text ?? string.Empty,
					text3 ?? string.Empty,
					text6 ?? string.Empty,
					text4 ?? string.Empty,
					text5 ?? string.Empty
				});
			}
			return appStateAssetInfo;
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x0021342E File Offset: 0x0021162E
		internal static AppStateAssetInfo CreateWithState(XElement element, AppState forceState)
		{
			return AppStateAssetInfo.Create(element, new AppState?(forceState));
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x0021343C File Offset: 0x0021163C
		internal static AppStateAssetInfo Create(XElement element)
		{
			return AppStateAssetInfo.Create(element, null);
		}
	}
}
