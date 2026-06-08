using System;

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x02002178 RID: 8568
	internal class ProofKeySet
	{
		// Token: 0x17006478 RID: 25720
		// (get) Token: 0x06014F98 RID: 85912 RVA: 0x00816892 File Offset: 0x00814A92
		// (set) Token: 0x06014F99 RID: 85913 RVA: 0x0081689A File Offset: 0x00814A9A
		public string Old { get; private set; }

		// Token: 0x17006479 RID: 25721
		// (get) Token: 0x06014F9A RID: 85914 RVA: 0x008168A3 File Offset: 0x00814AA3
		// (set) Token: 0x06014F9B RID: 85915 RVA: 0x008168AB File Offset: 0x00814AAB
		public string OldModulus { get; private set; }

		// Token: 0x1700647A RID: 25722
		// (get) Token: 0x06014F9C RID: 85916 RVA: 0x008168B4 File Offset: 0x00814AB4
		// (set) Token: 0x06014F9D RID: 85917 RVA: 0x008168BC File Offset: 0x00814ABC
		public string OldExponent { get; private set; }

		// Token: 0x1700647B RID: 25723
		// (get) Token: 0x06014F9E RID: 85918 RVA: 0x008168C5 File Offset: 0x00814AC5
		// (set) Token: 0x06014F9F RID: 85919 RVA: 0x008168CD File Offset: 0x00814ACD
		public string Current { get; private set; }

		// Token: 0x1700647C RID: 25724
		// (get) Token: 0x06014FA0 RID: 85920 RVA: 0x008168D6 File Offset: 0x00814AD6
		// (set) Token: 0x06014FA1 RID: 85921 RVA: 0x008168DE File Offset: 0x00814ADE
		public string CurrentModulus { get; private set; }

		// Token: 0x1700647D RID: 25725
		// (get) Token: 0x06014FA2 RID: 85922 RVA: 0x008168E7 File Offset: 0x00814AE7
		// (set) Token: 0x06014FA3 RID: 85923 RVA: 0x008168EF File Offset: 0x00814AEF
		public string CurrentExponent { get; private set; }

		// Token: 0x06014FA4 RID: 85924 RVA: 0x008168F8 File Offset: 0x00814AF8
		public ProofKeySet(string old, string current)
		{
			this.Old = old;
			this.Current = current;
		}

		// Token: 0x06014FA5 RID: 85925 RVA: 0x0081690E File Offset: 0x00814B0E
		public ProofKeySet(string old, string oldModulus, string oldExponent, string current, string currentModulus, string currentExponent)
		{
			this.Old = old;
			this.OldModulus = oldModulus;
			this.OldExponent = oldExponent;
			this.Current = current;
			this.CurrentModulus = currentModulus;
			this.CurrentExponent = currentExponent;
		}
	}
}
