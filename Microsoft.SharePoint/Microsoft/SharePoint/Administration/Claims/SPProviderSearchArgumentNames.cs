using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B3B RID: 6971
	internal sealed class SPProviderSearchArgumentNames : IEnumerable<string>, IEnumerable
	{
		// Token: 0x06011572 RID: 71026 RVA: 0x006BF78D File Offset: 0x006BD98D
		public SPProviderSearchArgumentNames(IEnumerable<SPProviderSearchArguments> arguments)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			this.m_Arguments = arguments;
		}

		// Token: 0x06011573 RID: 71027 RVA: 0x006BF8E4 File Offset: 0x006BDAE4
		public IEnumerator<string> GetEnumerator()
		{
			foreach (SPProviderSearchArguments argument in this.m_Arguments)
			{
				yield return argument.ProviderName;
			}
			yield break;
		}

		// Token: 0x06011574 RID: 71028 RVA: 0x006BFA38 File Offset: 0x006BDC38
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (SPProviderSearchArguments argument in this.m_Arguments)
			{
				yield return argument.ProviderName;
			}
			yield break;
		}

		// Token: 0x0400B73C RID: 46908
		private IEnumerable<SPProviderSearchArguments> m_Arguments;
	}
}
