using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class UserSyncUtility
{
	private class ListBatchEnumerator<T> : IEnumerable<List<T>>, IEnumerable
	{
		private int _batchSize;

		private List<T> _list;

		public ListBatchEnumerator(List<T> list, int batchSize)
		{
			_list = list;
			_batchSize = batchSize;
		}

		IEnumerator<List<T>> IEnumerable<List<T>>.GetEnumerator()
		{
			List<List<T>> list = new List<List<T>>();
			int num = _list.Count;
			while (num > 0)
			{
				int num2 = Math.Min(num, _batchSize);
				List<T> range = _list.GetRange(_list.Count - num, num2);
				list.Add(range);
				num -= num2;
			}
			return list.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException("The method or operation is not implemented.");
		}
	}

	private IPlatformContext _context;

	private ResourceAuthorizationDataSet _usersDataSet;

	private ResourceDataSet _resourcesDataSet;

	private Resource _resourceBO;

	private Dictionary<Guid, PSErrorID> _failedResourceUpdates;

	public IEnumerable<ResourceAuthorizationDataSet.ResourcesRow> UserDataRows
	{
		get
		{
			EnsureResourceData();
			return _usersDataSet.Resources.Rows.OfType<ResourceAuthorizationDataSet.ResourcesRow>();
		}
	}

	public IEnumerable<ResourceDataSet.ResourcesRow> ResourceDataRows
	{
		get
		{
			EnsureResourceData();
			return _resourcesDataSet.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>();
		}
	}

	public IDictionary<Guid, PSErrorID> FailedResourceUpdates => _failedResourceUpdates;

	public UserSyncUtility(IPlatformContext context)
	{
		_context = context;
		_resourceBO = new Resource(_context);
	}

	public void BeginUpdateSession()
	{
		EnsureResourceData();
		_failedResourceUpdates = new Dictionary<Guid, PSErrorID>();
	}

	public bool UpdateResource(ref ADSyncStatus status, ResourceAuthorizationDataSet.ResourcesRow user, ResourceDataSet.ResourcesRow resource, IExternalUser externalUser, bool activateIfDeactivated, bool promotePureUserToWorkResource, bool allowEmptyAccountField)
	{
		bool flag = resource.RowState == DataRowState.Added || resource.RowState == DataRowState.Detached;
		bool result = false;
		_context.Error.SendTraceTag(2188567u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering UpdateResource.");
		Microsoft.Office.Project.Server.Library.Resource.Type type = (promotePureUserToWorkResource ? Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource : ((Microsoft.Office.Project.Server.Library.Resource.Type)resource.RES_TYPE));
		if (externalUser != null)
		{
			string text = _resourceBO.SanitizeDisplayName(externalUser.DisplayName);
			bool flag2 = flag;
			if (!flag2)
			{
				if (resource.RES_NAME != text)
				{
					_context.Error.SendTraceTag(4735366u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because display name changed from '{1}' to '{2}'", resource.RES_UID, PIIUtility.FormatForPIIScrub(resource.RES_NAME), PIIUtility.FormatForPIIScrub(text));
					flag2 = true;
				}
				if (!(user.Field<string>("WRES_ACCOUNT") ?? string.Empty).Equals(externalUser.UserAccount ?? string.Empty, StringComparison.OrdinalIgnoreCase))
				{
					_context.Error.SendTraceTag(4735367u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because account changed from '{1}' to '{2}'", resource.RES_UID, PIIUtility.FormatForPIIScrub(user.Field<string>("WRES_ACCOUNT")), PIIUtility.FormatForPIIScrub(externalUser.UserAccount));
					flag2 = true;
				}
				if ((resource.Field<string>("WRES_EMAIL") ?? string.Empty) != (externalUser.EmailAddress ?? string.Empty))
				{
					_context.Error.SendTraceTag(4735368u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because email changed from '{1}' to '{2}'", resource.RES_UID, PIIUtility.FormatForPIIScrub(resource.Field<string>("WRES_EMAIL")), PIIUtility.FormatForPIIScrub(externalUser.EmailAddress));
					flag2 = true;
				}
				if (externalUser.AdGuid != Guid.Empty && user.Field<Guid?>("WRES_AD_GUID") != externalUser.AdGuid)
				{
					_context.Error.SendTraceTag(4735369u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because AD guid changed from '{1}' to '{2}'", resource.RES_UID, PIIUtility.FormatForPIIScrub(user.Field<Guid?>("WRES_AD_GUID")), PIIUtility.FormatForPIIScrub(externalUser.AdGuid));
					flag2 = true;
				}
				if (ResourceDeactivated(resource.RES_TYPE) && activateIfDeactivated)
				{
					_context.Error.SendTraceTag(4735370u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because this deactivated resource was reactivated", resource.RES_UID);
					flag2 = true;
				}
				if (ResourceActive(resource.RES_TYPE) && resource.RES_TYPE != (int)type)
				{
					_context.Error.SendTraceTag(4735371u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because resource type changed from '{1}' to '{2}'", resource.RES_UID, resource.RES_TYPE, (int)type);
					flag2 = true;
				}
				if ((resource.Field<string>("RES_GROUP") ?? string.Empty) != (externalUser.Department ?? string.Empty))
				{
					_context.Error.SendTraceTag(4735372u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Resource update required for RES_UID {0} because department changed from '{1}' to '{2}'", resource.RES_UID, PIIUtility.FormatForPIIScrub(resource.Field<string>("RES_GROUP")), PIIUtility.FormatForPIIScrub(externalUser.Department));
					flag2 = true;
				}
			}
			if (flag2 && string.IsNullOrEmpty(externalUser.UserAccount) && !allowEmptyAccountField)
			{
				_context.Error.SendTraceTag(2188568u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Monitorable, "The user exists in active directory but does not have an account set. Distinguished Name: '{0}'", PIIUtility.FormatForPIIScrub(externalUser.DistinguishedName));
				status = ADSyncStatus.PartialFail;
			}
			if (flag2)
			{
				user.BeginEdit();
				resource.BeginEdit();
				try
				{
					_context.Error.SendTraceTag(2188569u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Updating resource {0}, {1}.", resource.RES_UID, PIIUtility.FormatForPIIScrub(text));
					if (externalUser.AdGuid != Guid.Empty)
					{
						user.WRES_AD_GUID = externalUser.AdGuid;
					}
					if (string.IsNullOrEmpty(externalUser.UserAccount))
					{
						user.SetWRES_ACCOUNTNull();
						user.SetRES_IS_WINDOWS_USERNull();
					}
					else
					{
						user.WRES_ACCOUNT = externalUser.UserAccount;
						user.RES_IS_WINDOWS_USER = true;
					}
					resource.RES_NAME = text;
					resource.RES_INITIALS = Resource.GetInitialsFromResourceName(resource.RES_NAME);
					if (string.IsNullOrEmpty(externalUser.EmailAddress))
					{
						resource.SetWRES_EMAILNull();
					}
					else
					{
						resource.WRES_EMAIL = externalUser.EmailAddress;
					}
					resource.SetWRES_EMAIL_LANGUAGENull();
					if (resource.IsRES_DEF_ASSN_OWNERNull() || resource.RES_DEF_ASSN_OWNER == Guid.Empty)
					{
						resource.RES_DEF_ASSN_OWNER = resource.RES_UID;
					}
					if ((ResourceDeactivated(resource.RES_TYPE) && activateIfDeactivated) || ResourceActive(resource.RES_TYPE))
					{
						resource.RES_TYPE = (int)type;
						ActivateResource(resource);
					}
					if (string.IsNullOrEmpty(externalUser.Department))
					{
						resource.SetRES_GROUPNull();
					}
					else
					{
						resource.RES_GROUP = externalUser.Department;
					}
					result = true;
				}
				finally
				{
					resource.EndEdit();
					user.EndEdit();
				}
			}
			else
			{
				_context.Error.SendTraceTag(2188571u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Not updating resource {0} - no changes.", resource.RES_UID);
			}
		}
		else if ((ResourceDeactivated(resource.RES_TYPE) && activateIfDeactivated) || ResourceActive(resource.RES_TYPE))
		{
			user.BeginEdit();
			resource.BeginEdit();
			try
			{
				resource.RES_TYPE = (int)type;
				ActivateResource(resource);
				result = true;
			}
			finally
			{
				resource.EndEdit();
				user.EndEdit();
			}
		}
		_context.Error.SendTraceTag(2188572u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving UpdateResource.");
		return result;
	}

	private static bool ResourceActive(int resType)
	{
		return resType < 100;
	}

	private static bool ResourceDeactivated(int resType)
	{
		return resType >= 100;
	}

	private void ActivateResource(ResourceDataSet.ResourcesRow resource)
	{
		int rES_TYPE = resource.RES_TYPE;
		if (ResourceDeactivated(rES_TYPE))
		{
			resource.RES_TYPE -= 100;
			_context.Error.SendTraceTag(2188573u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "A deactivated resource '{0}' with name '{1}' has been marked for activation by Project Server Active Directory Synchronization.", resource.RES_UID, PIIUtility.FormatForPIIScrub(resource.RES_NAME));
		}
	}

	public void CreateResource(out ResourceAuthorizationDataSet.ResourcesRow user, ref ADSyncStatus status, Microsoft.Office.Project.Server.Library.Resource.Type resType, IExternalUser externalUser, bool markAsActive, bool allowEmptyAccountField)
	{
		_context.Error.SendTraceTag(2188574u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering CreateResource.");
		user = _usersDataSet.Resources.NewResourcesRow();
		ResourceDataSet.ResourcesRow resourcesRow = _resourcesDataSet.Resources.NewResourcesRow();
		user.RES_UID = PSUtility.NewSequentialUid();
		if (externalUser.AdGuid != Guid.Empty)
		{
			user.WRES_AD_GUID = externalUser.AdGuid;
		}
		resourcesRow.RES_UID = user.RES_UID;
		resourcesRow.RES_TYPE = (int)resType;
		if (UpdateResource(ref status, user, resourcesRow, externalUser, markAsActive, promotePureUserToWorkResource: false, allowEmptyAccountField))
		{
			_usersDataSet.Resources.AddResourcesRow(user);
			_resourcesDataSet.Resources.AddResourcesRow(resourcesRow);
		}
		_context.Error.SendTraceTag(2188575u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving CreateResource.");
	}

	private bool HandleResourceUpdateDataSetErrors(string datasetName, ResourceDataSet resUpdates, ResourceAuthorizationDataSet userUpdates, DataRowState operation, ref ADSyncStatus status)
	{
		bool result = false;
		List<PSErrorInfo[]> errInfoList;
		DataSet errorDataSet = _context.Error.GetErrorDataSet(datasetName, out errInfoList);
		if (errorDataSet != null)
		{
			foreach (DataTable table in errorDataSet.Tables)
			{
				if (table == null || !table.Columns.Contains("RES_UID") || !table.Columns.Contains("ErrorIndex"))
				{
					continue;
				}
				foreach (DataRow row in table.Rows)
				{
					Guid guid = new Guid((string)row["RES_UID"]);
					int index = (int)row["ErrorIndex"];
					PSErrorInfo pSErrorInfo = errInfoList[index][0];
					PSErrorID errId = pSErrorInfo.ErrId;
					_context.Error.SendTraceTag(2188576u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Error updating resource '{0}' error id '{1}'.", guid, errId.ToString());
					ResourceDataSet.ResourcesRow resourcesRow = resUpdates.Resources.FindByRES_UID(guid);
					ResourceAuthorizationDataSet.ResourcesRow resourcesRow2 = userUpdates.Resources.FindByRES_UID(guid);
					if (resourcesRow != null)
					{
						string piiValue = resourcesRow2.Field<string>("WRES_CLAIMS_ACCOUNT") ?? string.Empty;
						result = true;
						switch (errId)
						{
						case PSErrorID.ResourceNTAccountAlreadyInUse:
							status = ADSyncStatus.PartialFail;
							_context.Error.SendTraceTag(2188577u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "The resource '{0}' with name '{1}' could not be updated during Resource Synchronization because a duplicate Windows account name conflict occured that could not be resolved: '{2}'", resourcesRow.RES_UID, PIIUtility.FormatForPIIScrub(resourcesRow.RES_NAME), PIIUtility.FormatForPIIScrub(piiValue));
							RejectResourceChanges(resUpdates, resourcesRow, userUpdates, resourcesRow2, errId);
							break;
						case PSErrorID.ResourceNTAccountInvalid:
							status = ADSyncStatus.PartialFail;
							_context.Error.SendTraceTag(2188578u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "The resource '{0}' with name '{1}' could not be updated during Resource Synchronization because the supplied Windows account name '{2}' is invalid.", resourcesRow.RES_UID, PIIUtility.FormatForPIIScrub(resourcesRow.RES_NAME), PIIUtility.FormatForPIIScrub(piiValue));
							RejectResourceChanges(resUpdates, resourcesRow, userUpdates, resourcesRow2, errId);
							break;
						case PSErrorID.AdminNTAccountNotFound:
							status = ADSyncStatus.PartialFail;
							_context.Error.SendTraceTag(2413319u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "The resource '{0}' with name '{1}' could not be updated during Resource Synchronization because the supplied Windows account name '{2}' is either not found in Active Directory, or it is in Active Directory but disabled.", resourcesRow.RES_UID, PIIUtility.FormatForPIIScrub(resourcesRow.RES_NAME), PIIUtility.FormatForPIIScrub(piiValue));
							RejectResourceChanges(resUpdates, resourcesRow, userUpdates, resourcesRow2, errId);
							break;
						case PSErrorID.GeneralSecurityAccessDenied:
							status = ADSyncStatus.PartialFail;
							_context.Error.SendTraceTag(2188608u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "The resource '{0}' with name '{1}' could not be updated. The update failed because the project server account performing synchronization did not have permission to update this resource.", resourcesRow.RES_UID, PIIUtility.FormatForPIIScrub(resourcesRow.RES_NAME));
							RejectResourceChanges(resUpdates, resourcesRow, userUpdates, resourcesRow2, errId);
							break;
						case PSErrorID.ResourceInvalidTimesheetManager:
							_context.Error.SendTraceTag(2188609u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "The resource '{0}' with name '{1}' has an invalid timesheet manager which has been changed to '{0}'.", resourcesRow.RES_UID, PIIUtility.FormatForPIIScrub(resourcesRow.RES_NAME));
							resourcesRow.RES_TIMESHEET_MGR_UID = resourcesRow.RES_UID;
							break;
						default:
							status = ADSyncStatus.PartialFail;
							_context.Error.SendTraceTag(2188610u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "The resource '{0}' with name '{1}' could not be updated during Resource Synchronization. ErrorId '{2}'.", resourcesRow.RES_UID, PIIUtility.FormatForPIIScrub(resourcesRow.RES_NAME), errId);
							RejectResourceChanges(resUpdates, resourcesRow, userUpdates, resourcesRow2, errId);
							break;
						}
					}
				}
			}
		}
		return result;
	}

	private void RejectResourceChanges(ResourceDataSet resUpdates, ResourceDataSet.ResourcesRow resource, ResourceAuthorizationDataSet userUpdates, ResourceAuthorizationDataSet.ResourcesRow user, PSErrorID error)
	{
		if (resource != null)
		{
			ULS.SendTraceTag(5560396u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Rejecting resource '{0}' due to a '{1}' error.", resource.RES_UID, error);
			_failedResourceUpdates[resource.RES_UID] = error;
			if (resource.RowState == DataRowState.Added)
			{
				resource.RejectChanges();
			}
			if (resource.RowState == DataRowState.Modified)
			{
				resource.RejectChanges();
				resUpdates.Resources.Rows.Remove(resource);
			}
		}
		if (user != null)
		{
			_failedResourceUpdates[user.RES_UID] = error;
			RejectMembershipChanges(userUpdates, user.RES_UID);
			if (user.RowState == DataRowState.Added)
			{
				user.RejectChanges();
			}
			if (user.RowState == DataRowState.Modified)
			{
				user.RejectChanges();
				userUpdates.Resources.Rows.Remove(user);
			}
		}
	}

	private static void RejectMembershipChanges(ResourceAuthorizationDataSet userUpdates, Guid resUid)
	{
		if (userUpdates.GroupMemberships == null || userUpdates.GroupMemberships.GetChanges() == null)
		{
			return;
		}
		for (int num = userUpdates.GroupMemberships.Rows.Count - 1; num >= 0; num--)
		{
			ResourceAuthorizationDataSet.GroupMembershipsRow groupMembershipsRow = userUpdates.GroupMemberships[num];
			if (groupMembershipsRow.RES_UID == resUid)
			{
				if (groupMembershipsRow.RowState == DataRowState.Added)
				{
					groupMembershipsRow.RejectChanges();
				}
				if (groupMembershipsRow.RowState == DataRowState.Modified)
				{
					groupMembershipsRow.RejectChanges();
					userUpdates.GroupMemberships.Rows.Remove(groupMembershipsRow);
				}
			}
		}
	}

	private bool HandleResourceUpdateErrors(ResourceDataSet resUpdates, ResourceAuthorizationDataSet userUpdates, DataRowState operation, ref ADSyncStatus status)
	{
		_context.Error.SendTraceTag(2188611u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering HandleResourceUpdateErrors");
		bool flag = false;
		if (_context.Error.HasDataSetErrors)
		{
			_context.Error.SendTraceTag(2188612u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Found dataset errors in HandleResourceUpdateErrors");
			string[] dataSetNames = _context.Error.GetDataSetNames();
			foreach (string datasetName in dataSetNames)
			{
				flag |= HandleResourceUpdateDataSetErrors(datasetName, resUpdates, userUpdates, operation, ref status);
			}
		}
		if (_context.Error.HasArrayErrors)
		{
			PSErrorInfo[] arrayItemErrors = _context.Error.GetArrayItemErrors("Array", null);
			if (arrayItemErrors != null)
			{
				status = ADSyncStatus.PartialFail;
				PSErrorInfo[] array = arrayItemErrors;
				foreach (PSErrorInfo pSErrorInfo in array)
				{
					_context.Error.SendTraceTag(2188613u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Found array error '{0}' in HandleResourceUpdateErrors", new object[1] { pSErrorInfo.ErrId }));
				}
			}
		}
		if (_context.Error.HasGeneralErrors)
		{
			PSErrorInfo[] generalErrors = _context.Error.GetGeneralErrors(string.Empty);
			if (generalErrors != null)
			{
				status = ADSyncStatus.Failed;
				PSErrorInfo[] array2 = generalErrors;
				foreach (PSErrorInfo pSErrorInfo2 in array2)
				{
					_context.Error.SendTraceTag(2188614u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Found general error '{0}' in HandleResourceUpdateErrors", new object[1] { pSErrorInfo2.ErrId }));
				}
			}
		}
		_context.Error.SendTraceTag(2188615u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Leaving HandleResourceUpdateErrors");
		_context.Error.ClearAllErrors();
		return flag;
	}

	private void UpdateResourcesToDatabaseWork(DataRowState operation, ref ADSyncStatus status)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("UpdateResourcesToDatabaseWork, operation=" + operation);
		try
		{
			ResourceAuthorizationDataSet resourceAuthorizationDataSet = (ResourceAuthorizationDataSet)_usersDataSet.GetChanges(operation);
			ResourceDataSet resourceDataSet = (ResourceDataSet)_resourcesDataSet.GetChanges(operation);
			if (resourceDataSet != null && resourceAuthorizationDataSet != null && resourceDataSet.Resources.Count > 0 && resourceAuthorizationDataSet.Resources.Count > 0)
			{
				try
				{
					do
					{
						_context.Error.ClearAllErrors();
						_resourceBO.UpdateResourceAndAuthorizationInternal(resourceDataSet.Copy() as ResourceDataSet, resourceAuthorizationDataSet, validateOnly: false, isUserSync: true);
					}
					while (_context.Error.HasErrors && HandleResourceUpdateErrors(resourceDataSet, resourceAuthorizationDataSet, operation, ref status));
					return;
				}
				catch (Exception ex)
				{
					_context.Error.SendEventWithExceptionTag(2188630u, ULSCat.msoulscat_PS_ProjectResource, PSUlsEventID.AdSyncExceptionOccurred, ULSTraceLevel.Monitorable, "UpdateResourcesToDatabaseWork", "An exception occurred in UpdateResourcesToDatabaseWork.", ex);
					status = ADSyncStatus.Failed;
					throw;
				}
				finally
				{
					if (_context.Error.HasErrors)
					{
						status = ADSyncStatus.Failed;
						_context.Error.ClearAllErrors();
					}
				}
			}
			_context.Error.SendTraceTag(2188631u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "No resource or user updates to process");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ADSyncStatus WriteChangesToDatabase()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		ADSyncStatus status = ADSyncStatus.Succeeded;
		SPMonitoredScope val = new SPMonitoredScope("WriteChangesToDatabase");
		try
		{
			using (new PSPermissionSynchronizerWithUserFilterScope(_context, Admin.GetUserUidsFromResAuthDataSet(_usersDataSet)))
			{
				IPSError error = _context.Error;
				PSError.CreatePSErrorInPlatformContext(_context);
				try
				{
					UpdateResourcesToDatabaseWork(DataRowState.Modified, ref status);
					UpdateResourcesToDatabaseWork(DataRowState.Added, ref status);
					return status;
				}
				finally
				{
					_usersDataSet.AcceptChanges();
					_resourcesDataSet.AcceptChanges();
					_context.Error = error;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void EnsureResourceData()
	{
		if (_usersDataSet == null)
		{
			_context.Dal.Resource.ReadUsersAndResourcesForAdSync(out _usersDataSet, out _resourcesDataSet);
		}
	}
}
