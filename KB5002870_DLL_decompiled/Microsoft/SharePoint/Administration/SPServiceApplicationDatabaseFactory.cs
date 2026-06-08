using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPServiceApplicationDatabaseFactory : SPDatabaseFactory
{
	internal string path;

	public SPServiceApplicationDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
		: base(roles, databaseUserName, databasePassword)
	{
	}

	internal List<PairName> GetAnswerFileAndPrebakedDBNamePair()
	{
		base.BackUpPath = path;
		if (!Directory.Exists(base.BackUpPath))
		{
			ULS.SendTraceTag(5890143u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Either path {0} is not accessible or path does not exists", base.BackUpPath);
			throw new DirectoryNotFoundException("Either path is not accessible or path does not exists : " + base.BackUpPath);
		}
		List<PairName> list = new List<PairName>();
		string[] databaseRoles = base.DatabaseRoles;
		foreach (string text in databaseRoles)
		{
			PrebakedPrerequisite(text);
			List<AnswerFileDBAndPrebakedDBPair> answerFileAndPrebakedDatabasePair = getAnswerFileAndPrebakedDatabasePair(text);
			if (answerFileAndPrebakedDatabasePair.Count == 0)
			{
				throw new SPException("No AnswerFile entry and prebaked db pair found for Role" + text);
			}
			foreach (AnswerFileDBAndPrebakedDBPair item in answerFileAndPrebakedDatabasePair)
			{
				list.Add(new PairName
				{
					AnswerFileDBName = item.AnswerFileDBName,
					PrebakedDBName = item.PrebakedDBName
				});
			}
		}
		return list;
	}
}
