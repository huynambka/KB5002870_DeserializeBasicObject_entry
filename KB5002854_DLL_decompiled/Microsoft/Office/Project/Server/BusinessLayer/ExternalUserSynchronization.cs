using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ExternalUserSynchronization
{
	private IPlatformContext _context;

	private UserSyncUtility _userSyncUtility;

	private Dictionary<IExternalUser, Guid> _userToResUidMap;

	public IEnumerable<ResourceAuthorizationDataSet.ResourcesRow> UserDataRows => _userSyncUtility.UserDataRows;

	public IEnumerable<ResourceDataSet.ResourcesRow> ResourceDataRows => _userSyncUtility.ResourceDataRows;

	private Func<IExternalUser, ResourceAuthorizationDataSet.ResourcesRow> LookupByAccount
	{
		get
		{
			Dictionary<string, ResourceAuthorizationDataSet.ResourcesRow> usersByAccount = UserDataRows.Where((ResourceAuthorizationDataSet.ResourcesRow dr) => !dr.IsNull("WRES_CLAIMS_ACCOUNT")).ToDictionary((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.Field<string>("WRES_CLAIMS_ACCOUNT"), ignoreMultipleEntries: true);
			return delegate(IExternalUser extUser)
			{
				usersByAccount.TryGetValue(extUser.ID, out var value);
				return value;
			};
		}
	}

	public ExternalUserSynchronization(IPlatformContext context)
	{
		_context = context;
		_userSyncUtility = new UserSyncUtility(context);
		_userToResUidMap = new Dictionary<IExternalUser, Guid>();
	}

	public void CreateUser(IExternalUser externalUser, Microsoft.Office.Project.Server.Library.Resource.Type resType)
	{
		CreateAndUpdateUsersInternal(new IExternalUser[1] { externalUser }, resType, LookupByAccount, allowCreation: true);
	}

	public void UpdateUsers(IEnumerable<IExternalUser> externalUsers, bool promotePureUserToWorkResource)
	{
		Microsoft.Office.Project.Server.Library.Resource.Type desiredResType = ((!promotePureUserToWorkResource) ? Microsoft.Office.Project.Server.Library.Resource.Type.PureUser : Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource);
		CreateAndUpdateUsersInternal(externalUsers, desiredResType, LookupByAccount, allowCreation: false);
	}

	public void CreateOrUpdateUsers(IEnumerable<IExternalUser> externalUsers, Microsoft.Office.Project.Server.Library.Resource.Type desiredResType)
	{
		CreateAndUpdateUsersInternal(externalUsers, desiredResType, LookupByAccount, allowCreation: true);
	}

	public void UpdateResource(Guid resUid, IExternalUser externalUser)
	{
		ResourceAuthorizationDataSet.ResourcesRow userRow = UserDataRows.FirstOrDefault((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID == resUid);
		if (userRow == null)
		{
			_context.Error.AddGeneralErrorTag(2363529u, ULSCat.msoulscat_PS_ProjectResource, "ResUid", PSErrorID.ProjectResourceNotFound);
			return;
		}
		CreateAndUpdateUsersInternal(new IExternalUser[1] { externalUser }, Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource, (IExternalUser extUser) => userRow, allowCreation: false);
	}

	private void CreateAndUpdateUsersInternal(IEnumerable<IExternalUser> externalUsers, Microsoft.Office.Project.Server.Library.Resource.Type desiredResType, Func<IExternalUser, ResourceAuthorizationDataSet.ResourcesRow> fnUserLookup, bool allowCreation)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("CreateAndUpdateUsersInternal");
		try
		{
			if (externalUsers == null)
			{
				throw new ArgumentNullException("externalUsers");
			}
			ULS.ShipAssertTag(2212301u, ULSCat.msoulscat_PS_ProjectResource, desiredResType == Microsoft.Office.Project.Server.Library.Resource.Type.PureUser || desiredResType == Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource);
			Dictionary<Guid, ResourceDataSet.ResourcesRow> dictionary = ResourceDataRows.ToDictionary((ResourceDataSet.ResourcesRow dr) => dr.RES_UID, ignoreMultipleEntries: true);
			_userSyncUtility.BeginUpdateSession();
			ADSyncStatus status;
			foreach (IExternalUser externalUser in externalUsers)
			{
				ResourceAuthorizationDataSet.ResourcesRow user = fnUserLookup(externalUser);
				if (user != null)
				{
					_userToResUidMap[externalUser] = user.RES_UID;
					status = ADSyncStatus.Succeeded;
					_userSyncUtility.UpdateResource(ref status, user, dictionary[user.RES_UID], externalUser, activateIfDeactivated: true, desiredResType == Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource, allowEmptyAccountField: false);
					if (status != ADSyncStatus.Succeeded)
					{
						_context.Error.SendTraceTag(2212302u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, $"Failed to sync user {externalUser.ID}");
					}
				}
				else if (allowCreation)
				{
					status = ADSyncStatus.Succeeded;
					_userSyncUtility.CreateResource(out user, ref status, desiredResType, externalUser, markAsActive: true, allowEmptyAccountField: false);
					if (status != ADSyncStatus.Succeeded)
					{
						_context.Error.SendTraceTag(2212303u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, $"Failed to create a new project server user {externalUser.ID}");
					}
					else
					{
						_userToResUidMap[externalUser] = user.RES_UID;
					}
				}
			}
			status = _userSyncUtility.WriteChangesToDatabase();
			if (status == ADSyncStatus.Failed)
			{
				_context.Error.SendTraceTag(2212304u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "Resource sync failed");
			}
			if (_userSyncUtility.FailedResourceUpdates.Any())
			{
				Dictionary<Guid, ResourceAuthorizationDataSet.ResourcesRow> dictionary2 = UserDataRows.ToDictionary((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID, ignoreMultipleEntries: true);
				foreach (KeyValuePair<Guid, PSErrorID> failedResourceUpdate in _userSyncUtility.FailedResourceUpdates)
				{
					Guid key = failedResourceUpdate.Key;
					PSErrorID value = failedResourceUpdate.Value;
					_context.Error.SendTraceTag(2212305u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, string.Format("Failed to sync user {0}; error={1}", PIIUtility.FormatForPIIScrub(dictionary2[key].Field<string>("WRES_CLAIMS_ACCOUNT")), value));
					_context.Error.AddArrayItemErrorTag(2363530u, ULSCat.msoulscat_PS_ProjectResource, _userToResUidMap, "ResUid", value);
				}
			}
			_userSyncUtility = new UserSyncUtility(_context);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal Guid GetResUid(IExternalUser externalUser)
	{
		if (!_userToResUidMap.TryGetValue(externalUser, out var value))
		{
			return Guid.Empty;
		}
		return value;
	}
}
