using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA;

internal static class SecurityAuthorizationFactory
{
	private class PJContextSecurityAuthorizationDataProvider : ISecurityAuthorizationDataProvider
	{
		private PJContext _context;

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

		public PJContextSecurityAuthorizationDataProvider(PJContext context)
		{
			_context = context;
		}

		public Security.PermissionMode ReadPermissionMode()
		{
			return _context.PSI.SecurityWebService.ReadPermissionMode();
		}

		public DataSet ReadEffectiveGlobalPermissions()
		{
			return _context.PSI.PWAWebService.SecurityReadUserGrantedGlobalPermissions();
		}

		public DataSet ReadEffectiveCategoryPermissions(ISet<Guid> objUids, Guid objTypeUid)
		{
			return _context.PSI.PWAWebService.SecurityReadEffectiveCategoryPermissionsOnObjects(objTypeUid, objUids.ToArray());
		}
	}

	private class PJContextCentralAdminSecurityAuthorizationDataProvider : ISecurityAuthorizationDataProvider
	{
		private PJContext _context;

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

		public PJContextCentralAdminSecurityAuthorizationDataProvider(PJContext context)
		{
			_context = context;
		}

		public Security.PermissionMode ReadPermissionMode()
		{
			return _context.InProc.Security.ElevatedReadPermissionMode();
		}

		public DataSet ReadEffectiveGlobalPermissions()
		{
			return _context.InProc.PWA.ElevatedSecurityReadUserGrantedGlobalPermissions();
		}

		public DataSet ReadEffectiveCategoryPermissions(ISet<Guid> objUids, Guid objTypeUid)
		{
			return _context.InProc.PWA.ElevatedSecurityReadEffectiveCategoryPermissionsOnObjects(objTypeUid, objUids.ToArray());
		}
	}

	internal static SecurityAuthorization GetInstance(PJContext pjContext, IAuthenticator authenticator)
	{
		object obj;
		if (!pjContext.IsCentralAdmin)
		{
			ISecurityAuthorizationDataProvider securityAuthorizationDataProvider = new PJContextSecurityAuthorizationDataProvider(pjContext);
			obj = securityAuthorizationDataProvider;
		}
		else
		{
			obj = new PJContextCentralAdminSecurityAuthorizationDataProvider(pjContext);
		}
		ISecurityAuthorizationDataProvider dataProvider = (ISecurityAuthorizationDataProvider)obj;
		return new SecurityAuthorization(dataProvider, authenticator);
	}
}
