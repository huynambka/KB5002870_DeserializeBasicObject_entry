using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "quota", RequiredRight = ResourceRight.None, ServerTypeId = "AD825EB1-2404-4E35-8781-3628BFFB9EC1", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
internal sealed class DriveQuota
{
	private static readonly Guid ExposeFileCountKillSwitch = Guid.Parse("9f58751b-1abb-4ff8-becc-c5d88206b107");

	[ClientCallableProperty(Name = "fileCount", RequiredRight = ResourceRight.None, SetProperty = false)]
	public long? FileCount { get; private set; }

	[ClientCallableProperty(Name = "total", RequiredRight = ResourceRight.None, SetProperty = false)]
	public long Total { get; private set; }

	[ClientCallableProperty(Name = "remaining", RequiredRight = ResourceRight.None, SetProperty = false)]
	public long Remaining { get; private set; }

	[ClientCallableProperty(Name = "deleted", RequiredRight = ResourceRight.None, SetProperty = false)]
	public long Deleted { get; private set; }

	[ClientCallableProperty(Name = "state", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string State { get; private set; }

	[ClientCallableProperty(Name = "used", RequiredRight = ResourceRight.None, SetProperty = false)]
	public long Used { get; private set; }

	internal DriveQuota(SPSite site, SPList list)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		CodeToRunElevated val = null;
		base._002Ector();
		DriveQuota driveQuota = this;
		if (site == null)
		{
			throw SPUtility.GetStandardArgumentNullException("site");
		}
		try
		{
			Initialize(site, list);
		}
		catch (UnauthorizedAccessException ex)
		{
			if (SPAppRequestContext.PeekCurrent() == null)
			{
				ULS.SendTraceTag(7647646u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DriveQuota access from user denied: {0}", new object[1] { ex.ToString() });
				return;
			}
			if (FileServiceHelper.IsVroomScopeAppOnlyRequest() && ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)1))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						SPSite val3 = new SPSite(site.ID);
						try
						{
							driveQuota.Initialize(val3, list);
						}
						catch (UnauthorizedAccessException ex3)
						{
							ULS.SendTraceTag(21762203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DriveQuota access from apponly call denied: {0}", new object[1] { ex3.ToString() });
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				return;
			}
			if (FeatureHelper.Instance.IsKilled(FileServiceConstants.AuthZChecksKillSwitch, "05/29/2018", "AuthZChecksKillSwitch") || ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)1))
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					SPSite val2 = new SPSite(site.ID);
					try
					{
						Initialize(val2, list);
						return;
					}
					catch (UnauthorizedAccessException ex2)
					{
						ULS.SendTraceTag(7647647u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DriveQuota access from app denied: {0}", new object[1] { ex2.ToString() });
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			ULS.SendTraceTag(37524885u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DriveQuota access from app denied: {0}", new object[1] { ex.ToString() });
		}
	}

	private void Initialize(SPSite site, SPList list)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SPQuota quota = site.Quota;
		SPStorageMetrics storageMetrics = list.RootFolder.StorageMetrics;
		long storageMaximumLevel = quota.StorageMaximumLevel;
		long storage = site.Usage.Storage;
		long storageWarningLevel = quota.StorageWarningLevel;
		int num = default(int);
		long deleted = default(long);
		site.GetRecycleBinStatistics(ref num, ref deleted);
		Deleted = deleted;
		Total = storageMaximumLevel;
		Remaining = ((storageMaximumLevel > 0) ? (storageMaximumLevel - storage) : long.MaxValue);
		State = "normal";
		Used = storageMetrics.TotalFileStreamSize;
		if (storageMaximumLevel > 0 && storage > storageMaximumLevel)
		{
			State = "exceeded";
		}
		else if (storageWarningLevel > 0 && storage > storageWarningLevel)
		{
			State = "nearing";
		}
		if (!FeatureHelper.Instance.IsKilled(ExposeFileCountKillSwitch, "20180205", "ExposeFileCountKillSwitch"))
		{
			FileCount = storageMetrics.TotalFileCount;
		}
	}
}
