using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F42 RID: 8002
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBlockedSolutionCollection : ICollection<SPBlockedSolution>, IEnumerable<SPBlockedSolution>, IEnumerable
	{
		// Token: 0x06013CE3 RID: 81123 RVA: 0x007AE4BA File Offset: 0x007AC6BA
		internal SPBlockedSolutionCollection(SPUserCodeService parent, Dictionary<string, SPBlockedSolution> blockedSolutions)
		{
			this.parent = parent;
			this.blockedSolutions = blockedSolutions;
		}

		// Token: 0x06013CE4 RID: 81124 RVA: 0x007AE608 File Offset: 0x007AC808
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPBlockedSolution> GetEnumerator()
		{
			foreach (KeyValuePair<string, SPBlockedSolution> kvp in this.blockedSolutions)
			{
				KeyValuePair<string, SPBlockedSolution> keyValuePair = kvp;
				yield return keyValuePair.Value;
			}
			yield break;
		}

		// Token: 0x06013CE5 RID: 81125 RVA: 0x007AE75C File Offset: 0x007AC95C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (KeyValuePair<string, SPBlockedSolution> kvp in this.blockedSolutions)
			{
				KeyValuePair<string, SPBlockedSolution> keyValuePair = kvp;
				yield return keyValuePair.Value;
			}
			yield break;
		}

		// Token: 0x17005F8C RID: 24460
		// (get) Token: 0x06013CE6 RID: 81126 RVA: 0x007AE778 File Offset: 0x007AC978
		public bool IsReadOnly
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17005F8D RID: 24461
		// (get) Token: 0x06013CE7 RID: 81127 RVA: 0x007AE77B File Offset: 0x007AC97B
		public int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.blockedSolutions.Count;
			}
		}

		// Token: 0x06013CE8 RID: 81128 RVA: 0x007AE788 File Offset: 0x007AC988
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Add(SPBlockedSolution solution)
		{
			if (solution == null || string.IsNullOrEmpty(solution.Signature))
			{
				throw new ArgumentNullException();
			}
			this.blockedSolutions.Add(solution.Signature, solution);
			this.parent.Update();
		}

		// Token: 0x06013CE9 RID: 81129 RVA: 0x007AE7BD File Offset: 0x007AC9BD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Clear()
		{
			this.blockedSolutions.Clear();
			this.parent.Update();
		}

		// Token: 0x06013CEA RID: 81130 RVA: 0x007AE7D5 File Offset: 0x007AC9D5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Contains(SPBlockedSolution solution)
		{
			if (solution == null || string.IsNullOrEmpty(solution.Signature))
			{
				throw new ArgumentNullException();
			}
			return this.blockedSolutions.ContainsKey(solution.Signature);
		}

		// Token: 0x06013CEB RID: 81131 RVA: 0x007AE800 File Offset: 0x007ACA00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(SPBlockedSolution[] array, int count)
		{
			int num = count;
			foreach (SPBlockedSolution spblockedSolution in this)
			{
				array[num++] = spblockedSolution;
			}
		}

		// Token: 0x06013CEC RID: 81132 RVA: 0x007AE84C File Offset: 0x007ACA4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Remove(SPBlockedSolution solution)
		{
			if (solution == null)
			{
				throw new ArgumentNullException("solution");
			}
			return this.Remove(solution.Signature);
		}

		// Token: 0x06013CED RID: 81133 RVA: 0x007AE868 File Offset: 0x007ACA68
		internal bool Remove(string signature)
		{
			if (string.IsNullOrEmpty(signature))
			{
				throw new ArgumentNullException("signature");
			}
			bool flag = this.blockedSolutions.Remove(signature);
			this.parent.Update();
			return flag;
		}

		// Token: 0x06013CEE RID: 81134 RVA: 0x007AE8A4 File Offset: 0x007ACAA4
		internal SPBlockedSolution TryGetSolution(string signature)
		{
			if (string.IsNullOrEmpty(signature))
			{
				throw new ArgumentNullException("signature");
			}
			SPBlockedSolution spblockedSolution;
			this.blockedSolutions.TryGetValue(signature, out spblockedSolution);
			return spblockedSolution;
		}

		// Token: 0x0400CF54 RID: 53076
		private SPUserCodeService parent;

		// Token: 0x0400CF55 RID: 53077
		private Dictionary<string, SPBlockedSolution> blockedSolutions;
	}
}
