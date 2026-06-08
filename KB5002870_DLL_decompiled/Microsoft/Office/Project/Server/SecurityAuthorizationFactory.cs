using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

internal static class SecurityAuthorizationFactory
{
	internal class PlatformContextSecurityAuthorizationDataProvider : ISecurityAuthorizationDataProvider
	{
		private IPlatformContext _context;

		public Guid SiteId
		{
			[DebuggerStepThrough]
			get
			{
				return _context.Site.ID;
			}
		}

		public Guid CorrelationUid
		{
			[DebuggerStepThrough]
			get
			{
				return _context.ContextInfo.UlsCorrelationUid;
			}
		}

		public PlatformContextSecurityAuthorizationDataProvider(IPlatformContext context)
		{
			_context = context;
		}

		public Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode()
		{
			return new Microsoft.Office.Project.Server.BusinessLayer.Security(_context).ReadPermissionMode();
		}

		public DataSet ReadEffectiveGlobalPermissions()
		{
			if (AuthUserByAccountStatsDatabaseUpgrade.IsInstalled(_context.Dal) && !KillSwitch.AuthUserByAccountStatsKillSwitch_IsActivated)
			{
				return _context.Dal.Operational.Security.ReadGrantedGlobalPermissionsForUser2(_context.EncodedClaims, _context.ResId);
			}
			return _context.Dal.Operational.Security.ReadGrantedGlobalPermissionsForUser_Obsolete(_context.EncodedClaims, _context.ResId);
		}

		public DataSet ReadEffectiveCategoryPermissions(ISet<Guid> objUids, Guid objTypeUid)
		{
			return _context.Dal.Operational.Security.ReadGrantedCategoryPermissionsForUserOnObjects(_context.EncodedClaims, _context.ResId, objTypeUid, objUids);
		}
	}

	internal static SecurityAuthorization GetInstance(IPlatformContext context, IAuthenticator authenticator)
	{
		return new SecurityAuthorization(new PlatformContextSecurityAuthorizationDataProvider(context), authenticator);
	}
}
