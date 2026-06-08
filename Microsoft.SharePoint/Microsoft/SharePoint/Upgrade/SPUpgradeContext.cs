using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A7 RID: 12455
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUpgradeContext : SPAutoSerializingObject
	{
		// Token: 0x17009AF7 RID: 39671
		// (get) Token: 0x0601E26F RID: 123503 RVA: 0x00A6D135 File Offset: 0x00A6B335
		internal Dictionary<string, string> StringDictionary
		{
			get
			{
				if (this.m_dictString == null)
				{
					this.m_dictString = new Dictionary<string, string>();
				}
				return this.m_dictString;
			}
		}

		// Token: 0x17009AF8 RID: 39672
		// (get) Token: 0x0601E270 RID: 123504 RVA: 0x00A6D150 File Offset: 0x00A6B350
		internal Dictionary<Type, object> TypeDictionary
		{
			get
			{
				if (this.m_dictType == null)
				{
					this.m_dictType = new Dictionary<Type, object>();
				}
				return this.m_dictType;
			}
		}

		// Token: 0x17009AF9 RID: 39673
		public string this[string key]
		{
			get
			{
				string text;
				if (this.StringDictionary.TryGetValue(key, out text))
				{
					return text;
				}
				return null;
			}
			set
			{
				this.StringDictionary[key] = value;
			}
		}

		// Token: 0x17009AFA RID: 39674
		public object this[Type key]
		{
			get
			{
				object obj;
				if (this.TypeDictionary.TryGetValue(key, out obj))
				{
					return obj;
				}
				return null;
			}
			set
			{
				this.TypeDictionary[key] = value;
			}
		}

		// Token: 0x0601E276 RID: 123510 RVA: 0x00A6D1D3 File Offset: 0x00A6B3D3
		public void Clear()
		{
			this.StringDictionary.Clear();
			this.TypeDictionary.Clear();
		}

		// Token: 0x0601E277 RID: 123511 RVA: 0x00A6D1EC File Offset: 0x00A6B3EC
		internal void EnsureAttribute(string name, Type type, object defaultValue)
		{
			object obj;
			if ((obj = this[name]) == null)
			{
				obj = defaultValue;
				this[name] = obj as string;
			}
			if (!obj.GetType().Equals(type))
			{
				throw new InvalidCastException();
			}
		}

		// Token: 0x0401925C RID: 103004
		[Persisted]
		private Dictionary<string, string> m_dictString;

		// Token: 0x0401925D RID: 103005
		private Dictionary<Type, object> m_dictType;
	}
}
