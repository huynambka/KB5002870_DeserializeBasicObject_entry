using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5806341C-B5CA-490C-9526-B16389501DB6")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPDeferredAclApplicationJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-deferred-acl-application";

	public override string DisplayName => SPResource.GetString("TimerJobTitleDeferredAclApplication");

	public override string Description => SPResource.GetString("TimerJobDescriptionDeferredAclApplication");

	public override bool EnableBackup => true;

	public SPDeferredAclApplicationJobDefinition()
	{
	}

	public SPDeferredAclApplicationJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!db.SupportsDeferredAclUpdates || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
		{
			return;
		}
		int value = (int)((base.FetchLimit > int.MaxValue) ? int.MaxValue : base.FetchLimit);
		while (!jobState.ShouldStop)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecProcessDeferredUpdateAclForScope(value);
			SqlSession sqlSession = db.SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 18)
			{
				break;
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new Win32Exception(sPSqlCommand.ReturnValue);
			}
		}
	}
}
