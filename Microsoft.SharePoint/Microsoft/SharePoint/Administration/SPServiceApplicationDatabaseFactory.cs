using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000846 RID: 2118
	internal class SPServiceApplicationDatabaseFactory : SPDatabaseFactory
	{
		// Token: 0x060056F0 RID: 22256 RVA: 0x002A03B4 File Offset: 0x0029E5B4
		public SPServiceApplicationDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
			: base(roles, databaseUserName, databasePassword)
		{
		}

		// Token: 0x060056F1 RID: 22257 RVA: 0x002A03C0 File Offset: 0x0029E5C0
		internal List<PairName> GetAnswerFileAndPrebakedDBNamePair()
		{
			base.BackUpPath = this.path;
			if (!Directory.Exists(base.BackUpPath))
			{
				ULS.SendTraceTag(5890143U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Either path {0} is not accessible or path does not exists", new object[] { base.BackUpPath });
				throw new DirectoryNotFoundException("Either path is not accessible or path does not exists : " + base.BackUpPath);
			}
			List<PairName> list = new List<PairName>();
			foreach (string text in base.DatabaseRoles)
			{
				base.PrebakedPrerequisite(text);
				List<AnswerFileDBAndPrebakedDBPair> answerFileAndPrebakedDatabasePair = base.getAnswerFileAndPrebakedDatabasePair(text);
				if (answerFileAndPrebakedDatabasePair.Count == 0)
				{
					throw new SPException("No AnswerFile entry and prebaked db pair found for Role" + text);
				}
				foreach (AnswerFileDBAndPrebakedDBPair answerFileDBAndPrebakedDBPair in answerFileAndPrebakedDatabasePair)
				{
					list.Add(new PairName
					{
						AnswerFileDBName = answerFileDBAndPrebakedDBPair.AnswerFileDBName,
						PrebakedDBName = answerFileDBAndPrebakedDBPair.PrebakedDBName
					});
				}
			}
			return list;
		}

		// Token: 0x040034F2 RID: 13554
		internal string path;
	}
}
