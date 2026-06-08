using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PSPermissionSyncState
{
	internal struct SyncStateRow
	{
		public Guid ResUid;

		public string LoginName;

		public Guid FeaActUid;

		public Guid ProjUid;

		public RowState State;
	}

	internal enum RowState
	{
		Unchanged,
		Added,
		Deleted
	}

	private IPlatformContext _context;

	private IEnumerable<SyncStateRow> _globalPermissions;

	private IEnumerable<Guid> _affectedProjectSites;

	private ISet<Guid> _affectedResources;

	public Guid StateUid { get; private set; }

	public IEnumerable<SyncStateRow> GlobalPermissions
	{
		get
		{
			if (_globalPermissions == null)
			{
				_globalPermissions = GetPermissionStates(Guid.Empty);
			}
			return _globalPermissions;
		}
	}

	public IEnumerable<Guid> AffectedProjectSites
	{
		get
		{
			if (_affectedProjectSites == null)
			{
				_affectedProjectSites = from r in _context.Dal.Security.PSPermSyncReadAffectedProjects(StateUid).Tables[0].Rows.OfType<DataRow>()
					where (Guid)r["PROJ_UID"] != Guid.Empty
					select (Guid)r["PROJ_UID"];
			}
			return _affectedProjectSites;
		}
	}

	public ISet<Guid> AffectedResources
	{
		get
		{
			if (_affectedResources == null)
			{
				_affectedResources = (from r in _context.Dal.Security.PSPermSyncReadAffectedResources(StateUid).Tables[0].Rows.OfType<DataRow>()
					select PSDataTable.GetColumnAsGuid(r, "RES_UID")).ToSet();
			}
			return _affectedResources;
		}
	}

	public PSPermissionSyncState(IPlatformContext context, Guid stateUid)
	{
		_context = context;
		StateUid = stateUid;
	}

	public IEnumerable<SyncStateRow> GetCategoryPermissions(Guid projUid)
	{
		return GetPermissionStates(projUid);
	}

	public void DeletePermissionState(Guid projUid)
	{
		_context.Dal.Security.PSPermSyncDeletePermissionState(StateUid, projUid);
		_context.Error.SendTraceTag(811858u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DeletePermissionState: Permission sync state ({0}) for project ({1}) has been deleted", StateUid, projUid);
	}

	private IEnumerable<SyncStateRow> GetPermissionStates(Guid projUid)
	{
		_context.Error.SendTraceTag(811859u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "GetPermissionStates: Retrieving permissions states for project ({0})", projUid);
		DataSet dataSet = _context.Dal.Security.PSPermSyncReadPermissionState(StateUid, projUid);
		return from r in dataSet.Tables[0].Rows.OfType<DataRow>()
			select new SyncStateRow
			{
				ResUid = (Guid)r["RES_UID"],
				LoginName = (string)r["WRES_CLAIMS_ACCOUNT"],
				ProjUid = (Guid)r["PROJ_UID"],
				FeaActUid = (Guid)r["WSEC_FEA_ACT_UID"],
				State = (RowState)(byte)r["ROW_STATE"]
			};
	}

	public static bool IsEmpty(PSPermissionSyncState state)
	{
		if (state != null)
		{
			return state.StateUid == Guid.Empty;
		}
		return true;
	}
}
