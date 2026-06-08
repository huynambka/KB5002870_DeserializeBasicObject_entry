using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000770 RID: 1904
	internal class BingMapsKey : SPPersistedObject
	{
		// Token: 0x06004A3E RID: 19006 RVA: 0x00244386 File Offset: 0x00242586
		public BingMapsKey()
		{
		}

		// Token: 0x06004A3F RID: 19007 RVA: 0x0024438E File Offset: 0x0024258E
		public BingMapsKey(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x06004A40 RID: 19008 RVA: 0x00244398 File Offset: 0x00242598
		// (set) Token: 0x06004A41 RID: 19009 RVA: 0x002443A0 File Offset: 0x002425A0
		public string BingKey
		{
			get
			{
				return this.bingKey;
			}
			set
			{
				this.bingKey = value;
			}
		}

		// Token: 0x04002E28 RID: 11816
		[Persisted]
		private string bingKey;
	}
}
