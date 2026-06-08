using System;
using System.Collections;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FBD RID: 4029
	internal class WebPartConfiguration
	{
		// Token: 0x170031D3 RID: 12755
		// (get) Token: 0x0600A39A RID: 41882 RVA: 0x0042135A File Offset: 0x0041F55A
		// (set) Token: 0x0600A39B RID: 41883 RVA: 0x00421362 File Offset: 0x0041F562
		internal SafeControls SafeControls
		{
			get
			{
				return this._safeControls;
			}
			set
			{
				this._safeControls = value;
			}
		}

		// Token: 0x170031D4 RID: 12756
		// (get) Token: 0x0600A39C RID: 41884 RVA: 0x0042136B File Offset: 0x0041F56B
		// (set) Token: 0x0600A39D RID: 41885 RVA: 0x00421373 File Offset: 0x0041F573
		internal TypeCache TypeCache
		{
			get
			{
				return this._typeCache;
			}
			set
			{
				this._typeCache = value;
			}
		}

		// Token: 0x170031D5 RID: 12757
		// (get) Token: 0x0600A39E RID: 41886 RVA: 0x0042137C File Offset: 0x0041F57C
		// (set) Token: 0x0600A39F RID: 41887 RVA: 0x00421384 File Offset: 0x0041F584
		internal SafeModeSettings SafeModeSettings
		{
			get
			{
				return this._safeModeSettings;
			}
			set
			{
				this._safeModeSettings = value;
			}
		}

		// Token: 0x0600A3A0 RID: 41888 RVA: 0x00421390 File Offset: 0x0041F590
		internal static WebPartConfiguration GetWPInfo(SPWebApplication app, SPUrlZone zone)
		{
			WebPartConfiguration webPartConfiguration = null;
			if (null != app)
			{
				string text = app.Id.ToString() + zone.ToString();
				text = text.ToUpperInvariant();
				webPartConfiguration = WebPartConfiguration.GetWPInfo(text);
				if (webPartConfiguration == null)
				{
					lock (WebPartConfiguration.SyncRoot)
					{
						webPartConfiguration = WebPartConfiguration.GetWPInfo(text);
						if (webPartConfiguration == null)
						{
							webPartConfiguration = new WebPartConfiguration();
							webPartConfiguration.SafeControls = new SafeControls(app, zone);
							webPartConfiguration.TypeCache = new TypeCache(webPartConfiguration.SafeControls);
							if (WebPartConfiguration._virtualServerWPInfo == null)
							{
								WebPartConfiguration._virtualServerWPInfo = new Hashtable();
							}
							WebPartConfiguration._virtualServerWPInfo[text] = webPartConfiguration;
						}
					}
				}
			}
			return webPartConfiguration;
		}

		// Token: 0x170031D6 RID: 12758
		// (get) Token: 0x0600A3A1 RID: 41889 RVA: 0x0042145C File Offset: 0x0041F65C
		private static object SyncRoot
		{
			get
			{
				if (WebPartConfiguration._syncRoot == null)
				{
					Interlocked.CompareExchange(ref WebPartConfiguration._syncRoot, new object(), null);
				}
				return WebPartConfiguration._syncRoot;
			}
		}

		// Token: 0x0600A3A2 RID: 41890 RVA: 0x0042147B File Offset: 0x0041F67B
		private static WebPartConfiguration GetWPInfo(string virtualServerKey)
		{
			if (WebPartConfiguration._virtualServerWPInfo != null && WebPartConfiguration._virtualServerWPInfo.Contains(virtualServerKey))
			{
				return WebPartConfiguration._virtualServerWPInfo[virtualServerKey] as WebPartConfiguration;
			}
			return null;
		}

		// Token: 0x04005DEF RID: 24047
		private SafeControls _safeControls;

		// Token: 0x04005DF0 RID: 24048
		private TypeCache _typeCache;

		// Token: 0x04005DF1 RID: 24049
		private SafeModeSettings _safeModeSettings;

		// Token: 0x04005DF2 RID: 24050
		private static object _syncRoot;

		// Token: 0x04005DF3 RID: 24051
		private static Hashtable _virtualServerWPInfo;
	}
}
