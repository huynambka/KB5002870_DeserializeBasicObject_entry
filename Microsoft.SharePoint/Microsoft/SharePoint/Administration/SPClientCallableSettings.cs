using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200079D RID: 1949
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClientCallableSettings : SPAutoSerializingObject
	{
		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x06004BB0 RID: 19376 RVA: 0x0024D19C File Offset: 0x0024B39C
		public Collection<SPClientCallableProxyLibrary> ProxyLibraries
		{
			get
			{
				Collection<SPClientCallableProxyLibrary> collection = this.m_ProxyLibraries;
				if (collection == null)
				{
					collection = new Collection<SPClientCallableProxyLibrary>();
					this.m_ProxyLibraries = collection;
				}
				return collection;
			}
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x0024D1C1 File Offset: 0x0024B3C1
		// (set) Token: 0x06004BB2 RID: 19378 RVA: 0x0024D1C9 File Offset: 0x0024B3C9
		public int MaxResourcesPerRequest
		{
			get
			{
				return this.m_MaxNumberOfSPRequest;
			}
			set
			{
				this.m_MaxNumberOfSPRequest = value;
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06004BB3 RID: 19379 RVA: 0x0024D1D2 File Offset: 0x0024B3D2
		// (set) Token: 0x06004BB4 RID: 19380 RVA: 0x0024D1DA File Offset: 0x0024B3DA
		public int MaxObjectPaths
		{
			get
			{
				return this.m_MaxObjectPaths;
			}
			set
			{
				this.m_MaxObjectPaths = value;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06004BB5 RID: 19381 RVA: 0x0024D1E3 File Offset: 0x0024B3E3
		// (set) Token: 0x06004BB6 RID: 19382 RVA: 0x0024D1EB File Offset: 0x0024B3EB
		public TimeSpan ExecutionTimeout
		{
			get
			{
				return this.m_executionTimeout;
			}
			set
			{
				this.m_executionTimeout = value;
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06004BB7 RID: 19383 RVA: 0x0024D1F4 File Offset: 0x0024B3F4
		// (set) Token: 0x06004BB8 RID: 19384 RVA: 0x0024D1FC File Offset: 0x0024B3FC
		public int RequestXmlMaxDepth
		{
			get
			{
				return this.m_RequestXmlMaxDepth;
			}
			set
			{
				this.m_RequestXmlMaxDepth = value;
			}
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06004BB9 RID: 19385 RVA: 0x0024D205 File Offset: 0x0024B405
		// (set) Token: 0x06004BBA RID: 19386 RVA: 0x0024D20D File Offset: 0x0024B40D
		public bool EnableXsdValidation
		{
			get
			{
				return this.m_enableXsdValidation;
			}
			set
			{
				this.m_enableXsdValidation = value;
			}
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06004BBB RID: 19387 RVA: 0x0024D216 File Offset: 0x0024B416
		// (set) Token: 0x06004BBC RID: 19388 RVA: 0x0024D21E File Offset: 0x0024B41E
		public bool EnableStackTrace
		{
			get
			{
				return this.m_EnableStackTrace;
			}
			set
			{
				this.m_EnableStackTrace = value;
			}
		}

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x06004BBD RID: 19389 RVA: 0x0024D228 File Offset: 0x0024B428
		public IList<string> StackTraceEnabledUsers
		{
			get
			{
				List<string> list = this.m_EnableStackTraceUsers;
				if (list == null)
				{
					list = new List<string>();
					this.m_EnableStackTraceUsers = list;
				}
				return list;
			}
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x06004BBE RID: 19390 RVA: 0x0024D250 File Offset: 0x0024B450
		internal ISet<string> StackTraceEnabledUserLoginSet
		{
			get
			{
				HashSet<string> hashSet = this.m_EnableStackTraceUserLoginSet;
				if (hashSet == null)
				{
					hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (string text in this.StackTraceEnabledUsers)
					{
						hashSet.Add(text);
					}
					this.m_EnableStackTraceUserLoginSet = hashSet;
				}
				return hashSet;
			}
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x06004BBF RID: 19391 RVA: 0x0024D2BC File Offset: 0x0024B4BC
		// (set) Token: 0x06004BC0 RID: 19392 RVA: 0x0024D2C4 File Offset: 0x0024B4C4
		public int RequestUsageExecutionTimeThreshold
		{
			get
			{
				return this.m_RequestUsageExecutionTimeThreshold;
			}
			set
			{
				this.m_RequestUsageExecutionTimeThreshold = ((value < 0) ? 0 : value);
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06004BC1 RID: 19393 RVA: 0x0024D2D4 File Offset: 0x0024B4D4
		// (set) Token: 0x06004BC2 RID: 19394 RVA: 0x0024D2DC File Offset: 0x0024B4DC
		public bool EnableRequestUsage
		{
			get
			{
				return this.m_EnableRequestUsage;
			}
			set
			{
				this.m_EnableRequestUsage = value;
			}
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x06004BC3 RID: 19395 RVA: 0x0024D2E5 File Offset: 0x0024B4E5
		// (set) Token: 0x06004BC4 RID: 19396 RVA: 0x0024D2ED File Offset: 0x0024B4ED
		public bool LogActionsIfHasRequestException
		{
			get
			{
				return this.m_LogActionsIfHasRequestException;
			}
			set
			{
				this.m_LogActionsIfHasRequestException = value;
			}
		}

		// Token: 0x06004BC5 RID: 19397 RVA: 0x0024D2F8 File Offset: 0x0024B4F8
		internal bool RemoveO14DefaultServerStubLibraries()
		{
			bool flag = false;
			foreach (SPClientCallableProxyLibrary spclientCallableProxyLibrary in this.ProxyLibraries)
			{
				if (!string.IsNullOrEmpty(spclientCallableProxyLibrary.AssemblyName) && string.Compare(spclientCallableProxyLibrary.AssemblyName, "Microsoft.SharePoint.Proxy", StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					this.ProxyLibraries.Remove(spclientCallableProxyLibrary);
					break;
				}
			}
			return flag;
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x06004BC6 RID: 19398 RVA: 0x0024D374 File Offset: 0x0024B574
		public SPObjectModelTypeCollection AnonymousRestrictedTypes
		{
			get
			{
				SPObjectModelTypeCollection spobjectModelTypeCollection = this.m_anonymousRestrictedTypes;
				if (spobjectModelTypeCollection == null)
				{
					spobjectModelTypeCollection = new SPObjectModelTypeCollection();
					SPClientCallableSettings.AddDefaultAnonymousBlockedApis(spobjectModelTypeCollection);
					this.m_anonymousRestrictedTypes = spobjectModelTypeCollection;
				}
				return spobjectModelTypeCollection;
			}
		}

		// Token: 0x06004BC7 RID: 19399 RVA: 0x0024D39F File Offset: 0x0024B59F
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			this.m_EnableStackTraceUserLoginSet = null;
		}

		// Token: 0x06004BC8 RID: 19400 RVA: 0x0024D3B0 File Offset: 0x0024B5B0
		private static void AddDefaultAnonymousBlockedApis(SPObjectModelTypeCollection types)
		{
			types.Add(typeof(SPList), "GetItems");
			types.Add(typeof(SPList), "GetChanges");
			types.Add(typeof(SPWeb), "GetChanges");
			types.Add(typeof(SPSite), "GetChanges");
			types.Add(typeof(SPWeb), "GetSubwebsForCurrentUser");
		}

		// Token: 0x04002EC3 RID: 11971
		internal const int DefaultMaxNumberOfSPRequest = 16;

		// Token: 0x04002EC4 RID: 11972
		internal const int DefaultMaxObjectPaths = 256;

		// Token: 0x04002EC5 RID: 11973
		internal const int DefaultRequestXmlMaxDepth = 32;

		// Token: 0x04002EC6 RID: 11974
		internal const bool DefaultEnableXsdValidation = true;

		// Token: 0x04002EC7 RID: 11975
		internal const int DefaultRequestExectuionTimeUsageThreshold = 0;

		// Token: 0x04002EC8 RID: 11976
		internal const bool DefaultEnableRequestUsage = true;

		// Token: 0x04002EC9 RID: 11977
		internal const bool DefaultLogActionsIfHasRequestException = true;

		// Token: 0x04002ECA RID: 11978
		internal const bool DefaultEnableStackTrace = false;

		// Token: 0x04002ECB RID: 11979
		private const string O14SharePointServerStubName = "Microsoft.SharePoint.Proxy";

		// Token: 0x04002ECC RID: 11980
		internal static TimeSpan DefaultExecutionTimeout = TimeSpan.FromSeconds(90.0);

		// Token: 0x04002ECD RID: 11981
		[Persisted]
		private Collection<SPClientCallableProxyLibrary> m_ProxyLibraries;

		// Token: 0x04002ECE RID: 11982
		[Persisted]
		private int m_MaxNumberOfSPRequest = 16;

		// Token: 0x04002ECF RID: 11983
		[Persisted]
		private int m_MaxObjectPaths = 256;

		// Token: 0x04002ED0 RID: 11984
		[Persisted]
		private bool m_EnableStackTrace;

		// Token: 0x04002ED1 RID: 11985
		[Persisted]
		private List<string> m_EnableStackTraceUsers;

		// Token: 0x04002ED2 RID: 11986
		private HashSet<string> m_EnableStackTraceUserLoginSet;

		// Token: 0x04002ED3 RID: 11987
		[Persisted]
		private int m_RequestXmlMaxDepth = 32;

		// Token: 0x04002ED4 RID: 11988
		[Persisted]
		private bool m_enableXsdValidation = true;

		// Token: 0x04002ED5 RID: 11989
		[Persisted]
		private SPObjectModelTypeCollection m_anonymousRestrictedTypes;

		// Token: 0x04002ED6 RID: 11990
		[Persisted]
		private TimeSpan m_executionTimeout = SPClientCallableSettings.DefaultExecutionTimeout;

		// Token: 0x04002ED7 RID: 11991
		[Persisted]
		private int m_RequestUsageExecutionTimeThreshold;

		// Token: 0x04002ED8 RID: 11992
		[Persisted]
		private bool m_EnableRequestUsage = true;

		// Token: 0x04002ED9 RID: 11993
		[Persisted]
		private bool m_LogActionsIfHasRequestException = true;
	}
}
