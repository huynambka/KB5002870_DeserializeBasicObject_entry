using System;
using System.ComponentModel;
using System.Web;
using System.Web.Caching;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

internal class CacheObject : IStateManager
{
	private bool _tracking;

	private StateBag _viewState;

	public static readonly int Infinite;

	public virtual bool Enabled
	{
		get
		{
			object obj = ViewState["Enabled"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["Enabled"] = value;
		}
	}

	public int Duration
	{
		get
		{
			object obj = ViewState["Duration"];
			if (obj != null)
			{
				return (int)obj;
			}
			return Infinite;
		}
		set
		{
			ViewState["Duration"] = value;
		}
	}

	public int ErrorDuration
	{
		get
		{
			object obj = ViewState["ErrorDuration"];
			if (obj != null)
			{
				return (int)obj;
			}
			return 0;
		}
		set
		{
			ViewState["ErrorDuration"] = value;
		}
	}

	public DataSourceCacheExpiry ExpirationPolicy
	{
		get
		{
			object obj = ViewState["ExpirationPolicy"];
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
			ViewState["ExpirationPolicy"] = value;
		}
	}

	protected bool IsTrackingViewState => _tracking;

	[DefaultValue("")]
	[NotifyParentProperty(true)]
	public virtual string KeyDependency
	{
		get
		{
			object obj = ViewState["KeyDependency"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ViewState["KeyDependency"] = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	protected StateBag ViewState
	{
		get
		{
			if (_viewState == null)
			{
				_viewState = new StateBag();
				if (_tracking)
				{
					((IStateManager)_viewState).TrackViewState();
				}
			}
			return _viewState;
		}
	}

	bool IStateManager.IsTrackingViewState => _tracking;

	public void Invalidate(string key)
	{
		if (key == null || key.Length == 0)
		{
			throw new ArgumentNullException("key");
		}
		if (!Enabled)
		{
			throw new InvalidOperationException("SR.GetString(SR.DataSourceCache_CacheMustBeEnabled)");
		}
		HttpRuntime.Cache.Remove(key);
	}

	public object LoadDataFromCache(string key)
	{
		if (key == null || key.Length == 0)
		{
			throw new ArgumentNullException("key");
		}
		if (!Enabled)
		{
			throw new InvalidOperationException("SR.GetString(SR.DataSourceCache_CacheMustBeEnabled)");
		}
		return HttpRuntime.Cache.Get(key);
	}

	protected virtual void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			((IStateManager)ViewState).LoadViewState(savedState);
		}
	}

	public void SaveDataToCache(string key, object data)
	{
		SaveDataToCache(key, data, null);
	}

	public void SaveDataToCache(string key, object data, CacheDependency dependency)
	{
		SaveDataToCacheNormal(key, data, dependency);
	}

	protected virtual void SaveDataToCacheNormal(string key, object data, CacheDependency dependency)
	{
		if (key == null || key.Length == 0)
		{
			throw new ArgumentNullException("key");
		}
		if (!Enabled)
		{
			throw new InvalidOperationException("SR.GetString(SR.DataSourceCache_CacheMustBeEnabled)");
		}
		DateTime absoluteExpiration = Cache.NoAbsoluteExpiration;
		TimeSpan slidingExpiration = Cache.NoSlidingExpiration;
		int num = 0;
		if (data is ICacheableErrorObject)
		{
			ICacheableErrorObject cacheableErrorObject = data as ICacheableErrorObject;
			num = ((!cacheableErrorObject.IsObjectInErrorState) ? Duration : ErrorDuration);
		}
		switch (ExpirationPolicy)
		{
		case DataSourceCacheExpiry.Absolute:
			absoluteExpiration = DateTime.UtcNow.AddSeconds((num == 0) ? int.MaxValue : num);
			break;
		case DataSourceCacheExpiry.Sliding:
			slidingExpiration = TimeSpan.FromSeconds(num);
			break;
		}
		AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
		string[] array = null;
		if (KeyDependency.Length > 0)
		{
			array = new string[1] { KeyDependency };
			aggregateCacheDependency.Add(new CacheDependency(null, array));
		}
		if (dependency != null)
		{
			aggregateCacheDependency.Add(dependency);
		}
		HttpRuntime.Cache.Insert(key, data, aggregateCacheDependency, absoluteExpiration, slidingExpiration);
	}

	protected virtual object SaveViewState()
	{
		if (_viewState == null)
		{
			return null;
		}
		return ((IStateManager)_viewState).SaveViewState();
	}

	protected void TrackViewState()
	{
		_tracking = true;
		if (_viewState != null)
		{
			((IStateManager)_viewState).TrackViewState();
		}
	}

	void IStateManager.LoadViewState(object savedState)
	{
		LoadViewState(savedState);
	}

	object IStateManager.SaveViewState()
	{
		return SaveViewState();
	}

	void IStateManager.TrackViewState()
	{
		TrackViewState();
	}
}
