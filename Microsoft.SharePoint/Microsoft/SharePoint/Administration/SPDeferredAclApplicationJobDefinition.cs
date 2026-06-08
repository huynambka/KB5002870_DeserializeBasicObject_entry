using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB7 RID: 2743
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("5806341C-B5CA-490C-9526-B16389501DB6")]
	internal class SPDeferredAclApplicationJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007463 RID: 29795 RVA: 0x00358D70 File Offset: 0x00356F70
		public SPDeferredAclApplicationJobDefinition()
		{
		}

		// Token: 0x06007464 RID: 29796 RVA: 0x00358D78 File Offset: 0x00356F78
		public SPDeferredAclApplicationJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021AF RID: 8623
		// (get) Token: 0x06007465 RID: 29797 RVA: 0x00358D82 File Offset: 0x00356F82
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleDeferredAclApplication", new object[0]);
			}
		}

		// Token: 0x170021B0 RID: 8624
		// (get) Token: 0x06007466 RID: 29798 RVA: 0x00358D94 File Offset: 0x00356F94
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionDeferredAclApplication", new object[0]);
			}
		}

		// Token: 0x06007467 RID: 29799 RVA: 0x00358DA8 File Offset: 0x00356FA8
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!db.SupportsDeferredAclUpdates || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
			{
				return;
			}
			int num = ((base.FetchLimit > 2147483647L) ? int.MaxValue : ((int)base.FetchLimit));
			while (!jobState.ShouldStop)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecProcessDeferredUpdateAclForScope(new int?(num)))
				{
					SqlSession sqlSession = db.SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 18)
					{
						break;
					}
					if (spsqlCommand.ReturnValue != 0)
					{
						throw new Win32Exception(spsqlCommand.ReturnValue);
					}
				}
			}
		}

		// Token: 0x170021B1 RID: 8625
		// (get) Token: 0x06007468 RID: 29800 RVA: 0x00358E54 File Offset: 0x00357054
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400433B RID: 17211
		internal const string DefaultName = "job-deferred-acl-application";
	}
}
