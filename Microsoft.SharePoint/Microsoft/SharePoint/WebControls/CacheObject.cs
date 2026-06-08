using System;
using System.ComponentModel;
using System.Web;
using System.Web.Caching;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003037 RID: 12343
	internal class CacheObject : IStateManager
	{
		// Token: 0x170099AB RID: 39339
		// (get) Token: 0x0601DE4A RID: 122442 RVA: 0x00A519A4 File Offset: 0x00A4FBA4
		// (set) Token: 0x0601DE4B RID: 122443 RVA: 0x00A519CD File Offset: 0x00A4FBCD
		public virtual bool Enabled
		{
			get
			{
				object obj = this.ViewState["Enabled"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Enabled"] = value;
			}
		}

		// Token: 0x170099AC RID: 39340
		// (get) Token: 0x0601DE4C RID: 122444 RVA: 0x00A519E8 File Offset: 0x00A4FBE8
		// (set) Token: 0x0601DE4D RID: 122445 RVA: 0x00A51A15 File Offset: 0x00A4FC15
		public int Duration
		{
			get
			{
				object obj = this.ViewState["Duration"];
				if (obj != null)
				{
					return (int)obj;
				}
				return CacheObject.Infinite;
			}
			set
			{
				this.ViewState["Duration"] = value;
			}
		}

		// Token: 0x170099AD RID: 39341
		// (get) Token: 0x0601DE4E RID: 122446 RVA: 0x00A51A30 File Offset: 0x00A4FC30
		// (set) Token: 0x0601DE4F RID: 122447 RVA: 0x00A51A59 File Offset: 0x00A4FC59
		public int ErrorDuration
		{
			get
			{
				object obj = this.ViewState["ErrorDuration"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.ViewState["ErrorDuration"] = value;
			}
		}

		// Token: 0x170099AE RID: 39342
		// (get) Token: 0x0601DE50 RID: 122448 RVA: 0x00A51A74 File Offset: 0x00A4FC74
		// (set) Token: 0x0601DE51 RID: 122449 RVA: 0x00A51A9D File Offset: 0x00A4FC9D
		public DataSourceCacheExpiry ExpirationPolicy
		{
			get
			{
				object obj = this.ViewState["ExpirationPolicy"];
				if (obj != null)
				{
					return (DataSourceCacheExpiry)obj;
				}
				return DataSourceCacheExpiry.Absolute;
			}
			set
			{
				if (value < DataSourceCacheExpiry.Absolute || value > DataSourceCacheExpiry.Sliding)
				{
					throw new ArgumentOutOfRangeException("HttpRuntime.FormatResourceString(SR.DataSourceCache_InvalidExpiryPolicy)");
				}
				this.ViewState["ExpirationPolicy"] = value;
			}
		}

		// Token: 0x170099AF RID: 39343
		// (get) Token: 0x0601DE52 RID: 122450 RVA: 0x00A51AC8 File Offset: 0x00A4FCC8
		protected bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x170099B0 RID: 39344
		// (get) Token: 0x0601DE53 RID: 122451 RVA: 0x00A51AD0 File Offset: 0x00A4FCD0
		// (set) Token: 0x0601DE54 RID: 122452 RVA: 0x00A51AFD File Offset: 0x00A4FCFD
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		public virtual string KeyDependency
		{
			get
			{
				object obj = this.ViewState["KeyDependency"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["KeyDependency"] = value;
			}
		}

		// Token: 0x170099B1 RID: 39345
		// (get) Token: 0x0601DE55 RID: 122453 RVA: 0x00A51B10 File Offset: 0x00A4FD10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x0601DE56 RID: 122454 RVA: 0x00A51B3E File Offset: 0x00A4FD3E
		public void Invalidate(string key)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException("SR.GetString(SR.DataSourceCache_CacheMustBeEnabled)");
			}
			HttpRuntime.Cache.Remove(key);
		}

		// Token: 0x0601DE57 RID: 122455 RVA: 0x00A51B75 File Offset: 0x00A4FD75
		public object LoadDataFromCache(string key)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException("SR.GetString(SR.DataSourceCache_CacheMustBeEnabled)");
			}
			return HttpRuntime.Cache.Get(key);
		}

		// Token: 0x0601DE58 RID: 122456 RVA: 0x00A51BAB File Offset: 0x00A4FDAB
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				((IStateManager)this.ViewState).LoadViewState(savedState);
			}
		}

		// Token: 0x0601DE59 RID: 122457 RVA: 0x00A51BBC File Offset: 0x00A4FDBC
		public void SaveDataToCache(string key, object data)
		{
			this.SaveDataToCache(key, data, null);
		}

		// Token: 0x0601DE5A RID: 122458 RVA: 0x00A51BC7 File Offset: 0x00A4FDC7
		public void SaveDataToCache(string key, object data, CacheDependency dependency)
		{
			this.SaveDataToCacheNormal(key, data, dependency);
		}

		// Token: 0x0601DE5B RID: 122459 RVA: 0x00A51BD4 File Offset: 0x00A4FDD4
		protected virtual void SaveDataToCacheNormal(string key, object data, CacheDependency dependency)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentNullException("key");
			}
			if (!this.Enabled)
			{
				throw new InvalidOperationException("SR.GetString(SR.DataSourceCache_CacheMustBeEnabled)");
			}
			DateTime dateTime = Cache.NoAbsoluteExpiration;
			TimeSpan timeSpan = Cache.NoSlidingExpiration;
			int num = 0;
			if (data is ICacheableErrorObject)
			{
				ICacheableErrorObject cacheableErrorObject = data as ICacheableErrorObject;
				if (cacheableErrorObject.IsObjectInErrorState)
				{
					num = this.ErrorDuration;
				}
				else
				{
					num = this.Duration;
				}
			}
			switch (this.ExpirationPolicy)
			{
			case DataSourceCacheExpiry.Absolute:
				dateTime = DateTime.UtcNow.AddSeconds((double)((num == 0) ? int.MaxValue : num));
				break;
			case DataSourceCacheExpiry.Sliding:
				timeSpan = TimeSpan.FromSeconds((double)num);
				break;
			}
			AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
			if (this.KeyDependency.Length > 0)
			{
				string[] array = new string[] { this.KeyDependency };
				aggregateCacheDependency.Add(new CacheDependency[]
				{
					new CacheDependency(null, array)
				});
			}
			if (dependency != null)
			{
				aggregateCacheDependency.Add(new CacheDependency[] { dependency });
			}
			HttpRuntime.Cache.Insert(key, data, aggregateCacheDependency, dateTime, timeSpan);
		}

		// Token: 0x0601DE5C RID: 122460 RVA: 0x00A51CF1 File Offset: 0x00A4FEF1
		protected virtual object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return ((IStateManager)this._viewState).SaveViewState();
		}

		// Token: 0x0601DE5D RID: 122461 RVA: 0x00A51D08 File Offset: 0x00A4FF08
		protected void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		// Token: 0x170099B2 RID: 39346
		// (get) Token: 0x0601DE5E RID: 122462 RVA: 0x00A51D24 File Offset: 0x00A4FF24
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x0601DE5F RID: 122463 RVA: 0x00A51D2C File Offset: 0x00A4FF2C
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x0601DE60 RID: 122464 RVA: 0x00A51D35 File Offset: 0x00A4FF35
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x0601DE61 RID: 122465 RVA: 0x00A51D3D File Offset: 0x00A4FF3D
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x04019021 RID: 102433
		private bool _tracking;

		// Token: 0x04019022 RID: 102434
		private StateBag _viewState;

		// Token: 0x04019023 RID: 102435
		public static readonly int Infinite;
	}
}
