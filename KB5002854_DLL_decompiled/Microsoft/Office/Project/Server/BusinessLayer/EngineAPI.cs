using System;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EngineAPI : BusinessObject
{
	public EngineAPI(IPlatformContext context)
		: base(context)
	{
	}

	public string OpenProject(string sessionIdToken, Guid projectGuid, bool inVisibilitySyncMode = false)
	{
		if (!string.IsNullOrEmpty(sessionIdToken))
		{
			PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(sessionIdToken);
			Guid id = ((SPPersistedObject)SPServer.Local).Id;
			if (id != pcsSessionInfo.ServerUid)
			{
				throw new InvalidOperationException("OpenProject was routed to the wrong endpoint!");
			}
		}
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectView,
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
		}) || !_context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		}, projectGuid))
		{
			return string.Empty;
		}
		EngineSessionState sessionState = EngineSessionState.Initialized;
		EngineSessionType sessionType = (inVisibilitySyncMode ? EngineSessionType.VisibilityModeSync : EngineSessionType.SWP);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		return calcServiceProxy.OpenProjectRemappedProject(projectGuid, projectGuid, ref sessionState, sessionType);
	}

	public void SaveProject(string sessionIdToken, Guid projectGuid, Guid jobGuid, Guid sessionUid)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		EngineSessionState sessionState = EngineSessionState.OpenedProject;
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.SaveProject(sessionIdToken, jobGuid, sessionUid, saveSync: false, ref sessionState);
	}

	public void CloseProject(string sessionIdToken, Guid projectGuid)
	{
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectView,
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
		}) || !_context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		}, projectGuid))
		{
			return;
		}
		EngineSessionState sessionState = EngineSessionState.OpenedProject;
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.CloseProject(sessionIdToken, projectGuid, ref sessionState);
	}

	public void CreateTask(string sessionIdToken, Guid projectGuid, Guid newTaskGuid, Guid taskAfterGuid, int outlineLevel, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		CreateTaskValue baseValue = new CreateTaskValue(newTaskGuid, taskAfterGuid, outlineLevel, _context.ResId);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Task, newTaskGuid, new OperationChange(baseValue), changeNumber);
	}

	public void CreateAssignment(string sessionIdToken, Guid projectGuid, Guid assignmentGuid, Guid taskGuid, Guid resourceGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		CreateAssignmentValue baseValue = new CreateAssignmentValue(assignmentGuid, taskGuid, resourceGuid);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Assignment, assignmentGuid, new OperationChange(baseValue), changeNumber);
	}

	public void CreateResource(string sessionIdToken, Guid projectGuid, Guid resourceGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		CreateResourceValue baseValue = new CreateResourceValue(resourceGuid);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Resource, resourceGuid, new OperationChange(baseValue), changeNumber);
	}

	public void CreateLink(string sessionIdToken, Guid projectGuid, Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		CreateLinkValue baseValue = new CreateLinkValue(linkGuid, predecessorTaskGuid, successorTaskGuid);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Constraint, linkGuid, new OperationChange(baseValue), changeNumber);
	}

	public void DeleteData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		DeleteEntityValue baseValue = new DeleteEntityValue(entityType, entityGuid);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, entityType, entityGuid, new OperationChange(baseValue), changeNumber);
	}

	public void Undo(string sessionIdToken, Guid projectGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.Undo(sessionIdToken, changeNumber);
	}

	public void Redo(string sessionIdToken, Guid projectGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.Redo(sessionIdToken, changeNumber);
	}

	public void IndentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		MoteTaskValue baseValue = new MoteTaskValue(taskGuid, fDemote: true);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Task, taskGuid, new OperationChange(baseValue), changeNumber);
	}

	public void OutdentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		MoteTaskValue baseValue = new MoteTaskValue(taskGuid, fDemote: false);
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, EntityType.Task, taskGuid, new OperationChange(baseValue), changeNumber);
	}

	public void SetBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.SetBaseline(sessionIdToken, baselineNum, changeNumber);
	}

	public void ClearBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ClearBaseline(sessionIdToken, baselineNum, changeNumber);
	}

	public void UpdateData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid, object workerData, int changeNumber)
	{
		if (!_context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProject, projectGuid))
		{
			return;
		}
		BaseValue baseValue;
		if (entityType == EntityType.Invalid || entityType == EntityType.Project)
		{
			baseValue = new StringValue(workerData.ToString());
		}
		else
		{
			Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(entityType);
			string tableNameFromEntityType = EngineUtil.GetTableNameFromEntityType(entityType);
			string baselineTableNameFromEntityType = EngineUtil.GetBaselineTableNameFromEntityType(entityType);
			Property property = entityFromEntityType.GetProperty(tableNameFromEntityType + "." + propertyId);
			if (property == null && !string.IsNullOrEmpty(baselineTableNameFromEntityType))
			{
				property = entityFromEntityType.GetProperty(baselineTableNameFromEntityType + "." + propertyId);
			}
			switch (property.Type)
			{
			case PropertyType.BoolEng96:
			case PropertyType.YesNoEng96:
				baseValue = PCSTypeConverter<BooleanConverter>.Instance.Convert(workerData);
				break;
			case PropertyType.LongEng96:
				baseValue = PCSTypeConverter<LongConverter>.Instance.Convert(workerData);
				break;
			case PropertyType.GuidEng96:
				baseValue = PCSTypeConverter<GuidConverter>.Instance.Convert(workerData);
				break;
			case PropertyType.DoubleEng96:
				baseValue = PCSTypeConverter<DoubleConverter>.Instance.Convert(workerData);
				break;
			case PropertyType.LinkEng96:
				baseValue = PCSTypeConverter<LinkConverter>.Instance.Convert(workerData);
				break;
			default:
				baseValue = PCSTypeConverter<StringConverter>.Instance.Convert(workerData.ToString());
				break;
			}
		}
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		calcServiceProxy.ApplyChange(sessionIdToken, entityType, entityGuid, new BatchDataChange((uint)winProjPid, baseValue), changeNumber);
	}

	public object ReadData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid)
	{
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ViewProjectView,
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional
		}) || !_context.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter
		}, projectGuid))
		{
			return string.Empty;
		}
		GetProjectDataInfo getProjectDataInfo = new GetProjectDataInfo();
		GetProjectTableDataInfo item = new GetProjectTableDataInfo(new uint[1] { (uint)winProjPid }, entityType, null, setView: true);
		getProjectDataInfo.data.Add(item);
		ProjectData projectData;
		using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken))
		{
			projectData = calcServiceProxy.ReadProjectData(sessionIdToken, getProjectDataInfo);
		}
		ProjectTableData projectTableData = projectData.data.Single((ProjectTableData x) => x.tableType == EngineUtil.GetPCSTableTypeFromEntityType(entityType));
		Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData entityData = projectTableData.data.First((Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData x) => x.row == entityGuid);
		Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(entityType);
		string tableNameFromEntityType = EngineUtil.GetTableNameFromEntityType(entityType);
		string baselineTableNameFromEntityType = EngineUtil.GetBaselineTableNameFromEntityType(entityType);
		Property property = entityFromEntityType.GetProperty(tableNameFromEntityType + "." + propertyId);
		if (property == null && !string.IsNullOrEmpty(baselineTableNameFromEntityType))
		{
			property = entityFromEntityType.GetProperty(baselineTableNameFromEntityType + "." + propertyId);
		}
		int num = projectTableData.pids.ToList().IndexOf(winProjPid);
		if (num == -1 && ManualFieldUtil.IsBaselineTextField(propertyId))
		{
			string text = ManualFieldUtil.ManTextKeyToManKey(propertyId);
			property = entityFromEntityType.GetProperty(baselineTableNameFromEntityType + "." + text);
			num = projectTableData.pids.ToList().IndexOf(property.WinprojPid);
		}
		if (num == -1)
		{
			num = 0;
		}
		BaseValue baseValue = entityData.values.ElementAt(num);
		if (baseValue.Simple)
		{
			return baseValue.GetData();
		}
		if (baseValue is FreeformValue)
		{
			return GetTextOrDataFromBaseValue(property, baseValue);
		}
		return null;
	}

	private static object GetTextOrDataFromBaseValue(Property prop, BaseValue bv)
	{
		FreeformValue freeformValue = bv as FreeformValue;
		string text = freeformValue.text;
		long data = freeformValue.data;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return Project.ConvertWinProjDataToJSSerializer(prop, data);
	}
}
