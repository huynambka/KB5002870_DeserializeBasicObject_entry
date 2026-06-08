using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200378A RID: 14218
	internal sealed class ODataMetadataCache
	{
		// Token: 0x06020F30 RID: 134960 RVA: 0x00B69298 File Offset: 0x00B67498
		private ODataMetadataCache()
		{
			BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(new ObjectCacheInvalidationDelegate(this.OnObjectCacheInvalidation));
		}

		// Token: 0x1700A787 RID: 42887
		// (get) Token: 0x06020F31 RID: 134961 RVA: 0x00B692CC File Offset: 0x00B674CC
		public static ODataMetadataCache Instance
		{
			get
			{
				return ODataMetadataCache.instance.Value;
			}
		}

		// Token: 0x06020F32 RID: 134962 RVA: 0x00B692D8 File Offset: 0x00B674D8
		public IEdmModel GetODataMetadata(Uri odataMetadataUri, ILobSystem lobSystem)
		{
			if (odataMetadataUri == null)
			{
				throw new ArgumentNullException("odataMetadataUri");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			string text = lobSystem.Name;
			IScopedNameProvider scopedNameProvider = lobSystem as IScopedNameProvider;
			if (scopedNameProvider != null)
			{
				text = scopedNameProvider.ScopedName;
			}
			IEdmModel edmModel = null;
			if (this.rwLock.TryEnterReadLock(300000))
			{
				if (this.metadataCache.TryGetValue(text, out edmModel))
				{
					this.rwLock.ExitReadLock();
					ULS.SendTraceTag(647496U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading cached metadata bits...");
				}
				else
				{
					this.rwLock.ExitReadLock();
					ULS.SendTraceTag(647497U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initializing new metadata bits...");
					edmModel = this.GetODataMetadataProvider(lobSystem);
					if (this.rwLock.TryEnterWriteLock(300000))
					{
						try
						{
							if (!this.metadataCache.ContainsKey(text))
							{
								this.metadataCache.Add(text, edmModel);
							}
							else
							{
								this.metadataCache[text] = edmModel;
							}
						}
						finally
						{
							this.rwLock.ExitWriteLock();
						}
					}
				}
			}
			return edmModel;
		}

		// Token: 0x06020F33 RID: 134963 RVA: 0x00B693F0 File Offset: 0x00B675F0
		private IEdmModel GetODataMetadataProvider(ILobSystem lobSystem)
		{
			if (!ODataConnectionHelper.IsAppScopedRequest(lobSystem))
			{
				using (new SPMonitoredScope(true, "ODataMetadataCache.GetODataMetadataProvider - Getting OData Metadata from Proxy Assembly", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					return this.GetMetadataFromProxyAssembly(lobSystem);
				}
			}
			IEdmModel edmModel = null;
			using (new SPMonitoredScope(true, "ODataMetadataCache.GetODataMetadataProvider - Getting OData Metadata from the OData Service", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				ODataSystemUtility.GetMetadataXml(lobSystem, lobSystem.GetProperties(), out edmModel);
			}
			return edmModel;
		}

		// Token: 0x06020F34 RID: 134964 RVA: 0x00B694A8 File Offset: 0x00B676A8
		private IEdmModel GetMetadataFromProxyAssembly(ILobSystem lobSystem)
		{
			IEdmModel edmModel = null;
			Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystem);
			if (proxyAssembly == null)
			{
				throw new InvalidOperationException("Unable to obtain OData proxy assembly required from the LobSystem");
			}
			string text = "ODataProxyAssembly.ODataMetadataFactory";
			Type type = null;
			foreach (Type type2 in proxyAssembly.GetTypes())
			{
				string text2 = type2.ToString();
				if (text2.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					type = type2;
					break;
				}
			}
			if (type != null)
			{
				object obj = null;
				try
				{
					obj = Activator.CreateInstance(type);
				}
				catch (TargetInvocationException ex)
				{
					ULS.SendTraceTag(841690U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error while instantiating OData service proxy type: {0}", new object[] { type });
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						ULS.SendTraceTag(841691U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner Exception {0}: {1}", new object[]
						{
							num,
							ex2.ToString()
						});
						ex2 = ex2.InnerException;
						num++;
					}
					throw ex.InnerException;
				}
				if (obj != null)
				{
					MemberInfo[] member = obj.GetType().GetMember("ReadODataMetadataXML", BindingFlags.Instance | BindingFlags.Public);
					if (member != null && member.Length >= 1 && member[0] != null)
					{
						MethodInfo methodInfo = member[0] as MethodInfo;
						string text3 = (string)methodInfo.Invoke(obj, null);
						edmModel = ODataLibHelper.GetMetadataEdmModel(text3);
					}
				}
			}
			return edmModel;
		}

		// Token: 0x06020F35 RID: 134965 RVA: 0x00B6961C File Offset: 0x00B6781C
		private void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
		{
			if (typeof(ILobSystemStruct).IsAssignableFrom(metadataObjectType))
			{
				ULS.SendTraceTag(647498U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing OData Metadata Cache.");
				if (this.rwLock.TryEnterWriteLock(300000))
				{
					try
					{
						this.metadataCache.Clear();
					}
					finally
					{
						this.rwLock.ExitWriteLock();
					}
					ULS.SendTraceTag(647499U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "OData Metadata cache cleared.");
				}
			}
		}

		// Token: 0x0401AB8F RID: 109455
		private const int LockTimeout = 300000;

		// Token: 0x0401AB90 RID: 109456
		private readonly IDictionary<string, IEdmModel> metadataCache = new Dictionary<string, IEdmModel>();

		// Token: 0x0401AB91 RID: 109457
		private readonly ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

		// Token: 0x0401AB92 RID: 109458
		private static Lazy<ODataMetadataCache> instance = new Lazy<ODataMetadataCache>(() => new ODataMetadataCache());
	}
}
