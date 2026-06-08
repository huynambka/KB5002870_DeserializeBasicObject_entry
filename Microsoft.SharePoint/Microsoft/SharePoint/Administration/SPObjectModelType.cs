using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000956 RID: 2390
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPObjectModelType : SPAutoSerializingObject
	{
		// Token: 0x17001BFC RID: 7164
		// (get) Token: 0x06006315 RID: 25365 RVA: 0x002EA1AE File Offset: 0x002E83AE
		// (set) Token: 0x06006316 RID: 25366 RVA: 0x002EA1B6 File Offset: 0x002E83B6
		public string FullName
		{
			get
			{
				return this.m_typeFullName;
			}
			internal set
			{
				this.m_typeFullName = value;
			}
		}

		// Token: 0x17001BFD RID: 7165
		// (get) Token: 0x06006317 RID: 25367 RVA: 0x002EA1C0 File Offset: 0x002E83C0
		internal List<string> Methods
		{
			get
			{
				List<string> list = this.m_methods;
				if (list == null)
				{
					list = new List<string>();
					this.m_methods = list;
				}
				return list;
			}
		}

		// Token: 0x17001BFE RID: 7166
		// (get) Token: 0x06006318 RID: 25368 RVA: 0x002EA1E8 File Offset: 0x002E83E8
		internal List<string> GetProperties
		{
			get
			{
				List<string> list = this.m_getProperties;
				if (list == null)
				{
					list = new List<string>();
					this.m_getProperties = list;
				}
				return list;
			}
		}

		// Token: 0x17001BFF RID: 7167
		// (get) Token: 0x06006319 RID: 25369 RVA: 0x002EA210 File Offset: 0x002E8410
		internal List<string> SetProperties
		{
			get
			{
				List<string> list = this.m_setProperties;
				if (list == null)
				{
					list = new List<string>();
					this.m_setProperties = list;
				}
				return list;
			}
		}

		// Token: 0x17001C00 RID: 7168
		// (get) Token: 0x0600631A RID: 25370 RVA: 0x002EA238 File Offset: 0x002E8438
		public ReadOnlyCollection<string> MethodNames
		{
			get
			{
				ReadOnlyCollection<string> readOnlyCollection = this.m_methodsWrapper;
				if (readOnlyCollection == null)
				{
					List<string> methods = this.Methods;
					readOnlyCollection = new ReadOnlyCollection<string>(methods);
					this.m_methodsWrapper = readOnlyCollection;
				}
				return readOnlyCollection;
			}
		}

		// Token: 0x17001C01 RID: 7169
		// (get) Token: 0x0600631B RID: 25371 RVA: 0x002EA268 File Offset: 0x002E8468
		public ReadOnlyCollection<string> GetPropertyNames
		{
			get
			{
				ReadOnlyCollection<string> readOnlyCollection = this.m_getPropertiesWrapper;
				if (readOnlyCollection == null)
				{
					List<string> getProperties = this.GetProperties;
					readOnlyCollection = new ReadOnlyCollection<string>(getProperties);
					this.m_getPropertiesWrapper = readOnlyCollection;
				}
				return readOnlyCollection;
			}
		}

		// Token: 0x17001C02 RID: 7170
		// (get) Token: 0x0600631C RID: 25372 RVA: 0x002EA298 File Offset: 0x002E8498
		public ReadOnlyCollection<string> SetPropertyNames
		{
			get
			{
				ReadOnlyCollection<string> readOnlyCollection = this.m_setPropertiesWrapper;
				if (readOnlyCollection == null)
				{
					List<string> setProperties = this.SetProperties;
					readOnlyCollection = new ReadOnlyCollection<string>(setProperties);
					this.m_setPropertiesWrapper = readOnlyCollection;
				}
				return readOnlyCollection;
			}
		}

		// Token: 0x04003B46 RID: 15174
		[Persisted]
		private string m_typeFullName;

		// Token: 0x04003B47 RID: 15175
		[Persisted]
		private List<string> m_methods;

		// Token: 0x04003B48 RID: 15176
		[Persisted]
		private List<string> m_getProperties;

		// Token: 0x04003B49 RID: 15177
		[Persisted]
		private List<string> m_setProperties;

		// Token: 0x04003B4A RID: 15178
		private ReadOnlyCollection<string> m_methodsWrapper;

		// Token: 0x04003B4B RID: 15179
		private ReadOnlyCollection<string> m_getPropertiesWrapper;

		// Token: 0x04003B4C RID: 15180
		private ReadOnlyCollection<string> m_setPropertiesWrapper;
	}
}
