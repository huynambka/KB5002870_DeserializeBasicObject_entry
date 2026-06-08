using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Xml.Serialization;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FA6 RID: 12198
	internal class TypeCacheEntry
	{
		// Token: 0x1700981A RID: 38938
		// (get) Token: 0x0601D8C1 RID: 121025 RVA: 0x00A2BF2B File Offset: 0x00A2A12B
		public string AssemblyName
		{
			get
			{
				if (this._assemblyName == null)
				{
					this._assemblyName = this._type.Assembly.FullName;
				}
				return this._assemblyName;
			}
		}

		// Token: 0x1700981B RID: 38939
		// (get) Token: 0x0601D8C2 RID: 121026 RVA: 0x00A2BF51 File Offset: 0x00A2A151
		public string TypeName
		{
			get
			{
				if (this._typeName == null)
				{
					this._typeName = this._type.FullName;
				}
				return this._typeName;
			}
		}

		// Token: 0x1700981C RID: 38940
		// (get) Token: 0x0601D8C3 RID: 121027 RVA: 0x00A2BF72 File Offset: 0x00A2A172
		internal Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x0601D8C4 RID: 121028 RVA: 0x00A2BF7C File Offset: 0x00A2A17C
		internal bool IsSafeControl(SafeControls safeControls, bool isAppWeb, out string unsafeErrorMessage)
		{
			unsafeErrorMessage = null;
			bool flag = false;
			bool flag2 = false;
			if (null != this._type)
			{
				if (isAppWeb)
				{
					if (this._isSafeForAppWeb == null)
					{
						this._isSafeForAppWeb = new bool?(safeControls.IsSafeControl(isAppWeb, this.Type, out unsafeErrorMessage));
						flag2 = true;
					}
					flag = this._isSafeForAppWeb.Value;
				}
				else
				{
					if (this._isSafe == null)
					{
						this._isSafe = new bool?(safeControls.IsSafeControl(isAppWeb, this.Type, out unsafeErrorMessage));
						flag2 = true;
					}
					flag = this._isSafe.Value;
				}
				if (!flag && !flag2)
				{
					safeControls.IsSafeControl(isAppWeb, this.Type, out unsafeErrorMessage);
				}
			}
			return flag;
		}

		// Token: 0x1700981D RID: 38941
		// (get) Token: 0x0601D8C5 RID: 121029 RVA: 0x00A2C024 File Offset: 0x00A2A224
		public XmlSerializer XmlSerializer
		{
			get
			{
				this.CheckFailedEntry(ref this._xmlSerializer);
				if (this._xmlSerializer != null)
				{
					return this._xmlSerializer;
				}
				return this.ThreadSafeCreateXmlSerializer(ref this._xmlSerializer, Storage.None, true, false);
			}
		}

		// Token: 0x1700981E RID: 38942
		// (get) Token: 0x0601D8C6 RID: 121030 RVA: 0x00A2C050 File Offset: 0x00A2A250
		public XmlSerializer XmlNoSpecialSerializer
		{
			get
			{
				this.CheckFailedEntry(ref this._xmlNoSpecialSerializer);
				if (this._xmlNoSpecialSerializer != null)
				{
					return this._xmlNoSpecialSerializer;
				}
				return this.ThreadSafeCreateXmlSerializer(ref this._xmlNoSpecialSerializer, Storage.None, false, true);
			}
		}

		// Token: 0x1700981F RID: 38943
		// (get) Token: 0x0601D8C7 RID: 121031 RVA: 0x00A2C07C File Offset: 0x00A2A27C
		public XmlSerializer XmlSerializerPersonal
		{
			get
			{
				this.CheckFailedEntry(ref this._xmlSerializerPersonal);
				if (this._xmlSerializerPersonal != null)
				{
					return this._xmlSerializerPersonal;
				}
				return this.ThreadSafeCreateXmlSerializer(ref this._xmlSerializerPersonal, Storage.Personal, false, false);
			}
		}

		// Token: 0x17009820 RID: 38944
		// (get) Token: 0x0601D8C8 RID: 121032 RVA: 0x00A2C0A8 File Offset: 0x00A2A2A8
		public XmlSerializer XmlSerializerGlobal
		{
			get
			{
				this.CheckFailedEntry(ref this._xmlSerializerGlobal);
				if (this._xmlSerializerGlobal != null)
				{
					return this._xmlSerializerGlobal;
				}
				return this.ThreadSafeCreateXmlSerializer(ref this._xmlSerializerGlobal, Storage.Shared, false, false);
			}
		}

		// Token: 0x17009821 RID: 38945
		// (get) Token: 0x0601D8C9 RID: 121033 RVA: 0x00A2C0D4 File Offset: 0x00A2A2D4
		public Hashtable PersistedNames
		{
			get
			{
				if (this._persistedNames == null)
				{
					XmlSerializer xmlSerializer = this.XmlSerializer;
				}
				return this._persistedNames;
			}
		}

		// Token: 0x17009822 RID: 38946
		// (get) Token: 0x0601D8CA RID: 121034 RVA: 0x00A2C0EB File Offset: 0x00A2A2EB
		public Hashtable Namespaces
		{
			get
			{
				if (this._namespaces == null)
				{
					XmlSerializer xmlSerializer = this.XmlSerializer;
				}
				return this._namespaces;
			}
		}

		// Token: 0x17009823 RID: 38947
		// (get) Token: 0x0601D8CB RID: 121035 RVA: 0x00A2C102 File Offset: 0x00A2A302
		public Hashtable DwpNamespaces
		{
			get
			{
				if (this._dwpNamespaces == null)
				{
					XmlSerializer xmlSerializer = this.XmlSerializer;
				}
				return this._dwpNamespaces;
			}
		}

		// Token: 0x17009824 RID: 38948
		// (get) Token: 0x0601D8CC RID: 121036 RVA: 0x00A2C11C File Offset: 0x00A2A31C
		private static object InternalSyncObject
		{
			get
			{
				if (TypeCacheEntry._internalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref TypeCacheEntry._internalSyncObject, obj, null);
				}
				return TypeCacheEntry._internalSyncObject;
			}
		}

		// Token: 0x17009825 RID: 38949
		// (get) Token: 0x0601D8CD RID: 121037 RVA: 0x00A2C148 File Offset: 0x00A2A348
		public static XmlSerializer FailedXmlSerializer
		{
			get
			{
				if (TypeCacheEntry._failedXmlSerializer != null)
				{
					return TypeCacheEntry._failedXmlSerializer;
				}
				lock (TypeCacheEntry.InternalSyncObject)
				{
					if (TypeCacheEntry._failedXmlSerializer == null)
					{
						try
						{
							TypeCacheEntry._failedXmlSerializer = new XmlSerializer(typeof(object));
						}
						catch (Exception)
						{
							throw new Exception(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
						}
					}
				}
				return TypeCacheEntry._failedXmlSerializer;
			}
		}

		// Token: 0x0601D8CF RID: 121039 RVA: 0x00A2C1F4 File Offset: 0x00A2A3F4
		public TypeCacheEntry(Type type, bool? isSafe)
		{
			this.WebPartDefaults = Hashtable.Synchronized(new Hashtable());
			this._isSafe = isSafe;
			if (type != null)
			{
				new SharePointPermission(PermissionState.None)
				{
					ObjectModel = true
				}.Demand();
				new FileIOPermission(PermissionState.None)
				{
					AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)
				}.Assert();
				try
				{
					this._type = type;
					this.AssemblyCulture = type.Assembly.GetName().CultureInfo;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x0601D8D0 RID: 121040 RVA: 0x00A2C2A0 File Offset: 0x00A2A4A0
		private void CheckFailedEntry(ref XmlSerializer xmlSerializer)
		{
			if (xmlSerializer == TypeCacheEntry.FailedXmlSerializer)
			{
				throw new Exception(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
			}
		}

		// Token: 0x0601D8D1 RID: 121041 RVA: 0x00A2C2BC File Offset: 0x00A2A4BC
		private XmlSerializer ThreadSafeCreateXmlSerializer(ref XmlSerializer serializer, Storage storage, bool buildPersistedNames, bool shouldExcludeSpecialProperties)
		{
			lock (this)
			{
				if (serializer == null)
				{
					TypeCacheBuilder typeCacheBuilder = new TypeCacheBuilder(this._type, this.AssemblyCulture);
					try
					{
						serializer = typeCacheBuilder.CreateXmlSerializer(storage, buildPersistedNames, shouldExcludeSpecialProperties, ref this._persistedNames, ref this._namespaces, ref this._dwpNamespaces);
					}
					catch (Exception ex)
					{
						this._persistedNames = null;
						this._namespaces = null;
						this._dwpNamespaces = null;
						if ((Thread.CurrentThread.ThreadState & ThreadState.AbortRequested) == ThreadState.Running && !(ex is FileNotFoundException) && !(ex is BadImageFormatException))
						{
							serializer = TypeCacheEntry.FailedXmlSerializer;
							ULSEvent.eventULS6635.Send(ex.Message);
						}
						throw;
					}
				}
			}
			if (serializer == TypeCacheEntry.FailedXmlSerializer)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
			}
			return serializer;
		}

		// Token: 0x17009826 RID: 38950
		// (get) Token: 0x0601D8D2 RID: 121042 RVA: 0x00A2C3A4 File Offset: 0x00A2A5A4
		public string WebRelativeClassResourcePath
		{
			get
			{
				if (this._webRelativeClassResourcePath == null)
				{
					new SharePointPermission(PermissionState.None)
					{
						ObjectModel = true
					}.Demand();
					new FileIOPermission(PermissionState.None)
					{
						AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)
					}.Assert();
					try
					{
						string classResourceSubDir = WebPart.GetClassResourceSubDir(this._type.Assembly.GetName(), this._type.Assembly.GlobalAssemblyCache, false);
						if (this._type.Assembly.GlobalAssemblyCache)
						{
							this._webRelativeClassResourcePath = "_wpresources/" + classResourceSubDir;
						}
						else
						{
							this._webRelativeClassResourcePath = "wpresources/" + classResourceSubDir;
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				return this._webRelativeClassResourcePath;
			}
		}

		// Token: 0x04018B8E RID: 101262
		public Hashtable WebPartDefaults;

		// Token: 0x04018B8F RID: 101263
		private Type _type;

		// Token: 0x04018B90 RID: 101264
		private bool? _isSafe = null;

		// Token: 0x04018B91 RID: 101265
		private bool? _isSafeForAppWeb = null;

		// Token: 0x04018B92 RID: 101266
		private Hashtable _persistedNames;

		// Token: 0x04018B93 RID: 101267
		public static TypeCacheEntry FailedEntry = new TypeCacheEntry(null, null);

		// Token: 0x04018B94 RID: 101268
		private static XmlSerializer _failedXmlSerializer;

		// Token: 0x04018B95 RID: 101269
		private static object _internalSyncObject;

		// Token: 0x04018B96 RID: 101270
		private Hashtable _namespaces;

		// Token: 0x04018B97 RID: 101271
		private Hashtable _dwpNamespaces;

		// Token: 0x04018B98 RID: 101272
		private string _assemblyName;

		// Token: 0x04018B99 RID: 101273
		private string _typeName;

		// Token: 0x04018B9A RID: 101274
		public CultureInfo AssemblyCulture;

		// Token: 0x04018B9B RID: 101275
		private XmlSerializer _xmlSerializer;

		// Token: 0x04018B9C RID: 101276
		private XmlSerializer _xmlNoSpecialSerializer;

		// Token: 0x04018B9D RID: 101277
		private XmlSerializer _xmlSerializerPersonal;

		// Token: 0x04018B9E RID: 101278
		private XmlSerializer _xmlSerializerGlobal;

		// Token: 0x04018B9F RID: 101279
		private string _webRelativeClassResourcePath;

		// Token: 0x02002FA7 RID: 12199
		internal class PropertyMapping
		{
			// Token: 0x0601D8D3 RID: 121043 RVA: 0x00A2C460 File Offset: 0x00A2A660
			public PropertyMapping(string ns, string propName)
			{
				this.Namespace = ns;
				this.PropertyName = propName;
			}

			// Token: 0x04018BA0 RID: 101280
			public string Namespace;

			// Token: 0x04018BA1 RID: 101281
			public string PropertyName;
		}
	}
}
