using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC7 RID: 11719
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class ParameterNameValueHashtable
	{
		// Token: 0x170093BD RID: 37821
		// (get) Token: 0x0601C6A4 RID: 116388 RVA: 0x009B2A17 File Offset: 0x009B0C17
		public Hashtable Collection
		{
			get
			{
				if (this._coll == null)
				{
					this._coll = new Hashtable();
				}
				return this._coll;
			}
		}

		// Token: 0x0601C6A5 RID: 116389 RVA: 0x009B2A32 File Offset: 0x009B0C32
		public void Set(string key, string value)
		{
			this.Collection[key] = value;
		}

		// Token: 0x0601C6A6 RID: 116390 RVA: 0x009B2A44 File Offset: 0x009B0C44
		public string GetAt(string key)
		{
			object obj = this.Collection[key];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}

		// Token: 0x04017A07 RID: 96775
		private Hashtable _coll;
	}
}
