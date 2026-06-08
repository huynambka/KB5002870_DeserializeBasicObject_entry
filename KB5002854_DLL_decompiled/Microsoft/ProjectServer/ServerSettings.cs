using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "03359783-8F0A-4CD2-AA8D-1B485EC7B740", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, SampleUrl = "{apiroot}/ProjectServer/Settings", Name = "Settings", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "NotSupported", EntityKeyPropertyNames = "Id")]
public class ServerSettings : PJClientCallable, IClientCallable
{
	internal const string UrlSegment = "Settings";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Settings";

	private Lazy<WebAdminDataSet.WebAdminRow> _dataSource;

	private string _defaultCurrencyCode;

	internal static ServerSettings Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new ServerSettings()).Value;

	public Uri UrlPath => new Uri("Settings", UriKind.Relative);

	public string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty(IsBeta = true)]
	public bool IsAutoPublishOn
	{
		get
		{
			if (_dataSource.Value.Table.HasColumn("WADMIN_AUTOPUBLISH") && !_dataSource.Value.IsWADMIN_AUTOPUBLISHNull())
			{
				return _dataSource.Value.Field<bool>("WADMIN_AUTOPUBLISH");
			}
			return true;
		}
		set
		{
			if (_dataSource.Value.Table.HasColumn("WADMIN_AUTOPUBLISH"))
			{
				_dataSource.Value.SetField("WADMIN_AUTOPUBLISH", value);
				return;
			}
			throw new PJClientCallableException("Property IsAutoPublishOn cannot be set, database is not upgraded.");
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public string DefaultCurrency
	{
		get
		{
			return _dataSource.Value.Field<string>("WADMIN_SERVER_CURRENCY");
		}
		set
		{
			_defaultCurrencyCode = value;
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public bool AreManuallyScheduledTasksPublishedToTeamMember
	{
		get
		{
			return _dataSource.Value.Field<bool>("WADMIN_PUBLISH_MANUAL_TASKS");
		}
		set
		{
			_dataSource.Value.SetField("WADMIN_PUBLISH_MANUAL_TASKS", value);
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public bool AreManuallyScheduledTasksDefault
	{
		get
		{
			return _dataSource.Value.Field<bool>("WADMIN_SERVER_DEFAULT_TASK_MODE");
		}
		set
		{
			_dataSource.Value.SetField("WADMIN_SERVER_DEFAULT_TASK_MODE", value);
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public bool CanUsersOverrideScheduleMode
	{
		get
		{
			return _dataSource.Value.Field<bool>("WADMIN_LOCK_PRO_DEFAULT_TASK_MODE");
		}
		set
		{
			_dataSource.Value.SetField("WADMIN_LOCK_PRO_DEFAULT_TASK_MODE", value);
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public string ReportingTimephasedMode
	{
		get
		{
			if (CallPSITag(36480077u, (PSI psi) => psi.PWAWebService.IsReportingRollupFeatureEnabled()))
			{
				return Enum.GetName(typeof(Admin.ReportingTimephasedMode), _dataSource.Value.Field<int>("WADMIN_REPORTING_TP_SYNCMODE"));
			}
			return Admin.ReportingTimephasedMode.Daily.ToInvariantString();
		}
		set
		{
			if (CallPSITag(36480078u, (PSI psi) => psi.PWAWebService.IsReportingRollupFeatureEnabled()))
			{
				Admin.ReportingTimephasedMode result = Admin.ReportingTimephasedMode.Daily;
				if (Enum.TryParse<Admin.ReportingTimephasedMode>(value, ignoreCase: true, out result))
				{
					_dataSource.Value.SetField("WADMIN_REPORTING_TP_SYNCMODE", (int)result);
					return;
				}
				throw new PJClientCallableException(string.Format("Invalid Reporting Rollup mode set. Supported values: {0}", string.Join(", ", Enum.GetNames(typeof(Admin.ReportingTimephasedMode)))));
			}
			throw new PJClientCallableException("ReportingTimephasedMode cannot be set. Feature not supported.");
		}
	}

	private ServerSettings()
	{
		CheckSettingsAppPermission(manage: false);
		Func<WebAdminDataSet.WebAdminRow> valueFactory = () => CallPSITag(20300880u, PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => psi.CSOMWebService.ReadServerConfigSettings().WebAdmin[0]);
		_dataSource = new Lazy<WebAdminDataSet.WebAdminRow>(valueFactory);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify Administrative settings.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "Invalid currency code.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1049)]
	[ClientCallableMethod(IsBeta = true)]
	internal void Update()
	{
		CheckSettingsAppPermission(manage: true);
		if (!string.IsNullOrEmpty(_defaultCurrencyCode) && !string.Equals(_defaultCurrencyCode, _dataSource.Value.Field<string>("WADMIN_SERVER_CURRENCY"), StringComparison.OrdinalIgnoreCase))
		{
			CallPSITag(20300881u, delegate(PSI psi)
			{
				psi.CSOMWebService.SetServerCurrency(_defaultCurrencyCode);
			});
		}
		if (_dataSource.Value.HasChanges())
		{
			if (!string.IsNullOrEmpty(_defaultCurrencyCode))
			{
				_dataSource.Value.SetField("WADMIN_SERVER_CURRENCY", _defaultCurrencyCode);
			}
			CallPSITag(20300882u, delegate(PSI psi)
			{
				psi.CSOMWebService.UpdateServerConfigSettings(_dataSource.Value.Table.DataSet as WebAdminDataSet);
			});
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = " Administrative settings cannot be deleted", ErrorType = typeof(InvalidOperationException), ErrorCode = 20011)]
	[ClientCallableMethod(IsBeta = true)]
	internal void NotSupported()
	{
		throw new PJClientCallableException(PSErrorID.GeneralInvalidOperation);
	}

	private static void CheckSettingsAppPermission(bool manage)
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, manage ? AppPermissions.Right.Manage : AppPermissions.Right.Read))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied, string.Format(CultureInfo.InvariantCulture, "Accesing this object requires application scope {0} with right {1}", new object[2]
			{
				AppPermissions.Scope.Administrative.ToInvariantString(),
				manage ? AppPermissions.Right.Manage.ToInvariantString() : AppPermissions.Right.Read.ToInvariantString()
			}));
		}
	}
}
