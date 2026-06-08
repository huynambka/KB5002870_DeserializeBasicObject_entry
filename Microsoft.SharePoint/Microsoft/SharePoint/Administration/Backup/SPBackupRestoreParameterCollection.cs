using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB7 RID: 3255
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreParameterCollection : IEnumerable<SPBackupRestoreParameter>, IEnumerable
	{
		// Token: 0x06008BE2 RID: 35810 RVA: 0x003D8B5E File Offset: 0x003D6D5E
		internal SPBackupRestoreParameterCollection()
		{
			this.m_parameters = new SortedDictionary<string, SPBackupRestoreParameter>();
		}

		// Token: 0x06008BE3 RID: 35811 RVA: 0x003D8B71 File Offset: 0x003D6D71
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_parameters.Values.GetEnumerator();
		}

		// Token: 0x06008BE4 RID: 35812 RVA: 0x003D8B88 File Offset: 0x003D6D88
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPBackupRestoreParameter> GetEnumerator()
		{
			return this.Values.GetEnumerator();
		}

		// Token: 0x170029EB RID: 10731
		// (get) Token: 0x06008BE5 RID: 35813 RVA: 0x003D8B95 File Offset: 0x003D6D95
		private IEnumerable<SPBackupRestoreParameter> Values
		{
			get
			{
				return this.m_parameters.Values;
			}
		}

		// Token: 0x170029EC RID: 10732
		public SPBackupRestoreParameter this[string key]
		{
			get
			{
				if (!this.Contains(key))
				{
					return null;
				}
				return this.m_parameters[key];
			}
			set
			{
				SPBackupRestoreParameterCollection.ValidateKey(key);
				this.m_parameters[key] = value;
			}
		}

		// Token: 0x06008BE8 RID: 35816 RVA: 0x003D8BD0 File Offset: 0x003D6DD0
		public bool Contains(string key)
		{
			return !string.IsNullOrEmpty(key) && this.m_parameters.ContainsKey(key);
		}

		// Token: 0x06008BE9 RID: 35817 RVA: 0x003D8BE8 File Offset: 0x003D6DE8
		public void SetParameter(string key, string value)
		{
			SPBackupRestoreParameterCollection.ValidateKey(key);
			if (this.m_parameters.ContainsKey(key))
			{
				this[key].Value = value;
				return;
			}
			this.m_parameters[key] = new SPBackupRestoreParameter(key, value);
		}

		// Token: 0x06008BEA RID: 35818 RVA: 0x003D8C1F File Offset: 0x003D6E1F
		private static void ValidateKey(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
		}

		// Token: 0x04004E57 RID: 20055
		private SortedDictionary<string, SPBackupRestoreParameter> m_parameters;
	}
}
