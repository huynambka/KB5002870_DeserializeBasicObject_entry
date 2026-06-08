using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StaticViewFieldsCache : IViewFieldCache<StaticViewFieldsData.StaticViewFieldData>
{
	protected bool isResourceManagementFeatureEnabled;

	private bool ProjectCenterWorkflowFieldsInstalled;

	private static HashSet<Guid> ProjectCenterWorkflowFields = new HashSet<Guid>
	{
		StaticViewFieldsData.FieldUID.WorkflowCreatedDate,
		StaticViewFieldsData.FieldUID.WorkflowError,
		StaticViewFieldsData.FieldUID.WorkflowErrorResponseCode,
		StaticViewFieldsData.FieldUID.WorkflowInstanceUid,
		StaticViewFieldsData.FieldUID.WorkflowOwner,
		StaticViewFieldsData.FieldUID.WorkflowSubmittedDate
	};

	private static ViewFieldIndexManager<StaticViewFieldsData.StaticViewFieldData> StaticFieldIndexManager = ViewFieldIndexManager<StaticViewFieldsData.StaticViewFieldData>.BuildFromStaticViewFields();

	public StaticViewFieldsData.StaticViewFieldData this[PWAViewType pwaViewTypes, Guid fieldUid] => GetAllFieldsForViewType(pwaViewTypes).FirstOrDefault((StaticViewFieldsData.StaticViewFieldData field) => field.Uid == fieldUid);

	public StaticViewFieldsData.StaticViewFieldData this[Guid uid]
	{
		get
		{
			if (isResourceManagementFeatureEnabled ? (uid == ViewFieldUid.ResourcePlanExists) : (uid == ViewConstants.ResourceRequiresEngagements))
			{
				return null;
			}
			if (!ProjectCenterWorkflowFieldsInstalled && ProjectCenterWorkflowFields.Contains(uid))
			{
				return null;
			}
			return StaticFieldIndexManager[uid];
		}
	}

	public StaticViewFieldsCache(IPlatformContext context)
	{
		isResourceManagementFeatureEnabled = GetResourceManagementFlightEnabled(context);
		ProjectCenterWorkflowFieldsInstalled = GetWorkflowFieldsInstalled(context);
	}

	protected virtual bool GetResourceManagementFlightEnabled(IPlatformContext context)
	{
		return Engagement.IsResourceEngagementsFeatureEnabled(context);
	}

	protected virtual bool GetWorkflowFieldsInstalled(IPlatformContext context)
	{
		return ProjectCenterWorkflowFieldsDatabaseUpgrade.IsInstalled(context.Dal);
	}

	public IEnumerable<StaticViewFieldsData.StaticViewFieldData> GetFieldsWithSqlName(string fieldNameSql)
	{
		IEnumerable<StaticViewFieldsData.StaticViewFieldData> enumerable = ((!isResourceManagementFeatureEnabled) ? (from field in StaticFieldIndexManager.GetFieldsWithSqlName(fieldNameSql)
			where field.Uid != ViewConstants.ResourceRequiresEngagements
			select field) : (from fld in StaticFieldIndexManager.GetFieldsWithSqlName(fieldNameSql)
			where fld.Uid != ViewFieldUid.ResourcePlanExists
			select fld));
		if (!ProjectCenterWorkflowFieldsInstalled)
		{
			enumerable = enumerable.Where((StaticViewFieldsData.StaticViewFieldData field) => !ProjectCenterWorkflowFields.Contains(field.Uid));
		}
		return enumerable;
	}

	public IEnumerable<StaticViewFieldsData.StaticViewFieldData> GetAllFieldsForViewType(PWAViewType viewType)
	{
		IEnumerable<StaticViewFieldsData.StaticViewFieldData> allFieldsForViewType = StaticFieldIndexManager.GetAllFieldsForViewType(viewType);
		allFieldsForViewType = ((!isResourceManagementFeatureEnabled) ? allFieldsForViewType.Where((StaticViewFieldsData.StaticViewFieldData field) => field.Uid != ViewConstants.ResourceRequiresEngagements) : allFieldsForViewType.Where((StaticViewFieldsData.StaticViewFieldData f) => f.Uid != ViewFieldUid.ResourcePlanExists));
		if (!ProjectCenterWorkflowFieldsInstalled)
		{
			allFieldsForViewType = allFieldsForViewType.Where((StaticViewFieldsData.StaticViewFieldData field) => !ProjectCenterWorkflowFields.Contains(field.Uid));
		}
		return allFieldsForViewType;
	}

	public bool IsFieldUidInView(PWAViewType viewType, Guid fieldUid)
	{
		if (isResourceManagementFeatureEnabled ? (fieldUid == ViewFieldUid.ResourcePlanExists) : (fieldUid == ViewConstants.ResourceRequiresEngagements))
		{
			return false;
		}
		if (!ProjectCenterWorkflowFieldsInstalled && ProjectCenterWorkflowFields.Contains(fieldUid))
		{
			return false;
		}
		return StaticFieldIndexManager.IsFieldUidInView(viewType, fieldUid);
	}

	internal static void WarmUp()
	{
		_ = StaticFieldIndexManager[StaticViewFieldsData.FieldsArray[0].Uid];
	}
}
