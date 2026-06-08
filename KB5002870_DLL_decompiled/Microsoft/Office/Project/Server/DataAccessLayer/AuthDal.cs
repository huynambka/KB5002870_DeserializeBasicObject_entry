using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class AuthDal : DAL.SubDal
{
	internal AuthDal(DAL dal)
		: base(dal, DataStoreEnum.PublishedStore)
	{
		GC.SuppressFinalize(this);
		_dal = dal;
	}

	public PSAuthentication AuthenticateUserByAccount(string account, ISet<string> encodedClaims)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "AuthDal::AuthenticateUserByAccount, user={0}", new object[1] { account }));
		try
		{
			string text = ClaimsHelper.ConvertAccountFormat(account);
			string text2 = ClaimsHelper.ConvertAccountToNonClaims(account);
			account = (_dal.Context.Site.WebApplication.UseClaimsAuthentication ? text : text2);
			DataSet dataSet;
			try
			{
				ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("AuthenticateUserByAccount");
				BatchResultForQuery<DataSet> batchResultForQuery = ((!AuthUserByAccountStatsDatabaseUpgrade.IsInstalled(_dal) || KillSwitch.AuthUserByAccountStatsKillSwitch_IsActivated) ? _dal.Security.AuthenticateUserByAccountWithNoUpdate_Obsolete(sqlBatchRequest, encodedClaims, text) : _dal.Security.AuthenticateUserByAccountWithNoUpdate2(sqlBatchRequest, encodedClaims, text));
				ServerSettings.AttachCacheRefreshToBatch(_dal.Context, sqlBatchRequest);
				sqlBatchRequest.ProcessRequests();
				dataSet = batchResultForQuery.DataSet;
			}
			catch (SqlException ex)
			{
				_dal.Context.Error.SendTraceTag(1869207u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "DB sproc call AuthenticateUserByAccountUser failed.  Because this is the first database access made when calling into Project Server, is typically indicative of the database server being down or non-responsive.");
				ServerSettings.ThrowProjectInstanceNotFoundExceptionIfInstanceNotFound(ex);
				throw;
			}
			HashSet<Guid> hashSet = (from dr in dataSet.Tables["AUTHZ_GLOBAL"].Rows.OfType<DataRow>()
				select dr.Field<Guid>("GRANTED_PERMISSIONS")).ToSet();
			if (!hashSet.Contains(PSSecurityGlobalPermission.LogOn))
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "User {0} could not be authenticated because logon permission has not been granted", new object[1] { PIIUtility.FormatForPIIScrub(account) });
				_dal.Context.Error.SendTraceTag(2171032u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, text3);
				throw new ProjectServerUnauthorizedAccessException(text3);
			}
			DataRow row = dataSet.Tables["AUTHN"].Rows[0];
			Guid guid = row.Field<Guid?>("RES_UID") ?? Guid.Empty;
			if (guid == Guid.Empty)
			{
				_dal.Context.Error.SendTraceTag(1052946u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "User {0} was not found in the Project DB, but was authorized to log on via claims.  Creating user account.", account);
				guid = CreateUser(account);
			}
			else
			{
				int resType = row.Field<int>("RES_TYPE");
				bool flag = encodedClaims.SequenceEqual(SecurityAuthorization.ElevatedClaims);
				if (Microsoft.Office.Project.Server.BusinessLayer.Resource.IsInactivated(resType) && !flag)
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, "User {0} could not be authenticated because the account is inactive", new object[1] { PIIUtility.FormatForPIIScrub(account) });
					_dal.Context.Error.SendTraceTag(2171033u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, text4);
					throw new ProjectServerUnauthorizedAccessException(text4);
				}
				_dal.Context.Error.SendTraceTag(393635u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "User {0} was found in the Project DB", PIIUtility.FormatForPIIScrub(account));
			}
			PSAuthentication pSAuthentication = new PSAuthentication();
			pSAuthentication.UserUid = guid;
			pSAuthentication.UserAccount = account;
			pSAuthentication.DelegateUid = row.Field<Guid?>("RES_ACTING_AS_UID") ?? Guid.Empty;
			pSAuthentication.DelegateName = row.Field<string>("RES_DELEGATE_NAME");
			pSAuthentication.GlobalPermissions = hashSet;
			return pSAuthentication;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Guid CreateUser(string account)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("AuthDal::CreateUser");
		try
		{
			using IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(_dal.Context.Site.ID, _dal.Context.UrlZone);
			SPPrincipalInfo info;
			try
			{
				info = SPUtility.ResolvePrincipal(platformContext.Site.RootWeb, account, (SPPrincipalType)1, (SPPrincipalSource)15, (SPUserCollection)null, false);
			}
			catch (Exception ex)
			{
				_dal.Context.Error.SendTraceTag(1052947u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Unable to create new Project Server user because account {0} could not be resolved.  Exception: {1}", PIIUtility.FormatForPIIScrub(account), ex);
				throw;
			}
			IExternalUser externalUser = new SPPrincipalInfoWrapper(info);
			ExternalUserSynchronization externalUserSynchronization = new ExternalUserSynchronization(platformContext);
			externalUserSynchronization.CreateUser(externalUser, Microsoft.Office.Project.Server.Library.Resource.Type.PureUser);
			Guid resUid = externalUserSynchronization.GetResUid(externalUser);
			if (resUid == Guid.Empty)
			{
				throw new InvalidOperationException("Unable to create a new Project Server user entry because import from resolved account " + account + " failed.");
			}
			return resUid;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
