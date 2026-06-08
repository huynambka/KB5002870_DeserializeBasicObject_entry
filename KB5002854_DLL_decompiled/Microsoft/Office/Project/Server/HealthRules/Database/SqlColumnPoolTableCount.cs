using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal class SqlColumnPoolTableCount : DatabaseHealthRule
{
	private static readonly string RuleCategory = PrjAdminResourceManager.GetLocalizedString("RuleCategory_Upgrade");

	public override bool RuleApplies => true;

	public SqlColumnPoolTableCount(IDatabaseHealthRuleContext context)
		: base(context)
	{
	}

	protected override SPContentDatabaseTestResult PerformCheck()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		ULS.SendTraceTag(3672257u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Performing SqlColumnPoolTableCount upgrade pre-check for database {0} on server {1}.", _context.DatabaseName, _context.DatabaseServer);
		string message;
		bool flag = CheckNumberOfColumnPoolTables(out message);
		ULS.SendTraceTag(3672258u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Done Performing SqlColumnPoolTableCount upgrade pre-check for database {0} on server {1}.", _context.DatabaseName, _context.DatabaseServer);
		return new SPContentDatabaseTestResult(RuleCategory, flag, false, message, string.Empty);
	}

	private bool CheckNumberOfColumnPoolTables(out string message)
	{
		IProjectServerDataReader projectServerDataReader = null;
		message = string.Empty;
		string text = "";
		try
		{
			ULS.SendTraceTag(3672259u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Calling MSP_EPM_GetAllColumnPoolTables");
			projectServerDataReader = _context.ExecuteSelectAndReturnReader(DataStoreEnum.ReportingStore.GetSchemaName(_context.Session) + ".MSP_EPM_GetAllColumnPoolTables");
			bool flag = false;
			bool flag2 = true;
			while (projectServerDataReader.Read())
			{
				string text2 = (string)projectServerDataReader["TableName"];
				if (!RDBUtils.IsKnownColumnPoolTable(text2))
				{
					if (flag2)
					{
						flag2 = false;
						text += text2;
					}
					else
					{
						text = text + ", " + text2;
						flag = true;
					}
				}
			}
			if (flag)
			{
				message = PrjAdminResourceManager.GetLocalizedString("Rule_SqlColumnPoolTableCount", text);
			}
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4203290u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Test threw exception: {0}", ex);
			message = PrjAdminResourceManager.GetLocalizedString("Rule_SqlColumnPoolTableCount", string.Empty);
			return true;
		}
		finally
		{
			if (projectServerDataReader != null)
			{
				projectServerDataReader.Close();
				projectServerDataReader.Dispose();
				projectServerDataReader = null;
			}
		}
	}
}
