using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class BackEndContainerInfo : ContainerInfo
{
	private readonly Entity _entity;

	internal override int PIDMask => _entity.WinProjIdMask;

	internal override int CustomPIDMask
	{
		get
		{
			if (ContainerID.Project != base.ContainerID)
			{
				return PIDMask;
			}
			return EntityCollection.Entities.TaskEntity.WinProjIdMask | 0x200000;
		}
	}

	internal override int GuidPid => _containerID switch
	{
		ContainerID.Calendar => 222298139, 
		ContainerID.Project => 37748777, 
		ContainerID.Task => 188744823, 
		ContainerID.Resource => 205521624, 
		ContainerID.Assignment => 255853180, 
		ContainerID.Link => 239075349, 
		ContainerID.LookupTableStructure => 373293075, 
		ContainerID.EnterpriseCalendar => 222298139, 
		ContainerID.EnterpriseResource => 205521624, 
		ContainerID.EnterpriseAssignment => 255853180, 
		ContainerID.Sprint => 1044381698, 
		ContainerID.BoardColumn => 1010827266, 
		_ => throw new Exception($"Unknown backend container id: {_containerID}"), 
	};

	internal override string GuidColName => _containerID switch
	{
		ContainerID.Calendar => "CAL_UID", 
		ContainerID.Project => "PROJ_UID", 
		ContainerID.Task => "TASK_UID", 
		ContainerID.Resource => "RES_UID", 
		ContainerID.Assignment => "ASSN_UID", 
		ContainerID.Link => "LINK_UID", 
		ContainerID.LookupTableStructure => "LT_STRUCT_UID", 
		ContainerID.EnterpriseCalendar => "CAL_UID", 
		ContainerID.EnterpriseResource => "RES_UID", 
		ContainerID.EnterpriseAssignment => "ASSN_UID", 
		ContainerID.Sprint => "CONTAINER_UID", 
		ContainerID.BoardColumn => "CONTAINER_UID", 
		_ => throw new Exception($"Unknown backend container id: {_containerID}"), 
	};

	internal override bool HasBaselineProperties
	{
		get
		{
			if (ContainerID.Assignment != _containerID && ContainerID.Resource != _containerID)
			{
				return ContainerID.Task == _containerID;
			}
			return true;
		}
	}

	internal BackEndContainerInfo(ContainerID containerID, Guid entityTypeGuid, IPlatformContext context)
		: base(containerID, entityTypeGuid, context)
	{
		switch (containerID)
		{
		case ContainerID.Calendar:
			_entity = EntityCollection.Entities.CalendarEntity;
			break;
		case ContainerID.Project:
			_entity = EntityCollection.Entities.ProjectEntity;
			break;
		case ContainerID.Task:
			_entity = EntityCollection.Entities.TaskEntity;
			break;
		case ContainerID.Resource:
			_entity = EntityCollection.Entities.ResourceEntity;
			break;
		case ContainerID.Assignment:
			_entity = EntityCollection.Entities.AssignmentEntity;
			break;
		case ContainerID.Link:
			_entity = EntityCollection.Entities.ConstraintEntity;
			break;
		case ContainerID.LookupTableStructure:
			_entity = EntityCollection.Entities.OutlineCodeEntity;
			break;
		case ContainerID.EnterpriseCalendar:
			_entity = EntityCollection.Entities.CalendarEntity;
			break;
		case ContainerID.EnterpriseResource:
			_entity = EntityCollection.Entities.ResourceEntity;
			break;
		case ContainerID.EnterpriseAssignment:
			_entity = EntityCollection.Entities.AssignmentEntity;
			break;
		case ContainerID.Sprint:
			_entity = EntityCollection.Entities.SprintEntity;
			break;
		case ContainerID.BoardColumn:
			_entity = EntityCollection.Entities.BoardColumnEntity;
			break;
		default:
			throw new Exception($"Unknown backend container id: {containerID}");
		case ContainerID.CustomField:
		case ContainerID.LookupTable:
		case ContainerID.LookupTableMask:
			break;
		}
	}

	internal override Property GetProperty(int pid)
	{
		return _entity.GetProperty(pid);
	}

	internal override bool IsCompressedProperty(int pid)
	{
		return _containerID switch
		{
			ContainerID.Calendar => 222298143 == pid, 
			ContainerID.Project => 37753796 == pid, 
			ContainerID.Task => 188744829 == pid, 
			ContainerID.Resource => 205521628 == pid, 
			ContainerID.Assignment => 255853184 == pid, 
			ContainerID.Link => 239075352 == pid, 
			ContainerID.LookupTableStructure => 373293080 == pid, 
			ContainerID.EnterpriseCalendar => 222298143 == pid, 
			ContainerID.EnterpriseResource => 205521628 == pid, 
			ContainerID.EnterpriseAssignment => 255853184 == pid, 
			ContainerID.Sprint => 1044381710 == pid, 
			ContainerID.BoardColumn => 1010827274 == pid, 
			_ => false, 
		};
	}
}
