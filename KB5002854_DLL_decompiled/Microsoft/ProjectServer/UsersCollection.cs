using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.ProjectServer;

internal class UsersCollection : PJClientCallable
{
	private Lazy<Dictionary<Guid, User>> _usersByUid;

	private Lazy<Dictionary<string, User>> _usersByLoginAccount;

	internal ReadOnlyDictionary<Guid, User> UsersByUid => new ReadOnlyDictionary<Guid, User>(_usersByUid.Value);

	internal ReadOnlyDictionary<string, User> UsersByLoginAccount => new ReadOnlyDictionary<string, User>(_usersByLoginAccount.Value);

	internal static UsersCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new UsersCollection()).Value;

	private UsersCollection()
	{
		InitializeDataMembers();
	}

	internal void Invalidate()
	{
		if (_usersByUid.IsValueCreated || _usersByLoginAccount.IsValueCreated)
		{
			InitializeDataMembers();
		}
	}

	internal SPUser GetSPUserByResourceUid(Guid resourceUid)
	{
		if (UsersByUid.ContainsKey(resourceUid))
		{
			return UsersByUid[resourceUid].SPUser;
		}
		return null;
	}

	internal SPUser GetSPUserById(string userStringId)
	{
		if (!string.IsNullOrEmpty(userStringId) && int.TryParse(userStringId, out var result))
		{
			return GetSPUserById(result);
		}
		throw new PJClientCallableException(PSErrorID.GeneralNumberInvalid);
	}

	internal SPUser GetSPUserById(int userId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPUser user = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPSite val = new SPSite(base.Context.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(base.Context.Web.ID);
				try
				{
					user = val2.SiteUsers.GetByID(userId);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return user;
	}

	private void InitializeDataMembers()
	{
		Lazy<ResourceDataSet.ResourcesRow[]> allUsersData = new Lazy<ResourceDataSet.ResourcesRow[]>(delegate
		{
			ResourceDataSet resourceDataSet = CallPSITag(19702663u, (PSI psi) => DataSetProvider.ReadUserAccounts(psi));
			return (from r in resourceDataSet.Resources.OfType<ResourceDataSet.ResourcesRow>()
				where EnterpriseResource.HasAccount(r)
				select r).ToArray();
		});
		Lazy<User[]> allUsers = CreateUsersForResources(allUsersData);
		_usersByLoginAccount = new Lazy<Dictionary<string, User>>(() => allUsers.Value.ToDictionary((User u) => u.Account, (User u) => u));
		_usersByUid = new Lazy<Dictionary<Guid, User>>(() => allUsers.Value.ToDictionary((User u) => u.ResourceUid, (User u) => u));
	}

	private Lazy<User[]> CreateUsersForResources(Lazy<ResourceDataSet.ResourcesRow[]> allUsersData)
	{
		return new Lazy<User[]>(delegate
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			User[] result = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Expected O, but got Unknown
				SPSite val = new SPSite(base.Context.Site.ID);
				try
				{
					SPWeb web = val.OpenWeb(base.Context.Web.ID);
					try
					{
						web.AllowUnsafeUpdates = true;
						SPUserCollection siteUsers = web.SiteUsers.GetCollection(allUsersData.Value.Select((ResourceDataSet.ResourcesRow r) => r.WRES_ACCOUNT).ToArray());
						result = allUsersData.Value.Select((ResourceDataSet.ResourcesRow r) => new User(r.RES_UID, r.WRES_ACCOUNT, new Lazy<SPUser>(delegate
						{
							//IL_0040: Expected O, but got Unknown
							try
							{
								SPUser val2 = siteUsers.GetByLoginNoThrow(r.WRES_ACCOUNT);
								if (val2 == null)
								{
									val2 = web.EnsureUser(r.WRES_ACCOUNT);
								}
								return val2;
							}
							catch (SPException ex)
							{
								SPException ex2 = ex;
								ULS.SendTraceTag(19702664u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Caught an exception while trying to get user from web.SiteUsers. Returning null. [{0}]", ex2);
								return (SPUser)null;
							}
						}))).ToArray();
					}
					finally
					{
						if (web != null)
						{
							((IDisposable)web).Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			return result;
		});
	}
}
