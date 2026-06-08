using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Caching;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EA7 RID: 11943
	internal sealed class MemoryPartCache : PartCache
	{
		// Token: 0x0601CE34 RID: 118324 RVA: 0x009DDD84 File Offset: 0x009DBF84
		internal MemoryPartCache(WebPart wp)
			: base(wp)
		{
			if (this._page != null)
			{
				this.cache = this._page.Cache;
			}
			else
			{
				this.cache = HttpContext.Current.Cache;
			}
			this._webPartType = SPWebPartManager.GetSPWebPartType(wp);
			MemoryPartCache.BuildDependsKeys(wp.Web.Site.ID, wp, out this.partKeyAll, out this.dependStringKey, out this.dependStringPerUserKey);
			this.EnsureDependsKeyValid(true);
			this.EnsureDependsKeyValid(false);
		}

		// Token: 0x0601CE35 RID: 118325 RVA: 0x009DDE10 File Offset: 0x009DC010
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		internal string GetTotalPartKey(bool allUsers, bool outputCache, string userkey)
		{
			string text = this.partKeyAll;
			if (!allUsers)
			{
				SPWeb web = this._webpart.Web;
				if (web == null)
				{
					throw new InvalidOperationException();
				}
				if (this.userId == string.Empty)
				{
					if (web.CurrentUser != null)
					{
						byte[] binaryId = web.CurrentUser.GetBinaryId();
						StringBuilder stringBuilder = new StringBuilder("0x");
						for (int i = 0; i < binaryId.Length; i++)
						{
							stringBuilder.AppendFormat("{0:X2}", binaryId[i]);
						}
						this.userId = stringBuilder.ToString();
					}
					else
					{
						this.userId = null;
					}
				}
				if (this.userId == null)
				{
					return null;
				}
				text += this.userId;
			}
			return text + "?" + userkey;
		}

		// Token: 0x0601CE36 RID: 118326 RVA: 0x009DDED0 File Offset: 0x009DC0D0
		internal override void Add(string key, object data, TimeSpan timeout, bool allUsers)
		{
			if (this._webPartType == WebPartType.Shared && !allUsers)
			{
				return;
			}
			if (data == null)
			{
				this.Invalidate(key, allUsers);
				return;
			}
			ULS.SendTraceTag(943285348U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AddWithFile:{0}={1}", new object[]
			{
				key,
				data.ToString()
			});
			string totalPartKey = this.GetTotalPartKey(allUsers, false, key);
			if (totalPartKey == null)
			{
				return;
			}
			string text = (allUsers ? this.dependStringKey : this.dependStringPerUserKey);
			if (!(this.cache.Get(text) is string))
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (!(this.cache.Get(text) is string))
					{
						this.cache.Add(text, this.GetDependencyKeyHash(), null, DateTime.MaxValue, TimeSpan.Zero, CacheItemPriority.Normal, null);
					}
				}
			}
			CacheDependency cacheDependency = new CacheDependency(null, new string[] { text });
			DateTime dateTime;
			if (timeout >= TimeSpan.MaxValue)
			{
				dateTime = DateTime.MaxValue;
			}
			else
			{
				try
				{
					dateTime = DateTime.Now + timeout;
				}
				catch (OverflowException)
				{
					dateTime = DateTime.MaxValue;
				}
				catch (ArgumentOutOfRangeException)
				{
					dateTime = DateTime.MaxValue;
				}
			}
			this.cache.Insert(totalPartKey, data, cacheDependency, dateTime, TimeSpan.Zero, CacheItemPriority.Normal, null);
		}

		// Token: 0x0601CE37 RID: 118327 RVA: 0x009DE038 File Offset: 0x009DC238
		internal override object Get(string key, bool allUsers)
		{
			if (this._webPartType == WebPartType.Shared && !allUsers)
			{
				return null;
			}
			string totalPartKey = this.GetTotalPartKey(allUsers, false, key);
			if (totalPartKey == null)
			{
				return null;
			}
			return this.cache.Get(totalPartKey);
		}

		// Token: 0x0601CE38 RID: 118328 RVA: 0x009DE070 File Offset: 0x009DC270
		internal override void InvalidateAll(bool allUsers)
		{
			ULS.SendTraceTag(943285351U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "InvalidateAll" });
			this.cache.Remove(allUsers ? this.dependStringKey : this.dependStringPerUserKey);
		}

		// Token: 0x0601CE39 RID: 118329 RVA: 0x009DE0C0 File Offset: 0x009DC2C0
		internal override void Invalidate(string key, bool allUsers)
		{
			ULS.SendTraceTag(943285352U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Invalidate:{0}", new object[] { key });
			string totalPartKey = this.GetTotalPartKey(allUsers, false, key);
			if (totalPartKey == null)
			{
				return;
			}
			this.cache.Remove(totalPartKey);
		}

		// Token: 0x0601CE3A RID: 118330 RVA: 0x009DE10A File Offset: 0x009DC30A
		internal override void ClearCachedData(bool allUsers)
		{
			this.InvalidateAll(allUsers);
		}

		// Token: 0x0601CE3B RID: 118331 RVA: 0x009DE114 File Offset: 0x009DC314
		internal static void ClearCachedData(HttpContext context, Guid siteID, WebPart wp)
		{
			CacheType configCacheType = PartCache.GetConfigCacheType();
			if (CacheType.CacheObject == configCacheType && context != null)
			{
				Cache cache = context.Cache;
				if (cache != null)
				{
					string text;
					string text2;
					string text3;
					MemoryPartCache.BuildDependsKeys(siteID, wp, out text, out text2, out text3);
					cache.Remove(text2);
					cache.Remove(text3);
				}
			}
		}

		// Token: 0x0601CE3C RID: 118332 RVA: 0x009DE158 File Offset: 0x009DC358
		private static void BuildDependsKeys(Guid siteID, WebPart wp, out string partKeyAll, out string dependStringKey, out string dependStringPerUserKey)
		{
			if (wp.StorageKey != Guid.Empty)
			{
				partKeyAll = string.Concat(new object[]
				{
					siteID,
					wp.StorageKey.ToString(),
					'|',
					wp._cacheFileHash
				});
			}
			else
			{
				partKeyAll = string.Concat(new object[]
				{
					siteID,
					wp._docId.ToString(),
					wp.UniqueID,
					'|',
					wp._cacheFileHash
				});
			}
			dependStringKey = "Depend_String" + partKeyAll;
			dependStringPerUserKey = "Depend_String_Per_User" + partKeyAll;
		}

		// Token: 0x0601CE3D RID: 118333 RVA: 0x009DE220 File Offset: 0x009DC420
		private void EnsureDependsKeyValid(bool allUsers)
		{
			string text = (allUsers ? this.dependStringKey : this.dependStringPerUserKey);
			string text2 = this.cache.Get(text) as string;
			if (text2 != null && text2 != this.GetDependencyKeyHash())
			{
				this.InvalidateAll(allUsers);
			}
		}

		// Token: 0x0601CE3E RID: 118334 RVA: 0x009DE26C File Offset: 0x009DC46C
		private string GetDependencyKeyHash()
		{
			return this._webpart.Version.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x040180D0 RID: 98512
		private const string dependKeyPrefix = "Depend_String";

		// Token: 0x040180D1 RID: 98513
		private const string dependKeyPerUserPrefix = "Depend_String_Per_User";

		// Token: 0x040180D2 RID: 98514
		private string partKeyAll;

		// Token: 0x040180D3 RID: 98515
		private string dependStringKey;

		// Token: 0x040180D4 RID: 98516
		private string dependStringPerUserKey;

		// Token: 0x040180D5 RID: 98517
		private Cache cache;

		// Token: 0x040180D6 RID: 98518
		private string userId = string.Empty;

		// Token: 0x040180D7 RID: 98519
		private WebPartType _webPartType;
	}
}
