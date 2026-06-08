using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FA8 RID: 12200
	internal class TypeCache
	{
		// Token: 0x17009827 RID: 38951
		// (get) Token: 0x0601D8D4 RID: 121044 RVA: 0x00A2C476 File Offset: 0x00A2A676
		private Hashtable TypeCacheTable
		{
			get
			{
				return this._typeCacheTable;
			}
		}

		// Token: 0x0601D8D5 RID: 121045 RVA: 0x00A2C47E File Offset: 0x00A2A67E
		public TypeCache(SafeControls safeControls)
		{
			this._typeCacheTable = Hashtable.Synchronized(new Hashtable());
			this._safeControls = safeControls;
		}

		// Token: 0x17009828 RID: 38952
		public TypeCacheEntry this[Type type, bool isAppWeb, bool disableSafeControlsCheck]
		{
			get
			{
				if (type == null)
				{
					throw new SafeControls.UnsafeControlException();
				}
				TypeCacheEntry typeCacheEntry = null;
				typeCacheEntry = (TypeCacheEntry)this._typeCacheTable[type];
				if (typeCacheEntry == TypeCacheEntry.FailedEntry)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
				}
				if (typeCacheEntry == null)
				{
					lock (this._typeCacheTable.SyncRoot)
					{
						typeCacheEntry = (TypeCacheEntry)this._typeCacheTable[type];
						if (typeCacheEntry == null)
						{
							bool? flag2 = null;
							if (!disableSafeControlsCheck)
							{
								this.CheckIfSafeControl(type, false);
								flag2 = new bool?(true);
							}
							try
							{
								typeCacheEntry = new TypeCacheEntry(type, flag2);
								this._typeCacheTable[type] = typeCacheEntry;
							}
							catch (Exception ex)
							{
								if ((Thread.CurrentThread.ThreadState & ThreadState.AbortRequested) == ThreadState.Running && !(ex is FileNotFoundException) && !(ex is BadImageFormatException))
								{
									this._typeCacheTable[type] = TypeCacheEntry.FailedEntry;
									ULSEvent.eventULS6636.Send(ex.Message);
								}
								throw;
							}
						}
					}
				}
				if (typeCacheEntry != null && !disableSafeControlsCheck)
				{
					this.CheckIfSafeControl(typeCacheEntry, isAppWeb);
				}
				return typeCacheEntry;
			}
		}

		// Token: 0x0601D8D7 RID: 121047 RVA: 0x00A2C5CC File Offset: 0x00A2A7CC
		internal TypeCacheEntry GetTypeCacheEntry(SPWeb web, string assembly, string typeName)
		{
			TypeCacheEntry typeCacheEntry = null;
			bool flag = false;
			IEnumerable enumerable = null;
			foreach (object obj in enumerable)
			{
				TypeCacheEntry typeCacheEntry2 = (TypeCacheEntry)obj;
				if (typeName == typeCacheEntry2.TypeName && string.Compare(assembly, typeCacheEntry2.AssemblyName, true, CultureInfo.InvariantCulture) == 0)
				{
					this.CheckIfSafeControl(typeCacheEntry2, web.IsAppWeb);
					flag = true;
					typeCacheEntry = typeCacheEntry2;
					break;
				}
			}
			if (!flag)
			{
				Assembly assembly2 = SPAssemblyLoader.LoadForObjectModel(web.Site, assembly);
				Type type = assembly2.GetType(typeName);
				typeCacheEntry = web.TypeCache[type, web.IsAppWeb, false];
			}
			return typeCacheEntry;
		}

		// Token: 0x0601D8D8 RID: 121048 RVA: 0x00A2C68C File Offset: 0x00A2A88C
		private void CheckIfSafeControl(TypeCacheEntry typeEntry, bool isAppWeb)
		{
			string text = null;
			if (!typeEntry.IsSafeControl(this._safeControls, isAppWeb, out text))
			{
				throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text));
			}
		}

		// Token: 0x0601D8D9 RID: 121049 RVA: 0x00A2C6B8 File Offset: 0x00A2A8B8
		private void CheckIfSafeControl(Type type, bool isAppWeb)
		{
			string text = null;
			if (!this._safeControls.IsSafeControl(isAppWeb, type, out text))
			{
				throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text));
			}
		}

		// Token: 0x04018BA2 RID: 101282
		private Hashtable _typeCacheTable;

		// Token: 0x04018BA3 RID: 101283
		private SafeControls _safeControls;
	}
}
