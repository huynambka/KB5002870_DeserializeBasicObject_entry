using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PSPermissionSynchronizerWithUserFilterScope : IDisposable
{
	[ThreadStatic]
	private static PSPermissionSynchronizer s_permissionSynchronizer;

	[ThreadStatic]
	private static bool s_inScope;

	public static void AssertIsWithinScope()
	{
		if (!s_inScope)
		{
			string text = "A PSPermissionSynchronizerWithUserFilterScope should have been created somewhere in the call stack before entering this code.";
			ULS.SendTraceTag(17339150u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
	}

	public PSPermissionSynchronizerWithUserFilterScope(IPlatformContext context, ISet<Guid> affectedUsers)
	{
		Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings wSSSyncSettings = new Admin(context).WSSSyncSettings;
		bool flag = PSPermissionSynchronizer.ComparePSPermissionSyncSettings(wSSSyncSettings, Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWA) || PSPermissionSynchronizer.ComparePSPermissionSyncSettings(wSSSyncSettings, Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWS);
		s_permissionSynchronizer = null;
		if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer && flag)
		{
			if (context.Dal.IsInTransaction())
			{
				string text = "Permission baseline for Project Permission Sync must be created outside of a transaction in Project Permission mode.";
				ULS.SendTraceTag(17339151u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			if (s_inScope)
			{
				string text2 = "A PSPermissionSynchronizerWithUserFilterScope has already been created on this thread. Project Permission Sync baseline/diff captures cannot be nested.";
				ULS.SendTraceTag(17339152u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, text2);
				throw new InvalidOperationException(text2);
			}
			if (affectedUsers != null && affectedUsers.Any())
			{
				s_permissionSynchronizer = new PSPermissionSynchronizer(context, shouldSyncPWA: true, shouldSyncProjectSites: true, affectedUsers);
			}
		}
		s_inScope = true;
	}

	public void Dispose()
	{
		if (s_permissionSynchronizer != null)
		{
			s_permissionSynchronizer.QueueSynchronizeUsers();
			s_permissionSynchronizer = null;
		}
		s_inScope = false;
	}
}
