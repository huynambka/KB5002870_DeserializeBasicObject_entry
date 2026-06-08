using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002067 RID: 8295
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPKeyValuePairSerializationInfo : IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x06014651 RID: 83537 RVA: 0x007E3BB0 File Offset: 0x007E1DB0
		internal SPKeyValuePairSerializationInfo()
		{
			this.m_Properties = new Dictionary<string, object>();
		}

		// Token: 0x170061CE RID: 25038
		// (get) Token: 0x06014652 RID: 83538 RVA: 0x007E3BC3 File Offset: 0x007E1DC3
		public int Count
		{
			get
			{
				if (this.m_Properties == null)
				{
					return 0;
				}
				return this.m_Properties.Count;
			}
		}

		// Token: 0x06014653 RID: 83539 RVA: 0x007E3BDA File Offset: 0x007E1DDA
		public void AddValue(string name, object value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_Properties.Add(name, value);
		}

		// Token: 0x06014654 RID: 83540 RVA: 0x007E3BF8 File Offset: 0x007E1DF8
		public bool TryGetValue<T>(string name, out T value)
		{
			return this.TryGetValue<T>(name, out value, default(T));
		}

		// Token: 0x06014655 RID: 83541 RVA: 0x007E3C18 File Offset: 0x007E1E18
		public bool TryGetValue<T>(string name, out T value, T defaultValue)
		{
			object obj;
			if (!this.m_Properties.TryGetValue(name, out obj))
			{
				value = defaultValue;
				return false;
			}
			Type typeFromHandle = typeof(T);
			string text = obj as string;
			if (typeFromHandle.IsEnum && text != null)
			{
				value = (T)((object)Enum.Parse(typeFromHandle, text));
			}
			else
			{
				value = (T)((object)obj);
			}
			return true;
		}

		// Token: 0x06014656 RID: 83542 RVA: 0x007E3C7C File Offset: 0x007E1E7C
		public object GetRawValue(string name)
		{
			object obj = null;
			this.m_Properties.TryGetValue(name, out obj);
			return obj;
		}

		// Token: 0x06014657 RID: 83543 RVA: 0x007E3C9B File Offset: 0x007E1E9B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.m_Properties.GetEnumerator();
		}

		// Token: 0x06014658 RID: 83544 RVA: 0x007E3CAD File Offset: 0x007E1EAD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_Properties.GetEnumerator();
		}

		// Token: 0x0400D567 RID: 54631
		private Dictionary<string, object> m_Properties;
	}
}
