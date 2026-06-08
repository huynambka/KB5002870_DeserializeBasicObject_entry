using System;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC3 RID: 3267
	internal class SPPercentage : SPAutoSerializingObject
	{
		// Token: 0x06008C72 RID: 35954 RVA: 0x003DAB11 File Offset: 0x003D8D11
		public SPPercentage()
			: this(0)
		{
		}

		// Token: 0x06008C73 RID: 35955 RVA: 0x003DAB1A File Offset: 0x003D8D1A
		internal SPPercentage(int percentage)
		{
			this.Value = percentage;
		}

		// Token: 0x17002A1C RID: 10780
		// (get) Token: 0x06008C74 RID: 35956 RVA: 0x003DAB29 File Offset: 0x003D8D29
		// (set) Token: 0x06008C75 RID: 35957 RVA: 0x003DAB34 File Offset: 0x003D8D34
		internal int Value
		{
			get
			{
				return this.m_Percentage;
			}
			set
			{
				if (value < 0 || value > 100)
				{
					string @string = SPResource.GetString("InvalidPercentageZeroToOneHundred", new object[0]);
					throw new ArgumentException(@string);
				}
				this.m_Percentage = value;
			}
		}

		// Token: 0x06008C76 RID: 35958 RVA: 0x003DAB69 File Offset: 0x003D8D69
		public override string ToString()
		{
			return this.m_Percentage.ToString(SPGlobal.ServerCulture);
		}

		// Token: 0x04004E8D RID: 20109
		[Persisted]
		private int m_Percentage;
	}
}
