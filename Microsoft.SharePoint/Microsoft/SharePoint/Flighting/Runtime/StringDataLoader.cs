using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Search.Platform.Parallax.DataLoad;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001ABA RID: 6842
	internal class StringDataLoader : DataLoader
	{
		// Token: 0x06011166 RID: 69990 RVA: 0x0069DDB0 File Offset: 0x0069BFB0
		internal StringDataLoader(string datasourceName, string datasourceContent)
		{
			this.datasourceName = datasourceName;
			this.datasourceContent = datasourceContent;
		}

		// Token: 0x170053DF RID: 21471
		// (get) Token: 0x06011167 RID: 69991 RVA: 0x0069DE94 File Offset: 0x0069C094
		private IEnumerable<string> DataSourceNames
		{
			get
			{
				yield return this.datasourceName;
				yield break;
			}
		}

		// Token: 0x06011168 RID: 69992 RVA: 0x0069DEE8 File Offset: 0x0069C0E8
		protected override void OnInitialized()
		{
			base.ExecuteTransaction(delegate(TransactionContext context)
			{
				Func<TextReader> func = () => new StringReader(this.datasourceContent);
				context.LoadDataSource(this.datasourceName, func);
				return DataLoader.TransactionResult.Commit;
			}, this.DataSourceNames);
		}

		// Token: 0x0400AF15 RID: 44821
		private string datasourceName;

		// Token: 0x0400AF16 RID: 44822
		private string datasourceContent;
	}
}
