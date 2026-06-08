using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "71e9bce111e9429c")]
internal class Admin : BusinessObject, IAdminPostSyncMembership
{
	private const int PWSTemplateId = 6215;

	private static Guid _projectEntityTypeUid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);

	private static Guid _resourceEntityTypeUid = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);

	private readonly DateTime _minDate = new DateTime(1984, 1, 1);

	private readonly DateTime _maxDate = new DateTime(2149, 12, 31, 23, 59, 59);

	private Lazy<Security> _securityWorkerObject;

	private ISharePointWrapper SharePointHelper;

	private Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings _wssSyncSettings;

	private bool userSyncSettingsInited;

	private static readonly Guid ArchiveRestoreResourcesCorrelationUid = new Guid("{4651CC33-269B-4700-A718-B6B44B02005A}");

	private static readonly Guid ArchiveRestoreCustomFieldsCorrelationUid = new Guid("{092EAEF7-3D43-497e-A8B6-23F43B40E3C2}");

	private static readonly Guid ArchiveRestoreCategoriesCorrelationUid = new Guid("{9B181405-3C05-426f-8A4C-829826D48837}");

	private static readonly Guid ArchiveRestoreViewsCorrelationUid = new Guid("{967CA6C8-E2BC-4d7c-87B0-BC59586B95A6}");

	private static readonly Guid ArchiveRestoreGlobalProjectCorrelationUid = new Guid("{F230525B-834B-48d5-A093-AE4D13C9D0E9}");

	private ushort[] rgbHiraKataMap = new ushort[256]
	{
		12288, 12289, 12290, 12291, 12292, 12293, 12294, 12295, 12296, 12297,
		12298, 12299, 12300, 12301, 12302, 12303, 12304, 12305, 12306, 12307,
		12308, 12309, 12310, 12311, 12312, 12313, 12314, 12315, 12316, 12317,
		12318, 12319, 12320, 12321, 12322, 12323, 12324, 12325, 12326, 12327,
		12328, 12329, 12330, 12331, 12332, 12333, 12334, 12335, 12336, 12337,
		12338, 12339, 12340, 12341, 12342, 12343, 12344, 12345, 12346, 12347,
		12348, 12349, 12350, 12351, 12352, 12449, 12450, 12451, 12452, 12453,
		12454, 12455, 12456, 12457, 12458, 12459, 12460, 12461, 12462, 12463,
		12464, 12465, 12466, 12467, 12468, 12469, 12470, 12471, 12472, 12473,
		12474, 12475, 12476, 12477, 12478, 12479, 12480, 12481, 12482, 12483,
		12484, 12485, 12486, 12487, 12488, 12489, 12490, 12491, 12492, 12493,
		12494, 12495, 12496, 12497, 12498, 12499, 12500, 12501, 12502, 12503,
		12504, 12505, 12506, 12507, 12508, 12509, 12510, 12511, 12512, 12513,
		12514, 12515, 12516, 12517, 12518, 12519, 12520, 12521, 12522, 12523,
		12524, 12525, 12526, 12527, 12528, 12529, 12530, 12531, 12532, 12437,
		12438, 12439, 12440, 12441, 12442, 12443, 12444, 12541, 12542, 12447,
		12448, 12353, 12354, 12355, 12356, 12357, 12358, 12359, 12360, 12361,
		12362, 12363, 12364, 12365, 12366, 12367, 12368, 12369, 12370, 12371,
		12372, 12373, 12374, 12375, 12376, 12377, 12378, 12379, 12380, 12381,
		12382, 12383, 12384, 12385, 12386, 12387, 12388, 12389, 12390, 12391,
		12392, 12393, 12394, 12395, 12396, 12397, 12398, 12399, 12400, 12401,
		12402, 12403, 12404, 12405, 12406, 12407, 12408, 12409, 12410, 12411,
		12412, 12413, 12414, 12415, 12416, 12417, 12418, 12419, 12420, 12421,
		12422, 12423, 12424, 12425, 12426, 12427, 12428, 12429, 12430, 12431,
		12432, 12433, 12434, 12435, 12532, 12533, 12534, 12535, 12536, 12537,
		12538, 12539, 12540, 12445, 12446, 12543
	};

	private ushort[] rgbNormalizeTypeMap = new ushort[256]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 3, 0, 0, 1, 1,
		1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
		1, 1, 1, 0, 0, 0, 0, 0, 2, 2,
		2, 2, 2, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0
	};

	private ushort[] rgchNormalizeMap = new ushort[256]
	{
		65280, 33, 34, 35, 36, 37, 38, 39, 40, 41,
		42, 43, 44, 45, 46, 47, 48, 49, 50, 51,
		52, 53, 54, 55, 56, 57, 58, 59, 60, 61,
		62, 63, 64, 65, 66, 67, 68, 69, 70, 71,
		72, 73, 74, 75, 76, 77, 78, 79, 80, 81,
		82, 83, 84, 85, 86, 87, 88, 89, 90, 91,
		65340, 93, 94, 95, 96, 97, 98, 99, 100, 101,
		102, 103, 104, 105, 106, 107, 108, 109, 110, 111,
		112, 113, 114, 115, 116, 117, 118, 119, 120, 121,
		122, 123, 124, 125, 126, 65375, 65376, 12290, 12300, 12301,
		12289, 12539, 12530, 12449, 12451, 12453, 12455, 12457, 12515, 12517,
		12519, 12483, 12540, 12450, 12452, 12454, 12456, 12458, 12459, 12461,
		12463, 12465, 12467, 12469, 12471, 12473, 12475, 12477, 12479, 12481,
		12484, 12486, 12488, 12490, 12491, 12492, 12493, 12494, 12495, 12498,
		12501, 12504, 12507, 12510, 12511, 12512, 12513, 12514, 12516, 12518,
		12520, 12521, 12522, 12523, 12524, 12525, 12527, 12531, 12443, 12444,
		12644, 12593, 12594, 12595, 12596, 12597, 12598, 12599, 12600, 12601,
		12602, 12603, 12604, 12605, 12606, 12607, 12608, 12609, 12610, 12611,
		12612, 12613, 12614, 12615, 12616, 12617, 12618, 12619, 12620, 12621,
		12622, 65471, 65472, 65473, 12623, 12624, 12625, 12626, 12627, 12628,
		65480, 65481, 12629, 12630, 12631, 12632, 12633, 12634, 65488, 65489,
		12635, 12636, 12637, 12638, 12639, 12640, 65496, 65497, 12641, 12642,
		12643, 65501, 65502, 65503, 162, 163, 172, 175, 166, 165,
		8361, 65511, 65512, 65513, 65514, 65515, 65516, 65517, 65518, 65519,
		65520, 65521, 65522, 65523, 65524, 65525, 65526, 65527, 65528, 65529,
		65530, 65531, 65532, 65533, 65534, 65535
	};

	internal Security SecurityWorker => _securityWorkerObject.Value;

	internal Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings WSSSyncSettings
	{
		get
		{
			if (!userSyncSettingsInited)
			{
				_wssSyncSettings = _context.Dal.Operational.Admin.ReadUserSyncSetting();
				userSyncSettingsInited = true;
			}
			return _wssSyncSettings;
		}
	}

	public Admin(IPlatformContext context)
		: base(context)
	{
		SharePointHelper = new SharePointWrapper(context);
		Func<Security> valueFactory = () => new Security(context);
		_securityWorkerObject = new Lazy<Security>(valueFactory);
	}

	public void QueueADSyncJob(Guid jobUid, bool erpSync, bool groupSync)
	{
		_context.Error.SendTraceTag(1623581u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "QueueADSyncJob: Enqueueing AD Sync jobs, ERP={0}, Groups={1}", erpSync, groupSync);
		if (erpSync)
		{
			QueueSystem.SendAdSyncErpMessage(_context, jobUid, QueueConstants.QueueMsgPriority.StandardPriority);
		}
		if (groupSync)
		{
			QueueSystem.SendAdSyncGroupMessage(_context, jobUid, QueueConstants.QueueMsgPriority.StandardPriority);
		}
		_context.Error.SendTraceTag(1623582u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "QueueADSyncJob: AD Sync jobs enqueued");
	}

	public ADSyncERPSettings3 GetActiveDirectorySyncEnterpriseResourcePoolSettings3()
	{
		DataRow row = _context.Dal.Operational.Admin.ReadAdSyncSettings().Rows[0];
		ADSyncERPSettings3 aDSyncERPSettings = new ADSyncERPSettings3();
		aDSyncERPSettings.Status = (ADSyncStatus)row.Field<int>("WADMIN_AD_ERESPOOL_LOG_STATUS");
		aDSyncERPSettings.LastUpdateTime = row.Field<DateTime?>("WADMIN_AD_ERESPOOL_LAST_UPDATE_TIME") ?? DateTime.MinValue;
		aDSyncERPSettings.ScheduledUpdates = row.Field<byte>("WADMIN_AD_ERESPOOL_ENABLE_UPDATE") != 0;
		aDSyncERPSettings.AutoReactivateInactiveUsers = row.Field<byte>("WADMIN_AD_ERESPOOL_REACTIVATE_INACTIVE") != 0;
		string text = row.Field<string>("WADMIN_AD_ERESPOOL_GRP_GUIDS") ?? string.Empty;
		aDSyncERPSettings.ADGroupGuids = (from s in text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select new Guid(s)).ToArray();
		string path = string.Empty;
		if (TryGetTenantDistinguishedName(out path))
		{
			aDSyncERPSettings.OnlineTenantDistinguishedName = path;
		}
		else
		{
			_context.Error.SendTraceTag(19204258u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "GetActiveDirectorySyncEnterpriseResourcePoolSettings3: Tenant Distinguished Name not found");
		}
		_context.Error.SendTraceTag(1623583u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "GetActiveDirectorySyncEnterpriseResourcePoolSettings3: Settings retrieved, Status={0}, LastUpdateTime={1}, ScheduledUpdates={2}, ADGroupGuidCount={3}, OnlineTenantDistinguishedName={4}", aDSyncERPSettings.Status, aDSyncERPSettings.LastUpdateTime, aDSyncERPSettings.ScheduledUpdates, aDSyncERPSettings.ADGroupGuids.Length, aDSyncERPSettings.OnlineTenantDistinguishedName);
		return aDSyncERPSettings;
	}

	private bool TryGetTenantDistinguishedName(out string path)
	{
		path = string.Empty;
		bool result = false;
		if (_context != null && _context.Site != null)
		{
			SPSite site = _context.Site;
			Guid guid = ((site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id) : Guid.Empty);
			SPSiteSubscription val = SPFarm.Local.SiteSubscriptions[guid];
			if (val != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(val);
				string text = default(string);
				if (!settings.TryGetAdminProperty("UserAccountDirectoryPath", ref text))
				{
					_context.SendTraceTag(18748106u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "No directory path found");
				}
				path = text;
				result = true;
			}
			else
			{
				_context.SendTraceTag(18748107u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "Could not find a subscription");
			}
		}
		return result;
	}

	public void SetActiveDirectorySyncEnterpriseResourcePoolSettings3(ADSyncERPSettings3 settings)
	{
		_context.Error.SendTraceTag(1622361u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncEnterpriseResourcePoolSettings3: Entered update AD ERP settings");
		DataTable dataTable = _context.Dal.Operational.Admin.ReadAdSyncSettings();
		DataRow dataRow = dataTable.Rows[0];
		Guid empty = Guid.Empty;
		if (settings.ADGroupGuids.Length > 5)
		{
			_context.Error.AddGeneralErrorTag(1623584u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Maximum groups count exceeded; must be less than {0}", new object[1] { 6 }), PSErrorID.AdMaximumGroupsCountExceeded);
			return;
		}
		ActiveDirectoryUtility activeDirectoryUtility = new ActiveDirectoryUtility(_context);
		Guid[] aDGroupGuids = settings.ADGroupGuids;
		foreach (Guid guid in aDGroupGuids)
		{
			switch (activeDirectoryUtility.ValidateADObjectIsWithinTenancy(guid))
			{
			case ActiveDirectoryUtility.AdObjectValidationResult.ActiveDirectoryFailedToResolve:
				_context.Error.AddGeneralErrorTag(1623585u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Invalid AD Group UID - AD failed to resolve '{0}'", new object[1] { guid }), PSErrorID.GeneralInvalidValue);
				break;
			case ActiveDirectoryUtility.AdObjectValidationResult.OutsideDistinguishedNameFilter:
				_context.Error.AddGeneralErrorTag(1623586u, ULSCat.msoulscat_PS_Administration, string.Format(CultureInfo.InvariantCulture, "Invalid AD Group UID -  '{0}' is outside of distinguished name filter", new object[1] { guid }), PSErrorID.GeneralInvalidValue);
				break;
			}
		}
		if (!_context.Error.HasErrors)
		{
			dataRow.BeginEdit();
			if (!dataRow.IsNull("WADMIN_AD_ERESPOOL_TIMER_JOB_UID"))
			{
				empty = (Guid)dataRow["WADMIN_AD_ERESPOOL_TIMER_JOB_UID"];
			}
			empty = (settings.ScheduledUpdates ? PSUtility.NewSequentialUid() : Guid.Empty);
			string text = string.Join(",", settings.ADGroupGuids);
			_context.Error.SendTraceTag(1622364u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "SetActiveDirectorySyncEnterpriseResourcePoolSettings3: Updating AD ERP sync settings to -> ScheduledUpdates={0}; GroupGuids={1}; SyncJob={2}", settings.ScheduledUpdates, text, empty);
			dataRow["WADMIN_AD_ERESPOOL_ENABLE_UPDATE"] = settings.ScheduledUpdates;
			dataRow["WADMIN_AD_ERESPOOL_GRP_GUIDS"] = text;
			dataRow["WADMIN_AD_ERESPOOL_REACTIVATE_INACTIVE"] = (settings.AutoReactivateInactiveUsers ? 1 : 0);
			dataRow.SetField("WADMIN_AD_ERESPOOL_TIMER_JOB_UID", (empty != Guid.Empty) ? new Guid?(empty) : ((Guid?)null));
			dataRow.EndEdit();
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)21);
			_context.Dal.Operational.Admin.UpdateAdSyncERPSettings(dataTable);
			_context.Error.SendTraceTag(1622365u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncEnterpriseResourcePoolSettings3: Completed update AD ERP settings");
		}
	}

	internal void SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus(ADSyncStatus status)
	{
		_context.Error.SendTraceTag(1623618u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus: Entering");
		DataTable dataTable = _context.Dal.Operational.Admin.ReadAdSyncSettings();
		DataRow dataRow = dataTable.Rows[0];
		dataRow.BeginEdit();
		dataRow["WADMIN_AD_ERESPOOL_LOG_STATUS"] = (int)status;
		dataRow["WADMIN_AD_ERESPOOL_LAST_UPDATE_TIME"] = DateTime.UtcNow;
		dataRow.EndEdit();
		_context.Error.SendTraceTag(1623619u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus: Updating ERP Sync status to {0}", status);
		_context.Dal.Operational.Admin.UpdateAdSyncErpStatus(dataTable);
		_context.Error.SendTraceTag(1623620u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus: Exiting");
	}

	public ADSyncGroupSettings GetActiveDirectorySyncGroupSettings()
	{
		ADSyncGroupSettings aDSyncGroupSettings = new ADSyncGroupSettings();
		DataTable dataTable = _context.Dal.Operational.Admin.ReadAdSyncSettings();
		DataRow dataRow = dataTable.Rows[0];
		aDSyncGroupSettings.Status = (ADSyncStatus)(int)dataRow["WADMIN_AD_GRP_LOG_STATUS"];
		aDSyncGroupSettings.LastUpdateTime = DateTime.MinValue;
		if (!dataRow.IsNull("WADMIN_AD_GRP_LAST_UPDATE_TIME"))
		{
			aDSyncGroupSettings.LastUpdateTime = (DateTime)dataRow["WADMIN_AD_GRP_LAST_UPDATE_TIME"];
			_context.Error.SendTraceTag(1623621u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "GetActiveDirectorySyncGroupSettings: Last update time is not null, set lastUpdateTime to {0}", aDSyncGroupSettings.LastUpdateTime);
		}
		aDSyncGroupSettings.ScheduledUpdates = (byte)dataRow["WADMIN_AD_GRP_ENABLE_UPDATE"] != 0;
		aDSyncGroupSettings.AutoReactivateInactiveUsers = (byte)dataRow["WADMIN_AD_GRP_REACTIVATE_INACTIVE"] != 0;
		string path = string.Empty;
		if (TryGetTenantDistinguishedName(out path))
		{
			aDSyncGroupSettings.OnlineTenantDistinguishedName = path;
		}
		else
		{
			_context.SendTraceTag(19204259u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "GetActiveDirectorySyncGroupSettings: Distinguished Name not found");
		}
		return aDSyncGroupSettings;
	}

	public void SetActiveDirectorySyncGroupSettings(ADSyncGroupSettings settings)
	{
		_context.Error.SendTraceTag(1623622u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncGroupSettings: Entering");
		DataTable dataTable = _context.Dal.Operational.Admin.ReadAdSyncSettings();
		DataRow dataRow = dataTable.Rows[0];
		Guid empty = Guid.Empty;
		dataRow.BeginEdit();
		if (!dataRow.IsNull("WADMIN_AD_GRP_TIMER_JOB_UID"))
		{
			empty = (Guid)dataRow["WADMIN_AD_GRP_TIMER_JOB_UID"];
		}
		empty = (settings.ScheduledUpdates ? PSUtility.NewSequentialUid() : Guid.Empty);
		dataRow["WADMIN_AD_GRP_ENABLE_UPDATE"] = settings.ScheduledUpdates;
		dataRow["WADMIN_AD_GRP_REACTIVATE_INACTIVE"] = settings.AutoReactivateInactiveUsers;
		if (empty != Guid.Empty)
		{
			dataRow["WADMIN_AD_GRP_TIMER_JOB_UID"] = empty;
		}
		else
		{
			dataRow["WADMIN_AD_GRP_TIMER_JOB_UID"] = DBNull.Value;
		}
		dataRow.EndEdit();
		_context.Error.SendTraceTag(1623625u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "SetActiveDirectorySyncGroupSettings: Updating AD Group sync settings to -> ScheduledUpdates={0}; ReactivateUsers={1}; SyncJob={2}", settings.ScheduledUpdates, settings.AutoReactivateInactiveUsers, empty);
		_context.Dal.Operational.Admin.UpdateAdSyncGrpSettings(dataTable);
		_context.Error.SendTraceTag(1623626u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncGroupSettings: Exiting");
	}

	internal void SetActiveDirectorySyncGroupSyncStatus(ADSyncStatus status)
	{
		_context.Error.SendTraceTag(1623627u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncGroupSyncStatus: Entering");
		DataTable dataTable = _context.Dal.Operational.Admin.ReadAdSyncSettings();
		DataRow dataRow = dataTable.Rows[0];
		dataRow.BeginEdit();
		dataRow["WADMIN_AD_GRP_LOG_STATUS"] = (int)status;
		dataRow["WADMIN_AD_GRP_LAST_UPDATE_TIME"] = DateTime.UtcNow;
		dataRow.EndEdit();
		_context.Error.SendTraceTag(1623628u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "SetActiveDirectorySyncGroupSyncStatus: Status={0}", status);
		_context.Dal.Operational.Admin.UpdateAdSyncGrpStatus(dataTable);
		_context.Error.SendTraceTag(1623629u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetActiveDirectorySyncGroupSyncStatus: Exiting");
	}

	public void SetADSyncReplacementCharacter(char? replacementCharacter)
	{
		_context.Error.SendTraceTag(1623630u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "SetADSyncReplacementCharacter: Ensure replacement character is not an invalid ProjectServer character");
		if (((int?)replacementCharacter).HasValue && Microsoft.Office.Project.Server.Library.Resource.InvalidCharacters().Contains(replacementCharacter.Value))
		{
			_context.Error.AddGeneralErrorTag(963719279u, ULSCat.msoulscat_PS_Administration, null, PSErrorID.GeneralInvalidCharacters, replacementCharacter);
		}
		else
		{
			_context.Error.SendTraceTag(1623631u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "SetADSyncReplacementCharacter: Setting replacement character to {0}", replacementCharacter);
			_context.Dal.Operational.Admin.SetADSyncReplacementCharacter(replacementCharacter);
		}
	}

	public char? GetADSyncReplacementCharacter()
	{
		return _context.Dal.Operational.Admin.ADSyncReplacementCharacter;
	}

	public ActiveDirectoryGroup[] ResolveActiveDirectoryGroups(string[] encodedClaims, Guid[] adGroupGuids)
	{
		bool flag = encodedClaims?.Any((string ec) => !string.IsNullOrEmpty(ec)) ?? false;
		bool flag2 = adGroupGuids != null;
		if (flag2 && !flag)
		{
			_context.Error.SendTraceTag(1451359u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "ResolveActiveDirectoryGroups; resolving adGroupGuids={0}", string.Join(",", adGroupGuids));
		}
		else
		{
			if (!flag || flag2)
			{
				_context.Error.SendTraceTag(1451361u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Unexpected, "ResolveActiveDirectoryGroups: Invalid input; one and only one of encodedClaims and adGroupGuids must be specified");
				return null;
			}
			_context.Error.SendTraceTag(1451360u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "ResolveActiveDirectoryGroups; resolving encodedClaims={0}", PIIUtility.FormatForPIIScrub(string.Join(",", encodedClaims)));
		}
		ActiveDirectoryUtility adutil = new ActiveDirectoryUtility(_context);
		if (flag2)
		{
			return adGroupGuids.Select((Guid g) => adutil.TryGetGroupInfoByGuid(g)).ToArray();
		}
		return encodedClaims.Select((string ec) => adutil.TryGetGroupInfoByClaim(ec)).ToArray();
	}

	internal void SetMenuItem(Guid menuItemUID, string smUrl, string customUrl, string customTitle, bool hidden)
	{
		_context.Dal.Operational.Admin.UpdateMenuItem(menuItemUID, 0, smUrl, customUrl, customTitle, hidden);
		UpdateSitemapVersion();
	}

	public SiteMapDataSet ReadSiteMapTyped()
	{
		SiteMapDataSet siteMapDataSet = _context.Dal.Operational.Admin.ReadSiteMap();
		string wssLayoutsFolder = PsSharePointUtils.GetWssLayoutsFolder(_context.Site);
		foreach (SiteMapDataSet.SiteMapRow item in siteMapDataSet.SiteMap.Rows.OfType<SiteMapDataSet.SiteMapRow>())
		{
			if (!item.IsSM_URLNull())
			{
				item.SM_URL = item.SM_URL.Replace("$LAYOUTS", wssLayoutsFolder);
			}
		}
		return siteMapDataSet;
	}

	public void SetSiteMap(SiteMapDataSet newSiteMap)
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)207, (ProjectEntity)15);
		_context.Dal.Operational.Admin.SetSiteMap(newSiteMap.SiteMap);
	}

	public void QueueArchiveProjects()
	{
		try
		{
			DataSet projectsToArchive = _context.Dal.Working.Project.GetProjectsToArchive();
			DataTable dataTable = projectsToArchive.Tables["Projects"];
			foreach (DataRow row in dataTable.Rows)
			{
				Guid projectUID = (Guid)row["PROJ_UID"];
				QueueArchiveProject(PSUtility.NewSequentialUid(), projectUID, Guid.Empty, string.Empty, -1, permanentArchive: false);
			}
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903028u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveProjectsFailed);
		}
	}

	public Guid QueueArchiveProject(Guid jobUID, Guid projectUID, Guid archivedProjectUID, string versionDescription, int retentionPolicy, bool permanentArchive)
	{
		Guid guid = PSUtility.NewSequentialUid();
		try
		{
			if (retentionPolicy < -2)
			{
				_context.Error.AddGeneralErrorTag(913013366u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveInvalidRetentionPolicyValue);
			}
			else
			{
				bool flag = false;
				if (archivedProjectUID != Guid.Empty)
				{
					guid = archivedProjectUID;
					flag = true;
				}
				QueueSystem queueSystem = new QueueSystem(_context);
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectArchive, QueueConstants.QueueMsgPriority.StandardPriority, projectUID, jobUID);
				queueSender.Send(new VerifyWorkingProjectExistsMessage(projectUID));
				queueSender.Send(new ProjectArchiveParamsMessage(projectUID, guid, retentionPolicy));
				queueSender.Send(new CheckIsValidVersionUIDMessage());
				if (flag)
				{
					queueSender.Send(new DeleteArchivedProjectMessage());
				}
				queueSender.Send(new ArchiveProjectMessage(0));
				if (permanentArchive)
				{
					queueSender.Send(new MakeArchivePermanentMessage());
				}
				if (!string.IsNullOrEmpty(versionDescription))
				{
					queueSender.Send(new UpdateArchiveDescriptionMessage(versionDescription));
				}
				if (retentionPolicy != 0)
				{
					queueSender.Send(new ArchiveRetentionDeleteMessage(0));
				}
				queueSender.EndMessageGroup();
			}
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903030u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveProjectFailed);
		}
		return guid;
	}

	public void QueueRestoreProject(Guid jobUID, Guid projectUID, Guid versionUID)
	{
		try
		{
			new Project(_context);
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectRestore, QueueConstants.QueueMsgPriority.StandardPriority, projectUID, jobUID);
			queueSender.Send(new RestoreProjectParamsMessage(projectUID, versionUID));
			queueSender.Send(new ValidateProjectRestoreMessage());
			queueSender.Send(new GetRevCountersForProjUIDMessage());
			queueSender.Send(new DeleteWorkingProjectMessage());
			queueSender.Send(new RestoreProjectMessage(0));
			queueSender.Send(new DeleteProjectWorkflowMessage(projectUID, Workflow.SaveServiceCredentials()));
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903033u, ULSCat.msoulscat_PS_Administration, "Restore", PSErrorID.RestoreProjectFailed);
		}
	}

	public void QueueDeleteArchivedProjects(Guid[] projectUIDs, Guid[] archiveUIDs)
	{
		try
		{
			bool flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			if (!flag)
			{
				flag = true;
				for (int i = 0; i < projectUIDs.Length; i++)
				{
					if (!flag)
					{
						break;
					}
					flag = _context.Security.AccessCheckProject(PSSecurityCategoryPermission.DeleteProject, projectUIDs[i]);
				}
			}
			if (!flag)
			{
				_context.Error.AddGeneralErrorTag(913013367u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
				return;
			}
			ULS.ShipAssertTag(913732719u, ULSCat.msoulscat_PS_Administration, projectUIDs.Length == archiveUIDs.Length, "Size mismatch in proj uids and original proj uids");
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)216, (ProjectEntity)13, (ProjectAction)9);
			for (int j = 0; j < projectUIDs.Length; j++)
			{
				QueueDeleteArchivedProjectInternal(PSUtility.NewSequentialUid(), projectUIDs[j], archiveUIDs[j]);
			}
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903073u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.AdminDeleteArchivedProjectsFailed);
		}
	}

	public void QueueDeleteArchivedProject(Guid jobUID, Guid projectUID, Guid archiveUID)
	{
		bool flag = _context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.CleanupProjectServerDatabase);
		if (!flag)
		{
			flag = _context.Security.AccessCheckProject(PSSecurityCategoryPermission.DeleteProject, projectUID);
		}
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(913013368u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralSecurityAccessDenied);
		}
		else
		{
			QueueDeleteArchivedProjectInternal(jobUID, projectUID, archiveUID);
		}
	}

	private void QueueDeleteArchivedProjectInternal(Guid jobUID, Guid projectUID, Guid archiveUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ProjectDelete, QueueConstants.QueueMsgPriority.StandardPriority, projectUID, jobUID);
			queueSender.Send(new ProjectDeleteParamsMessage(archiveUID, projectUID));
			queueSender.Send(new DeleteArchivedProjectMessage());
			queueSender.Send(new CleanupProjectOwnersMessage());
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903075u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.AdminDeleteArchivedProjectsFailed);
		}
	}

	public ArchivedProjectsDataSet ReadArchivedProjectsList()
	{
		ArchivedProjectsDataSet result = null;
		try
		{
			result = _context.Dal.Versions.Admin.ReadProjectVersions();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903076u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.AdminReadArchivedProjectsListFailed);
		}
		return result;
	}

	public ProjectArchiveRetentionDataSet ReadProjectArchiveRetentionSetting()
	{
		ProjectArchiveRetentionDataSet result = null;
		try
		{
			result = _context.Dal.Working.Project.GetProjectsWithRetentionPolicy();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(913013369u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveReadProjectArchiveRetentionSettingFailed);
		}
		return result;
	}

	public ArchiveScheduleDataSet ReadArchiveSchedule()
	{
		ArchiveScheduleDataSet archiveScheduleDataSet = null;
		try
		{
			DataSet dataSet = _context.Dal.Operational.Admin.ReadArchiveSettings();
			DataRow row = dataSet.Tables[0].Rows[0];
			int num = row.Field<int>("WADMIN_ARCHIVE_RETENTION");
			Guid guid = row.Field<Guid?>("WADMIN_PROJECTS_TIMER") ?? Guid.Empty;
			Guid guid2 = row.Field<Guid?>("WADMIN_ENTERPRISE_RESOURCE_POOL_TIMER") ?? Guid.Empty;
			Guid guid3 = row.Field<Guid?>("WADMIN_ENTERPRISE_CUSTOM_FIELDS_TIMER") ?? Guid.Empty;
			Guid guid4 = row.Field<Guid?>("WADMIN_ENTERPRISE_GLOBAL_TIMER") ?? Guid.Empty;
			Guid guid5 = row.Field<Guid?>("WADMIN_SYSTEM_SETTINGS_TIMER") ?? Guid.Empty;
			Guid guid6 = row.Field<Guid?>("WADMIN_CATEGORY_GROUP_TIMER") ?? Guid.Empty;
			Guid guid7 = row.Field<Guid?>("WADMIN_VIEW_DEFINITIONS_TIMER") ?? Guid.Empty;
			archiveScheduleDataSet = new ArchiveScheduleDataSet();
			ArchiveScheduleDataSet.ArchiveScheduleRow archiveScheduleRow = archiveScheduleDataSet.ArchiveSchedule.NewArchiveScheduleRow();
			archiveScheduleRow.WADMIN_ARCHIVE_RETENTION = num;
			archiveScheduleRow.WADMIN_PROJECTS = ((guid != Guid.Empty) ? 1 : 0);
			archiveScheduleRow.WADMIN_ENTERPRISE_RESOURCE_POOL = ((guid2 != Guid.Empty) ? 1 : 0);
			archiveScheduleRow.WADMIN_ENTERPRISE_CUSTOM_FIELDS = ((guid3 != Guid.Empty) ? 1 : 0);
			archiveScheduleRow.WADMIN_ENTERPRISE_GLOBAL = ((guid4 != Guid.Empty) ? 1 : 0);
			archiveScheduleRow.WADMIN_SYSTEM_SETTINGS = ((guid5 != Guid.Empty) ? 1 : 0);
			archiveScheduleRow.WADMIN_CATEGORY_GROUP = ((guid6 != Guid.Empty) ? 1 : 0);
			archiveScheduleRow.WADMIN_VIEW_DEFINITIONS = ((guid7 != Guid.Empty) ? 1 : 0);
			archiveScheduleDataSet.ArchiveSchedule.Rows.Add(archiveScheduleRow);
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903077u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.AdminReadArchiveScheduleFailed);
		}
		return archiveScheduleDataSet;
	}

	public void UpdateArchiveSchedule(ArchiveScheduleDataSet scheduleDataSet)
	{
		try
		{
			ArchiveScheduleDataSet.ArchiveScheduleRow archiveScheduleRow = (ArchiveScheduleDataSet.ArchiveScheduleRow)scheduleDataSet.ArchiveSchedule.Rows[0];
			archiveScheduleRow.WADMIN_ARCHIVE_RETENTION = Math.Min(32767L, archiveScheduleRow.WADMIN_ARCHIVE_RETENTION);
			archiveScheduleRow.WADMIN_ARCHIVE_RETENTION = Math.Max(1L, archiveScheduleRow.WADMIN_ARCHIVE_RETENTION);
			_context.Dal.Operational.Admin.UpdateArchiveSettings((int)archiveScheduleRow.WADMIN_ARCHIVE_RETENTION, (archiveScheduleRow.WADMIN_PROJECTS != 0) ? PSUtility.NewSequentialUid() : Guid.Empty, (archiveScheduleRow.WADMIN_ENTERPRISE_RESOURCE_POOL != 0) ? PSUtility.NewSequentialUid() : Guid.Empty, (archiveScheduleRow.WADMIN_ENTERPRISE_CUSTOM_FIELDS != 0) ? PSUtility.NewSequentialUid() : Guid.Empty, (archiveScheduleRow.WADMIN_ENTERPRISE_GLOBAL != 0) ? PSUtility.NewSequentialUid() : Guid.Empty, (archiveScheduleRow.WADMIN_SYSTEM_SETTINGS != 0) ? PSUtility.NewSequentialUid() : Guid.Empty, (archiveScheduleRow.WADMIN_CATEGORY_GROUP != 0) ? PSUtility.NewSequentialUid() : Guid.Empty, (archiveScheduleRow.WADMIN_VIEW_DEFINITIONS != 0) ? PSUtility.NewSequentialUid() : Guid.Empty);
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903078u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.AdminUpdateArchiveScheduleFailed);
		}
	}

	public void QueueArchiveResources(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ArchiveResources, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreResourcesCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Versions.Admin.ArchiveResources(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new ArchiveResourceTablesMessage(i));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903080u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveResourcesFailed);
		}
	}

	public void QueueRestoreResources(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.RestoreResources, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreResourcesCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Operational.Admin.RestoreResources(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new RestoreResourceTablesMessage(i));
			}
			queueSender.Send(new ReportRefreshMessage(MessageAreaType.Epm, RefreshErrorMode.ContinueOnErrors, lockReportingDatabaseOnErrors: false, new TimeSpan(0, 5, 0)));
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903082u, ULSCat.msoulscat_PS_Administration, "Restore", PSErrorID.RestoreResourcesFailed);
		}
	}

	public void QueueArchiveCustomFields(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ArchiveCustomFields, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreCustomFieldsCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Versions.Admin.ArchiveCustomFields(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new ArchiveCustomFieldsTablesMessage(i));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903084u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveCustomFieldsFailed);
		}
	}

	public void QueueRestoreCustomFields(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.RestoreCustomFields, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreCustomFieldsCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Operational.Admin.RestoreCustomFields(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new RestoreCustomFieldsTablesMessage(i));
			}
			queueSender.Send(new ReportRefreshMessage(MessageAreaType.Epm, RefreshErrorMode.ContinueOnErrors, lockReportingDatabaseOnErrors: false, new TimeSpan(0, 5, 0)));
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903086u, ULSCat.msoulscat_PS_Administration, "Restore", PSErrorID.RestoreCustomFieldsFailed);
		}
	}

	public void QueueArchiveSystemSettings(Guid jobUID)
	{
		_context.Error.SendTraceTag(2372561u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.High, "Ignoring call to obsolete QueueArchiveSystemSettings method");
	}

	public void QueueRestoreSystemSettings(Guid jobUID)
	{
		_context.Error.SendTraceTag(2372562u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.High, "Ignoring call to obsolete QueueRestoreSystemSettings method");
	}

	public void QueueArchiveCategories(Guid jobUID)
	{
		_context.Error.SendTraceTag(296404u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Entered QueueArchiveCategories");
		if (!SecurityWorker.PerformPsiSecurityModeCheck())
		{
			return;
		}
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ArchiveCategories, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreCategoriesCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Versions.Admin.ArchiveCategories(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new ArchiveCategoriesTablesMessage(i));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903092u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveCategoriesFailed);
		}
	}

	public void QueueRestoreCategories(Guid jobUID)
	{
		_context.Error.SendTraceTag(296405u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Entered QueueRestoreCategories");
		if (!SecurityWorker.PerformPsiSecurityModeCheck())
		{
			return;
		}
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.RestoreCategories, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreCategoriesCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Operational.Admin.RestoreCategories(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new RestoreCategoriesTablesMessage(i));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903094u, ULSCat.msoulscat_PS_Administration, "Restore", PSErrorID.RestoreCategoriesFailed);
		}
	}

	public void QueueArchiveViews(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ArchiveViews, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreViewsCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Versions.Admin.ArchiveViews(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new ArchiveViewsTablesMessage(i));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903096u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveViewsFailed);
		}
	}

	public void QueueRestoreViews(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.RestoreViews, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreViewsCorrelationUid, jobUID);
			int value = 0;
			_context.Dal.Operational.Admin.RestoreViews(0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new RestoreViewsTablesMessage(i));
			}
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903098u, ULSCat.msoulscat_PS_Administration, "Restore", PSErrorID.RestoreViewsFailed);
		}
	}

	public void QueueArchiveGlobalProject(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ArchiveGlobalProject, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreGlobalProjectCorrelationUid, jobUID);
			queueSender.Send(new ArchiveGlobalProjectMessage());
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903281u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.ArchiveGlobalProjectFailed);
		}
	}

	public void QueueRestoreGlobalProject(Guid jobUID)
	{
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.RestoreGlobalProject, QueueConstants.QueueMsgPriority.StandardPriority, ArchiveRestoreGlobalProjectCorrelationUid, jobUID);
			queueSender.Send(new ValidateGlobalProjectArchiveMessage());
			queueSender.Send(new GetRevCounterValuesForRestoreEGlobalMessage());
			queueSender.Send(new RestoreGlobalProjectMessage());
			queueSender.EndMessageGroup();
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903283u, ULSCat.msoulscat_PS_Administration, "Restore", PSErrorID.RestoreGlobalProjectFailed);
		}
	}

	public void QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode opCode)
	{
		try
		{
			switch (opCode)
			{
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.Projects:
				QueueArchiveProjects();
				break;
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.Resources:
				QueueArchiveResources(PSUtility.NewSequentialUid());
				break;
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.CustomFields:
				QueueArchiveCustomFields(PSUtility.NewSequentialUid());
				break;
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.EnterpriseGlobal:
				QueueArchiveGlobalProject(PSUtility.NewSequentialUid());
				break;
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.SystemSettings:
				QueueArchiveSystemSettings(PSUtility.NewSequentialUid());
				break;
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.Categories:
				QueueArchiveCategories(PSUtility.NewSequentialUid());
				break;
			case Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.ViewDefinitions:
				QueueArchiveViews(PSUtility.NewSequentialUid());
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(895903284u, ULSCat.msoulscat_PS_Administration, "Archive", PSErrorID.AdminArchiveScheduleFailed);
		}
	}

	public AdminCheckedOutCalendarsDataSet ReadCheckedOutCalendars()
	{
		return _context.Dal.Operational.Admin.ReadCheckedOutCalendars();
	}

	public AdminCheckedOutCustomFieldsDataSet ReadCheckedOutCustomFields()
	{
		return _context.Dal.Operational.Admin.ReadCheckedOutCustomFields();
	}

	public AdminCheckedOutLookupTablesDataSet ReadCheckedOutLookupTables()
	{
		return _context.Dal.Operational.Admin.ReadCheckedOutLookupTables();
	}

	public AdminCheckedOutProjectsDataSet ReadCheckedOutEnterpriseProjects()
	{
		AdminCheckedOutProjectsDataSet adminCheckedOutProjectsDataSet = new AdminCheckedOutProjectsDataSet();
		ProjectDataSet projectDataSet;
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageCheckIns))
		{
			projectDataSet = ((!ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? _context.Dal.Working.Admin.ReadCheckedOutProjectsForManager_Obsolete(_context.ResId) : _context.Dal.Working.Admin.ReadCheckedOutProjectsForManager(_context.ResId));
		}
		else
		{
			projectDataSet = ((!ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? _context.Dal.Working.Admin.ReadCheckedOutProjects_Obsolete() : _context.Dal.Working.Admin.ReadCheckedOutProjects());
			if (ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal))
			{
				ProjectDataSet projectDataSet2 = _context.Dal.Operational.Admin.ReadCheckedOutEGlobalProject();
				if (projectDataSet2.Project.Rows.Count > 0)
				{
					ProjectDataSet.ProjectRow projectRow = projectDataSet2.Project[0];
					ProjectDataSet.ProjectRow projectRow2 = projectDataSet.Project.NewProjectRow();
					projectRow2.PROJ_UID = projectRow.PROJ_UID;
					projectRow2.PROJ_NAME = projectRow.PROJ_NAME;
					projectRow2.PROJ_TYPE = projectRow.PROJ_TYPE;
					projectRow2.PROJ_CHECKOUTBY = projectRow.PROJ_CHECKOUTBY;
					projectRow2.PROJ_CHECKOUTDATE = projectRow.PROJ_CHECKOUTDATE;
					projectDataSet.Project.AddProjectRow(projectRow2);
				}
			}
			else
			{
				ProjectDataSet projectDataSet3 = _context.Dal.Operational.Admin.ReadCheckedOutEGlobalProject_Obsolete();
				if (projectDataSet3.Project.Rows.Count > 0)
				{
					ProjectDataSet.ProjectRow projectRow3 = projectDataSet3.Project[0];
					ProjectDataSet.ProjectRow projectRow4 = projectDataSet.Project.NewProjectRow();
					projectRow4.PROJ_UID = projectRow3.PROJ_UID;
					projectRow4.PROJ_NAME = projectRow3.PROJ_NAME;
					projectRow4.PROJ_TYPE = projectRow3.PROJ_TYPE;
					projectRow4.PROJ_CHECKOUTBY = projectRow3.PROJ_CHECKOUTBY;
					projectRow4.PROJ_CHECKOUTDATE = projectRow3.PROJ_CHECKOUTDATE;
					projectDataSet.Project.AddProjectRow(projectRow4);
				}
			}
		}
		List<Guid> list = new List<Guid>();
		foreach (ProjectDataSet.ProjectRow row in projectDataSet.Project.Rows)
		{
			list.Add(row.PROJ_CHECKOUTBY);
		}
		string resUids = PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray());
		ResourceDataSet resourceDataSet = _context.Dal.Operational.Resource.ReadMinimalDataByUIDList(resUids);
		foreach (ProjectDataSet.ProjectRow row2 in projectDataSet.Project.Rows)
		{
			ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources.FindByRES_UID(row2.PROJ_CHECKOUTBY);
			string empty = string.Empty;
			string wRES_EMAIL = string.Empty;
			string rES_NAME = string.Empty;
			if (resourcesRow != null)
			{
				if (!resourcesRow.IsWRES_EMAILNull())
				{
					wRES_EMAIL = resourcesRow.WRES_EMAIL;
				}
				rES_NAME = resourcesRow.RES_NAME;
			}
			adminCheckedOutProjectsDataSet.CheckedOutProjects.AddCheckedOutProjectsRow(row2.PROJ_UID, row2.PROJ_NAME, row2.PROJ_TYPE, empty, rES_NAME, wRES_EMAIL, row2.PROJ_CHECKOUTDATE, 4);
		}
		AddProjectQueueStateToDataSet(adminCheckedOutProjectsDataSet);
		return adminCheckedOutProjectsDataSet;
	}

	private void AddProjectQueueStateToDataSet(AdminCheckedOutProjectsDataSet ds)
	{
		List<Guid> list = new List<Guid>();
		Dictionary<Guid, QueueConstants.JobState> dictionary = new Dictionary<Guid, QueueConstants.JobState>();
		QueueSystem queueSystem = new QueueSystem(_context);
		foreach (AdminCheckedOutProjectsDataSet.CheckedOutProjectsRow row in ds.CheckedOutProjects.Rows)
		{
			Guid pROJ_UID = row.PROJ_UID;
			if (!list.Contains(pROJ_UID))
			{
				list.Add(row.PROJ_UID);
			}
		}
		QueueConstants.JobState[] jobCompletionStates = new QueueConstants.JobState[13]
		{
			QueueConstants.JobState.Canceled,
			QueueConstants.JobState.CorrelationBlocked,
			QueueConstants.JobState.Failed,
			QueueConstants.JobState.FailedNotBlocking,
			QueueConstants.JobState.OnHold,
			QueueConstants.JobState.Processing,
			QueueConstants.JobState.ProcessingDeferred,
			QueueConstants.JobState.ReadyForLaunch,
			QueueConstants.JobState.ReadyForProcessing,
			QueueConstants.JobState.SendIncomplete,
			QueueConstants.JobState.Sleeping,
			QueueConstants.JobState.Success,
			QueueConstants.JobState.Unknown
		};
		QueueConstants.QueueMsgType[] messageTypes = new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.ProjectCheckIn };
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		QueueStatusDataSet queueStatusDataSet = queueSystem.ReadProjectJobStatusInternal(list.ToArray(), messageTypes, jobCompletionStates, currentDateTime - new TimeSpan(10, 0, 0), currentDateTime, -1, includeWaitTime: false, QueueConstants.SortColumn.QueueEntryTime, QueueConstants.SortOrder.Descending);
		foreach (QueueStatusDataSet.StatusRow row2 in queueStatusDataSet.Status.Rows)
		{
			if (!dictionary.ContainsKey(row2.CorrelationGUID))
			{
				dictionary.Add(row2.CorrelationGUID, (QueueConstants.JobState)row2.JobCompletionState);
			}
		}
		foreach (AdminCheckedOutProjectsDataSet.CheckedOutProjectsRow row3 in ds.CheckedOutProjects.Rows)
		{
			if (dictionary.ContainsKey(row3.PROJ_UID) && dictionary[row3.PROJ_UID] != QueueConstants.JobState.Success)
			{
				row3.QUEUE_STATUS = (int)dictionary[row3.PROJ_UID];
			}
		}
	}

	public AdminCheckedOutResourcesDataSet ReadCheckedOutEnterpriseResources()
	{
		return _context.Dal.Operational.Admin.ReadCheckedOutResources();
	}

	public AdminCheckedOutResourcePlansDataSet ReadCheckedOutEnterpriseResourcePlans()
	{
		return _context.Dal.Operational.Admin.ReadCheckedOutResourcePlans();
	}

	private string ReadFilteredData(Guid[] previouslyEnteredItems, string filter, bool resources, bool projects, bool users, bool usersAndGroups)
	{
		filter = HttpUtility.UrlDecode(filter.Trim());
		filter = PSDBUtility.EscapeWildcardChars(filter);
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		if (projects)
		{
			LoadDataTableColumnsIntoGSDict(dictionary, new Project(_context).ReadProjectsFiltered(filter).Tables[0], "PROJ_UID", "PROJ_NAME");
		}
		if (resources)
		{
			LoadDataTableColumnsIntoGSDict(dictionary, _context.Dal.Operational.Admin.ReadResourcesFiltered("%" + filter + "%").Tables[0], "RES_UID", "RES_NAME");
		}
		if (usersAndGroups || users)
		{
			DataTable dataTable = _context.Dal.Operational.Admin.ReadUsersAndGroupsFiltered("%" + filter + "%", users).Tables[0];
			PrjAdminResourceManager.LocalizeColumns(dataTable, _context, "ITEM_NAME");
			LoadDataTableColumnsIntoGSDict(dictionary, dataTable, "ITEM_UID", "ITEM_NAME");
		}
		foreach (Guid key in previouslyEnteredItems)
		{
			if (dictionary.ContainsKey(key))
			{
				dictionary.Remove(key);
			}
		}
		return EncodeDictionayToString(dictionary);
	}

	private static void LoadDataTableColumnsIntoGSDict(Dictionary<Guid, string> d, DataTable dt, string guidColName, string nameColName)
	{
		foreach (DataRow row in dt.Rows)
		{
			d[PSDataTable.GetColumnAsGuid(row, guidColName)] = PSDataTable.GetColumnAsString(row, nameColName);
		}
	}

	public string ReadFilteredProjects(Guid[] previouslyEnteredItems, string filter)
	{
		return ReadFilteredData(previouslyEnteredItems, filter, resources: false, projects: true, users: false, usersAndGroups: false);
	}

	public string ReadFilteredResources(Guid[] previouslyEnteredItems, string filter)
	{
		return ReadFilteredData(previouslyEnteredItems, filter, resources: true, projects: false, users: false, usersAndGroups: false);
	}

	public string ReadFilteredUsersAndGroups(Guid[] previouslyEnteredItems, string filter)
	{
		return ReadFilteredData(previouslyEnteredItems, filter, resources: false, projects: false, users: false, usersAndGroups: true);
	}

	public string ReadFilteredUsers(Guid[] previouslyEnteredItems, string filter)
	{
		return ReadFilteredData(previouslyEnteredItems, filter, resources: false, projects: false, users: true, usersAndGroups: false);
	}

	public static string EncodeDictionayToString(Dictionary<Guid, string> items)
	{
		string text = "<;>";
		StringBuilder stringBuilder = new StringBuilder(text);
		foreach (Guid key in items.Keys)
		{
			stringBuilder.AppendFormat("{0}{2}{1}{2}", key.ToString(string.Empty, CultureInfo.InvariantCulture), items[key].Replace(";", ";;"), text);
		}
		return stringBuilder.ToString();
	}

	public TimesheetLineClassDataSet ReadLineClasses(TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState)
	{
		TimesheetLineClassDataSet timesheetLineClassDataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Admin.ReadLineClasses((int)type, (int)classState, -1);
	}

	public TimesheetLineClassDataSet ReadLineClassesForUser(Guid resourceUid, TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState)
	{
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Read data related to line classes");
		BatchResultForQuery<TimesheetLineClassDataSet> batchResultForQuery = _context.Dal.Operational.Admin.ReadLineClasses(sqlBatchRequest, (int)type, (int)classState, -1);
		BatchResultForQuery<ResourceDataSet> batchResultForQuery2 = _context.Dal.Resource.ReadResourcesWithoutFac(sqlBatchRequest, resourceUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		BatchResultForQuery<LookupTableDataSet> batchResultForQuery3 = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(sqlBatchRequest, _context.LCID, LookupTables.DEPARTMENTS_LT_UID);
		sqlBatchRequest.ProcessRequests();
		return ReadLineClassesForUserInternal(batchResultForQuery.DataSet, batchResultForQuery2.DataSet, batchResultForQuery3.DataSet);
	}

	internal TimesheetLineClassDataSet ReadLineClassesForUserInternal(TimesheetLineClassDataSet data, ResourceDataSet resDs, LookupTableDataSet validDepartments)
	{
		HashSet<Guid> validDepartmentUids = (from row in validDepartments.LookupTableTrees.Rows.OfType<LookupTableDataSet.LookupTableTreesRow>()
			select row.LT_STRUCT_UID).ToSet();
		IDictionary<Guid, IGrouping<Guid, DataRow>> dictionary = data.Departments.BuildChainedIndex((DataRow row) => row.Field<Guid>("TS_LINE_CLASS_DEPARTMENT_UID"));
		if (dictionary.Any())
		{
			HashSet<Guid> assignedDepts = (from row in resDs.ResourceCustomFields.Rows.OfType<ResourceDataSet.ResourceCustomFieldsRow>()
				where row.MD_PROP_UID == CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID
				select row.CODE_VALUE).ToSet();
			HashSet<Guid> allowedLineUids = new HashSet<Guid>();
			HashSet<Guid> linesWithDepartments = new HashSet<Guid>();
			dictionary.Apply(delegate(KeyValuePair<Guid, IGrouping<Guid, DataRow>> departmentGroup)
			{
				departmentGroup.Value.Apply(delegate(DataRow department)
				{
					TimesheetLineClassDataSet.DepartmentsRow departmentsRow = (TimesheetLineClassDataSet.DepartmentsRow)department;
					if (validDepartmentUids.Contains(departmentsRow.TS_LINE_CLASS_DEPARTMENT_UID))
					{
						if (assignedDepts.Contains(departmentsRow.TS_LINE_CLASS_DEPARTMENT_UID))
						{
							allowedLineUids.Add(departmentsRow.TS_LINE_CLASS_UID);
						}
						linesWithDepartments.Add(departmentsRow.TS_LINE_CLASS_UID);
					}
				});
			});
			(from row in data.LineClasses.Rows.OfType<TimesheetLineClassDataSet.LineClassesRow>()
				where !allowedLineUids.Contains(row.TS_LINE_CLASS_UID) && linesWithDepartments.Contains(row.TS_LINE_CLASS_UID)
				select row).Apply(delegate(TimesheetLineClassDataSet.LineClassesRow row)
			{
				row.Delete();
			});
			data.AcceptChanges();
		}
		return data;
	}

	public TimePeriodDataSet ReadPeriods(TimesheetEnum.PeriodState p0)
	{
		TimePeriodDataSet timePeriodDataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Admin.ReadPeriods((int)p0);
	}

	public void DeleteFiscalYears(int[] fiscalYears)
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)6);
		for (int i = 0; i < fiscalYears.Length; i++)
		{
			DAL dal = _context.Dal;
			dal.Operational.Admin.DeleteFiscalPeriodObjectsByYear(fiscalYears[i]);
		}
		if (!_context.Error.HasErrors)
		{
			QueueSystem.SendFiscalPeriodDeleteMessage(_context, fiscalYears);
		}
	}

	public void PurgeTimesheetAuditLog()
	{
		PurgeAuditLogNoResult();
	}

	public TimesheetAuditExportDataSet ReadTimesheetAuditLog(DateTime auditStart, DateTime auditFinish, DateTime periodStart, DateTime periodFinish, TimesheetEnum.AuditType auditType)
	{
		DAL dal = _context.Dal;
		return dal.Operational.Timesheet.ExportTimesheetAudit(auditStart, auditFinish, periodStart, periodFinish, (int)auditType);
	}

	public void UpdateReportingPeriods(TimePeriodDataSet dsDelta, bool validationOnly)
	{
		dsDelta = (TimePeriodDataSet)dsDelta.GetChanges();
		if (dsDelta == null)
		{
			return;
		}
		ValidateUpdateReportingPeriods(dsDelta);
		NormalizePeriodDates(dsDelta.TimePeriods, "WPRD_START_DATE", "WPRD_FINISH_DATE");
		if (_context.Error.HasErrors || validationOnly)
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		ReportingPeriodPreUpdateEventArgs e = new ReportingPeriodPreUpdateEventArgs(dsDelta);
		e = serverEventManager.Admin.FireReportingPeriodUpdating(_context, e);
		if (_context.Error.HasErrors)
		{
			return;
		}
		AuditReportingPeriods(dsDelta);
		DAL dal = _context.Dal;
		_context.Dal.BeginTransaction();
		dal.Operational.Admin.UpdateTimePeriods(dsDelta);
		if (!_context.Error.HasErrors)
		{
			_context.Dal.CommitTransaction();
			if (_context.Error.HasErrors)
			{
				return;
			}
			for (int i = 0; i < dsDelta.TimePeriods.Count; i++)
			{
				if (dsDelta.TimePeriods[i].RowState == DataRowState.Added || dsDelta.TimePeriods[i].RowState == DataRowState.Modified)
				{
					QueueSystem.SendTimesheetPeriodModifyMessage(_context, dsDelta.TimePeriods[i].WPRD_UID, dsDelta.TimePeriods[i].WPRD_START_DATE, dsDelta.TimePeriods[i].WPRD_FINISH_DATE, dsDelta.TimePeriods[i].WPRD_NAME, (TimesheetEnum.PeriodState)dsDelta.TimePeriods[i].WPRD_STATE_ENUM);
				}
				else if (dsDelta.TimePeriods[i].RowState == DataRowState.Deleted)
				{
					QueueSystem.SendTimesheetPeriodDeleteMessage(_context, (Guid)dsDelta.TimePeriods[i]["WPRD_UID", DataRowVersion.Original]);
				}
				if (_context.Error.HasErrors)
				{
					break;
				}
			}
			ReportingPeriodPostUpdateEventArgs e2 = new ReportingPeriodPostUpdateEventArgs();
			serverEventManager.Admin.FireReportingPeriodUpdated(_context, e2);
		}
		else
		{
			_context.Dal.RollbackTransaction();
		}
	}

	private void AuditReportingPeriods(TimePeriodDataSet dsDelta)
	{
		IEnumerable<TimePeriodDataSet.TimePeriodsRow> source = dsDelta.TimePeriods.OfType<TimePeriodDataSet.TimePeriodsRow>();
		if (source.Any((TimePeriodDataSet.TimePeriodsRow r) => r.RowState == DataRowState.Added || r.RowState == DataRowState.Deleted || r.RowState == DataRowState.Modified))
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)24);
		}
	}

	public void ValidateUpdateReportingPeriods(TimePeriodDataSet dsDelta)
	{
		TimePeriodDataSet timePeriodDataSet = (TimePeriodDataSet)dsDelta.Copy();
		TimePeriodDataSet timePeriodDataSet2 = ReadPeriods(TimesheetEnum.PeriodState.All);
		VerifyColumnsNotNull(timePeriodDataSet.TimePeriods, new string[5] { "WPRD_UID", "WPRD_NAME", "WPRD_STATE_ENUM", "WPRD_START_DATE", "WPRD_FINISH_DATE" });
		if (_context.Error.HasErrors)
		{
			return;
		}
		VerifyColumnsUnchanged(timePeriodDataSet.TimePeriods, new string[1] { "WPRD_UID" });
		if (_context.Error.HasErrors)
		{
			return;
		}
		for (int i = 0; i < timePeriodDataSet.TimePeriods.Count; i++)
		{
			if ((timePeriodDataSet.TimePeriods.Rows[i].RowState == DataRowState.Added || timePeriodDataSet.TimePeriods.Rows[i].RowState == DataRowState.Modified) && timePeriodDataSet.TimePeriods[i].WPRD_STATE_ENUM != 0 && timePeriodDataSet.TimePeriods[i].WPRD_STATE_ENUM != 1)
			{
				_context.Error.AddRowErrorTag(880374904u, ULSCat.msoulscat_PS_Administration, timePeriodDataSet.TimePeriods[i], PSErrorID.AdminInvalidTimePeriodState, "WPRD_STATE_ENUM");
				return;
			}
			TimePeriodDataSet.TimePeriodsRow timePeriodsRow = timePeriodDataSet.TimePeriods[i];
			if (timePeriodsRow.RowState == DataRowState.Added || timePeriodsRow.RowState == DataRowState.Modified)
			{
				if (timePeriodsRow.WPRD_START_DATE < _minDate || timePeriodsRow.WPRD_START_DATE > _maxDate)
				{
					_context.Error.AddRowErrorTag(946430822u, ULSCat.msoulscat_PS_ProjectServerGeneral, timePeriodDataSet.TimePeriods[i], PSErrorID.GeneralInvalidColumnValue, "WPRD_START_DATE");
					return;
				}
				if (timePeriodsRow.WPRD_FINISH_DATE < _minDate || timePeriodsRow.WPRD_FINISH_DATE > _maxDate)
				{
					_context.Error.AddRowErrorTag(946430823u, ULSCat.msoulscat_PS_ProjectServerGeneral, timePeriodDataSet.TimePeriods[i], PSErrorID.GeneralInvalidColumnValue, "WPRD_FINISH_DATE");
					return;
				}
			}
		}
		TimePeriodDataSet.TimePeriodsDataTable timePeriodsDataTable = (TimePeriodDataSet.TimePeriodsDataTable)timePeriodDataSet.TimePeriods.GetChanges(DataRowState.Deleted | DataRowState.Modified);
		if (timePeriodsDataTable != null)
		{
			for (int i = 0; i < timePeriodsDataTable.Count; i++)
			{
				if (timePeriodsDataTable[i].RowState == DataRowState.Deleted)
				{
					DataRow dataRow = timePeriodDataSet2.TimePeriods.Rows.Find(new Guid(timePeriodsDataTable[i]["WPRD_UID", DataRowVersion.Original].ToString()));
					if (dataRow == null)
					{
						DataRow dataRow2 = timePeriodsDataTable[i];
						string text = dataRow2["WPRD_NAME", DataRowVersion.Original].ToString();
						_context.Error.AddRowErrorTag(1719021618u, ULSCat.msoulscat_PS_Administration, dataRow2, PSErrorID.TimesheetIncorrectPeriod, text);
						return;
					}
					if ((int)dataRow["TReadOnly"] != 0)
					{
						_context.Error.AddRowErrorTag(880374905u, ULSCat.msoulscat_PS_Administration, dataRow, PSErrorID.GeneralReadOnlyRow);
						return;
					}
					continue;
				}
				DataRow dataRow3 = timePeriodDataSet2.TimePeriods.Rows.Find(timePeriodsDataTable[i]["WPRD_UID"]);
				if (dataRow3 == null || (int)dataRow3["TReadOnly"] == 0)
				{
					continue;
				}
				for (int j = 0; j < timePeriodsDataTable.Columns.Count; j++)
				{
					if (timePeriodsDataTable.Columns[j].ColumnName != "WPRD_UID" && timePeriodsDataTable.Columns[j].ColumnName != "WPRD_NAME" && timePeriodsDataTable.Columns[j].ColumnName != "TReadOnly" && timePeriodsDataTable.Columns[j].ColumnName != "WPRD_STATE_ENUM" && !timePeriodsDataTable.Rows[i][j, DataRowVersion.Current].Equals(timePeriodsDataTable.Rows[i][j, DataRowVersion.Original]))
					{
						DataRow dr = timePeriodDataSet.TimePeriods.Rows.Find(timePeriodsDataTable.Rows[i]["WPRD_UID"]);
						_context.Error.AddRowErrorTag(880374906u, ULSCat.msoulscat_PS_Administration, dr, PSErrorID.GeneralReadOnlyColumn, timePeriodsDataTable.Columns[j].ColumnName);
						return;
					}
				}
			}
		}
		try
		{
			timePeriodDataSet2.Merge(timePeriodDataSet);
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(880375088u, ULSCat.msoulscat_PS_Administration, "Merge error.", PSErrorID.AdminUnableToMerge);
			return;
		}
		NormalizePeriodDates(timePeriodDataSet2.TimePeriods, "WPRD_START_DATE", "WPRD_FINISH_DATE");
		using (DataView dataView = new DataView(timePeriodDataSet2.TimePeriods, "", "WPRD_NAME", DataViewRowState.CurrentRows))
		{
			for (int i = 0; i < dataView.Count - 1; i++)
			{
				if (dataView[i]["WPRD_NAME"].ToString() == dataView[i + 1]["WPRD_NAME"].ToString())
				{
					_context.Error.SendTraceAndAddRowErrorTag(5564253u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, PSErrorID.GeneralDuplicatedNames, dataView[i + 1].Row, "Invalid timesheet period '{0}' - duplicate names are not allowed.", PIIUtility.FormatForPIIScrub(dataView[i]["WPRD_NAME"]));
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		using (DataView dataView2 = new DataView(timePeriodDataSet2.TimePeriods, "", "WPRD_START_DATE", DataViewRowState.CurrentRows))
		{
			for (int i = 0; i < dataView2.Count; i++)
			{
				if ((DateTime)dataView2[i]["WPRD_START_DATE"] > (DateTime)dataView2[i]["WPRD_FINISH_DATE"])
				{
					_context.Error.SendTraceAndAddRowErrorTag(5564254u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, PSErrorID.TimesheetIncorrectPeriod, dataView2[i].Row, "Invalid timesheet period '{0}' - start date can't come after end date.", PIIUtility.FormatForPIIScrub(dataView2[i]["WPRD_NAME"]));
				}
				else if (i != dataView2.Count - 1 && ((DateTime)dataView2[i]["WPRD_FINISH_DATE"]).AddSeconds(1.0) != (DateTime)dataView2[i + 1]["WPRD_START_DATE"])
				{
					_context.Error.SendTraceAndAddRowErrorTag(5564255u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, PSErrorID.TimesheetIncorrectPeriod, dataView2[i].Row, "Invalid timesheet period '{0}' - overlaps with timesheet period: '{1}'.", PIIUtility.FormatForPIIScrub(dataView2[i]["WPRD_NAME"]), PIIUtility.FormatForPIIScrub(dataView2[i + 1]["WPRD_NAME"]));
				}
			}
		}
		_ = _context.Error.HasErrors;
	}

	public void UpdateLineClasses(TimesheetLineClassDataSet dsDelta)
	{
		dsDelta = (TimesheetLineClassDataSet)dsDelta.GetChanges();
		if (dsDelta == null || (dsDelta != null && dsDelta.LineClasses == null))
		{
			return;
		}
		ValidateUpdateLineClasses(dsDelta);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		LineClassPreUpdateEventArgs e = new LineClassPreUpdateEventArgs(dsDelta);
		e = serverEventManager.Admin.FireLineClassUpdating(_context, e);
		if (_context.Error.HasErrors)
		{
			return;
		}
		AuditLineClasses(dsDelta);
		_context.Dal.BeginTransaction();
		_context.Dal.Operational.Admin.UpdateLineClasses(dsDelta);
		if (!_context.Error.HasErrors)
		{
			_context.Dal.CommitTransaction();
			if (_context.Error.HasErrors)
			{
				return;
			}
			for (int i = 0; i < dsDelta.LineClasses.Count; i++)
			{
				if (dsDelta.LineClasses[i].RowState == DataRowState.Added || dsDelta.LineClasses[i].RowState == DataRowState.Modified)
				{
					string classDescription = dsDelta.LineClasses[i].Field<string>("TS_LINE_CLASS_DESC");
					QueueSystem.SendTimesheetClassCreateMessage(_context, dsDelta.LineClasses[i].TS_LINE_CLASS_UID, (TimesheetEnum.LineClassType)dsDelta.LineClasses[i].TS_LINE_CLASS_TYPE, dsDelta.LineClasses[i].TS_LINE_CLASS_NAME, classDescription);
				}
				if (_context.Error.HasErrors)
				{
					break;
				}
			}
			LineClassPostUpdateEventArgs e2 = new LineClassPostUpdateEventArgs();
			serverEventManager.Admin.FireLineClassUpdated(_context, e2);
		}
		else
		{
			_context.Dal.RollbackTransaction();
		}
	}

	private void AuditLineClasses(TimesheetLineClassDataSet dsDelta)
	{
		IEnumerable<TimesheetLineClassDataSet.LineClassesRow> source = dsDelta.LineClasses.OfType<TimesheetLineClassDataSet.LineClassesRow>();
		if (source.Any((TimesheetLineClassDataSet.LineClassesRow r) => r.RowState == DataRowState.Added || r.RowState == DataRowState.Modified || r.RowState == DataRowState.Deleted))
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)9);
		}
	}

	private void ValidateUpdateLineClasses(TimesheetLineClassDataSet ds)
	{
		TimesheetLineClassDataSet timesheetLineClassDataSet = (TimesheetLineClassDataSet)ds.GetChanges(DataRowState.Deleted);
		if (timesheetLineClassDataSet != null && timesheetLineClassDataSet.LineClasses != null && timesheetLineClassDataSet.LineClasses.Count != 0)
		{
			timesheetLineClassDataSet.RejectChanges();
			_context.Error.AddRowErrorTag(880375092u, ULSCat.msoulscat_PS_Administration, timesheetLineClassDataSet.LineClasses[0], PSErrorID.GeneralReadOnlyRow);
			return;
		}
		VerifyColumnsNotNull(ds.LineClasses, new string[9] { "TS_LINE_CLASS_UID", "TS_LINE_CLASS_IS_EDITABLE", "TS_LINE_CLASS_NAME", "TS_LINE_CLASS_IS_DISABLED", "TS_LINE_CLASS_TYPE", "TS_LINE_CLASS_NEED_APPROVAL", "TS_LINE_CLASS_DESC", "TS_LINE_CLASS_ORGANIZATION", "TS_LINE_CLASS_ALWAYS_DISPLAY" });
		if (_context.Error.HasErrors)
		{
			return;
		}
		VerifyColumnsUnchanged(ds.LineClasses, new string[2] { "TS_LINE_CLASS_UID", "TS_LINE_CLASS_IS_EDITABLE" });
		if (_context.Error.HasErrors)
		{
			return;
		}
		for (int i = 0; i < ds.LineClasses.Count; i++)
		{
			if ((ds.LineClasses[i].RowState == DataRowState.Added || ds.LineClasses[i].RowState == DataRowState.Modified) && ds.LineClasses[i].TS_LINE_CLASS_TYPE != 0 && ds.LineClasses[i].TS_LINE_CLASS_TYPE != 1 && ds.LineClasses[i].TS_LINE_CLASS_TYPE != 2)
			{
				_context.Error.AddRowErrorTag(880375093u, ULSCat.msoulscat_PS_Administration, ds.LineClasses[i], PSErrorID.GeneralInvalidColumnValue, "TS_LINE_CLASS_TYPE");
				return;
			}
		}
		timesheetLineClassDataSet = (TimesheetLineClassDataSet)ds.GetChanges(DataRowState.Modified);
		if (timesheetLineClassDataSet != null && timesheetLineClassDataSet.LineClasses != null)
		{
			for (int j = 0; j < timesheetLineClassDataSet.LineClasses.Count; j++)
			{
				if (!timesheetLineClassDataSet.LineClasses[j].TS_LINE_CLASS_IS_EDITABLE)
				{
					DataRow dr = ds.LineClasses.Rows.Find(timesheetLineClassDataSet.LineClasses[j].TS_LINE_CLASS_UID);
					_context.Error.AddRowErrorTag(880375094u, ULSCat.msoulscat_PS_Administration, dr, PSErrorID.GeneralReadOnlyRow);
					return;
				}
				if ((timesheetLineClassDataSet.LineClasses[j].TS_LINE_CLASS_TYPE == 0 || (byte)timesheetLineClassDataSet.LineClasses[j]["TS_LINE_CLASS_TYPE", DataRowVersion.Original] == 0) && timesheetLineClassDataSet.LineClasses[j].TS_LINE_CLASS_TYPE != (byte)timesheetLineClassDataSet.LineClasses[j]["TS_LINE_CLASS_TYPE", DataRowVersion.Original])
				{
					DataRow dr2 = ds.LineClasses.Rows.Find(timesheetLineClassDataSet.LineClasses[j].TS_LINE_CLASS_UID);
					_context.Error.AddRowErrorTag(880375095u, ULSCat.msoulscat_PS_Administration, dr2, PSErrorID.GeneralReadOnlyColumn);
					return;
				}
			}
		}
		TimesheetLineClassDataSet timesheetLineClassDataSet2 = ReadLineClasses(TimesheetEnum.LineClassType.All, TimesheetEnum.LineClassState.All);
		try
		{
			timesheetLineClassDataSet2.Merge(ds);
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(880375096u, ULSCat.msoulscat_PS_Administration, "Merge error.", PSErrorID.AdminUnableToMerge);
			return;
		}
		DataView dataView = new DataView(timesheetLineClassDataSet2.LineClasses, "", "TS_LINE_CLASS_ORGANIZATION,TS_LINE_CLASS_NAME", DataViewRowState.CurrentRows);
		for (int k = 0; k < dataView.Count - 1; k++)
		{
			if (dataView[k]["TS_LINE_CLASS_NAME"].ToString() == dataView[k + 1]["TS_LINE_CLASS_NAME"].ToString() && dataView[k]["TS_LINE_CLASS_ORGANIZATION"].ToString() == dataView[k + 1]["TS_LINE_CLASS_ORGANIZATION"].ToString())
			{
				int num = (byte)dataView[k]["TS_LINE_CLASS_TYPE"];
				int num2 = (byte)dataView[k + 1]["TS_LINE_CLASS_TYPE"];
				if ((num == 0 && num2 == 0) || (num != 0 && num2 != 0))
				{
					_context.Error.AddRowErrorTag(880375097u, ULSCat.msoulscat_PS_Administration, dataView[k + 1].Row, PSErrorID.GeneralDuplicatedNames, dataView[k]["TS_LINE_CLASS_TYPE"].ToString());
					break;
				}
			}
		}
	}

	public TimeSheetSettingsDataSet ReadTimeSheetSettings()
	{
		string[] array = new string[20]
		{
			"WADMIN_UIDFAKE", "WADMIN_TS_IS_UNVERS_TASK_ALLOWED", "WADMIN_TS_PROJECT_MANAGER_COORDINATION", "WADMIN_TS_PROJECT_MANAGER_APPROVAL", "WADMIN_TS_IS_AUDIT_ENABLED", "WADMIN_TS_IS_FUTURE_REP_ALLOWED", "WADMIN_TS_FIXED_APPROVAL_ROUTING", "WADMIN_TS_MIN_HR_PER_TS", "WADMIN_TS_MAX_HR_PER_TS", "WADMIN_TS_MAX_HR_PER_DAY",
			"WADMIN_TS_DEF_DISPLAY_ENUM", "WADMIN_TS_DEF_ENTRY_MODE_ENUM", "WADMIN_TS_HOURS_PER_DAY", "WADMIN_TS_HOURS_PER_WEEK", "WADMIN_TS_REPORT_UNIT_ENUM", "WADMIN_TS_CREATE_MODE_ENUM", "WADMIN_TS_TIED_MODE", "WADMIN_DEFAULT_TRACKING_METHOD", "WADMIN_IS_TRACKING_METHOD_LOCKED", "WADMIN_TS_ALLOW_PROJECT_LEVEL"
		};
		WebAdminDataSet.WebAdminRow webAdminRow = ReadServerConfigSettingsRow();
		TimeSheetSettingsDataSet timeSheetSettingsDataSet = new TimeSheetSettingsDataSet();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!timeSheetSettingsDataSet.TimeSheetSettings.HasColumn(text))
			{
				timeSheetSettingsDataSet.TimeSheetSettings.Columns.Add(text, webAdminRow.Table.Columns[text].DataType);
			}
		}
		TimeSheetSettingsDataSet.TimeSheetSettingsRow timeSheetSettingsRow = timeSheetSettingsDataSet.TimeSheetSettings.NewTimeSheetSettingsRow();
		string[] array3 = array;
		foreach (string columnName in array3)
		{
			timeSheetSettingsRow[columnName] = webAdminRow[columnName];
		}
		timeSheetSettingsDataSet.TimeSheetSettings.AddTimeSheetSettingsRow(timeSheetSettingsRow);
		timeSheetSettingsDataSet.AcceptChanges();
		return timeSheetSettingsDataSet;
	}

	public void UpdateTimeSheetSettings(TimeSheetSettingsDataSet dsDelta)
	{
		if (dsDelta == null)
		{
			_context.Error.AddGeneralErrorTag(1718892400u, ULSCat.msoulscat_PS_Administration, "dsDelta", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		dsDelta = (TimeSheetSettingsDataSet)dsDelta.GetChanges();
		if (dsDelta == null)
		{
			return;
		}
		dsDelta.ValidateTimeSheetSettings(_context.Error);
		if (_context.Error.HasErrors)
		{
			return;
		}
		if (dsDelta.TimeSheetSettings.Rows.Count > 0 && !((TimeSheetSettingsDataSet.TimeSheetSettingsRow)dsDelta.TimeSheetSettings.Rows[0]).WADMIN_TS_PROJECT_MANAGER_COORDINATION)
		{
			DataSet dataSet = _context.Dal.Operational.Timesheet.ReadTSLinesToAutoApproveNonAdmin();
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				new TimeSheet(_context).ApproveProjectTimesheetLines((from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
					select dr.GetValue<Guid>("TS_LINE_UID")).ToArray(), new Guid[0], string.Empty);
			}
		}
		_context.Dal.Operational.Admin.UpdateTimesheetConfigurationSettings(dsDelta);
	}

	public TimesheetManagersDataSet ReadTimesheetManagers()
	{
		return _context.Dal.Operational.Timesheet.ReadTimesheetManagers();
	}

	public void UpdateTimesheetManagers(TimesheetManagersDataSet managers)
	{
		AuditTimesheetManagers(managers);
		managers.AcceptChanges();
		ISet<Guid> managerUids = (from row in managers.TimesheetManagers.Rows.OfType<TimesheetManagersDataSet.TimesheetManagersRow>()
			select row.RES_UID).ToSet();
		_context.Dal.Transact(delegate
		{
			_context.Dal.Operational.Timesheet.UpdateTimesheetManagers(managerUids);
		});
	}

	private void AuditTimesheetManagers(TimesheetManagersDataSet managers)
	{
		IEnumerable<TimesheetManagersDataSet.TimesheetManagersRow> source = managers.TimesheetManagers.Rows.OfType<TimesheetManagersDataSet.TimesheetManagersRow>();
		if (source.Any((TimesheetManagersDataSet.TimesheetManagersRow r) => r.RowState == DataRowState.Added || r.RowState == DataRowState.Modified || r.RowState == DataRowState.Deleted))
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)27);
		}
	}

	public UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheet(Guid[] periods)
	{
		string periodList = ListBuilder(periods);
		return ReadPeriodsWithUnsubmittedTimesheetTyped(periodList);
	}

	public virtual GanttSettingsDataSet GetGanttSettingsForGridTyped()
	{
		GanttSettingsDataSet ganttSettingsDataSet = null;
		DAL dal = _context.Dal;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime p = currentDateTime.AddDays(7.0);
		ganttSettingsDataSet = dal.Operational.Admin.GetGanttSchemeSettings(currentDateTime, p, _context.LCID);
		PrjAdminResourceManager.LocalizeColumns(ganttSettingsDataSet.GanttSettings, _context, "WGANTT_SCHEME_NAME");
		ganttSettingsDataSet.AcceptChanges();
		return ganttSettingsDataSet;
	}

	public virtual GanttSettingsDataSet GetSpecifiedGanttSettingsForGridDS(Guid GanttSchemeUID)
	{
		return _context.Dal.Operational.Admin.GetGanttSchemeSettingsForGuid(GanttSchemeUID);
	}

	public virtual GanttSchemesDataSet ReadGanttSchemes()
	{
		GanttSchemesDataSet ganttSchemesDataSet = null;
		DAL dal = _context.Dal;
		ganttSchemesDataSet = dal.Operational.Admin.GetAllGanttSchemes();
		PrjAdminResourceManager.LocalizeColumns(ganttSchemesDataSet.GanttSchemes, _context, ganttSchemesDataSet.GanttSchemes.WGANTT_SCHEME_NAMEColumn.ColumnName);
		ganttSchemesDataSet.AcceptChanges();
		return ganttSchemesDataSet;
	}

	public virtual void RenameGanttScheme(Guid GanttSchemeUID, string NewName)
	{
		_context.Dal.Operational.Admin.RenameGanttScheme(GanttSchemeUID, NewName);
	}

	public virtual int UpdateGanttSettings(GanttSettingsDataSet dsDelta)
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)207, (ProjectEntity)7);
		DAL dal = _context.Dal;
		dal.Operational.Admin.UpdateGanttSettings(dsDelta);
		return 0;
	}

	public virtual GroupSettingsDataSet GetGroupSettingsForGridTyped()
	{
		GroupSettingsDataSet groupSchemeSettings = _context.Dal.Operational.Admin.GetGroupSchemeSettings(_context.LCID);
		PrjAdminResourceManager.LocalizeColumns(groupSchemeSettings.GroupSettings, _context, groupSchemeSettings.GroupSettings.WGROUP_SCHEME_NAMEColumn.ColumnName);
		return groupSchemeSettings;
	}

	public virtual GroupSchemesDataSet ReadGroupSchemes()
	{
		GroupSchemesDataSet groupSchemesDataSet = null;
		DAL dal = _context.Dal;
		groupSchemesDataSet = dal.Operational.Admin.GetAllGroupSchemes();
		PrjAdminResourceManager.LocalizeColumns(groupSchemesDataSet.GroupSchemes, _context, groupSchemesDataSet.GroupSchemes.WGROUP_SCHEME_NAMEColumn.ColumnName);
		groupSchemesDataSet.AcceptChanges();
		return groupSchemesDataSet;
	}

	public virtual void RenameGroupScheme(Guid GroupSchemeUID, string NewName)
	{
		_context.Dal.Operational.Admin.RenameGroupScheme(GroupSchemeUID, NewName);
	}

	public virtual int UpdateGroupSettings(GroupSettingsDataSet dsDelta)
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)207, (ProjectEntity)8);
		DAL dal = _context.Dal;
		dal.Operational.Admin.UpdateGroupSettings(dsDelta);
		return 0;
	}

	[Obsolete("used only by automation infrastructure")]
	public void DeleteSharePointUser(string accountName)
	{
		if (_context.Site.UserIsSiteAdminInSystem)
		{
			_context.Site.RootWeb.SiteUsers.Remove(accountName);
		}
		else
		{
			_context.AddGeneralErrorTag(8246021u, ULSCat.msoulscat_PS_ProjectSecurity, "Access denied", PSErrorID.GeneralSecurityAccessDenied, null);
		}
	}

	public DataSet GetAllProjectsAndWorkspaces()
	{
		return GetAllProjectsWSSInfo();
	}

	internal DataSet GetAllProjectsWSSInfo()
	{
		DataSet allProjectsWSSInfo = _context.Dal.Operational.Admin.GetAllProjectsWSSInfo();
		DataSet dataSet = new DataSet();
		DataTable dataTable = dataSet.Tables.Add();
		dataTable.Columns.Add("PROJ_UID", typeof(Guid));
		dataTable.Columns.Add("PROJ_NAME", typeof(string));
		dataTable.Columns.Add("WPROJ_STS_SUBWEB_NAME", typeof(string));
		dataTable.Columns.Add("WSTS_SERVER_UID", typeof(Guid));
		dataTable.Columns.Add("WSTS_SERVER_NAME", typeof(string));
		dataTable.Columns.Add("WSTS_SERVER_WEB_PORT", typeof(int));
		dataTable.Columns.Add("WSTS_WEB_PORT_IS_SSL", typeof(byte));
		dataTable.Columns.Add("WSS_SERVER_URL", typeof(string));
		dataTable.Columns.Add("WSS_WORKSPACE_URL", typeof(string));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["PROJ_UID"] };
		foreach (DataRow row in allProjectsWSSInfo.Tables[0].Rows)
		{
			DataRow dataRow2 = dataSet.Tables[0].NewRow();
			dataRow2["PROJ_UID"] = PSDataTable.GetColumnAsGuid(row, "PROJ_UID");
			dataRow2["PROJ_NAME"] = PSDataTable.GetColumnAsString(row, "PROJ_NAME");
			dataRow2["WPROJ_STS_SUBWEB_NAME"] = PSDataTable.GetColumnAsString(row, "WPROJ_STS_SUBWEB_NAME");
			dataRow2["WSTS_SERVER_UID"] = PSDataTable.GetColumnAsGuid(row, "WSTS_SERVER_UID");
			Uri wssVirtualServerUriObjectFromWssServerUid = SharePointHelper.GetWssVirtualServerUriObjectFromWssServerUid(PSDataTable.GetColumnAsGuid(row, "WSTS_SERVER_UID"));
			if (wssVirtualServerUriObjectFromWssServerUid != null)
			{
				dataRow2["WSTS_SERVER_NAME"] = wssVirtualServerUriObjectFromWssServerUid.Host;
				dataRow2["WSTS_SERVER_WEB_PORT"] = wssVirtualServerUriObjectFromWssServerUid.Port;
				dataRow2["WSTS_WEB_PORT_IS_SSL"] = ((wssVirtualServerUriObjectFromWssServerUid.Scheme.ToUpperInvariant() == "HTTPS") ? ((byte)1) : ((byte)0));
				dataRow2["WSS_SERVER_URL"] = SharePointHelper.GetWssServerRootUrlFromUriObject(wssVirtualServerUriObjectFromWssServerUid);
				dataRow2["WSS_WORKSPACE_URL"] = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
				{
					dataRow2["WSS_SERVER_URL"],
					row["WPROJ_STS_SUBWEB_NAME"]
				});
			}
			dataSet.Tables[0].Rows.Add(dataRow2);
		}
		return dataSet;
	}

	public DataSet GetAllProjectsAndWorkspacesExtended()
	{
		return GetAllProjectsWSSInfoExtended();
	}

	private DataSet GetAllProjectsWSSInfoExtended()
	{
		DataSet allProjectsWSSInfoExtended = _context.Dal.Operational.Admin.GetAllProjectsWSSInfoExtended();
		DataSet dataSet = new DataSet();
		DataTable dataTable = dataSet.Tables.Add();
		dataTable.Columns.Add("PROJ_UID", typeof(Guid));
		dataTable.Columns.Add("PROJ_NAME", typeof(string));
		dataTable.Columns.Add("WPROJ_STS_SUBWEB_NAME", typeof(string));
		dataTable.Columns.Add("WSTS_SERVER_UID", typeof(Guid));
		dataTable.Columns.Add("WSTS_SERVER_NAME", typeof(string));
		dataTable.Columns.Add("WSTS_SERVER_WEB_PORT", typeof(int));
		dataTable.Columns.Add("WSTS_WEB_PORT_IS_SSL", typeof(byte));
		dataTable.Columns.Add("WSS_SERVER_URL", typeof(string));
		dataTable.Columns.Add("WSS_WORKSPACE_URL", typeof(string));
		dataTable.Columns.Add("EPT_UID", typeof(Guid));
		dataTable.Columns.Add("EPT_WSTS_SERVER_UID", typeof(Guid));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["PROJ_UID"] };
		foreach (DataRow row in allProjectsWSSInfoExtended.Tables[0].Rows)
		{
			DataRow dataRow2 = dataSet.Tables[0].NewRow();
			dataRow2["PROJ_UID"] = PSDataTable.GetColumnAsGuid(row, "PROJ_UID");
			dataRow2["PROJ_NAME"] = PSDataTable.GetColumnAsString(row, "PROJ_NAME");
			dataRow2["WPROJ_STS_SUBWEB_NAME"] = PSDataTable.GetColumnAsString(row, "WPROJ_STS_SUBWEB_NAME");
			dataRow2["WSTS_SERVER_UID"] = PSDataTable.GetColumnAsGuid(row, "WSTS_SERVER_UID");
			dataRow2["EPT_UID"] = PSDataTable.GetColumnAsGuid(row, "ENTERPRISE_PROJECT_TYPE_UID");
			dataRow2["EPT_WSTS_SERVER_UID"] = PSDataTable.GetColumnAsGuid(row, "EPT_WSTS_SERVER_UID");
			Uri wssVirtualServerUriObjectFromWssServerUid = SharePointHelper.GetWssVirtualServerUriObjectFromWssServerUid(PSDataTable.GetColumnAsGuid(row, "WSTS_SERVER_UID"));
			if (wssVirtualServerUriObjectFromWssServerUid != null)
			{
				dataRow2["WSTS_SERVER_NAME"] = wssVirtualServerUriObjectFromWssServerUid.Host;
				dataRow2["WSTS_SERVER_WEB_PORT"] = wssVirtualServerUriObjectFromWssServerUid.Port;
				dataRow2["WSTS_WEB_PORT_IS_SSL"] = ((wssVirtualServerUriObjectFromWssServerUid.Scheme.ToUpperInvariant() == "HTTPS") ? ((byte)1) : ((byte)0));
				dataRow2["WSS_SERVER_URL"] = SharePointHelper.GetWssServerRootUrlFromUriObject(wssVirtualServerUriObjectFromWssServerUid);
				dataRow2["WSS_WORKSPACE_URL"] = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
				{
					dataRow2["WSS_SERVER_URL"],
					row["WPROJ_STS_SUBWEB_NAME"]
				});
			}
			dataSet.Tables[0].Rows.Add(dataRow2);
		}
		return dataSet;
	}

	public Guid[] GetUsedWorkspacesIds()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		List<Guid> usedWorkspaces = new List<Guid>();
		DataSet dsProjSites = _context.Dal.Operational.Admin.GetAllProjectsWSSInfo();
		dsProjSites.Tables[0].DefaultView.Sort = "PROJ_UID";
		usedWorkspaces.Add(_context.ContextInfo.PWAWebId);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_014b: Expected O, but got Unknown
			SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
			SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
			try
			{
				foreach (SPWeb item in val.SafeEnumerateWebs())
				{
					try
					{
						Project.GetMatchingProjectDataForWorkspace(_context.Site.ID, item, out var projUidForWeb, out var pwaUrlForWeb);
						if (projUidForWeb != Guid.Empty)
						{
							DataRowView[] array = dsProjSites.Tables[0].DefaultView.FindRows(projUidForWeb);
							if (array != null && array.Length > 0)
							{
								Guid? guid = array[0].Row.Field<Guid?>("WSTS_SERVER_UID");
								if (guid.HasValue)
								{
									Uri wssVirtualServerUriObjectFromWssServerUid = sharePointWrapper.GetWssVirtualServerUriObjectFromWssServerUid(guid.Value);
									string spWebUrl = SPUtility.ConcatUrls(SharePointHelper.GetWssServerRootUrlFromUriObject(wssVirtualServerUriObjectFromWssServerUid), array[0].Row.Field<string>("WPROJ_STS_SUBWEB_NAME") ?? "");
									if (Project.IsWebStillValidWorkspace(_context, item, projUidForWeb, pwaUrlForWeb, spWebUrl))
									{
										usedWorkspaces.Add(item.ID);
									}
								}
							}
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(4580942u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Error validating web {0} with error {1}", PIIUtility.FormatForPIIScrub(item.Name), ex2);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return usedWorkspaces.ToArray();
	}

	public virtual WssServersDataSet ReadWssServerInfo()
	{
		ULS.SendTraceTag(1880724u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Entering PSI method.");
		PsiServiceApplication sharedApplication = _context.SharedApplication;
		if ((SPPersistedObject)(object)sharedApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1880725u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: PsiServiceApplication is null");
			return null;
		}
		WssServersDataSet wssServersDataSet = new WssServersDataSet();
		WssSettingsDataSet wssSettingsDataSet = ReadWssSettings();
		WssSettingsDataSet.WssAdminRow wssAdminRow = null;
		if (wssSettingsDataSet != null && wssSettingsDataSet.WssAdmin.Count > 0)
		{
			wssAdminRow = wssSettingsDataSet.WssAdmin[0];
		}
		if (wssAdminRow != null && System.Convert.ToBoolean(wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION, CultureInfo.InvariantCulture))
		{
			ULS.SendTraceTag(1974295u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Restrict Workspace Creation");
			AddDefaultSiteCollectionUrl(wssServersDataSet, wssAdminRow);
		}
		else
		{
			ULS.SendTraceTag(1974297u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Not Restricted Workspace Creation");
			if (_context.Site.SiteSubscription != null)
			{
				ULS.SendTraceTag(1974298u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Using subscriptions info");
				try
				{
					foreach (SPSite item in _context.Site.SiteSubscription.SafeEnumerateSites())
					{
						if (SPSite.ValidateDomainCompatibility(_context.Site.Url, item.Url))
						{
							AddWssServersRow(wssServersDataSet, item.ID, new Uri(item.Url));
							ULS.SendTraceTag(1974299u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Returning Site ID = '{0}', Site Url = '{1}'", item.ID, item.Url);
						}
					}
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(7346310u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "InvalidOperationException calling SafeEnumerateSites due to non-elevated credentials.");
					AddDefaultSiteCollectionUrl(wssServersDataSet, wssAdminRow);
				}
			}
			else
			{
				ULS.SendTraceTag(1974300u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Looking for all SPSites");
				foreach (SPWebApplication item2 in sharedApplication.GetWebApplicationsWithFullControl())
				{
					try
					{
						foreach (SPSite item3 in item2.SafeEnumerateSites())
						{
							if (SPSite.ValidateDomainCompatibility(_context.Site, item3))
							{
								AddWssServersRow(wssServersDataSet, item3.ID, new Uri(item3.Url));
								ULS.SendTraceTag(1880726u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Returning Site ID = '{0}', Site Url = '{1}'", item3.ID, item3.Url);
							}
						}
					}
					catch (InvalidOperationException)
					{
						ULS.SendTraceTag(7346311u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "InvalidOperationException calling SafeEnumerateSites due to non-elevated credentials.");
						AddDefaultSiteCollectionUrl(wssServersDataSet, wssAdminRow);
					}
				}
			}
		}
		if (wssServersDataSet.WssServers.Count == 0 && wssAdminRow != null)
		{
			AddDefaultSiteCollectionUrl(wssServersDataSet, wssAdminRow);
		}
		return wssServersDataSet;
	}

	private void AddDefaultSiteCollectionUrl(WssServersDataSet data, WssSettingsDataSet.WssAdminRow rowAdmin)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = new SPSite(rowAdmin.WADMIN_CURRENT_STS_SERVER_UID);
		try
		{
			string text = SPUtility.ConcatUrls(val.Url, rowAdmin.WADMIN_DEFAULT_SITE_COLLECTION);
			AddWssServersRow(data, val.ID, new Uri(text));
			ULS.SendTraceTag(1974296u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssServerInfo: Returning Site ID = '{0}', Site Url = '{1}'", val.ID, text);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddWssServersRow(WssServersDataSet data, Guid siteId, Uri vServerUri)
	{
		string serverUrl = SharePointHelper.GetWssServerRootUrlFromUriObject(vServerUri);
		bool flag = data.WssServers.Rows.OfType<WssServersDataSet.WssServersRow>().Any((WssServersDataSet.WssServersRow row) => string.Compare(row.WSS_SERVER_URL, serverUrl, StringComparison.OrdinalIgnoreCase) == 0);
		if (data.WssServers.FindByWSTS_SERVER_UID(siteId) == null && !flag)
		{
			WssServersDataSet.WssServersRow wssServersRow = data.WssServers.NewWssServersRow();
			wssServersRow.WSTS_SERVER_UID = siteId;
			wssServersRow.WSS_SERVER_URL = serverUrl;
			wssServersRow.WSTS_SERVER_NAME = vServerUri.Host;
			wssServersRow.WSTS_SERVER_WEB_PORT = vServerUri.Port;
			wssServersRow.WSTS_WEB_PORT_IS_SSL = ((vServerUri.Scheme.ToUpperInvariant() == "HTTPS") ? ((byte)1) : ((byte)0));
			wssServersRow.WSTS_ADMIN_SERVER_NAME = string.Empty;
			wssServersRow.WSTS_SERVER_ADMIN_PORT = 0;
			wssServersRow.WSTS_ADMIN_PORT_IS_SSL = 0;
			wssServersRow.WSTS_EXTRANET_SERVER_NAME = string.Empty;
			wssServersRow.WSTS_MANAGED_PATH = string.Empty;
			wssServersRow.WSTS_NETBIOS_SERVER_NAME = string.Empty;
			data.WssServers.AddWssServersRow(wssServersRow);
		}
	}

	public virtual WssSettingsDataSet ReadWssSettings()
	{
		WebAdminDataSet.WebAdminRow webAdminRow = ReadServerConfigSettingsRow();
		WssSettingsDataSet wssSettingsDataSet = new WssSettingsDataSet();
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin.NewWssAdminRow();
		wssAdminRow["WADMIN_UIDFAKE"] = webAdminRow["WADMIN_UIDFAKE"];
		wssAdminRow["WADMIN_CURRENT_STS_SERVER_UID"] = webAdminRow.Field<Guid?>("WADMIN_CURRENT_STS_SERVER_UID") ?? Guid.Empty;
		wssAdminRow["WADMIN_DEFAULT_SITE_COLLECTION"] = webAdminRow["WADMIN_DEFAULT_SITE_COLLECTION"];
		wssAdminRow["WADMIN_WSS_RESTRICT_WORKSPACE_CREATION"] = (webAdminRow.Field<bool>("WADMIN_WSS_RESTRICT_WORKSPACE_CREATION") ? 1 : 0);
		wssAdminRow["WADMIN_STS_TEMPLATE_ID"] = webAdminRow.Field<string>("WADMIN_STS_TEMPLATE_ID") ?? string.Empty;
		wssAdminRow["WADMIN_STS_TEMPLATE_LCID"] = webAdminRow.Field<int?>("WADMIN_STS_TEMPLATE_LCID") ?? 0;
		wssAdminRow["WADMIN_AUTO_CREATE_SUBWEBS"] = webAdminRow["WADMIN_AUTO_CREATE_SUBWEBS"];
		wssAdminRow["WADMIN_AUTO_ADD_USER_TO_SUBWEB"] = webAdminRow["WADMIN_AUTO_ADD_USER_TO_SUBWEB"];
		wssAdminRow["WADMIN_WSS_PWA_ADMIN_ROLE_ID"] = webAdminRow["WADMIN_WSS_PWA_ADMIN_ROLE_ID"];
		wssAdminRow["WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID"] = webAdminRow["WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID"];
		wssAdminRow["WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID"] = webAdminRow["WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID"];
		wssAdminRow["WADMIN_WSS_PWA_READER_ROLE_ID"] = webAdminRow["WADMIN_WSS_PWA_READER_ROLE_ID"];
		wssAdminRow["WADMIN_USER_SYNC_SETTING"] = (int)webAdminRow.Field<short>("WADMIN_USER_SYNC_SETTING");
		wssSettingsDataSet.WssAdmin.AddWssAdminRow(wssAdminRow);
		wssSettingsDataSet.AcceptChanges();
		return wssSettingsDataSet;
	}

	public WssSettingsDataSet ReadWssSettingsWinProj()
	{
		WssSettingsDataSet wssSettingsDataSet = ReadWssSettings();
		_context.Error.SendTraceTag(22378586u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ReadWssSettingsWinProj: Attempting to get correct settings for WinProj");
		byte defaultEPTAutoCreateField = _context.Dal.Operational.Workflow.GetDefaultEPTAutoCreateField();
		_context.Error.SendTraceTag(22378587u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ReadWssSettingsWinProj: Replacing value [{0}] with [{1}]", wssSettingsDataSet.WssAdmin[0]["WADMIN_AUTO_CREATE_SUBWEBS"], defaultEPTAutoCreateField);
		wssSettingsDataSet.WssAdmin[0]["WADMIN_AUTO_CREATE_SUBWEBS"] = defaultEPTAutoCreateField;
		return wssSettingsDataSet;
	}

	public WssSettingsDataSet ReadWssSettingsWinProj(Guid projUid)
	{
		WssSettingsDataSet wssSettingsDataSet = ReadWssSettings();
		_context.Error.SendTraceTag(22675872u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ReadWssSettingsWinProj: Attempting to get correct settings for WinProj");
		Guid empty = Guid.Empty;
		try
		{
			empty = _context.Dal.Project.GetEptFromProject(projUid);
		}
		catch (InvalidCastException)
		{
			_context.Error.SendTraceTag(22675873u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ReadWssSettingsWinProj: Invalid projUid {0} or project is not associated with EPT, yet. Falling back to default EPT setting.", projUid);
			try
			{
				WorkflowDataSet.EnterpriseProjectTypeRow defaultEPT = Project.GetDefaultEPT(_context);
				empty = defaultEPT.ENTERPRISE_PROJECT_TYPE_UID;
			}
			catch (Exception ex2)
			{
				_context.Error.SendTraceTag(24438665u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "ReadWssSettingsWinProj: Failed to read default EPT. Falling back to global settings. Exception: {0}", ex2);
				return wssSettingsDataSet;
			}
		}
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectType(empty, string.Empty);
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = ((workflowDataSet.EnterpriseProjectType.Count > 0) ? workflowDataSet.EnterpriseProjectType[0] : null);
		if (enterpriseProjectTypeRow != null)
		{
			_context.Error.SendTraceTag(22675874u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ReadWssSettingsWinProj: Replacing global values with values from EPT [{0}]", empty);
			wssSettingsDataSet.WssAdmin[0]["WADMIN_AUTO_CREATE_SUBWEBS"] = enterpriseProjectTypeRow.AUTO_CREATE_SUBWEBS;
			wssSettingsDataSet.WssAdmin[0]["WADMIN_CURRENT_STS_SERVER_UID"] = enterpriseProjectTypeRow.WSTS_SERVER_UID;
			wssSettingsDataSet.WssAdmin[0]["WADMIN_DEFAULT_SITE_COLLECTION"] = enterpriseProjectTypeRow.WSS_SERVER_URL;
		}
		else
		{
			_context.Error.SendTraceTag(22675875u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "ReadWssSettingsWinProj: Could not find EPT [{0}] for project [{1}]", empty, projUid);
		}
		return wssSettingsDataSet;
	}

	public virtual DataSet ReadWssInstalledLanguagesAndWebTempalates()
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		DataSet dataSet = new DataSet("WebTemplateInfo");
		DataTable languagesTable = new DataTable("Languages");
		languagesTable.Columns.Add("LanguageId", typeof(int));
		languagesTable.Columns.Add("LanguageName", typeof(string));
		dataSet.Tables.Add(languagesTable);
		DataTable webTemplatesTable = new DataTable("WebTemplates");
		webTemplatesTable.Columns.Add("LanguageId", typeof(int));
		webTemplatesTable.Columns.Add("TemplateName", typeof(string));
		webTemplatesTable.Columns.Add("TemplateTitle", typeof(string));
		webTemplatesTable.Columns.Add("TemplateId", typeof(int));
		dataSet.Tables.Add(webTemplatesTable);
		string url = string.Empty;
		WssSettingsDataSet wssSettingsDataSet = ReadWssSettings();
		if (wssSettingsDataSet != null)
		{
			url = SharePointHelper.GetWssCurrentPWARootUrl(wssSettingsDataSet.WssAdmin[0]);
		}
		if (url.Length < 1)
		{
			_context.Error.SendTraceTag(1717645413u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "ReadWssInstalledLanguagesAndWebTempalates: Cannot obtain the PWA web url");
			return dataSet;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_00b1: Expected O, but got Unknown
			//IL_01e9: Expected O, but got Unknown
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Expected O, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected O, but got Unknown
			SPSite val = new SPSite(url);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					SPRegionalSettings val3 = new SPRegionalSettings(val2);
					SPLanguageCollection installedLanguages = val3.InstalledLanguages;
					DataRow dataRow = null;
					foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
					{
						SPLanguage val4 = item;
						dataRow = languagesTable.NewRow();
						dataRow["LanguageId"] = val4.LCID;
						dataRow["LanguageName"] = val4.DisplayName;
						languagesTable.Rows.Add(dataRow);
						SPWebTemplateCollection val5 = null;
						SPWebTemplateCollection val6 = null;
						try
						{
							val5 = val.GetWebTemplates((uint)val4.LCID);
							val6 = val.GetCustomWebTemplates((uint)val4.LCID);
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							if (-2130247159 != ex2.ErrorCode)
							{
								throw;
							}
							_context.Error.SendTraceTag(959656035u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ReadWssInstalledLanguagesAndWebTempalates: GetWebTemplates call failed for language {0} (LCID - {1}) with error code {2}", val4.DisplayName, val4.LCID, ex2);
							continue;
						}
						HashSet<int> hashSet = new HashSet<int>();
						foreach (SPWebTemplate item2 in (SPBaseCollection)val5)
						{
							SPWebTemplate val7 = item2;
							if (val7.IsCustomTemplate || (val7.ID != 6215 && val7.ID >= 6000 && val7.ID <= 6220))
							{
								AddRowToWebTemplatesTable(webTemplatesTable, val4, val7);
								hashSet.Add(val7.ID);
							}
						}
						foreach (SPWebTemplate item3 in (SPBaseCollection)val6)
						{
							SPWebTemplate val8 = item3;
							try
							{
								if (!hashSet.Contains(val8.ID))
								{
									AddRowToWebTemplatesTable(webTemplatesTable, val4, val8);
								}
							}
							catch (SPException ex3)
							{
								SPException ex4 = ex3;
								_context.Error.SendTraceTag(2368463u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ReadWssInstalledLanguagesAndWebTempalates: Adding Custom Web Templates to WebTemplatesTable failed for language {0} (LCID - {1}) with error code {2}", val4.DisplayName, val4.LCID, ex4);
							}
						}
					}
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
		return dataSet;
	}

	private static void AddRowToWebTemplatesTable(DataTable webTemplatesTable, SPLanguage language, SPWebTemplate webTemplate)
	{
		DataRow dataRow = null;
		dataRow = webTemplatesTable.NewRow();
		dataRow["LanguageId"] = language.LCID;
		dataRow["TemplateName"] = webTemplate.Name;
		dataRow["TemplateTitle"] = webTemplate.Title;
		dataRow["TemplateId"] = webTemplate.ID;
		webTemplatesTable.Rows.Add(dataRow);
	}

	internal bool ValidateUpdateWssSettingsArguments(WssSettingsDataSet newSettings, WssSettingsDataSet currentSettings, ISharePointWrapper spHelper, string webUrl)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		if (newSettings == null)
		{
			_context.Error.AddGeneralErrorTag(1681221481u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Parameter cannot be null", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (newSettings.WssAdmin == null || newSettings.WssAdmin.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1681221482u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Parameter cannot be empty", PSErrorID.GeneralDataTableCannotBeEmpty);
			return false;
		}
		string refSPWebName = string.Empty;
		string refNormalizedUrl = string.Empty;
		if (spHelper.CheckSPWebUrl(webUrl, checkSPWebPresence: false, comingFromPwa: true, ref refSPWebName, ref refNormalizedUrl) != 0)
		{
			_context.Error.SendTraceTag(947090787u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "UpdateWssSettings: failed at CheckProjectWorkspaceAndPath(). Url {0} is does not seem to be valid", webUrl);
			return false;
		}
		if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			bool badSiteCollection = false;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Expected O, but got Unknown
				SPSite val = new SPSite(webUrl);
				try
				{
					if (val.ID != _context.Site.ID)
					{
						badSiteCollection = true;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			if (badSiteCollection)
			{
				_context.Error.AddGeneralErrorTag(1958928u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "The specified workspace url is not in the site collection associated with this instance of project server.  This is required by the current permission mode.", PSErrorID.WSSWorkspaceUrlIsNotUnderPrimaryCollection, webUrl);
				return false;
			}
			if (newSettings.WssAdmin[0].WADMIN_WSS_RESTRICT_WORKSPACE_CREATION != 1)
			{
				_context.Error.AddGeneralErrorTag(1958929u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Workspaces must be restriced to the default site collection in the current permission mode.", PSErrorID.WSSWorkspacesMustBeRestrictedToDefaultCollection, webUrl);
				return false;
			}
		}
		return true;
	}

	public virtual void UpdateWssSettings(WssSettingsDataSet wssSettingsDataSet)
	{
		DAL dal = _context.Dal;
		WssSettingsDataSet currentSettings = ReadWssSettings();
		ProjectSiteAdminSettings projectSiteAdminSettings = new ProjectSiteAdminSettings(wssSettingsDataSet.WssAdmin[0]);
		string wssCurrentPWARootUrl = SharePointHelper.GetWssCurrentPWARootUrl(projectSiteAdminSettings.WssAdminRow);
		if (ValidateUpdateWssSettingsArguments(wssSettingsDataSet, currentSettings, SharePointHelper, wssCurrentPWARootUrl))
		{
			if (!SharePointHelper.EnsureWebTemplateLCID(wssCurrentPWARootUrl, projectSiteAdminSettings.SPTemplateLCID))
			{
				projectSiteAdminSettings.SPTemplateLCID = SharePointHelper.GetFirstAvailableLCIDForWeb(wssCurrentPWARootUrl);
			}
			if (!SharePointHelper.EnsureWebTemplate(wssCurrentPWARootUrl, projectSiteAdminSettings.SPTemplateLCID, projectSiteAdminSettings.SPTemplateName))
			{
				projectSiteAdminSettings.SPTemplateName = SharePointHelper.GetFirstAvailableTemplateForWeb(wssCurrentPWARootUrl, projectSiteAdminSettings.SPTemplateLCID);
			}
			dal.Operational.Admin.UpdateWSSSettingsDataSetToDatabase(projectSiteAdminSettings.WssSettingsDataSet);
			_context.Error.SendTraceTag(947090788u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "UpdateWssSettings: successfully updated workspace provisioning settings. Current PWA site collection UID is {0}, virtual server url - {1}, default site collection - {2}", projectSiteAdminSettings.PWASiteCollectionUID, wssCurrentPWARootUrl, PIIUtility.FormatForPIIScrub(projectSiteAdminSettings.PWARootWebServerRelativeURL));
		}
	}

	public virtual ProjectWSSInfoDataSet ReadWssData(Guid projectUID)
	{
		return ReadWssData(new HashSet<Guid> { projectUID });
	}

	public ProjectWSSInfoDataSet ReadWssData(ISet<Guid> projectUIDs)
	{
		ProjectWSSInfoDataSet projectWSSInfoDataSet = new ProjectWSSInfoDataSet();
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.LogOn,
			PSSecurityGlobalPermission.ManageWindowsSharePointServices
		}))
		{
			_context.Error.AddGeneralErrorTag(929523811u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to read Wss data", PSErrorID.GeneralSecurityAccessDenied);
			return projectWSSInfoDataSet;
		}
		if (!TryGetWssInfoFromProjectUids(projectUIDs, out var projectDataSet))
		{
			_context.Error.SendTraceTag(8196178u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ReadWssData: Failed to get WSS info for passed in project uids or the data is empty");
			return projectWSSInfoDataSet;
		}
		foreach (DataRow row in projectDataSet.Tables[0].Rows)
		{
			ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = projectWSSInfoDataSet.ProjWssInfo.NewProjWssInfoRow();
			projWssInfoRow.PROJECT_UID = row.Field<Guid>("PROJ_UID");
			projWssInfoRow.PROJECT_NAME = row.Field<string>("PROJ_NAME");
			projWssInfoRow.WSS_SERVER_UID = row.Field<Guid?>("WSTS_SERVER_UID") ?? Guid.Empty;
			projWssInfoRow.PROJECT_WORKSPACE_NAME = row.Field<string>("WPROJ_STS_SUBWEB_NAME");
			if (projWssInfoRow.WSS_SERVER_UID == Guid.Empty || projWssInfoRow.PROJECT_WORKSPACE_NAME.Length == 0)
			{
				_context.Error.SendTraceTag(947090790u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ReadWssData: Wss info for project {0} is empty", projWssInfoRow.PROJECT_UID);
				continue;
			}
			projWssInfoRow.PROJECT_WORKSPACE_VSERVER_URL = SharePointHelper.GetWssServerRootUrlFromWssServerUid(projWssInfoRow.WSS_SERVER_UID);
			projWssInfoRow.PROJECT_WORKSPACE_URL = SPUrlUtility.CombineUrl(projWssInfoRow.PROJECT_WORKSPACE_VSERVER_URL, projWssInfoRow.PROJECT_WORKSPACE_NAME);
			projWssInfoRow.PROJECT_ISSUES_URL = SPUrlUtility.CombineUrl(projWssInfoRow.PROJECT_WORKSPACE_URL, "/Lists/Issues/AllItems.aspx");
			projWssInfoRow.PROJECT_RISKS_URL = SPUrlUtility.CombineUrl(projWssInfoRow.PROJECT_WORKSPACE_URL, "/Lists/Risks/AllItems.aspx");
			projWssInfoRow.PROJECT_COMMITMENTS_URL = SPUrlUtility.CombineUrl(projWssInfoRow.PROJECT_WORKSPACE_URL, "/Lists/Deliverables/AllItems.aspx");
			projWssInfoRow.PROJECT_DOCUMENTS_URL = projWssInfoRow.PROJECT_WORKSPACE_URL;
			projWssInfoRow.WSS_PWA_ADMIN_ROLE_ID = row.Field<int?>("WSS_PWA_ADMIN_ROLE_ID") ?? 0;
			projWssInfoRow.WSS_PWA_PROJECT_MANAGER_ROLE_ID = row.Field<int?>("WSS_PWA_PROJECT_MANAGER_ROLE_ID") ?? 0;
			projWssInfoRow.WSS_PWA_TEAM_MEMBER_ROLE_ID = row.Field<int?>("WSS_PWA_TEAM_MEMBER_ROLE_ID") ?? 0;
			projWssInfoRow.WSS_PWA_READER_ROLE_ID = row.Field<int?>("WSS_PWA_READER_ROLE_ID") ?? 0;
			projectWSSInfoDataSet.ProjWssInfo.AddProjWssInfoRow(projWssInfoRow);
		}
		return projectWSSInfoDataSet;
	}

	public virtual string[] GetWSSVServerURLs()
	{
		WssServersDataSet wssServersDataSet = ReadWssServerInfo();
		string[] array = new string[wssServersDataSet.WssServers.Rows.Count];
		int num = 0;
		foreach (WssServersDataSet.WssServersRow wssServer in wssServersDataSet.WssServers)
		{
			array[num] = wssServer.WSS_SERVER_URL;
			num++;
		}
		return array;
	}

	public virtual string GetWSSVServerURL(Guid wssServerUID)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		ULS.SendTraceTag(1880727u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "GetWSSVServerURL: Entering PSI method. wssServerUID = {0}", wssServerUID);
		try
		{
			SPSite val = new SPSite(wssServerUID);
			try
			{
				string wssServerRootUrlFromUriObject = SharePointHelper.GetWssServerRootUrlFromUriObject(new Uri(val.Url));
				ULS.SendTraceTag(1880728u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "GetWSSVServerURL: WSS Server Url found = {0}", wssServerRootUrlFromUriObject);
				return wssServerRootUrlFromUriObject;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1880729u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "GetWSSVServerURL: WSS Server Url Not Found");
			return null;
		}
	}

	public virtual bool WSSWebExists(string wssWebFullUrl)
	{
		return SharePointHelper.WSSWebExists(wssWebFullUrl);
	}

	public virtual int ValidateProjectWorkspacePath(string wssWebUrl)
	{
		string refSPWebName = string.Empty;
		string refNormalizedUrl = string.Empty;
		return SharePointHelper.CheckSPWebUrl(wssWebUrl, checkSPWebPresence: true, comingFromPwa: false, ref refSPWebName, ref refNormalizedUrl);
	}

	public string ReadProjectSiteLocation()
	{
		WssSettingsDataSet wssSettingsDataSet = ReadWssSettings();
		if (wssSettingsDataSet == null || wssSettingsDataSet.WssAdmin.Rows.Count == 0)
		{
			return null;
		}
		string text = SharePointHelper.GetWssCurrentPWARootUrl(wssSettingsDataSet.WssAdmin[0]);
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		return text;
	}

	public virtual void CreateWssSite(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName)
	{
		ULS.SendTraceTag(946105190u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateWssSite: Entering PSI method. Project Uid = {0}", projectUID);
		Guid[] globalPermissionUids = new Guid[2]
		{
			PSSecurityGlobalPermission.ManageWindowsSharePointServices,
			PSSecurityGlobalPermission.NewProject
		};
		if (!_context.Security.AccessCheckGlobalAnyOf(globalPermissionUids) && !_context.Security.AccessCheckProject(PSSecurityCategoryPermission.PublishProject, projectUID))
		{
			_context.Error.AddGeneralErrorTag(1872340u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Cannot create a project workspace", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		serverEventManager.WssInterop.FireWssWorkspaceCreating(_context, new WssWorkspaceCreatingEventArgs(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName));
		AdminProjectSiteAllocator adminProjectSiteAllocator = new AdminProjectSiteAllocator(_context);
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)194, (ProjectEntity)13);
		adminProjectSiteAllocator.CreateProjectSite(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName);
	}

	public virtual void CreateWssSite2(Guid projectUID, string siteName)
	{
		ULS.SendTraceTag(7197640u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateWssSite2: Entering PSI method. Project Uid = {0} and Project Site Name = {1}", projectUID, PIIUtility.FormatForPIIScrub(siteName));
		WssSettingsDataSet wssSettingsDataSet = ReadWssSettings();
		string wSSVServerURL = GetWSSVServerURL(wssSettingsDataSet.WssAdmin[0].WADMIN_CURRENT_STS_SERVER_UID);
		string text = wSSVServerURL;
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypesByProjectUIDList(new HashSet<Guid> { projectUID }, "");
		if (workflowDataSet.EnterpriseProjectType.Rows.Count > 0)
		{
			wSSVServerURL = GetWSSVServerURL(workflowDataSet.EnterpriseProjectType[0].WSTS_SERVER_UID);
			text = SPUtility.ConcatUrls(wSSVServerURL, workflowDataSet.EnterpriseProjectType[0].WSS_SERVER_URL);
		}
		else
		{
			WorkflowDataSet.EnterpriseProjectTypeRow defaultEPT = Project.GetDefaultEPT(_context);
			if (defaultEPT != null)
			{
				text = defaultEPT.WSS_SERVER_URL;
				ULS.SendTraceTag(25817755u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "CreateWssSite2: Project Uid = {0} is not associated with an EPT. Attempting to create site = {1} based on the site collection specified in the default EPT", projectUID, text);
			}
			else if (!wssSettingsDataSet.WssAdmin[0].IsWADMIN_DEFAULT_SITE_COLLECTIONNull())
			{
				text = SPUtility.ConcatUrls(wSSVServerURL, wssSettingsDataSet.WssAdmin[0].WADMIN_DEFAULT_SITE_COLLECTION);
				ULS.SendTraceTag(25817756u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "CreateWssSite2: Project Uid = {0} is not associated with an EPT and default EPT is not specified. Attempting to create site = {1} based on default site collection", projectUID, text);
			}
			else
			{
				ULS.SendTraceTag(25817757u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "CreateWssSite2: Project Uid = {0} is not associated with an EPT; and default EPT is not specified; and default site collection is not specified. Attempting to create site = {1} based on server URL", projectUID, text);
			}
		}
		Guid wssServerUid = GetWssServerUid(text);
		string text2 = SPUtility.ConcatUrls(text, siteName.TrimStart('_'));
		ULS.SendTraceTag(7197641u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateWssSite2: Project Site will be created at the following URL: {0}", text2);
		CreateWssSite(projectUID, wssServerUid, text2, 0, string.Empty);
	}

	protected Guid GetWssServerUid(string siteUrl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		Guid empty = Guid.Empty;
		SPSite val = new SPSite(siteUrl);
		try
		{
			return val.ID;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void DeleteWSSSite(Guid projectUID)
	{
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		_context.Error.SendTraceTag(947090803u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteWSSSite: Project Uid = {0}", projectUID);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		WssWorkspaceAddressDeletingEventArgs e = serverEventManager.Project.FireWssWorkspaceAddressDeleting(_context, new WssWorkspaceAddressDeletingEventArgs(projectUID));
		if ((e != null && e.Cancel) || _context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(2405772u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Leaving DeleteWSSSite");
			return;
		}
		if (!TryGetWssInfoFromProjectUid(projectUID, out var _))
		{
			_context.Error.AddGeneralErrorTag(946105205u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid Project UID was passed in", PSErrorID.WSSInvalidProjectUID, projectUID);
			return;
		}
		string wssFullUrl = string.Empty;
		bool webWasDeleted = false;
		if (!TryGetServerRootURL(projectUID, out var wssServerRootUrl, out var webName))
		{
			_context.Error.AddGeneralErrorTag(598553u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "wss server root url or server relative workspace name null or empty", PSErrorID.WSSWebDoesNotExist, projectUID, wssFullUrl);
			return;
		}
		try
		{
			wssFullUrl = new Uri(wssServerRootUrl + "/" + webName).ToString();
		}
		catch (UriFormatException)
		{
			_context.Error.AddGeneralErrorTag(929523831u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web url not correct", PSErrorID.WSSWebDoesNotExist, projectUID, wssFullUrl);
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (SharePointHelper.WSSWebExists(wssFullUrl))
			{
				SPSite val = new SPSite(wssFullUrl);
				try
				{
					if (string.Compare(val.Url, wssFullUrl, StringComparison.OrdinalIgnoreCase) == 0)
					{
						_context.Error.AddGeneralErrorTag(947350069u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Cannot delete a site collection. The site collection must be deleted from SharePoint Central Administration.", PSErrorID.WSSCannotDeleteSiteCollection, projectUID, wssFullUrl);
						return;
					}
					string text = wssFullUrl.Substring(val.Url.Length + 1);
					SPWeb val2 = val.OpenWeb(text);
					try
					{
						if (((SPBaseCollection)val2.Webs).Count > 0)
						{
							_context.Error.AddGeneralErrorTag(929523832u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "An attempt to delete {0} failed because that site has children. Delete the child sites from this site and try again.", PSErrorID.WSSSPWebHasChildren, wssFullUrl);
							return;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					SPWeb val3 = val.OpenWeb();
					try
					{
						string text2 = val3.AllProperties["MSPWAPROJUID"] as string;
						if (text2 == null)
						{
							text2 = string.Empty;
						}
						Guid guid;
						try
						{
							guid = new Guid(text2);
						}
						catch (FormatException)
						{
							guid = Guid.Empty;
						}
						if (Project.IsProjectSite(val3) && guid.Equals(projectUID))
						{
							try
							{
								AuditLogger.LogAudit(_context, (SharePointAuditOperation)194, (ProjectEntity)13);
								val.AllWebs.Delete(text);
							}
							catch (FileNotFoundException)
							{
								_context.Error.SendTraceTag(959656037u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteWSSSite: Failed to delete the Wss workspace for project {0}", projectUID);
							}
							webWasDeleted = true;
							_context.Error.SendTraceTag(959656038u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteWSSSite: The project workspace at {0} was deleted. It was related to Project {1} on PWA site {2}.", val.Url, projectUID, PIIUtility.FormatForPIIScrub(text));
						}
						else
						{
							_context.Error.SendTraceTag(959656039u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteWSSSite: Suspicious activity detected. The project workspace at {0} is not related to project {1} on PWA site {2}.", val.Url, projectUID, PIIUtility.FormatForPIIScrub(text));
						}
						return;
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			webWasDeleted = true;
		});
		if (!_context.Error.HasErrors && webWasDeleted)
		{
			DAL dal = _context.Dal;
			dal.Operational.Admin.UpdateDBCreateDeleteSPWeb(Guid.Empty, string.Empty, projectUID, Guid.Empty, Guid.Empty, 0, 0, 0, 0, wssRemoved: true);
			ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(_context);
			ObjectLinkProvider.RemoveCachedDeliverableListUidForProject(wssFullUrl);
			objectLinkProvider.DeleteProjectWebObjects(projectUID);
			if (!KillSwitch.FixWSSReferenceInReportingSchemaKillSwitch_IsActivated)
			{
				try
				{
					Project project = new Project(_context);
					project.QueueSynchronizeProjectWorkspace(PSUtility.NewSequentialUid(), projectUID, forceFullSync: false);
				}
				catch (Exception)
				{
					_context.Error.AddGeneralErrorTag(36991053u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Failed to synchronize reporting data", PSErrorID.WSSSyncReportingDataFailed, projectUID);
				}
			}
		}
		serverEventManager.Project.FireWssWorkspaceAddressDeleted(_context, new WssWorkspaceAddressDeletedEventArgs(projectUID));
	}

	public virtual void QueueSynchronizeMembershipForWssSite(Guid projectUID, Guid jobUid)
	{
		QueueSynchronizeMembershipForWssSite(projectUID, jobUid, -1);
	}

	public virtual void QueueSynchronizeMembershipForWssSite(Guid projectUID, Guid jobUid, int revCounter)
	{
		if (SecurityWorker.SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			_context.Error.SendTraceTag(1115596u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeMembershipForWssSite: Skipping because system is in SharePoint security mode");
			return;
		}
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.PublishProject, projectUID) && !_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWindowsSharePointServices))
		{
			_context.Error.AddGeneralErrorTag(946696244u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to queue synchronize membership for Wss Site", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		_context.Error.SendTraceTag(17666956u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeMembershipForWssSite: Staring UserSync for Project:{0}, RevCounter:{1}", projectUID, revCounter);
		PSProjectPublishPermissionSynchronizer pSProjectPublishPermissionSynchronizer = ((revCounter == -1) ? new PSProjectPublishPermissionSynchronizer(_context, projectUID) : new PSProjectPublishPermissionSynchronizer(_context, projectUID, revCounter));
		if (pSProjectPublishPermissionSynchronizer.ShouldSyncProjectSite(projectUID))
		{
			pSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers(jobUid);
		}
	}

	public virtual void SynchronizeMembershipForWssSites(Guid[] projectUids)
	{
		new PSProjectPermissionSynchronizer(_context, new HashSet<Guid>(projectUids)).QueueSynchronizeUsers();
		foreach (Guid guid in projectUids)
		{
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)194, (ProjectEntity)13);
				Project project = new Project(_context);
				project.QueueSynchronizeProjectWorkspace(PSUtility.NewSequentialUid(), guid, forceFullSync: false);
			}
			catch (Exception)
			{
				_context.Error.AddGeneralErrorTag(929524024u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Failed to synchronize reporting data", PSErrorID.WSSSyncReportingDataFailed, guid);
			}
		}
	}

	internal void SynchronizeMembershipForWssSite(Guid projectUID)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		_context.Error.SendTraceTag(947090808u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SynchronizeMembershipForWssSite: Project Uid = {0}", projectUID);
		if (SecurityWorker.SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			_context.Error.SendTraceTag(264353u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SynchronizeMembershipForWssSite: Skipping because system is in SharePoint security mode");
			return;
		}
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.PublishProject, projectUID) && !_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWindowsSharePointServices))
		{
			_context.Error.AddGeneralErrorTag(929524018u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to synchronize membership for Wss Site", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			PSProjectPermissionSynchronizer pSProjectPermissionSynchronizer = new PSProjectPermissionSynchronizer(_context, new HashSet<Guid> { projectUID });
			pSProjectPermissionSynchronizer.SynchronizeUsers(async: false);
			_context.Error.SendTraceTag(947090809u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SynchronizeMembershipForWssSite: Synchronization completed for projectUid = {0}", projectUID);
		});
	}

	public virtual void UpdateMembershipForWssSite(Guid projectUID, int lastRevCounter)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		_context.Error.SendTraceTag(947090994u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "UpdateMembershipForWssSite: Project Uid = {0}", projectUID);
		Guid[] categoryPermissionUids = new Guid[2]
		{
			PSSecurityCategoryPermission.PublishProject,
			PSSecurityCategoryPermission.SaveProject
		};
		if (!_context.Security.AccessCheckProjectAnyOf(categoryPermissionUids, projectUID) && !_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWindowsSharePointServices))
		{
			_context.Error.AddGeneralErrorTag(929524065u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to update membership for Wss Site", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			PSProjectPermissionSynchronizer pSProjectPermissionSynchronizer = ((lastRevCounter >= 1) ? new PSProjectPublishPermissionSynchronizer(_context, projectUID, lastRevCounter) : new PSProjectPublishPermissionSynchronizer(_context, projectUID));
			pSProjectPermissionSynchronizer.SynchronizeUsers(async: false);
			_context.Error.SendTraceTag(947090998u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "UpdateMembershipForWssSite: Project site membership for project {0} completed", projectUID);
		});
	}

	public virtual void SynchronizeMembershipForPwaAppRootSite()
	{
		_context.Error.SendTraceTag(947091046u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SynchronizeMembershipForPwaAppRootSite: synchronizing user for the PWA app root.");
		new PSPermissionSynchronizer(_context, shouldSyncPWA: true, shouldSyncProjectSites: false, clearExistingPermissions: true).QueueSynchronizeUsers();
	}

	public virtual void DeleteStaleWSSSite(Guid ServerUID, string SubwebName)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		if (Guid.Empty.Equals(ServerUID))
		{
			_context.Error.SendTraceTag(947091047u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeleteStaleWSSSite: This method was called with an serverUID equal to Guid.Empty. Returning as there is nothing to do.");
			return;
		}
		string wssServerRootUrlFromWssServerUid = SharePointHelper.GetWssServerRootUrlFromWssServerUid(ServerUID);
		string wssFullUrl = string.Empty;
		try
		{
			wssFullUrl = new Uri(wssServerRootUrlFromWssServerUid + "/" + SubwebName).ToString();
		}
		catch (UriFormatException)
		{
			_context.Error.AddGeneralErrorTag(929524074u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web url not correct", PSErrorID.WSSWebDoesNotExist, null, wssFullUrl);
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (SharePointHelper.WSSWebExists(wssFullUrl))
			{
				SPSite val = new SPSite(wssFullUrl);
				try
				{
					string text = wssFullUrl.Substring(val.Url.Length + 1);
					SPWeb val2 = val.OpenWeb(text);
					try
					{
						if (((SPBaseCollection)val2.Webs).Count > 0)
						{
							_context.Error.AddGeneralErrorTag(929524075u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "An attempt to delete {0} failed because that site has children. Delete the child sites from this site and try again.", PSErrorID.WSSSPWebHasChildren, wssFullUrl);
							return;
						}
						try
						{
							val.AllWebs.Delete(text);
						}
						catch (FileNotFoundException)
						{
						}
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
			}
		});
	}

	internal static ISet<Guid> GetUserUidsFromResAuthDataSet(ResourceAuthorizationDataSet users)
	{
		return (from r in users.Resources.Rows.OfType<ResourceAuthorizationDataSet.ResourcesRow>()
			where Guid.Empty != r.RES_UID && !r.IsWRES_ACCOUNTNull() && !string.IsNullOrEmpty(r.WRES_ACCOUNT)
			select r.RES_UID).ToSet();
	}

	public bool TryGetServerRootURL(Guid projectUID, out string wssServerRootUrl, out string webName)
	{
		ProjectWSSInfoDataSet projectInfoDataSet = ReadWssData(projectUID);
		return TryGetServerRootUrlFromProjectInfo(projectUID, projectInfoDataSet, out wssServerRootUrl, out webName);
	}

	public bool TryGetServerRootUrlFromProjectInfo(Guid projectUID, ProjectWSSInfoDataSet projectInfoDataSet, out string wssServerRootUrl, out string webName)
	{
		wssServerRootUrl = null;
		webName = null;
		if (projectInfoDataSet != null && projectInfoDataSet.ProjWssInfo.Rows.Count > 0)
		{
			ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = projectInfoDataSet.ProjWssInfo[0];
			wssServerRootUrl = projWssInfoRow.PROJECT_WORKSPACE_VSERVER_URL;
			webName = projWssInfoRow.PROJECT_WORKSPACE_NAME;
		}
		if (!string.IsNullOrWhiteSpace(wssServerRootUrl) && !string.IsNullOrWhiteSpace(webName))
		{
			_context.Error.SendTraceTag(598554u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "retrieved wss root url {0} and web name {1} for project uid {2}", wssServerRootUrl, webName, projectUID);
			return true;
		}
		_context.Error.SendTraceTag(598555u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "could not retrieve wss root url for project {0}", projectUID);
		return false;
	}

	internal bool TryGetWssInfoFromProjectUid(Guid projectUID, out DataSet projectDataSet)
	{
		return TryGetWssInfoFromProjectUids(new HashSet<Guid> { projectUID }, out projectDataSet);
	}

	internal bool TryGetWssInfoFromProjectUids(ISet<Guid> projectUids, out DataSet projectDataSet)
	{
		if (projectUids == null || !projectUids.Any())
		{
			projectDataSet = null;
			return false;
		}
		DataSet wSSInfoForProjUIDs = _context.Dal.Operational.Admin.GetWSSInfoForProjUIDs(projectUids);
		if (wSSInfoForProjUIDs == null || wSSInfoForProjUIDs.Tables[0].Rows.Count < 1)
		{
			projectDataSet = null;
			return false;
		}
		projectDataSet = wSSInfoForProjUIDs;
		return true;
	}

	internal static bool IsContentDBReadOnly(SPSite site)
	{
		if (!site.ReadOnly && !site.ReadLocked)
		{
			return ((SPDatabase)site.ContentDatabase).IsReadOnly;
		}
		return true;
	}

	public WssServersDataSet ReadProjectSiteBaseUrls()
	{
		WssServersDataSet wssServersDataSet = _context.Dal.Operational.Admin.ReadProjectSiteBaseUrls();
		foreach (WssServersDataSet.WssServersRow wssServer in wssServersDataSet.WssServers)
		{
			if (wssServer.IsWSS_SERVER_URLNull() || string.IsNullOrEmpty(wssServer.WSS_SERVER_URL))
			{
				string wssServerRootUrlFromWssServerUid = SharePointHelper.GetWssServerRootUrlFromWssServerUid(wssServer.WSTS_SERVER_UID);
				if (!string.IsNullOrEmpty(wssServerRootUrlFromWssServerUid))
				{
					wssServer.WSS_SERVER_URL = wssServerRootUrlFromWssServerUid;
				}
			}
		}
		return wssServersDataSet;
	}

	public DataSet ReadSubwebNames(Guid[] webAppUids)
	{
		return _context.Dal.Operational.Admin.ReadSubwebNames(PSDBUtility.GuidArrayToCommaDelimitedString(webAppUids));
	}

	public void UpdateProjectSitePaths(Guid oldWebAppUid, string oldSitePath, Guid newWebAppUid, string newSitePath, bool updateContentTypes, bool synchronizeSitePermissions)
	{
		Uri wssVirtualServerUriObjectFromWssServerUid = SharePointHelper.GetWssVirtualServerUriObjectFromWssServerUid(newWebAppUid);
		if (wssVirtualServerUriObjectFromWssServerUid == null)
		{
			_context.Error.AddGeneralErrorTag(1651663671u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid Web Application UID", PSErrorID.WSSInvalidWssServerUid, newWebAppUid, newSitePath);
			return;
		}
		oldSitePath = ((!string.IsNullOrEmpty(oldSitePath)) ? oldSitePath.TrimStart('/') : string.Empty);
		newSitePath = ((!string.IsNullOrEmpty(newSitePath)) ? newSitePath.TrimStart('/') : string.Empty);
		if (!string.IsNullOrEmpty(newSitePath) || !string.IsNullOrEmpty(oldSitePath))
		{
			string text = SharePointHelper.GetWssServerRootUrlFromWssServerUid(newWebAppUid) + "/" + newSitePath;
			if (!SharePointHelper.WSSWebExists(text))
			{
				_context.Error.AddGeneralErrorTag(1651663672u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web does not exist", PSErrorID.WSSWebDoesNotExist, Guid.Empty, text);
				return;
			}
		}
		ProjectUpdatesDataSet projectUpdatesDataSet = _context.Dal.Operational.Admin.ReadBrokenProjectSites(oldWebAppUid, oldSitePath);
		DataColumn column = projectUpdatesDataSet.Project.Columns["PROJ_UID"];
		DataColumn column2 = projectUpdatesDataSet.Project.Columns["WPROJ_STS_SUBWEB_NAME"];
		QueueSystem queueSystem = new QueueSystem(_context);
		foreach (ProjectUpdatesDataSet.ProjectRow item in projectUpdatesDataSet.Project)
		{
			Guid guid = (Guid)item[column];
			try
			{
				Guid guid2 = PSUtility.NewSequentialUid();
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.UpdateProjectSitePath, QueueConstants.QueueMsgPriority.StandardPriority, guid, guid2);
				string text2 = item[column2].ToString().TrimStart('/');
				if (!string.IsNullOrEmpty(oldSitePath))
				{
					if (text2.StartsWith(oldSitePath))
					{
						text2 = text2.Remove(0, oldSitePath.Length).Insert(0, newSitePath);
					}
				}
				else if (!string.IsNullOrEmpty(newSitePath))
				{
					text2 = newSitePath + "/" + text2;
				}
				queueSender.Send(new UpdateProjectSitePathMessage(guid, newWebAppUid, text2, updateContentTypes, synchronizeSitePermissions, guid2));
				queueSender.EndMessageGroup();
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(1651663673u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Enqueue of UpdateProjectSitePathMessage failed for project: {0}, caused by {1}", new object[2]
				{
					guid.ToString(string.Empty, CultureInfo.InvariantCulture),
					ex.GetStringForULS()
				}));
			}
		}
	}

	public FiscalPeriodDataSet ReadFiscalPeriods(int fiscalYear)
	{
		return GetFiscalMonthsByYearTyped(fiscalYear);
	}

	public FiscalYearDataSet ReadAllDefinedFiscalYears()
	{
		return GetAllFiscalYears();
	}

	public void UpdateFiscalPeriods(FiscalPeriodDataSet dsDelta)
	{
		dsDelta = (FiscalPeriodDataSet)dsDelta.GetChanges();
		if (dsDelta == null || dsDelta.FiscalPeriods.Count == 0)
		{
			return;
		}
		ValidateUpdateFiscalPeriods(dsDelta);
		if (!_context.Error.HasErrors)
		{
			NormalizePeriodDates(dsDelta.FiscalPeriods, "WFISCAL_PERIOD_START_DATE", "WFISCAL_PERIOD_FINISH_DATE");
			DAL dal = _context.Dal;
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)6);
			dal.Operational.Admin.UpdateFiscalPeriods(dsDelta);
			if (!_context.Error.HasErrors)
			{
				QueueSystem.SendFiscalPeriodChangeMessage(_context);
			}
		}
	}

	protected void ValidateUpdateFiscalPeriods(FiscalPeriodDataSet dsDelta)
	{
		FiscalPeriodDataSet fiscalPeriodDataSet = (FiscalPeriodDataSet)dsDelta.Copy();
		FiscalPeriodDataSet fiscalMonthsByYearTyped = GetFiscalMonthsByYearTyped(-1);
		VerifyColumnsNotNull(fiscalPeriodDataSet.FiscalPeriods, new string[7] { "WFISCAL_PERIOD_UID", "WFISCAL_MONTH", "WFISCAL_YEAR", "WFISCAL_PERIOD_START_DATE", "WFISCAL_PERIOD_FINISH_DATE", "WFISCAL_PERIOD_NAME", "WFISCAL_QUARTER" });
		if (_context.Error.HasErrors)
		{
			return;
		}
		VerifyColumnsUnchanged(fiscalPeriodDataSet.FiscalPeriods, new string[3] { "WFISCAL_PERIOD_UID", "WFISCAL_YEAR", "WFISCAL_MONTH" });
		if (_context.Error.HasErrors)
		{
			return;
		}
		FiscalPeriodDataSet.FiscalPeriodsDataTable fiscalPeriodsDataTable = (FiscalPeriodDataSet.FiscalPeriodsDataTable)fiscalPeriodDataSet.FiscalPeriods.GetChanges(DataRowState.Deleted);
		if (fiscalPeriodsDataTable != null)
		{
			_context.Error.AddGeneralErrorTag(880375146u, ULSCat.msoulscat_PS_Administration, "Use DeleteFiscalYears() to delete fiscal years.", PSErrorID.GeneralInvalidOperation);
			return;
		}
		try
		{
			fiscalMonthsByYearTyped.Merge(fiscalPeriodDataSet);
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(880375147u, ULSCat.msoulscat_PS_Administration, "Merge error.", PSErrorID.AdminUnableToMerge);
			return;
		}
		NormalizePeriodDates(fiscalMonthsByYearTyped.FiscalPeriods, "WFISCAL_PERIOD_START_DATE", "WFISCAL_PERIOD_FINISH_DATE");
		DataView dataView = new DataView(fiscalMonthsByYearTyped.FiscalPeriods, "", "WFISCAL_PERIOD_NAME", DataViewRowState.CurrentRows);
		for (int i = 0; i < dataView.Count - 1; i++)
		{
			if (dataView[i]["WFISCAL_PERIOD_NAME"].ToString() == dataView[i + 1]["WFISCAL_PERIOD_NAME"].ToString() && (int)dataView[i]["WFISCAL_YEAR"] == (int)dataView[i + 1]["WFISCAL_YEAR"])
			{
				_context.Error.AddRowErrorTag(880375148u, ULSCat.msoulscat_PS_Administration, dataView[i + 1].Row, PSErrorID.GeneralDuplicatedNames, dataView[i]["WPRD_NAME"].ToString());
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		dataView = new DataView(fiscalMonthsByYearTyped.FiscalPeriods, "", "WFISCAL_PERIOD_START_DATE", DataViewRowState.CurrentRows);
		for (int i = 0; i < dataView.Count; i++)
		{
			if ((DateTime)dataView[i]["WFISCAL_PERIOD_START_DATE"] > (DateTime)dataView[i]["WFISCAL_PERIOD_FINISH_DATE"])
			{
				_context.Error.SendTraceAndAddRowErrorTag(880375149u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Monitorable, PSErrorID.TimesheetIncorrectPeriod, dataView[i].Row, "Invalid timesheet fiscal period '{0}' - start date can't come after end date.", dataView[i]["WFISCAL_PERIOD_NAME"]);
			}
			else if (i != dataView.Count - 1 && ((DateTime)dataView[i]["WFISCAL_PERIOD_FINISH_DATE"]).AddSeconds(1.0) != (DateTime)dataView[i + 1]["WFISCAL_PERIOD_START_DATE"] && (int)dataView[i]["WFISCAL_YEAR"] == (int)dataView[i + 1]["WFISCAL_YEAR"])
			{
				_context.Error.SendTraceAndAddRowErrorTag(880375150u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Monitorable, PSErrorID.TimesheetIncorrectPeriod, dataView[i].Row, "Invalid timesheet fiscal period '{0}' - overlapping within fiscal year.", dataView[i]["WFISCAL_PERIOD_NAME"]);
			}
			else if (i != dataView.Count - 1 && ((DateTime)dataView[i]["WFISCAL_PERIOD_FINISH_DATE"]).AddSeconds(1.0) > (DateTime)dataView[i + 1]["WFISCAL_PERIOD_START_DATE"])
			{
				_context.Error.SendTraceAndAddRowErrorTag(926315830u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Monitorable, PSErrorID.TimesheetIncorrectPeriod, dataView[i].Row, "Invalid timesheet fiscal period '{0}' - fiscal year overlaps with successor.", dataView[i]["WFISCAL_PERIOD_NAME"]);
			}
		}
		_ = _context.Error.HasErrors;
	}

	[Obsolete("Use SPAdministrationWebApplication.UpdateMailSettings instead")]
	public virtual int SetNotificationAdminInfoNoResult(string WADMIN_ORG_EMAIL_ADDRESS, string WADMIN_NTFY_FROM_EMAIL, string WADMIN_NTFY_EMAIL_TRAILER, string WADMIN_SMTP_SERVER_NAME, int WADMIN_SMTP_SERVER_PORT, string WADMIN_EMAIL_CHARSET)
	{
		throw new NotSupportedException("SetNotificationAdminInfoNoResult method is obsolete. Use SPAdministrationWebApplication.UpdateMailSettings instead.");
	}

	public void SetServerCurrencyInWebAdmin(string currencyCode)
	{
		_context.Dal.Operational.Admin.SetServerCurrencyInWebAdmin(currencyCode);
	}

	public void SetPermissionModeInDatabase(Microsoft.Office.Project.Server.Library.Security.PermissionMode mode)
	{
		_context.Dal.Operational.Admin.SetPermissionModeInDatabase(mode);
	}

	public void SetSPPermissionModeLastSyncTime(string serializedXml)
	{
		_context.Dal.Operational.Admin.SetSPPermissionModeLastSyncTime(serializedXml);
	}

	public void SetCurrentTimesheetViewUid(Guid uid)
	{
		_context.Dal.Operational.Admin.SetCurrentTimesheetViewUid(uid);
	}

	public void SetWorkflowProxyAccount(string account, Guid resUid, bool isWindowsUser, string updatedByAccount)
	{
		_context.Dal.Operational.Admin.SetWorkflowProxyAccount(account, resUid, isWindowsUser, updatedByAccount);
	}

	public void UpdateSitemapVersion()
	{
		_context.Dal.Operational.Admin.UpdateSitemapVersion();
	}

	public void SetPSPermissionModeOffPeakSyncThreshold(int threshold)
	{
		_context.Dal.Operational.Admin.SetPSPermissionModeOffPeakSyncThreshold(threshold);
	}

	public void SetPSPermissionModeFullSyncThreshold(int threshold)
	{
		_context.Dal.Operational.Admin.SetPSPermissionModeFullSyncThreshold(threshold);
	}

	public void SetPSPermissionModeDisabledSyncThreshold(int threshold)
	{
		_context.Dal.Operational.Admin.SetPSPermissionModeDisabledSyncThreshold(threshold);
	}

	public int[] ListInstalledLanguages()
	{
		return LanguageUtility.GetInstalledLanguages(_context);
	}

	protected void VerifyColumnsUnchanged(DataTable dt, string[] columns)
	{
		if (dt == null)
		{
			return;
		}
		for (int i = 0; i < dt.Rows.Count; i++)
		{
			if (dt.Rows[i].RowState != DataRowState.Modified)
			{
				continue;
			}
			for (int j = 0; j < columns.Length; j++)
			{
				if (!dt.Rows[i][columns[j], DataRowVersion.Current].Equals(dt.Rows[i][columns[j], DataRowVersion.Original]))
				{
					_context.Error.AddRowErrorTag(880375151u, ULSCat.msoulscat_PS_Administration, dt.Rows[i], PSErrorID.GeneralReadOnlyColumn, columns[j]);
					return;
				}
			}
		}
	}

	protected void VerifyColumnsNotNull(DataTable dt, string[] columns)
	{
		if (dt == null)
		{
			return;
		}
		for (int i = 0; i < dt.Rows.Count; i++)
		{
			if (dt.Rows[i].RowState != DataRowState.Modified && dt.Rows[i].RowState != DataRowState.Added)
			{
				continue;
			}
			for (int j = 0; j < columns.Length; j++)
			{
				if (dt.Rows[i].IsNull(dt.Columns[columns[j]]))
				{
					_context.Error.AddRowErrorTag(880375152u, ULSCat.msoulscat_PS_Administration, dt.Rows[i], PSErrorID.GeneralNotNullColumn, columns[j]);
					return;
				}
			}
		}
	}

	protected static void NormalizePeriodDates(DataTable dt, string startDate, string finishDate)
	{
		for (int i = 0; i < dt.Rows.Count; i++)
		{
			if (dt.Rows[i].RowState != DataRowState.Deleted)
			{
				dt.Rows[i][startDate] = ((DateTime)dt.Rows[i][startDate]).Date;
				DateTime dateTime = (DateTime)dt.Rows[i][finishDate];
				dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 59, 59);
				dt.Rows[i][finishDate] = dateTime;
			}
		}
	}

	protected static string ListBuilder(Guid[] UIDs)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (UIDs != null)
		{
			for (int i = 0; i < UIDs.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(UIDs[i].ToString(string.Empty, CultureInfo.InvariantCulture));
			}
		}
		return stringBuilder.ToString();
	}

	private bool CheckForCommonSecurityErrors(Guid permission)
	{
		if (_context.Error.HasErrors)
		{
			return false;
		}
		if (!_context.Security.AccessCheckGlobal(permission))
		{
			_context.Error.AddGeneralErrorTag(880375345u, ULSCat.msoulscat_PS_Administration, "Access Denied.", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		return true;
	}

	public DataSet ReadDBCleanableProjects(bool fFromWorking)
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		if (fFromWorking)
		{
			return dal.Working.Admin.GetDBCleanableProjects();
		}
		return dal.Operational.Admin.GetDBCleanableProjects();
	}

	public ResourceDataSet GetDBCleanableResources(string filter)
	{
		if (string.IsNullOrEmpty(filter))
		{
			return _context.Dal.Operational.Resource.GetDBCleanableResources(_context.LCID);
		}
		return _context.Dal.Operational.Resource.GetDBCleanableResourcesFilterByNameOrEmail("%" + PSDBUtility.EscapeWildcardChars(filter) + "%", _context.LCID);
	}

	public DataSet ReadServerVersion()
	{
		System.Version version = new System.Version(_context.Dal.Operational.Admin.ReadServerVersion().Tables[0].Rows[0][0].ToString());
		DataSet dataSet = new DataSet();
		dataSet.DataSetName = "ServerVersionDataSet";
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataSet dataSet2 = dataSet;
		DataTable dataTable = dataSet2.Tables.Add("ServerVersion");
		dataTable.Columns.Add("WADMIN_VERSION_MAJOR", typeof(byte));
		dataTable.Columns.Add("WADMIN_VERSION_MINOR", typeof(byte));
		dataTable.Columns.Add("WADMIN_VERSION_BUILD", typeof(int));
		dataTable.Columns.Add("WADMIN_VERSION_REVISION", typeof(byte));
		DataRow dataRow = dataTable.NewRow();
		dataRow["WADMIN_VERSION_MAJOR"] = version.Major;
		dataRow["WADMIN_VERSION_MINOR"] = version.Minor;
		dataRow["WADMIN_VERSION_BUILD"] = version.Build * 10000 + version.Revision;
		dataRow["WADMIN_VERSION_REVISION"] = 0;
		dataTable.Rows.Add(dataRow);
		dataSet2.AcceptChanges();
		return dataSet2;
	}

	public EventsDataSet ReadEventsList()
	{
		byte[] bytes = Encoding.UTF8.GetBytes(ServerEventManager.EventList.GetXml());
		using MemoryStream stream = new MemoryStream(bytes);
		EventsDataSet eventsDataSet = new EventsDataSet();
		eventsDataSet.ReadXml(stream);
		return eventsDataSet;
	}

	public void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		if (eventHandlers == null)
		{
			_context.Error.AddGeneralErrorTag(896362034u, ULSCat.msoulscat_PS_Administration, "eventHandlers", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Validation.CheckDataRowStatesForCreate(eventHandlers, _context);
		ValidateOrder(eventHandlers);
		ValidateEventIds(eventHandlers);
		if (!_context.Error.HasErrors)
		{
			UpdateEventHandlers(eventHandlers);
		}
	}

	public void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		if (eventHandlers == null)
		{
			_context.Error.AddGeneralErrorTag(896362035u, ULSCat.msoulscat_PS_Administration, "eventHandlers", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		ValidateOrder(eventHandlers);
		ValidateEventIds(eventHandlers);
		if (!_context.Error.HasErrors)
		{
			UpdateEventHandlers(eventHandlers);
		}
	}

	private void ValidateEventIds(EventHandlersDataSet eventHandlers)
	{
		foreach (EventHandlersDataSet.EventHandlersRow eventHandler in eventHandlers.EventHandlers)
		{
			if (!Enum.IsDefined(typeof(PSEventID), eventHandler.EventId))
			{
				_context.Error.AddRowErrorTag(896825461u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventInvalidEventId);
			}
		}
	}

	private void ValidateOrder(EventHandlersDataSet eventHandlers)
	{
		foreach (EventHandlersDataSet.EventHandlersRow eventHandler in eventHandlers.EventHandlers)
		{
			if (eventHandler.IsOrderNull())
			{
				eventHandler.Order = 999;
			}
			else if (eventHandler.Order < 0 || eventHandler.Order > 999)
			{
				_context.Error.AddRowErrorTag(895903336u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventHandlerOrderInvalid);
			}
		}
	}

	private void UpdateEventHandlers(EventHandlersDataSet eventHandlers)
	{
		EventHandlersDataSet eventHandlersDataSet = ReadEventHandlerAssociations();
		eventHandlersDataSet.EventHandlers.Merge(eventHandlers.EventHandlers);
		foreach (EventHandlersDataSet.EventHandlersRow eventHandler in eventHandlersDataSet.EventHandlers)
		{
			if (eventHandler.RowState == DataRowState.Unchanged || eventHandler.RowState == DataRowState.Deleted)
			{
				continue;
			}
			if (eventHandler.IsAssemblyNameNull() && eventHandler.IsEndpointUrlNull())
			{
				_context.Error.AddRowErrorTag(645025u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventHandlerNullAssemblyNameAndEndpointUrl);
				continue;
			}
			try
			{
				if (eventHandler.IsAssemblyNameNull())
				{
					continue;
				}
				AssemblyName assemblyName = new AssemblyName(eventHandler.AssemblyName);
				byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
				if (publicKeyToken == null || publicKeyToken.Length == 0)
				{
					_context.Error.AddRowErrorTag(880375397u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventHandlerNotSigned);
					continue;
				}
				DataRow[] array = eventHandlersDataSet.EventHandlers.Select(string.Format(CultureInfo.InvariantCulture, "Name='{0}'", new object[1] { eventHandler.Name }));
				if (array.Length != 1)
				{
					_context.Error.AddRowErrorTag(895903337u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventHandlerDuplicateName);
				}
				array = eventHandlersDataSet.EventHandlers.Select(string.Format(CultureInfo.InvariantCulture, "AssemblyName='{0}' AND ClassName='{1}' AND EventId='{2}'", new object[3] { eventHandler.AssemblyName, eventHandler.ClassName, eventHandler.EventId }));
				if (array.Length != 1)
				{
					_context.Error.AddRowErrorTag(880375398u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventHandlerDuplicateEntry);
				}
			}
			catch (Exception)
			{
				_context.Error.AddRowErrorTag(880375399u, ULSCat.msoulscat_PS_Administration, eventHandler, PSErrorID.ServerEventHandlerMalformedAssemblyName);
			}
		}
		if (!_context.Error.HasErrors)
		{
			try
			{
				eventHandlersDataSet.AcceptChanges();
				ULSEvent.eventULS2068.Send();
				_context.Dal.Operational.Admin.SetEventReceivers(eventHandlersDataSet.EventHandlers);
			}
			catch (SqlException ex2)
			{
				_context.Error.SendTraceTag(4333773u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.High, "Failed to write event handlers to database: {0}", ex2);
			}
			ULSEvent.eventULS2069.Send();
		}
	}

	public EventHandlersDataSet ReadEventHandlerAssociationsForEvent(PSEventID eventId)
	{
		EventHandlersDataSet eventHandlersDataSet = ReadEventHandlerAssociations();
		EventHandlersDataSet.EventHandlersDataTable eventHandlers = eventHandlersDataSet.EventHandlers;
		int num = (int)eventId;
		IEnumerable<EventHandlersDataSet.EventHandlersRow> enumerable = eventHandlers.Select("EventId=" + num).OfType<EventHandlersDataSet.EventHandlersRow>();
		EventHandlersDataSet eventHandlersDataSet2 = new EventHandlersDataSet();
		foreach (EventHandlersDataSet.EventHandlersRow item in enumerable)
		{
			EventHandlersDataSet.EventHandlersRow eventHandlersRow = eventHandlersDataSet2.EventHandlers.NewEventHandlersRow();
			CopyEventRowFromSourceToTarget(item, eventHandlersRow);
			eventHandlersDataSet2.EventHandlers.AddEventHandlersRow(eventHandlersRow);
		}
		eventHandlersDataSet2.AcceptChanges();
		return eventHandlersDataSet2;
	}

	private void CopyEventRowFromSourceToTarget(EventHandlersDataSet.EventHandlersRow srcRow, EventHandlersDataSet.EventHandlersRow targetRow)
	{
		if (srcRow != null && targetRow != null)
		{
			targetRow.EventHandlerUid = srcRow.EventHandlerUid;
			targetRow.Name = srcRow.Name;
			targetRow.AssemblyName = (srcRow.IsAssemblyNameNull() ? null : srcRow.AssemblyName);
			targetRow.ClassName = (srcRow.IsClassNameNull() ? null : srcRow.ClassName);
			targetRow.EventId = srcRow.EventId;
			targetRow.Description = (srcRow.IsDescriptionNull() ? null : srcRow.Description);
			targetRow.Order = (int)srcRow["Order"];
			targetRow.EndpointUrl = (srcRow.IsEndpointUrlNull() ? null : srcRow.EndpointUrl);
		}
	}

	public EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid)
	{
		EventHandlersDataSet eventHandlersDataSet = ReadEventHandlerAssociations();
		EventHandlersDataSet.EventHandlersRow eventHandlersRow = eventHandlersDataSet.EventHandlers.FindByEventHandlerUid(eventHandlerUid);
		if (eventHandlersRow == null)
		{
			_context.Error.AddGeneralErrorTag(880375400u, ULSCat.msoulscat_PS_Administration, "Event Handler does not exist.", PSErrorID.ServerEventHandlerNotFound);
			return null;
		}
		EventHandlersDataSet eventHandlersDataSet2 = new EventHandlersDataSet();
		EventHandlersDataSet.EventHandlersRow eventHandlersRow2 = eventHandlersDataSet2.EventHandlers.NewEventHandlersRow();
		CopyEventRowFromSourceToTarget(eventHandlersRow, eventHandlersRow2);
		eventHandlersDataSet2.EventHandlers.AddEventHandlersRow(eventHandlersRow2);
		eventHandlersDataSet2.AcceptChanges();
		return eventHandlersDataSet2;
	}

	public EventHandlersDataSet ReadEventHandlerAssociations()
	{
		return _context.Dal.Operational.Admin.ReadEventReceivers();
	}

	public void DeleteEventHandlerAssociations(Guid[] eventHandlerUids)
	{
		if (eventHandlerUids == null)
		{
			_context.Error.AddGeneralErrorTag(896362036u, ULSCat.msoulscat_PS_Administration, "eventHandlerUids", PSErrorID.GeneralParameterCannotBeNull);
		}
		else
		{
			if (eventHandlerUids.Length == 0)
			{
				return;
			}
			EventHandlersDataSet eventHandlersDataSet = ReadEventHandlerAssociations();
			bool flag = false;
			foreach (Guid guid in eventHandlerUids)
			{
				EventHandlersDataSet.EventHandlersRow eventHandlersRow = eventHandlersDataSet.EventHandlers.FindByEventHandlerUid(guid);
				if (eventHandlersRow != null)
				{
					_context.Error.SendTraceTag(2097427u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Deleting the event handler with uid:{0}", new object[1] { guid }));
					eventHandlersRow.Delete();
				}
				else
				{
					flag = true;
					_context.Error.AddArrayItemErrorTag(896825462u, ULSCat.msoulscat_PS_Administration, guid, "eventHandlerUids", PSErrorID.GeneralItemDoesNotExist);
				}
			}
			if (!flag)
			{
				UpdateEventHandlers(eventHandlersDataSet);
			}
		}
	}

	public Guid GetEntityGuidByDisplayName(string displayName)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetEntityGuidByDisplayName(displayName);
		}
		return Guid.Empty;
	}

	public Guid GetEntityGuidByNtAccount(string ntAccount)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetEntityGuidByNtAccount(ntAccount);
		}
		return Guid.Empty;
	}

	public void GetNtAccountEntityGuid(Guid ResUid, out string ntAccount, out int resType)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			_context.Dal.Operational.Admin.GetNtAccountByEntityGuid(ResUid, out ntAccount, out resType);
			return;
		}
		ntAccount = string.Empty;
		resType = -1;
	}

	public Guid GetEntityGuidByEmail(string email)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetEntityGuidByEmail(email);
		}
		return Guid.Empty;
	}

	public Guid GetGroupGuidByGroupName(string groupName)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetGroupGuidByGroupName(groupName);
		}
		return Guid.Empty;
	}

	public Guid GetSecurityTemplateGuidBySecurityTemplateName(string securityTemplateName)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetSecurityTemplateGuidBySecurityTemplateName(securityTemplateName);
		}
		return Guid.Empty;
	}

	public Guid GetProjectGuidByProjectName(string projectName)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetProjectGuidByProjectName(projectName);
		}
		return Guid.Empty;
	}

	public Guid GetViewGuidByViewName(string viewName)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetViewGuidByViewName(viewName);
		}
		return Guid.Empty;
	}

	public Guid GetCategoryGuidByCategoryName(string categoryName)
	{
		if (CheckForCommonSecurityErrors(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			return _context.Dal.Operational.Admin.GetCategoryGuidByCategoryName(categoryName);
		}
		return Guid.Empty;
	}

	public WebAdminDataSet ReadServerConfigSettings()
	{
		return ServerSettings.GetSettings(_context);
	}

	public WebAdminDataSet.WebAdminRow ReadServerConfigSettingsRow()
	{
		return ReadServerConfigSettings().WebAdmin[0];
	}

	public void UpdateServerConfigSettings(WebAdminDataSet settings)
	{
		if (settings == null)
		{
			_context.Error.AddGeneralErrorTag(896362038u, ULSCat.msoulscat_PS_Administration, "settings", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		WebAdminDataSet.WebAdminDataTable webAdmin = ReadServerConfigSettings().WebAdmin;
		WebAdminDataSet.WebAdminRow webAdminRow = webAdmin[0];
		WebAdminDataSet.WebAdminRow webAdminRow2 = settings.WebAdmin[0];
		if (webAdminRow2.WADMIN_MIN_WINPROJ_BUILD_NUMBERS != webAdminRow.WADMIN_MIN_WINPROJ_BUILD_NUMBERS)
		{
			string wADMIN_MIN_WINPROJ_BUILD_NUMBERS = webAdminRow2.WADMIN_MIN_WINPROJ_BUILD_NUMBERS;
			ProjectVersions projectVersions = new ProjectVersions(_context);
			PSErrorID pSErrorID = projectVersions.TryValidateVersions(wADMIN_MIN_WINPROJ_BUILD_NUMBERS);
			if (pSErrorID == PSErrorID.NoError)
			{
				webAdminRow2.WADMIN_MIN_WINPROJ_BUILD_NUMBERS = wADMIN_MIN_WINPROJ_BUILD_NUMBERS;
			}
			else
			{
				_context.Error.AddGeneralErrorTag(20563596u, ULSCat.msoulscat_PS_Administration, pSErrorID.ToString(), pSErrorID, wADMIN_MIN_WINPROJ_BUILD_NUMBERS);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		bool flag = SPFarm.Local.CurrentUserIsAdministrator();
		Guid empty = Guid.Empty;
		if (!webAdminRow.IsWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDNull())
		{
			empty = webAdminRow.WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID;
		}
		if (flag)
		{
			if (!webAdminRow2.IsWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDNull() && webAdminRow2.WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED)
			{
				empty = PSUtility.NewSequentialUid();
				webAdminRow2.WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID = empty;
			}
			else if (!webAdminRow.IsWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDNull() && webAdminRow.WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED)
			{
				webAdminRow2.SetWADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UIDNull();
			}
		}
		else
		{
			_context.Error.AddGeneralErrorTag(1650947896u, ULSCat.msoulscat_PS_Administration, null, PSErrorID.GeneralSecurityAccessDenied);
		}
		if (webAdminRow.WADMIN_USE_ENGAGEMENTS && !webAdminRow2.WADMIN_USE_ENGAGEMENTS)
		{
			_context.Error.AddGeneralErrorTag(7906176u, ULSCat.msoulscat_PS_Administration, "Engagements cannot be turned OFF", PSErrorID.EngagementsCannotBeTurnedOff);
		}
		if (!webAdminRow.WADMIN_USE_ENGAGEMENTS && webAdminRow2.WADMIN_USE_ENGAGEMENTS)
		{
			CleanUpFieldsFromViews(_context);
		}
		string settingChangeDescripton = GetSettingChangeDescripton(settings.WebAdmin);
		try
		{
			webAdminRow2.SetWADMIN_EXCHANGE_INTEGRATION_ENABLEDNull();
			_context.Dal.Operational.Admin.UpdateWebAdminSettings(settings.WebAdmin);
			if (webAdminRow2.WADMIN_MIN_WINPROJ_BUILD_NUMBERS != webAdminRow.WADMIN_MIN_WINPROJ_BUILD_NUMBERS)
			{
				_context.Error.SendEventTag(862938979u, ULSCat.msoulscat_PS_Administration, PSUlsEventID.AdminProjectProfessionalMinimumBuildNumbersChanged, webAdminRow2.WADMIN_MIN_WINPROJ_BUILD_NUMBERS);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947091251u, ULSCat.msoulscat_PS_ProjectGlobal, ULSTraceLevel.Monitorable, ex.GetStringForULS());
			throw;
		}
		finally
		{
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(947091252u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Updating Server Admin Settings failed trying to set:\n{0}", new object[1] { settingChangeDescripton }));
			}
			else
			{
				_context.Error.SendTraceTag(947091253u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Updated Server Admin Settings Successfully: {0}", new object[1] { settingChangeDescripton }));
			}
		}
	}

	private static void CleanUpFieldsFromViews(IPlatformContext context)
	{
		try
		{
			ULS.SendTraceTag(8754334u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Medium, "RM features are being activated, updating existing views to remove ResourcePlanExists field.");
			context.Dal.Operational.View.RemoveFieldsFromAllViews(new HashSet<Guid> { ViewFieldUid.ResourcePlanExists });
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8754336u, ULSCat.msoulscat_PS_Engagements, ex, "Cleaning up 'ResourcePlanExists' field (Field Uid: {0}) from existing views encountered an exception.", ViewFieldUid.ResourcePlanExists);
		}
	}

	private static string GetSettingChangeDescripton(WebAdminDataSet.WebAdminDataTable settingsTable)
	{
		StringBuilder stringBuilder = new StringBuilder();
		object[] itemArray = settingsTable.Rows[0].ItemArray;
		for (int i = 0; i < itemArray.Length; i++)
		{
			stringBuilder.AppendFormat("{0} = {1}\n", settingsTable.Columns[i].ColumnName, (itemArray[i] != null) ? itemArray[i].ToString() : "NULL");
		}
		return stringBuilder.ToString();
	}

	public DataTable ReadConflictingProjects(string sCurrency)
	{
		return _context.Dal.Working.Admin.ReadConflictingProjects(sCurrency);
	}

	public bool GetSingleCurrencyEnforced()
	{
		return _context.Dal.Operational.Admin.GetSingleCurrencyEnforced();
	}

	public void SetSingleCurrencyEnforced(bool bEnforced)
	{
		_context.Dal.Operational.Admin.SetSingleCurrencyEnforced(bEnforced);
	}

	public string GetServerCurrency()
	{
		return _context.Dal.Operational.Admin.GetServerCurrency();
	}

	public void SetServerCurrency(string currencyCode)
	{
		string text = TextConverter.CurrencySymbolFromCurrencyCode(currencyCode);
		if (!string.IsNullOrEmpty(text))
		{
			NumberFormatInfo numberFormat = _context.LocaleCulture.NumberFormat;
			short num = System.Convert.ToInt16(numberFormat.CurrencyDecimalDigits);
			if (num > 2)
			{
				num = 2;
			}
			short currencyPlacement = System.Convert.ToInt16(numberFormat.CurrencyPositivePattern);
			switch (_context.Dal.Operational.Admin.SetServerCurrency(currencyCode, text, num, currencyPlacement))
			{
			case 0:
				_context.Dal.Operational.Admin.SetServerCurrencyInWebAdmin(currencyCode);
				break;
			case 1:
				_context.Error.AddGeneralErrorTag(926315831u, ULSCat.msoulscat_PS_Administration, "Unable to update eglobal", PSErrorID.AdminGlobalUpdateFailed, currencyCode);
				break;
			case 2:
				_context.Error.AddGeneralErrorTag(926315832u, ULSCat.msoulscat_PS_Administration, "eglobal is checked out", PSErrorID.AdminGlobalCheckedOut, currencyCode);
				break;
			}
		}
		else
		{
			_context.Error.AddGeneralErrorTag(895903338u, ULSCat.msoulscat_PS_Administration, "Invalid or unknown currency code", PSErrorID.ProjectCurrencyCodeInvalid, currencyCode);
		}
	}

	public void SetPSPermModeOffPeakSyncJobId(Guid id)
	{
		_context.Dal.Operational.Admin.SetPSPermModeOffPeakSyncJobId(id);
	}

	public VersionsDataSet GetProjectProfessionalMinimumBuildNumbers()
	{
		ProjectVersions projectVersions = new ProjectVersions(_context);
		return projectVersions.GetProjectProfessionalMinimumBuildNumbers();
	}

	public void SetProjectProfessionalMinimumBuildNumbers(VersionsDataSet versions)
	{
		ProjectVersions projectVersions = new ProjectVersions(_context);
		projectVersions.SetProjectProfessionalMinimumBuildNumbers(versions);
	}

	public void UpdateUserSyncSetting(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings userSyncSetting)
	{
		if (SecurityWorker.PerformPsiSecurityModeCheck())
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)208, (ProjectEntity)21);
			_context.Dal.Operational.Admin.UpdateUserSyncSetting(userSyncSetting);
		}
	}

	public DataSet GetUserSyncConfigurations()
	{
		if (SecurityWorker.PerformPsiSecurityModeCheck())
		{
			return _context.Dal.Operational.Admin.PSPermSyncGetSyncConfigurations();
		}
		return null;
	}

	public bool ReadActualsProtected()
	{
		return _context.Dal.Operational.Admin.ReadActualsProtected();
	}

	public StatusingSettingsDataSet ReadStatusingSettings()
	{
		string[] array = new string[17]
		{
			"WADMIN_UIDFAKE", "WADMIN_DEFAULT_TRACKING_METHOD", "WADMIN_IS_TRACKING_METHOD_LOCKED", "WADMIN_PROTECT_ACTUALS", "WADMIN_STAT_LOOK_AHEAD", "WADMIN_STAT_PERIOD_TYPE", "WADMIN_TS_DEF_ENTRY_MODE_ENUM", "WADMIN_WEEK_START_ON_ENUM", "WADMIN_STAT_ENABLE_DOWNLOAD", "WADMIN_TS_OUTLOOK_DISPLAY_ENUM",
			"WADMIN_STAT_TIMESHEET_TIED", "WADMIN_TS_TIED_MODE", "WADMIN_STAT_IMPORT_LINE_CLASSES", "WADMIN_STAT_ALLOW_FREEFORM_PERIODS", "WADMIN_STAT_LOOK_AHEAD_PERIODS", "WADMIN_TS_IS_FUTURE_REP_ALLOWED", "WADMIN_TEAMTASK_MULTIASSIGN"
		};
		WebAdminDataSet.WebAdminRow webAdminRow = ReadServerConfigSettingsRow();
		StatusingSettingsDataSet statusingSettingsDataSet = new StatusingSettingsDataSet();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!statusingSettingsDataSet.StatusingSettings.HasColumn(text))
			{
				statusingSettingsDataSet.StatusingSettings.Columns.Add(text, webAdminRow.Table.Columns[text].DataType);
			}
		}
		StatusingSettingsDataSet.StatusingSettingsRow statusingSettingsRow = statusingSettingsDataSet.StatusingSettings.NewStatusingSettingsRow();
		string[] array3 = array;
		foreach (string columnName in array3)
		{
			statusingSettingsRow[columnName] = webAdminRow[columnName];
		}
		statusingSettingsDataSet.StatusingSettings.AddStatusingSettingsRow(statusingSettingsRow);
		statusingSettingsDataSet.AcceptChanges();
		return statusingSettingsDataSet;
	}

	public void UpdateStatusingSettings(StatusingSettingsDataSet dsDelta)
	{
		if (dsDelta == null)
		{
			_context.Error.AddGeneralErrorTag(896362033u, ULSCat.msoulscat_PS_Administration, "dsDelta", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		StatusingSettingsDataSet statusingSettingsDataSet = (StatusingSettingsDataSet)dsDelta.GetChanges();
		if (statusingSettingsDataSet != null)
		{
			_context.Dal.Operational.Admin.UpdateStatusingSettings(dsDelta);
		}
	}

	internal int GetFirstDayOfWeek()
	{
		int result = 0;
		StatusingSettingsDataSet statusingSettingsDataSet = ReadStatusingSettings();
		if (statusingSettingsDataSet != null && statusingSettingsDataSet.StatusingSettings != null && statusingSettingsDataSet.StatusingSettings.Count > 0 && !statusingSettingsDataSet.StatusingSettings[0].IsWADMIN_WEEK_START_ON_ENUMNull())
		{
			result = statusingSettingsDataSet.StatusingSettings[0].WADMIN_WEEK_START_ON_ENUM;
		}
		return result;
	}

	public void SetResourceEmailLanguage(int emailLcid)
	{
		_context.Dal.Operational.Notifications.SetResourceEmailLanguageId(_context.ResId, emailLcid);
	}

	public int GetResourceEmailLanguage()
	{
		return _context.Dal.Operational.Notifications.GetResourceEmailLanguageId(_context.ResId);
	}

	public int GetDatabaseTimeout(DatabaseTimeoutType timeoutType)
	{
		if (!ValidiateDatabaseTimeoutType(timeoutType))
		{
			return 0;
		}
		return _context.Dal.Operational.Admin.GetDatabaseTimeout(timeoutType);
	}

	public void SetDatabaseTimeout(DatabaseTimeoutType timeoutType, int timeout)
	{
		if (ValidiateDatabaseTimeoutType(timeoutType))
		{
			if (timeout < 30)
			{
				_context.Error.AddGeneralErrorTag(2020632184u, ULSCat.msoulscat_PS_Administration, null, PSErrorID.AdminInvalidDatabaseTimeout);
			}
			else
			{
				_context.Dal.Operational.Admin.SetDatabaseTimeout(timeoutType, timeout);
			}
		}
	}

	private bool ValidiateDatabaseTimeoutType(DatabaseTimeoutType timeoutType)
	{
		if (timeoutType != DatabaseTimeoutType.Core)
		{
			_context.Error.AddGeneralErrorTag(2020632185u, ULSCat.msoulscat_PS_Administration, null, PSErrorID.AdminInvalidDatabaseTimeoutType);
			return false;
		}
		return true;
	}

	public bool GetDatabaseReadOnlyState()
	{
		return _context.Dal.Operational.Admin.GetDatabaseReadOnlyState();
	}

	public bool IsCachingEnabled(CacheType cacheType)
	{
		return _context.Dal.Operational.Admin.GetCacheEnabledState(cacheType);
	}

	public void EnableCaching(CacheType cacheType, bool enable)
	{
		_context.Dal.Operational.Admin.SetCacheEnabledState(cacheType, enable);
	}

	public string NormalizePhonetic(string source)
	{
		StringBuilder stringBuilder = new StringBuilder(source.Length);
		for (int i = 0; i < source.Length; i++)
		{
			if ((int)source[i] >> 8 == 255)
			{
				char dest;
				int num = NormalizeFF(source, i, out dest);
				stringBuilder.Append(dest);
				i += num - 1;
			}
			else if (IsHiragana(source[i]))
			{
				stringBuilder.Append((char)rgbHiraKataMap[source[i] & 0xFF]);
			}
			else if (source[i] == '\u3000')
			{
				stringBuilder.Append(' ');
			}
			else
			{
				stringBuilder.Append(source[i]);
			}
		}
		return stringBuilder.ToString();
	}

	private int NormalizeFF(string source, int index, out char dest)
	{
		ushort num = rgbNormalizeTypeMap[source[index] & 0xFF];
		ushort num2 = rgchNormalizeMap[source[index] & 0xFF];
		int result = 1;
		ushort num3 = 0;
		if (source.Length > index + 1 && (source[index + 1] == 'ﾞ' || source[index + 1] == 'ﾟ'))
		{
			num3 = source[index + 1];
		}
		switch (num)
		{
		case 1:
			if (num3 == 65438)
			{
				result = 2;
				num2++;
			}
			break;
		case 2:
			switch (num3)
			{
			case 65438:
				result = 2;
				num2++;
				break;
			case 65439:
				result = 2;
				num2 += 2;
				break;
			}
			break;
		case 3:
			if (num3 == 65438)
			{
				result = 2;
				num2 = 12532;
			}
			break;
		}
		dest = (char)num2;
		return result;
	}

	private static bool IsHiragana(char ch)
	{
		if (('〱' <= ch && ch < '〶') || ('ぁ' <= ch && ch < 'ゕ') || ('\u3099' <= ch && ch < 'ゟ') || 'ー' == ch)
		{
			return true;
		}
		return false;
	}

	public void QueueApplyResourceCapacityTimeRange(Guid jobUid, bool forceFullSync)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dtToday = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day);
		ApplyResourceCapacityTimeRange(jobUid, dtToday, forceFullSync);
	}

	public void ApplyResourceCapacityTimeRange(Guid jobUid, DateTime dtToday, bool forceFullSync)
	{
		ReportResourceCapacityRangeUpdateMessageEx resourceCapacityMessage = new ReportResourceCapacityRangeUpdateMessageEx(dtToday, forceFullSync, isPartOfRefresh: false);
		QueueSystem.SendReportingResourcesCapacityUpdate(jobUid, _context, resourceCapacityMessage);
	}

	public object GetUserProperty(string propname)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		UserPropertiesDataSet userProperty = _context.Dal.Operational.Admin.GetUserProperty(_context.ResId, propname);
		if (userProperty.UserProperties.Rows.Count > 0)
		{
			UserPropertiesDataSet.UserPropertiesRow userPropertiesRow = userProperty.UserProperties[0];
			if (!userPropertiesRow.IsPROP_STRINGNull())
			{
				return userPropertiesRow.PROP_STRING;
			}
			if (!userPropertiesRow.IsPROP_DATANull())
			{
				byte[] pROP_DATA = userPropertiesRow.PROP_DATA;
				object obj = null;
				using MemoryStream serializationStream = new MemoryStream(pROP_DATA);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				Type[] array = new Type[1] { typeof(Guid) };
				string text = "Class: Admin Method: GetUserProperty";
				SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)array, true, true, text);
				binaryFormatter.Binder = (SerializationBinder)(object)binder;
				return binaryFormatter.Deserialize(serializationStream);
			}
		}
		return null;
	}

	public void SetUserProperty(string propname, string propstring, object propdata)
	{
		_context.Dal.Operational.Admin.SetUserProperty(_context.ResId, propname, propstring, ObjectToByteArray(propdata));
	}

	private static byte[] ObjectToByteArray(object propdata)
	{
		byte[] result = null;
		if (propdata != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, propdata);
			memoryStream.Flush();
			result = memoryStream.ToArray();
		}
		return result;
	}

	public void PersistUserWebpartProperties(string persistenceKey, string[] propnames, string[] propstrings, object[] propobjects)
	{
		if (persistenceKey == null || propnames == null || (propstrings != null && propnames.Length != propstrings.Length) || (propobjects != null && propnames.Length != propobjects.Length))
		{
			throw new ArgumentException();
		}
		_context.Error.SendTraceTag(1115403u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "PersistUserWebpartProperties: persistentKey-{0}", persistenceKey);
		UserPropertiesRecord record = new UserPropertiesRecord();
		_context.Dal.Operational.Admin.SetUserProperties(_context.ResId, propnames.Select(delegate(string propname, int idx)
		{
			record.PropName = propname + persistenceKey;
			record.PropString = ((propstrings != null && !string.IsNullOrEmpty(propstrings[idx])) ? propstrings[idx] : null);
			record.PropData = ((propobjects != null && propobjects[idx] != null) ? ObjectToByteArray(propobjects[idx]) : null);
			record.PersistKey = persistenceKey.ToLower();
			return record;
		}));
	}

	public DataSet GetUserWebpartProperties(string webpartId)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		DataSet dataSet = new DataSet();
		dataSet.Tables.Add(new DataTable());
		dataSet.Tables[0].Columns.Add(new DataColumn("NAME", typeof(string)));
		dataSet.Tables[0].Columns.Add(new DataColumn("STRING_VALUE", typeof(string)));
		dataSet.Tables[0].Columns.Add(new DataColumn("OBJECT_VALUE", typeof(object)));
		UserPropertiesDataSet userProperties = _context.Dal.Operational.Admin.GetUserProperties(_context.ResId, '%' + webpartId);
		foreach (UserPropertiesDataSet.UserPropertiesRow row in userProperties.UserProperties.Rows)
		{
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["NAME"] = row.PROP_NAME.Substring(0, row.PROP_NAME.IndexOf(webpartId, StringComparison.OrdinalIgnoreCase));
			if (!row.IsPROP_STRINGNull())
			{
				dataRow["STRING_VALUE"] = row.PROP_STRING;
			}
			else if (!row.IsPROP_DATANull())
			{
				byte[] pROP_DATA = row.PROP_DATA;
				using MemoryStream serializationStream = new MemoryStream(pROP_DATA);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				Type[] array = new Type[1] { typeof(object) };
				string text = "Class: Admin Method: GetUserWebpartProperties";
				SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)array, true, true, text);
				binaryFormatter.Binder = (SerializationBinder)(object)binder;
				dataRow["OBJECT_VALUE"] = binaryFormatter.Deserialize(serializationStream);
			}
			dataSet.Tables[0].Rows.Add(dataRow);
		}
		return dataSet;
	}

	public void DeleteUserPropertiesBasedOnPersistenceKey(string persistkey)
	{
		_context.Dal.Operational.Admin.DeleteUserPropertiesBasedOnPersistenceKey(persistkey.ToLower());
		_context.Error.SendTraceTag(1115404u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "AdminView change: DeleteUserPropertiesBasedOnPersistenceKey: {0}", persistkey);
	}

	public DepartmentsDataSet ReadDepartments(int language)
	{
		if (language <= 0)
		{
			language = _context.DefaultLCID;
		}
		return _context.Dal.Operational.Admin.ReadDepartments(language);
	}

	public DepartmentsDataSet ReadDepartmentsByEntity(Guid entityUid, Guid entityTypeUid, int language)
	{
		if (entityTypeUid != _projectEntityTypeUid && entityTypeUid != _resourceEntityTypeUid && entityTypeUid != Microsoft.Office.Project.Server.Library.Optimizer.ANALYSIS_ENTITY_UID && entityTypeUid != Microsoft.Office.Project.Server.Library.Optimizer.DRIVER_ENTITY_UID && entityTypeUid != Microsoft.Office.Project.Server.Library.Optimizer.PRIORITIZATION_ENTITY_UID && entityTypeUid != Microsoft.Office.Project.Server.Library.Workflow.EnterpriseProjectTypeEntityUid)
		{
			_context.Error.AddGeneralErrorTag(846031222u, ULSCat.msoulscat_PS_Administration, "entityTypeUid", PSErrorID.AdminInvalidEntityType);
			return null;
		}
		bool flag = false;
		if (entityTypeUid == _projectEntityTypeUid)
		{
			flag = new Security(_context).CheckUserObjectPermission(entityUid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.OpenProject);
		}
		else if (entityTypeUid == _resourceEntityTypeUid)
		{
			flag = new Security(_context).CheckUserObjectPermission(entityUid, PSSecurityObjectType.Resource, PSSecurityCategoryPermission.ViewEnterpriseResourceData);
		}
		else if (entityTypeUid == Microsoft.Office.Project.Server.Library.Optimizer.ANALYSIS_ENTITY_UID)
		{
			flag = new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ManagePortfolioAnalyses);
		}
		else if (entityTypeUid == Microsoft.Office.Project.Server.Library.Optimizer.DRIVER_ENTITY_UID)
		{
			flag = new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageDrivers);
		}
		else if (entityTypeUid == Microsoft.Office.Project.Server.Library.Optimizer.PRIORITIZATION_ENTITY_UID)
		{
			flag = new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ManagePrioritizations);
		}
		else if (entityTypeUid == Microsoft.Office.Project.Server.Library.Workflow.EnterpriseProjectTypeEntityUid)
		{
			bool[] array = new Security(_context).CheckUserGlobalPermissions(new Guid[2]
			{
				PSSecurityGlobalPermission.ManageWorkflow,
				PSSecurityGlobalPermission.NewProject
			});
			flag = array[0] || array[1];
		}
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(1702114681u, ULSCat.msoulscat_PS_Administration, "User does not have permissions to read departments by entity.", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		return ReadDepartmentsByEntityInternal(entityUid, entityTypeUid, language);
	}

	internal DepartmentsDataSet ReadDepartmentsByEntityInternal(Guid entityUid, Guid entityTypeUid, int language)
	{
		if (language <= 0)
		{
			language = _context.DefaultLCID;
		}
		return _context.Dal.Operational.Admin.ReadDepartmentsByEntity(entityUid, entityTypeUid, language);
	}

	public int[] GetAllRemindersCount(bool getCountOfTasks, bool getCountOfResourceLateTimesheets, bool getCountOfLateTimesheets, bool getCountOfAdminTaskUpdatesToApprove, bool getCountOfAdminTimesheetsPendingApproval, bool getCountOfAdminTimeOffRequestsToApprove, bool getCountOfStatusReports, bool getCountOfIssues, bool getCountOfRisks, bool getCountOfProjectTimesheetLinesPendingApproval)
	{
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewApprovals))
		{
			getCountOfAdminTaskUpdatesToApprove = false;
			getCountOfAdminTimeOffRequestsToApprove = false;
		}
		if ((getCountOfResourceLateTimesheets || getCountOfAdminTimesheetsPendingApproval || getCountOfAdminTimeOffRequestsToApprove) && !TimeSheet.CanResourceAcceptTimesheets(_context, _context.ResId))
		{
			getCountOfResourceLateTimesheets = (getCountOfAdminTimesheetsPendingApproval = (getCountOfAdminTimeOffRequestsToApprove = false));
		}
		int[] array = ReadRemindersCount(getCountOfTasks, getCountOfResourceLateTimesheets, getCountOfLateTimesheets, getCountOfAdminTaskUpdatesToApprove, getCountOfAdminTimesheetsPendingApproval, getCountOfAdminTimeOffRequestsToApprove, getCountOfStatusReports, getCountOfIssues, getCountOfRisks, getCountOfProjectTimesheetLinesPendingApproval);
		if (getCountOfStatusReports)
		{
			try
			{
				array[6] = new StatusReports(_context).GetMyOverdueStatusReportsCount();
			}
			catch (Exception ex)
			{
				array[6] = -2;
				_context.Error.AddGeneralErrorTag(842232941u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Error calling GetMyOverdueStatusReportsCount", PSErrorID.GeneralUnhandledException, ex);
			}
		}
		return array;
	}

	public FiscalYearDataSet GetAllFiscalYears()
	{
		FiscalYearDataSet fiscalYearDataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Admin.GetAllFiscalYears();
	}

	public FiscalPeriodDataSet GetFiscalMonthsByYearTyped(int fiscalYear)
	{
		FiscalPeriodDataSet fiscalPeriodDataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Admin.GetFiscalMonthsByYear(fiscalYear);
	}

	public DataSet GetOnePeriod(Guid periodUID)
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Admin.GetOnePeriod(periodUID);
	}

	public void PurgeAuditLogNoResult()
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)222, (ProjectEntity)26);
		_context.Dal.Operational.Admin.PurgeAuditLog();
	}

	public UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheetTyped(string periodList)
	{
		UnsubmittedTimesheetDataSet unsubmittedTimesheetDataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Admin.ReadPeriodsWithUnsubmittedTimesheet(periodList);
	}

	public bool SystemValidate(string validationContext, ValidationStore store, ValidationItemType item)
	{
		return SystemValidationFunctionality.SystemValidate(automaticValidation: false, _context, validationContext, store, item);
	}

	public bool SpecificItemValidate(string validationContext, ValidationStore store, ValidationItemType item, Guid itemUid)
	{
		return SystemValidationFunctionality.SpecificItemValidate(automaticValidation: false, _context, validationContext, store, item, itemUid);
	}

	internal void StoreProjectSiteBaseUrl(Guid siteUID)
	{
		_context.Dal.Operational.Admin.StoreProjectSiteBaseUrl(siteUID, SharePointHelper.GetWssServerRootUrlFromWssServerUid(siteUID));
	}

	public DatabaseQuotaAndUsage ReadDatabaseQuotaAndUsage()
	{
		IDBQuotaSettings databaseQuotaSettings = _context.Dal.DBQuota.GetDatabaseQuotaSettings();
		int readOnlyMegaByteLimit = databaseQuotaSettings.ReadOnlyMegaByteLimit;
		int usage = _context.Dal.DBQuota.CurrentDatabaseSizeMB();
		DatabaseQuotaAndUsage databaseQuotaAndUsage = new DatabaseQuotaAndUsage();
		databaseQuotaAndUsage.Quota = readOnlyMegaByteLimit;
		databaseQuotaAndUsage.Usage = usage;
		return databaseQuotaAndUsage;
	}

	public int[] ReadRemindersCount(bool getTaskReminder, bool getTimesheetResourceLateReminder, bool getTimesheetLateReminder, bool getAdminTasksUpdatesToApproveReminder, bool getAdminTimesheetsPendingApprovalReminder, bool getAdminTimeOffRequestsToApproveReminder, bool getStatusReportReminder, bool getIssueReminder, bool getRiskReminder, bool getProjectTimesheetLinesPendingApprovalReminder)
	{
		int[] array = Enumerable.Repeat(-2, 10).ToArray();
		int num = 0;
		try
		{
			DateTime today = ((getTimesheetResourceLateReminder || getTimesheetLateReminder) ? PlatformContextUtility.GetTodaysDate(_context) : DateTime.UtcNow);
			using (DataSet dataSet = _context.Dal.Operational.Admin.ReadRemindersCount(_context.ResId, today, getTaskReminder, getTimesheetResourceLateReminder, getTimesheetLateReminder, getAdminTasksUpdatesToApproveReminder, getAdminTimesheetsPendingApprovalReminder, getAdminTimeOffRequestsToApproveReminder, getStatusReportReminder, getIssueReminder, getRiskReminder, getProjectTimesheetLinesPendingApprovalReminder))
			{
				foreach (DataTable table in dataSet.Tables)
				{
					if (table.Rows.Count > 0 && !table.Rows[0].IsNull(0))
					{
						array[num] = (int)table.Rows[0][0];
					}
					num++;
				}
			}
			if (num != 10)
			{
				_context.Error.AddGeneralErrorTag(2171545u, ULSCat.msoulscat_PS_ProjectServerGeneral, "The call to ReadRemindersCount returned an invalid number of values.", PSErrorID.GeneralUnhandledException);
			}
		}
		catch (SqlException ex)
		{
			_context.Error.AddGeneralErrorTag(2171546u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Error calling ReadRemindersCount", PSErrorID.GeneralUnhandledException, ex);
		}
		return array;
	}

	public void EnqueueActiveMonitorCheckJob(Guid jobUid)
	{
		_context.Error.SendTraceTag(2486940u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Entering EnqueueActiveMonitorCheckJob JobUid: {0:D}", jobUid);
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ActiveMonitorCheck, QueueConstants.QueueMsgPriority.StandardPriority, PSUtility.NewSequentialUid(), jobUid);
		queueSender.EndMessageGroup();
		_context.Error.SendTraceTag(2486943u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Leaving EnqueueActiveMonitorCheckJob JobUid: {0}", jobUid);
	}

	public bool TryGetResPlanDataForMigrate(out DataSet resPlanData, bool includeAll)
	{
		resPlanData = _context.Dal.Operational.Admin.GetProjectDataForResPlanMigration(includeAll);
		if (resPlanData == null || resPlanData.Tables[0] == null || resPlanData.Tables[0].Rows.Count == 0)
		{
			return false;
		}
		return true;
	}

	public bool IsEmailNotificationEnabled()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		bool flag = false;
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		flag = readOnlySettings.GetValue<bool>("WADMIN_IS_NOTIFICATION_ENABLED");
		_context.SendTraceTag(7894279u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Email enabled flag is set:{0} for url:{1}.", flag, _context.Site.Url);
		if (flag)
		{
			SPSite val = new SPSite(_context.Site.ID, _context.Site.Zone, SPUserToken.SystemAccount);
			try
			{
				if (!SPUtility.IsEmailServerSet(_context.Site.RootWeb))
				{
					_context.SendTraceTag(7894281u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "SMTP server is not set on the web application:{0}.", ((SPPersistedObject)_context.Site.WebApplication).DisplayName);
					return false;
				}
				_context.SendTraceTag(17068064u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "SMTP server is set on the web application:{0}.", ((SPPersistedObject)_context.Site.WebApplication).DisplayName);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return flag;
	}

	public void SetEmailNotifications(bool enabled)
	{
		WebAdminDataSet settings = ServerSettings.GetSettings(_context);
		bool flag = System.Convert.ToBoolean(settings.WebAdmin.Rows[0]["WADMIN_IS_NOTIFICATION_ENABLED"], CultureInfo.InvariantCulture);
		if (flag != enabled)
		{
			settings.WebAdmin.Rows[0]["WADMIN_IS_NOTIFICATION_ENABLED"] = enabled;
			UpdateServerConfigSettings(settings);
			ULS.SendTraceTag(7894282u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Updated current pwa instance email notification state to [{0}] for site:{1}.", enabled, _context.Site.Url);
		}
		else
		{
			_context.Error.AddGeneralErrorTag(7894283u, ULSCat.msoulscat_PS_ProjectNotifications, "Email Notification is already set to [{0}]", PSErrorID.GeneralInvalidOperation, enabled);
		}
	}

	public bool IsReportingRollupFeatureEnabled()
	{
		if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ReportingTimephasedRollup) && TimephasedReportingSyncModeDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			return TimephasedReportingSyncMode2DatabaseUpgrade.IsInstalled(_context.Dal);
		}
		return false;
	}

	public int GetReportingTimephasedMode()
	{
		WebAdminDataSet settings = ServerSettings.GetSettings(_context);
		return System.Convert.ToInt16(settings.WebAdmin.Rows[0]["WADMIN_REPORTING_TP_SYNCMODE"]);
	}

	public void SetReportingTimephasedMode(int timephasedMode)
	{
		if (!Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode), timephasedMode))
		{
			_context.Error.AddGeneralErrorTag(22816290u, ULSCat.msoulscat_PS_Administration, "Invalid value for Reporting Time phased mode.", PSErrorID.GeneralInvalidOperation);
		}
		else
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)225, (ProjectEntity)21);
		}
		WebAdminDataSet settings = ServerSettings.GetSettings(_context);
		settings.WebAdmin.Rows[0]["WADMIN_REPORTING_TP_SYNCMODE"] = timephasedMode;
		UpdateServerConfigSettings(settings);
		ULS.SendTraceTag(22816291u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Updated Reporting Time-phased mode to {0} for site:{1}.", (Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode)timephasedMode, _context.Site.Url);
	}
}
