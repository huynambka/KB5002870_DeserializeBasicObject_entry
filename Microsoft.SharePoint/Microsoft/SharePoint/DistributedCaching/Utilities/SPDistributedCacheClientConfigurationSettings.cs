using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A45 RID: 6725
	[Guid("58EDCD9C-5FB3-4AC2-A386-A3DD7ADC56AD")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheClientConfigurationSettings : SPAutoSerializingObject
	{
		// Token: 0x06010D89 RID: 69001 RVA: 0x00683680 File Offset: 0x00681880
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPDistributedCacheClientConfigurationSettings()
		{
		}

		// Token: 0x17005341 RID: 21313
		// (get) Token: 0x06010D8A RID: 69002 RVA: 0x00683724 File Offset: 0x00681924
		// (set) Token: 0x06010D8B RID: 69003 RVA: 0x0068372C File Offset: 0x0068192C
		public TimeSpan ChannelInitializationTimeout
		{
			get
			{
				return this._channelInitializationTimeout;
			}
			internal set
			{
				this._channelInitializationTimeout = value;
			}
		}

		// Token: 0x17005342 RID: 21314
		// (get) Token: 0x06010D8C RID: 69004 RVA: 0x00683735 File Offset: 0x00681935
		// (set) Token: 0x06010D8D RID: 69005 RVA: 0x0068373D File Offset: 0x0068193D
		public int ConnectionBufferSize
		{
			get
			{
				return this._connectionBufferSize;
			}
			internal set
			{
				this._connectionBufferSize = value;
			}
		}

		// Token: 0x17005343 RID: 21315
		// (get) Token: 0x06010D8E RID: 69006 RVA: 0x00683746 File Offset: 0x00681946
		// (set) Token: 0x06010D8F RID: 69007 RVA: 0x0068374E File Offset: 0x0068194E
		public long MaxBufferPoolSize
		{
			get
			{
				return this._maxBufferPoolSize;
			}
			internal set
			{
				this._maxBufferPoolSize = value;
			}
		}

		// Token: 0x17005344 RID: 21316
		// (get) Token: 0x06010D90 RID: 69008 RVA: 0x00683757 File Offset: 0x00681957
		// (set) Token: 0x06010D91 RID: 69009 RVA: 0x0068375F File Offset: 0x0068195F
		public int MaxBufferSize
		{
			get
			{
				return this._maxBufferSize;
			}
			internal set
			{
				this._maxBufferSize = value;
			}
		}

		// Token: 0x17005345 RID: 21317
		// (get) Token: 0x06010D92 RID: 69010 RVA: 0x00683768 File Offset: 0x00681968
		// (set) Token: 0x06010D93 RID: 69011 RVA: 0x00683770 File Offset: 0x00681970
		public TimeSpan MaxOutputDelay
		{
			get
			{
				return this._maxOutputDelay;
			}
			internal set
			{
				this._maxOutputDelay = value;
			}
		}

		// Token: 0x17005346 RID: 21318
		// (get) Token: 0x06010D94 RID: 69012 RVA: 0x00683779 File Offset: 0x00681979
		// (set) Token: 0x06010D95 RID: 69013 RVA: 0x00683781 File Offset: 0x00681981
		public TimeSpan ReceiveTimeout
		{
			get
			{
				return this._receiveTimeout;
			}
			internal set
			{
				this._receiveTimeout = value;
			}
		}

		// Token: 0x17005347 RID: 21319
		// (get) Token: 0x06010D96 RID: 69014 RVA: 0x0068378A File Offset: 0x0068198A
		// (set) Token: 0x06010D97 RID: 69015 RVA: 0x00683792 File Offset: 0x00681992
		public TimeSpan ChannelOpenTimeOut
		{
			get
			{
				return this._channelOpenTimeOut;
			}
			internal set
			{
				this._channelOpenTimeOut = value;
			}
		}

		// Token: 0x17005348 RID: 21320
		// (get) Token: 0x06010D98 RID: 69016 RVA: 0x0068379B File Offset: 0x0068199B
		// (set) Token: 0x06010D99 RID: 69017 RVA: 0x006837A3 File Offset: 0x006819A3
		public TimeSpan RequestTimeout
		{
			get
			{
				return this._requestTimeout;
			}
			internal set
			{
				this._requestTimeout = value;
			}
		}

		// Token: 0x17005349 RID: 21321
		// (get) Token: 0x06010D9A RID: 69018 RVA: 0x006837AC File Offset: 0x006819AC
		// (set) Token: 0x06010D9B RID: 69019 RVA: 0x006837B4 File Offset: 0x006819B4
		public int MaxConnectionsToServer
		{
			get
			{
				return this._maxConnectionsToServer;
			}
			internal set
			{
				this._maxConnectionsToServer = value;
			}
		}

		// Token: 0x06010D9C RID: 69020 RVA: 0x006837C0 File Offset: 0x006819C0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings = obj as SPDistributedCacheClientConfigurationSettings;
			return spdistributedCacheClientConfigurationSettings != null && (this._connectionBufferSize == spdistributedCacheClientConfigurationSettings.ConnectionBufferSize && this._maxBufferSize == spdistributedCacheClientConfigurationSettings.MaxBufferSize && this._maxBufferPoolSize == spdistributedCacheClientConfigurationSettings.MaxBufferPoolSize && this._channelInitializationTimeout == spdistributedCacheClientConfigurationSettings.ChannelInitializationTimeout && this._channelOpenTimeOut == spdistributedCacheClientConfigurationSettings.ChannelOpenTimeOut && this._maxOutputDelay == spdistributedCacheClientConfigurationSettings.MaxOutputDelay && this._receiveTimeout == spdistributedCacheClientConfigurationSettings.ReceiveTimeout && this._requestTimeout == spdistributedCacheClientConfigurationSettings.RequestTimeout) && this._maxConnectionsToServer == spdistributedCacheClientConfigurationSettings.MaxConnectionsToServer;
		}

		// Token: 0x06010D9D RID: 69021 RVA: 0x0068387A File Offset: 0x00681A7A
		public override int GetHashCode()
		{
			return this.GetHashCode();
		}

		// Token: 0x0400AD40 RID: 44352
		[Persisted]
		private TimeSpan _channelInitializationTimeout = TimeSpan.FromMilliseconds(60000.0);

		// Token: 0x0400AD41 RID: 44353
		[Persisted]
		private int _connectionBufferSize = 131072;

		// Token: 0x0400AD42 RID: 44354
		[Persisted]
		private long _maxBufferPoolSize = 268435456L;

		// Token: 0x0400AD43 RID: 44355
		[Persisted]
		private int _maxBufferSize = 8388608;

		// Token: 0x0400AD44 RID: 44356
		[Persisted]
		private TimeSpan _maxOutputDelay = TimeSpan.FromMilliseconds(2.0);

		// Token: 0x0400AD45 RID: 44357
		[Persisted]
		private TimeSpan _receiveTimeout = TimeSpan.FromMilliseconds(60000.0);

		// Token: 0x0400AD46 RID: 44358
		[Persisted]
		private TimeSpan _channelOpenTimeOut = TimeSpan.FromMilliseconds(3000.0);

		// Token: 0x0400AD47 RID: 44359
		[Persisted]
		private TimeSpan _requestTimeout = TimeSpan.FromMilliseconds(3000.0);

		// Token: 0x0400AD48 RID: 44360
		[Persisted]
		private int _maxConnectionsToServer = SPDataCacheClientConfigDefaultSettings.MaxConnectionsToServer;
	}
}
