using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003435 RID: 13365
	internal abstract class SingleChunkQueryBase : IChunkableQuery
	{
		// Token: 0x1700A0A8 RID: 41128
		// (get) Token: 0x0601F2D5 RID: 127701
		public abstract SPQuery.SPQueryOpt QueryOpt { get; }

		// Token: 0x1700A0A9 RID: 41129
		// (get) Token: 0x0601F2D6 RID: 127702
		public abstract string Query { get; }

		// Token: 0x1700A0AA RID: 41130
		// (get) Token: 0x0601F2D7 RID: 127703 RVA: 0x00AB8FDC File Offset: 0x00AB71DC
		public IEnumerable<string> ChunkedQuery
		{
			get
			{
				yield return this.Query;
				yield break;
			}
		}

		// Token: 0x1700A0AB RID: 41131
		// (get) Token: 0x0601F2D8 RID: 127704 RVA: 0x00AB8FF9 File Offset: 0x00AB71F9
		public virtual SPFolder Folder
		{
			get
			{
				return null;
			}
		}
	}
}
