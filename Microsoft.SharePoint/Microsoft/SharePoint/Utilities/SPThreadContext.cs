using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020E1 RID: 8417
	[SubsetCallableType]
	internal static class SPThreadContext
	{
		// Token: 0x06014A56 RID: 84566 RVA: 0x007FCE64 File Offset: 0x007FB064
		public static object Get(string key)
		{
			return SPThreadContext.Items[key];
		}

		// Token: 0x06014A57 RID: 84567 RVA: 0x007FCE71 File Offset: 0x007FB071
		public static void Set(string objectName, object objectValue)
		{
			if (objectValue == null)
			{
				SPThreadContext.Items.Remove(objectName);
				return;
			}
			SPThreadContext.Items[objectName] = objectValue;
		}

		// Token: 0x170062C7 RID: 25287
		// (get) Token: 0x06014A58 RID: 84568 RVA: 0x007FCE90 File Offset: 0x007FB090
		internal static IDictionary Items
		{
			get
			{
				IDictionary dictionary;
				switch (SPUserCodeContext.Current.Role)
				{
				case SPUserCodeContextRole.WorkerProcess:
				case SPUserCodeContextRole.WorkerProcessPartialTrustAppDomain:
					dictionary = SPThreadContext.UserCodeContext;
					break;
				case SPUserCodeContextRole.WorkerProcessProxy:
					if (SPProxyThreadEnabler.InProxyCall)
					{
						dictionary = SPThreadContext.UserCodeContext;
					}
					else
					{
						dictionary = SPThreadContext.CommonContext;
					}
					break;
				default:
					dictionary = SPThreadContext.CommonContext;
					break;
				}
				return dictionary;
			}
		}

		// Token: 0x06014A59 RID: 84569 RVA: 0x007FCEE4 File Offset: 0x007FB0E4
		internal static T Get<T>() where T : new()
		{
			string text = SPThreadContext.KeyFromType<T>();
			T t = (T)((object)SPThreadContext.Get(text));
			if (t == null)
			{
				t = ((default(T) == null) ? new T() : default(T));
				SPThreadContext.Set(text, t);
			}
			return t;
		}

		// Token: 0x06014A5A RID: 84570 RVA: 0x007FCF3C File Offset: 0x007FB13C
		internal static T GetWithoutCreating<T>()
		{
			string text = SPThreadContext.KeyFromType<T>();
			return (T)((object)SPThreadContext.Get(text));
		}

		// Token: 0x06014A5B RID: 84571 RVA: 0x007FCF5C File Offset: 0x007FB15C
		internal static void Set<T>(T objectValue)
		{
			SPThreadContext.Set(SPThreadContext.KeyFromType<T>(), objectValue);
		}

		// Token: 0x06014A5C RID: 84572 RVA: 0x007FD100 File Offset: 0x007FB300
		internal static IEnumerable<T> GetFromAllCaches<T>()
		{
			string key = SPThreadContext.KeyFromType<T>();
			HttpContext cxt = HttpContext.Current;
			if (cxt != null)
			{
				object obj = cxt.Items[key];
				T retval = (T)((object)obj);
				if (retval != null)
				{
					yield return retval;
				}
			}
			IDictionary callContext = (IDictionary)CallContext.GetData("SP_CALL_CONTEXT_CACHE");
			if (callContext != null)
			{
				object obj2 = callContext[key];
				T retval2 = (T)((object)obj2);
				if (retval2 != null)
				{
					yield return retval2;
				}
			}
			yield break;
		}

		// Token: 0x06014A5D RID: 84573 RVA: 0x007FD116 File Offset: 0x007FB316
		private static string KeyFromType<T>()
		{
			return typeof(T).FullName;
		}

		// Token: 0x170062C8 RID: 25288
		// (get) Token: 0x06014A5E RID: 84574 RVA: 0x007FD128 File Offset: 0x007FB328
		private static IDictionary CommonContext
		{
			get
			{
				IDictionary dictionary;
				if (HttpContext.Current != null)
				{
					dictionary = HttpContext.Current.Items;
				}
				else
				{
					dictionary = (IDictionary)CallContext.GetData("SP_CALL_CONTEXT_CACHE");
					if (dictionary == null)
					{
						dictionary = new Hashtable();
						CallContext.SetData("SP_CALL_CONTEXT_CACHE", dictionary);
					}
				}
				return dictionary;
			}
		}

		// Token: 0x170062C9 RID: 25289
		// (get) Token: 0x06014A5F RID: 84575 RVA: 0x007FD170 File Offset: 0x007FB370
		private static IDictionary UserCodeContext
		{
			get
			{
				Guid guid = Guid.Empty;
				SPCallContextId spcallContextId = SPCallContextId.Current;
				if (spcallContextId == null)
				{
					if (!Guid.Empty.Equals(SPCallContextIdClone.Value))
					{
						ULS.SendTraceTag(7115164U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "User code context is null, so falling back to the cloned instance whose value is {0}.", new object[] { SPCallContextIdClone.Value });
						guid = SPCallContextIdClone.Value;
					}
					else
					{
						ULS.SendTraceTag(18720030U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "User code context has not been initialized and unable to fallback to the cloned instance. A new one will be created. Stack: {0}", new object[] { Environment.StackTrace });
						spcallContextId = SPCallContextId.TryCreateAndOverwriteCurrent();
						if (spcallContextId == null)
						{
							ULS.SendTraceTag(18720031U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "User code context has not been initialized, unable to fallback to the cloned instance, and unable to create a new conext. And InvalidOperationException will be thrown. Stack: {0}", new object[] { Environment.StackTrace });
							throw new InvalidOperationException();
						}
						guid = spcallContextId.Value;
					}
				}
				else
				{
					guid = spcallContextId.Value;
				}
				IDictionary dictionary = (IDictionary)SPProcessContext.Current[guid];
				if (dictionary == null)
				{
					dictionary = (SPProcessContext.Current[guid] = new Hashtable());
				}
				return dictionary;
			}
		}

		// Token: 0x06014A60 RID: 84576 RVA: 0x007FD27C File Offset: 0x007FB47C
		[SubsetCallableIncludeInternalMember]
		internal static void FreeUserCodeCallContext()
		{
			try
			{
				SPThreadContext.Set("Microsoft.SharePoint.SPServiceContext", null);
				SPCallContextId spcallContextId = SPCallContextId.Current;
				if (spcallContextId != null)
				{
					IDictionary dictionary = (IDictionary)SPProcessContext.Current[spcallContextId.Value];
					if (dictionary != null)
					{
						object[] array = new object[dictionary.Values.Count];
						dictionary.Values.CopyTo(array, 0);
						foreach (object obj in array)
						{
							IDisposable disposable = obj as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
					SPProcessContext.Current.Remove(spcallContextId.Value);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0400D76B RID: 55147
		private const string s_CallContextCache = "SP_CALL_CONTEXT_CACHE";
	}
}
