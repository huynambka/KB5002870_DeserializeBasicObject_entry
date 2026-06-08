using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C1D RID: 7197
	[DebuggerDisplay("{HasLocalizedValue ? \"Localized = \" + LocalizedValue : \"\",nq}{HasLocalizedValue && HasDataValue ? \", \" : \"\",nq}{HasDataValue ? \"Data = \" + DataValue : \"\",nq}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class Prop : IJsonSerializable
	{
		// Token: 0x170056FC RID: 22268
		// (get) Token: 0x06011D74 RID: 73076 RVA: 0x006E4E57 File Offset: 0x006E3057
		// (set) Token: 0x06011D75 RID: 73077 RVA: 0x006E4E69 File Offset: 0x006E3069
		public object DataValue
		{
			get
			{
				if (!this.HasDataValue)
				{
					return null;
				}
				return this._dataValue;
			}
			set
			{
				this._dataValue = value;
				this.HasDataValue = true;
			}
		}

		// Token: 0x170056FD RID: 22269
		// (get) Token: 0x06011D76 RID: 73078 RVA: 0x006E4E79 File Offset: 0x006E3079
		// (set) Token: 0x06011D77 RID: 73079 RVA: 0x006E4E8B File Offset: 0x006E308B
		public string LocalizedValue
		{
			get
			{
				if (!this.HasLocalizedValue)
				{
					return null;
				}
				return this._localizedValue;
			}
			set
			{
				this._localizedValue = value;
				this.HasLocalizedValue = true;
			}
		}

		// Token: 0x170056FE RID: 22270
		// (get) Token: 0x06011D78 RID: 73080 RVA: 0x006E4E9B File Offset: 0x006E309B
		// (set) Token: 0x06011D79 RID: 73081 RVA: 0x006E4EA3 File Offset: 0x006E30A3
		public bool HasDataValue { get; set; }

		// Token: 0x170056FF RID: 22271
		// (get) Token: 0x06011D7A RID: 73082 RVA: 0x006E4EAC File Offset: 0x006E30AC
		// (set) Token: 0x06011D7B RID: 73083 RVA: 0x006E4EB4 File Offset: 0x006E30B4
		public bool HasLocalizedValue { get; set; }

		// Token: 0x06011D7C RID: 73084 RVA: 0x006E4EBD File Offset: 0x006E30BD
		public Prop()
		{
		}

		// Token: 0x06011D7D RID: 73085 RVA: 0x006E4EC5 File Offset: 0x006E30C5
		public Prop(bool hasDataValue, bool hasLocalizedValue, object dataValue, string localizedValue)
		{
			this.HasDataValue = hasDataValue;
			this.HasLocalizedValue = hasLocalizedValue;
			this._dataValue = dataValue;
			this._localizedValue = localizedValue;
		}

		// Token: 0x06011D7E RID: 73086 RVA: 0x006E4EEA File Offset: 0x006E30EA
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}

		// Token: 0x0400BAD9 RID: 47833
		private object _dataValue;

		// Token: 0x0400BADA RID: 47834
		private string _localizedValue;
	}
}
