using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowActivities : BusinessObject
{
	private const string TitleFieldName = "Title";

	private Security _securityWorkerObject;

	private bool isProjectOwnerCustomMapped;

	private Lazy<IntrinsicFieldAccess[]> _comparePropertyIntrinsicFields;

	private Lazy<IntrinsicFieldAccess[]> _propertyContainsIntrinsicFields;

	private Lazy<IntrinsicFieldAccess[]> _readPropertyIntrinsicFields;

	private Lazy<IntrinsicFieldAccess[]> _updatePropertyIntrinsicFields;

	internal IntrinsicFieldAccess[] ComparePropertyIntrinsicFields => _comparePropertyIntrinsicFields.Value;

	internal IntrinsicFieldAccess[] PropertyContainsIntrinsicFields => _propertyContainsIntrinsicFields.Value;

	internal IntrinsicFieldAccess[] ReadPropertyIntrinsicFields => _readPropertyIntrinsicFields.Value;

	internal IntrinsicFieldAccess[] UpdatePropertyIntrinsicFields => _updatePropertyIntrinsicFields.Value;

	public WorkflowActivities(IPlatformContext context)
		: base(context)
	{
		_comparePropertyIntrinsicFields = new Lazy<IntrinsicFieldAccess[]>(() => new IntrinsicFieldAccess[13]
		{
			new NameIntrinsicField(),
			new CreatedDateIntrinsicField(),
			new ProjectTypeIntrinsicField(),
			new LastPublishedDateIntrinsicField(),
			new StartDateIntrinsicField(),
			new FinishDateIntrinsicField(),
			new OwnerIntrinsicField(),
			new PercentCompleteIntrinsicField(),
			new PercentCompleteWF4IntrinsicField(),
			new OptimizerDecisionIntrinsicField(),
			new PlannerDecisionIntrinsicField(),
			new ApprovedStartIntrinsicField(),
			new ApprovedEndIntrinsicField()
		});
		_propertyContainsIntrinsicFields = new Lazy<IntrinsicFieldAccess[]>(() => new IntrinsicFieldAccess[2]
		{
			new NameIntrinsicField(),
			new OwnerIntrinsicField()
		});
		_readPropertyIntrinsicFields = new Lazy<IntrinsicFieldAccess[]>(() => new IntrinsicFieldAccess[17]
		{
			new NameIntrinsicField(),
			new CreatedDateIntrinsicField(),
			new ProjectTypeIntrinsicField(),
			new LastPublishedDateIntrinsicField(),
			new StartDateIntrinsicField(),
			new FinishDateIntrinsicField(),
			new OwnerIntrinsicField(),
			new OwnerNameIntrinsicField(_context),
			new OwnerDisplayNameIntrinsicField(_context),
			new OwnerEmailIntrinsicField(_context),
			new PercentCompleteIntrinsicField(),
			new PercentCompleteWF4IntrinsicField(),
			new OptimizerDecisionIntrinsicField(),
			new PlannerDecisionIntrinsicField(),
			new ApprovedStartIntrinsicField(),
			new ApprovedEndIntrinsicField(),
			new ProjectUidIntrinsicField()
		});
		_updatePropertyIntrinsicFields = new Lazy<IntrinsicFieldAccess[]>(() => new IntrinsicFieldAccess[3]
		{
			new NameIntrinsicField(),
			new OwnerIntrinsicField(),
			new StartDateIntrinsicField()
		});
	}

	public Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	private bool CheckProjectPermissions(Guid projectId, Guid[] permissionIds)
	{
		bool flag = true;
		for (int i = 0; i < permissionIds.Length; i++)
		{
			flag &= CheckProjectPermission(projectId, permissionIds[i]);
		}
		return flag;
	}

	private bool CheckProjectPermission(Guid projectId, Guid permissionId)
	{
		bool flag = GetSecurityWorkerObject().CheckUserProjectPermission(projectId, permissionId);
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(83106u, ULSCat.msoulscat_PS_PWAWorkflow, string.Format(CultureInfo.InvariantCulture, "Project = {0}, Permission = {1}", new object[2] { projectId, permissionId }), PSErrorID.GeneralCategoryPermissionDenied);
		}
		return flag;
	}

	public CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308253u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "Ideation", webId, "listId", listId, "itemId", itemId, "eptId", eptId, "SiteId", _context.SiteId);
		CreateProjectFromListItemResultInfo createProjectFromListItemResultInfo = new CreateProjectFromListItemResultInfo();
		using IIdeasListWrapper ideasListWrapper = new IdeasListWrapper(_context, webId, listId, itemId);
		if (!ValidateNewIdea(ideasListWrapper, _context.Error, out var projectExists))
		{
			createProjectFromListItemResultInfo.projectName = ideasListWrapper["Title"] as string;
			createProjectFromListItemResultInfo.projUid = Guid.Empty;
			createProjectFromListItemResultInfo.AddError(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_ERRMSG_CREATE_PROJ", _context.LanguageCulture), ideasListWrapper["Title"] as string));
			return createProjectFromListItemResultInfo;
		}
		if (projectExists)
		{
			_context.Error.SendTraceTag(5629464u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "CreateProjectFromListItem called more than once for the item WebId:{0} ListId:{1} ItemId:{2} EptId:{3} ProjectUid:{4}", webId, listId, itemId, eptId, ideasListWrapper.ProjectUid);
			bool flag = false;
			if (ideasListWrapper.ProjectPublishJobId == Guid.Empty)
			{
				flag = true;
			}
			else
			{
				QueueSystem queueSystem = new QueueSystem(_context);
				string errorString;
				QueueConstants.JobState jobCompletionState = queueSystem.GetJobCompletionState(ideasListWrapper.ProjectPublishJobId, out errorString);
				if (jobCompletionState != QueueConstants.JobState.Canceled && jobCompletionState != QueueConstants.JobState.CorrelationBlocked && jobCompletionState != QueueConstants.JobState.Failed && jobCompletionState != QueueConstants.JobState.SendIncomplete)
				{
					flag = true;
				}
			}
			if (flag)
			{
				createProjectFromListItemResultInfo.projectName = ideasListWrapper["Title"] as string;
				createProjectFromListItemResultInfo.projUid = ideasListWrapper.ProjectUid;
				createProjectFromListItemResultInfo.AddWarning(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_WARNING_PROJ_ALREADY_CREATED", _context.LanguageCulture), ideasListWrapper["Title"] as string));
				return createProjectFromListItemResultInfo;
			}
			_context.Error.SendTraceTag(5629465u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Queue job for publishing project failed. Will try creating another project for the list item.");
		}
		ProjectDataSet projectDataSet = new ProjectDataSet();
		ProjectDataSet.ProjectRow projectRow = FillNewProjectRow(ideasListWrapper, _context.Error, eptId, projectDataSet);
		FillProjectFields(ideasListWrapper, projectDataSet, projectRow, createProjectFromListItemResultInfo);
		createProjectFromListItemResultInfo.projUid = projectRow.PROJ_UID;
		if (!isProjectOwnerCustomMapped)
		{
			projectDataSet.Project[0].SetProjectOwnerIDNull();
		}
		if (_context.Dal.Working.Project.CheckProjectNameExists(projectRow.PROJ_NAME))
		{
			string uniqueProjectName = GetUniqueProjectName(projectRow.PROJ_NAME);
			if (string.IsNullOrEmpty(uniqueProjectName))
			{
				_context.Error.SendTraceTag(7345496u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Could not create an unique project name for list item named '{0}'", PIIUtility.FormatForPIIScrub(projectRow.PROJ_NAME));
				createProjectFromListItemResultInfo.projectName = projectRow.PROJ_NAME;
				createProjectFromListItemResultInfo.projUid = Guid.Empty;
				createProjectFromListItemResultInfo.AddError(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_ERRMSG_CREATE_PROJ", _context.LanguageCulture), projectRow.PROJ_NAME));
				return createProjectFromListItemResultInfo;
			}
			projectRow.PROJ_NAME = uniqueProjectName;
		}
		createProjectFromListItemResultInfo.projectName = projectRow.PROJ_NAME;
		Workflow workflow = new Workflow(_context);
		WorkflowDataSet workflowDataSet = workflow.ReadEnterpriseProjectType(eptId);
		if (workflowDataSet.EnterpriseProjectType.Count < 1)
		{
			_context.Error.SendTraceTag(7345497u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Invalid EPTId '{0}'", eptId);
			createProjectFromListItemResultInfo.projUid = Guid.Empty;
			createProjectFromListItemResultInfo.AddError(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_ERRMSG_CREATE_PROJ", _context.LanguageCulture), projectRow.PROJ_NAME));
			return createProjectFromListItemResultInfo;
		}
		Guid projectModeFeatureUID = (workflowDataSet.EnterpriseProjectType[0].IS_MANAGED_PROJECT ? WSS.PWSManagedFeatureUid : WSS.PWSVisibilityFeatureUid);
		Project project = new Project(_context);
		_context.Error.ClearAllErrors();
		project.QueueCreateProject_WithoutRequiredCF(projectRow.PROJ_UID, projectDataSet, validateOnly: false);
		_context.Error.SendTraceTag(83136u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Called QueueCreateProject for project {0}", projectRow.PROJ_UID);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(7345498u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "QueueCreateProject call failed for project {0}", projectRow.PROJ_UID);
			createProjectFromListItemResultInfo.projUid = Guid.Empty;
			createProjectFromListItemResultInfo.AddError(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_ERRMSG_CREATE_PROJ", _context.LanguageCulture), projectRow.PROJ_NAME));
			return createProjectFromListItemResultInfo;
		}
		Guid guid = PSUtility.NewSequentialUid();
		project.QueuePublish(guid, projectRow.PROJ_UID, fullPublish: true, new ProjectSiteConfiguration(string.Empty, projectModeFeatureUID), PSSecurityCategoryPermission.PublishProject, bypassOwnerValidation: false, addIdeaListLink: true);
		_context.Error.SendTraceTag(83137u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Called QueuePublish for project {0}", projectRow.PROJ_UID);
		_context.Error.SendTraceTag(5629466u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Adding idea list link for project {0}", projectRow.PROJ_UID);
		ideasListWrapper.ProjectUid = projectRow.PROJ_UID;
		ideasListWrapper.ProjectPublishJobId = guid;
		_context.Error.SendTraceTag(5629467u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Added idea list link for project {0}", projectRow.PROJ_UID);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308254u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "Ideation");
		return createProjectFromListItemResultInfo;
	}

	private string GetUniqueProjectName(string name)
	{
		for (int i = 0; i < 100; i++)
		{
			string text = "_" + i.ToString(CultureInfo.CurrentCulture);
			if (name.Length + text.Length > Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN)
			{
				name = name.Remove(Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN - text.Length);
			}
			string text2 = name + text;
			if (text2.Length > Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN)
			{
				_context.Error.SendTraceTag(267142u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Generated unique name exceeds max project name length {0}", PIIUtility.FormatForPIIScrub(text2));
				return string.Empty;
			}
			if (!_context.Dal.Working.Project.CheckProjectNameExists(text2))
			{
				return text2;
			}
		}
		_context.Error.SendTraceTag(267143u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Unable to generate unique name for {0}", PIIUtility.FormatForPIIScrub(name));
		return string.Empty;
	}

	internal static bool ValidateNewIdea(IIdeasListWrapper idea, IPSError error, out bool projectExists)
	{
		projectExists = false;
		try
		{
			if (idea.ProjectUid != Guid.Empty)
			{
				error.SendTraceTag(83139u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Already created project {0}", idea.ProjectUid);
				projectExists = true;
			}
			return true;
		}
		catch (ArgumentException ex)
		{
			error.AddGeneralErrorTag(83140u, ULSCat.msoulscat_PS_PWAWorkflow, "CreateProjectFromListItem", PSErrorID.WorkflowActivityInvalidArgument, ex);
		}
		return false;
	}

	internal ProjectDataSet.ProjectRow FillNewProjectRow(IIdeasListWrapper idea, IPSError error, Guid eptId, ProjectDataSet pDS)
	{
		try
		{
			ProjectDataSet.ProjectRow projectRow = pDS.Project.NewProjectRow();
			projectRow.PROJ_TYPE = 0;
			projectRow.ENTERPRISE_PROJECT_TYPE_UID = eptId;
			projectRow.PROJ_UID = PSUtility.NewSequentialUid();
			projectRow.IDEA_WEB_UID = idea.WebId;
			projectRow.IDEA_LIST_UID = idea.ListId;
			projectRow.IDEA_ITEM_ID = idea.ItemId;
			projectRow.PROJ_NAME = ScrubProjectName(idea["Title"] as string) ?? PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_DEFAULT_PROJ_NAME", _context.LanguageCulture);
			pDS.Project.AddProjectRow(projectRow);
			return projectRow;
		}
		catch (ArgumentException ex)
		{
			error.AddGeneralErrorTag(83141u, ULSCat.msoulscat_PS_PWAWorkflow, "CreateProjectFromListItem", PSErrorID.WorkflowActivityInvalidArgument, ex);
		}
		return null;
	}

	private static string ScrubProjectName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return null;
		}
		char[] array = Microsoft.Office.Project.Server.Library.Project.InvalidCharacters();
		char[] array2 = array;
		foreach (char oldChar in array2)
		{
			name = name.Replace(oldChar, '_');
		}
		if (name.Length > Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN)
		{
			name = name.Remove(Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN);
		}
		return name.Trim();
	}

	internal void FillProjectFields(IIdeasListWrapper idea, ProjectDataSet pDS, ProjectDataSet.ProjectRow projRow, CreateProjectFromListItemResultInfo results)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Invalid comparison between Unknown and I4
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Invalid comparison between Unknown and I4
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> xmlMappings = idea.XmlMappings;
		ProjectDataSet.ProjectCustomFieldsDataTable projectCustomFields = pDS.ProjectCustomFields;
		List<Guid> list = new List<Guid>();
		foreach (string key in xmlMappings.Keys)
		{
			if (Guid.TryParse(key, out var result))
			{
				list.Add(result);
				continue;
			}
			string fieldName = xmlMappings[key];
			object obj = idea[fieldName];
			SPFieldType sPType = idea.GetSPType(fieldName);
			if (obj == null)
			{
				continue;
			}
			if (key.Equals(pDS.Project.ProjectOwnerIDColumn.ColumnName, StringComparison.OrdinalIgnoreCase))
			{
				HandleProjectOwnerId(idea, obj, sPType, projRow);
			}
			else
			{
				if (!pDS.Project.HasColumn(key))
				{
					continue;
				}
				Type dataType = pDS.Project.Columns[key].DataType;
				object obj2 = ConvertByType(dataType, obj, sPType, idea);
				if (obj2 != null)
				{
					if (key.Equals("PROJ_NAME"))
					{
						obj2 = ScrubProjectName(obj2.ToString());
					}
					if (pDS.Project.HasColumn(key))
					{
						projRow[key] = obj2;
					}
				}
			}
		}
		LookupTable lookupTable = new LookupTable(_context);
		CustomFieldDataSet customFieldDataSet = new CustomFields(_context).ReadCustomFieldsByMdPropUids(list.ToArray(), autoCheckOut: false);
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
		{
			string text = xmlMappings[customField.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture)];
			object obj3 = idea[text];
			if (obj3 == null)
			{
				continue;
			}
			SPFieldType sPType2 = idea.GetSPType(text);
			if (!customField.IsMD_LOOKUP_TABLE_UIDNull() && customField.MD_LOOKUP_TABLE_UID != Guid.Empty)
			{
				LookupTableMultiLangDataSet ltds = lookupTable.ReadLookupTablesMultiLangByUids(new Guid[1] { customField.MD_LOOKUP_TABLE_UID }, autoCheckOut: false);
				if ((int)sPType2 == 7)
				{
					SPFieldLookupValueCollection val = new SPFieldLookupValueCollection(obj3.ToString());
					foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val)
					{
						if (!FillLookupTableField(projRow, projectCustomFields, customField, item.LookupValue, ltds))
						{
							results.AddWarning(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_WARNING_NO_LOOKUP_MATCH", _context.LanguageCulture), text));
						}
					}
				}
				else if ((int)sPType2 == 15)
				{
					string text2 = obj3.ToString();
					string[] array = text2.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string spValue in array)
					{
						if (!FillLookupTableField(projRow, projectCustomFields, customField, spValue, ltds))
						{
							results.AddWarning(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_WARNING_NO_LOOKUP_MATCH", _context.LanguageCulture), text));
						}
					}
				}
				else if (!FillLookupTableField(projRow, projectCustomFields, customField, obj3, ltds))
				{
					results.AddWarning(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_WARNING_NO_LOOKUP_MATCH", _context.LanguageCulture), text));
				}
			}
			else
			{
				ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = projectCustomFields.NewProjectCustomFieldsRow();
				projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
				projectCustomFieldsRow.MD_PROP_UID = customField.MD_PROP_UID;
				projectCustomFieldsRow.PROJ_UID = projRow.PROJ_UID;
				projectCustomFieldsRow.FIELD_TYPE_ENUM = customField.MD_PROP_TYPE_ENUM;
				projectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow);
				switch ((CustomField.Type)projectCustomFieldsRow.FIELD_TYPE_ENUM)
				{
				case CustomField.Type.COST:
					projectCustomFieldsRow.NUM_VALUE = System.Convert.ToDecimal(obj3, CultureInfo.CurrentCulture) * (decimal)CostConverter.CostMultiplier;
					break;
				case CustomField.Type.DATE:
					projectCustomFieldsRow.DATE_VALUE = System.Convert.ToDateTime(obj3, CultureInfo.CurrentCulture);
					break;
				case CustomField.Type.NUMBER:
					projectCustomFieldsRow.NUM_VALUE = System.Convert.ToDecimal(obj3, CultureInfo.CurrentCulture);
					break;
				case CustomField.Type.TEXT:
					projectCustomFieldsRow.TEXT_VALUE = ConvertToString(obj3, sPType2, idea);
					break;
				case CustomField.Type.FLAG:
					projectCustomFieldsRow.FLAG_VALUE = System.Convert.ToBoolean(obj3, CultureInfo.CurrentCulture);
					break;
				}
			}
		}
	}

	private bool FillLookupTableField(ProjectDataSet.ProjectRow projRow, ProjectDataSet.ProjectCustomFieldsDataTable cftab, CustomFieldDataSet.CustomFieldsRow cfRow, object spValue, LookupTableMultiLangDataSet ltds)
	{
		CustomField.Type mD_PROP_TYPE_ENUM = (CustomField.Type)cfRow.MD_PROP_TYPE_ENUM;
		Guid guid = Guid.Empty;
		bool flag = !cfRow.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && cfRow.MD_PROP_IS_LEAF_NODE_ONLY;
		HashSet<Guid> hashSet = (from row in ltds.LookupTableStructures.Rows.OfType<LookupTableMultiLangDataSet.LookupTableStructuresRow>()
			where !row.IsLT_PARENT_STRUCT_UIDNull()
			select row.LT_PARENT_STRUCT_UID).ToSet();
		foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValue in ltds.LookupTableValues)
		{
			if (flag && hashSet.Contains(lookupTableValue.LT_STRUCT_UID))
			{
				continue;
			}
			switch (mD_PROP_TYPE_ENUM)
			{
			case CustomField.Type.DATE:
				if (!lookupTableValue.IsLT_VALUE_DATENull())
				{
					DateTime dateTime = System.Convert.ToDateTime(spValue, CultureInfo.CurrentCulture);
					if (dateTime == lookupTableValue.LT_VALUE_DATE)
					{
						guid = lookupTableValue.LT_STRUCT_UID;
					}
				}
				break;
			case CustomField.Type.NUMBER:
				if (!lookupTableValue.IsLT_VALUE_NUMNull())
				{
					decimal num2 = System.Convert.ToDecimal(spValue, CultureInfo.CurrentCulture);
					if (num2 == lookupTableValue.LT_VALUE_NUM)
					{
						guid = lookupTableValue.LT_STRUCT_UID;
					}
				}
				break;
			case CustomField.Type.COST:
				if (!lookupTableValue.IsLT_VALUE_NUMNull())
				{
					decimal num = System.Convert.ToDecimal(spValue, CultureInfo.CurrentCulture);
					if (num == lookupTableValue.LT_VALUE_NUM / (decimal)CostConverter.CostMultiplier)
					{
						guid = lookupTableValue.LT_STRUCT_UID;
					}
				}
				break;
			case CustomField.Type.TEXT:
				if (!lookupTableValue.IsLT_VALUE_TEXTNull())
				{
					string value = spValue.ToString();
					if (lookupTableValue.LT_VALUE_TEXT.Equals(value) || lookupTableValue.LT_VALUE_FULL.Equals(value))
					{
						guid = lookupTableValue.LT_STRUCT_UID;
					}
				}
				break;
			}
		}
		if (guid != Guid.Empty)
		{
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = cftab.NewProjectCustomFieldsRow();
			projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			projectCustomFieldsRow.MD_PROP_UID = cfRow.MD_PROP_UID;
			projectCustomFieldsRow.PROJ_UID = projRow.PROJ_UID;
			projectCustomFieldsRow.FIELD_TYPE_ENUM = cfRow.MD_PROP_TYPE_ENUM;
			projectCustomFieldsRow.CODE_VALUE = guid;
			cftab.AddProjectCustomFieldsRow(projectCustomFieldsRow);
			return true;
		}
		return false;
	}

	private void HandleProjectOwnerId(IIdeasListWrapper idea, object spValue, SPFieldType spType, ProjectDataSet.ProjectRow projRow)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		if ((int)spType == 20)
		{
			_context.Error.SendTraceTag(1074387u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering HandleProjectOwnerId");
			Resource resource = new Resource(_context);
			SPWeb val = _context.Site.OpenWeb(idea.WebId);
			SPFieldUserValue val2;
			try
			{
				val2 = new SPFieldUserValue(val, (string)spValue);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			string claim = SPClaimProviderManager.Local.EncodeClaim(SPClaimProviderManager.Local.ConvertSPUserToClaim(val2.User));
			string[] wresAccount = new string[1] { claim };
			ResourceDataSet resUidsByWresClaimsAccounts = resource.GetResUidsByWresClaimsAccounts(wresAccount);
			ResourceDataSet.ResourcesRow resourcesRow = resUidsByWresClaimsAccounts.Resources.OfType<ResourceDataSet.ResourcesRow>().FirstOrDefault(delegate(ResourceDataSet.ResourcesRow row)
			{
				string value = row.Field<string>("WRES_CLAIMS_ACCOUNT");
				return claim.Equals(value, StringComparison.OrdinalIgnoreCase);
			});
			if (resourcesRow != null)
			{
				projRow.ProjectOwnerID = resourcesRow.RES_UID;
				isProjectOwnerCustomMapped = true;
			}
			_context.Error.SendTraceTag(1074388u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving HandleProjectOwnerId");
		}
	}

	private object ConvertByType(Type toConvertTo, object val, SPFieldType spType, IIdeasListWrapper idea)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		switch (Type.GetTypeCode(toConvertTo))
		{
		case TypeCode.Boolean:
			result = System.Convert.ToBoolean(val, CultureInfo.CurrentCulture);
			break;
		case TypeCode.String:
			result = ConvertToString(val, spType, idea);
			break;
		case TypeCode.DateTime:
			result = System.Convert.ToDateTime(val, CultureInfo.CurrentCulture);
			break;
		case TypeCode.Decimal:
			result = System.Convert.ToDecimal(val, CultureInfo.CurrentCulture);
			break;
		case TypeCode.Double:
		{
			double num = (((int)spType == 10) ? ((double)CostConverter.CostMultiplier) : 1.0);
			result = System.Convert.ToDouble(val, CultureInfo.CurrentCulture) * num;
			break;
		}
		case TypeCode.Int32:
			result = System.Convert.ToInt32(val, CultureInfo.CurrentCulture);
			break;
		}
		return result;
	}

	private string ConvertToString(object spObject, SPFieldType spType, IIdeasListWrapper idea)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		string empty = string.Empty;
		empty = ((!(spObject is string)) ? spObject.ToString() : ((string)spObject));
		if ((int)spType == 11)
		{
			empty = empty.Split(',')[0];
		}
		else if ((int)spType == 15)
		{
			empty = empty.Replace(";#", ";");
		}
		else if ((int)spType == 14)
		{
			if (spObject is Guid guid)
			{
				empty = guid.ToString(string.Empty, CultureInfo.InvariantCulture);
			}
		}
		else if ((int)spType == 20)
		{
			SPWeb val = _context.Site.OpenWeb(idea.WebId);
			SPFieldUserValue val2;
			try
			{
				val2 = new SPFieldUserValue(val, (string)spObject);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			empty = ((SPPrincipal)val2.User).Name;
		}
		return empty;
	}

	public void UpdateIdeaListItemStatus(Guid projectId, string status)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308255u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.ListItem, "Ideation", projectId, "StatusMessage", status, "SiteId", _context.SiteId, "SiteId", _context.SiteId);
		if (!CheckProjectPermission(projectId, PSSecurityCategoryPermission.OpenProject))
		{
			return;
		}
		Project project = new Project(_context);
		ProjectDataSet projectDataSet = project.ReadProjectEntities(projectId, 1, DataStoreEnum.PublishedStore);
		ProjectDataSet.ProjectRow pRow = projectDataSet.Project[0];
		if (ValidateIdeaListProjectRow(pRow, _context.Error, out var webId, out var listId, out var itemId))
		{
			using IdeasListWrapper idea = new IdeasListWrapper(_context, webId, listId, itemId);
			FillIdeaListItemStatus(status, _context.Error, idea);
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308256u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.ListItem, "Ideation");
	}

	public static void RemoveIdeaListLink(IPlatformContext context, Guid projectId)
	{
		//IL_00db: Expected O, but got Unknown
		ProjectUsageLogging.ProjectUsageLogTag(6308257u, ULSCat.msoulscat_PS_PWAWorkflow, context, ProjectUsageLogging.Action.Remove, ProjectUsageLogging.Entity.List, "Ideation", projectId);
		Project project = new Project(context);
		ProjectDataSet projectDataSet = project.ReadProjectEntities(projectId, 1, DataStoreEnum.PublishedStore);
		if (projectDataSet == null)
		{
			context.Error.SendTraceTag(19194633u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "RemoveIdeaListLink found no entities for project {0}.", projectId);
			return;
		}
		ProjectDataSet.ProjectRow pRow = projectDataSet.Project[0];
		if (!ValidateIdeaListProjectRow(pRow, context.Error, out var webId, out var listId, out var itemId))
		{
			return;
		}
		using IdeasListWrapper ideasListWrapper = new IdeasListWrapper(context, webId, listId, itemId);
		try
		{
			ideasListWrapper.ProjectUid = Guid.Empty;
		}
		catch (ArgumentException ex)
		{
			context.Error.SendTraceTag(2425551u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "RemoveIdeaListLink threw an exception {0}. The idea for projuid {1} may have been deleted", ex, projectId);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			context.Error.SendTraceTag(4486936u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "RemoveIdeaListLink threw an exception {0}. The idea or list for projuid {1} may have been deleted", ex3, projectId);
		}
		catch (FileNotFoundException ex4)
		{
			context.Error.SendTraceTag(4507459u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "RemoveIdeaListLink threw an exception {0}. The site the idea for projuid {1} came from may have been deleted", ex4, projectId);
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308258u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Remove, ProjectUsageLogging.Entity.ListItem, "Ideation");
	}

	internal static void AddIdeaListLink(IPlatformContext context, Guid projectId)
	{
		Project project = new Project(context);
		ProjectDataSet projectDataSet = project.ReadProjectEntities(projectId, 1, DataStoreEnum.PublishedStore);
		ProjectDataSet.ProjectRow pRow = projectDataSet.Project[0];
		if (ValidateIdeaListProjectRow(pRow, context.Error, out var webId, out var listId, out var itemId))
		{
			using (IdeasListWrapper ideasListWrapper = new IdeasListWrapper(context, webId, listId, itemId))
			{
				ideasListWrapper.ProjectUid = projectId;
				ideasListWrapper.ProjectPublishJobId = Guid.Empty;
			}
		}
	}

	internal static bool ValidateIdeaListProjectRow(ProjectDataSet.ProjectRow pRow, IPSError error, out Guid webId, out Guid listId, out int itemId)
	{
		if (pRow.IsIDEA_WEB_UIDNull() || pRow.IsIDEA_LIST_UIDNull() || pRow.IsIDEA_ITEM_IDNull())
		{
			error.SendTraceTag(132066u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Project was not created from an idea list: projectId = {0}", pRow.PROJ_UID);
			webId = Guid.Empty;
			listId = Guid.Empty;
			itemId = 0;
			return false;
		}
		webId = pRow.IDEA_WEB_UID;
		listId = pRow.IDEA_LIST_UID;
		itemId = pRow.IDEA_ITEM_ID;
		return true;
	}

	internal static bool FillIdeaListItemStatus(string status, IPSError error, IIdeasListWrapper idea)
	{
		try
		{
			idea.ProjectStatus = status;
			return true;
		}
		catch (ArgumentException ex)
		{
			error.AddGeneralErrorTag(132067u, ULSCat.msoulscat_PS_PWAWorkflow, "UpdateIdeaListItemStatus", PSErrorID.WorkflowActivityInvalidArgument, ex);
		}
		return false;
	}

	public int CompareProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308259u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Compare, ProjectUsageLogging.Entity.ProjectProperty, "Workflow", projectId, "PropertyName", propertyName, "SiteId", _context.SiteId);
		if (!CheckProjectPermission(projectId, PSSecurityCategoryPermission.OpenProject))
		{
			return 0;
		}
		int? num = null;
		try
		{
			IFieldAccess fieldAccess = GetFieldAccess(propertyName, ComparePropertyIntrinsicFields, mdPropUid);
			ProjectDataSet projectProperties = GetProjectProperties(projectId, propertyName, mdPropUid);
			num = fieldAccess.CompareProperty(projectProperties, propertyValue);
		}
		catch (ArgumentException ex)
		{
			_context.Error.SendEventWithExceptionTag(6870816u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityFieldAccessFailed, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed CompareProjectProperty: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}), ex);
			ProjectUsageLogging.ProjectUsageFailureLogTag(6308288u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Compare, ProjectUsageLogging.Entity.ProjectProperty, "Workflow", string.Format(CultureInfo.InvariantCulture, "Failed CompareProjectProperty: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}) + "Exception: " + ex.ToString());
		}
		if (!num.HasValue)
		{
			_context.Error.AddGeneralErrorTag(6870817u, ULSCat.msoulscat_PS_PWAWorkflow, "CompareProjectProperty", PSErrorID.WorkflowActivityInvalidArgument, string.Format(CultureInfo.InvariantCulture, "Project property not found: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}));
			ProjectUsageLogging.ProjectUsageFailureLogTag(6308289u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Compare, ProjectUsageLogging.Entity.ProjectProperty, "Workflow", string.Format(CultureInfo.InvariantCulture, "Project property not found: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}));
			num = 0;
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308290u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Compare, ProjectUsageLogging.Entity.ProjectProperty, "Workflow");
		return num.Value;
	}

	public bool ProjectPropertyContains(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308291u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Contains, ProjectUsageLogging.Entity.ProjectProperty, "Workflow", projectId, "Propertyname", propertyName, "SiteId", _context.SiteId);
		if (!CheckProjectPermission(projectId, PSSecurityCategoryPermission.OpenProject))
		{
			return false;
		}
		bool? flag = null;
		try
		{
			IFieldAccess fieldAccess = GetFieldAccess(propertyName, PropertyContainsIntrinsicFields, mdPropUid);
			ProjectDataSet projectProperties = GetProjectProperties(projectId, propertyName, mdPropUid);
			flag = fieldAccess.PropertyContains(projectProperties, propertyValue);
		}
		catch (ArgumentException ex)
		{
			_context.Error.SendEventWithExceptionTag(83149u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityFieldAccessFailed, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed ProjectPropertyContains: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}), ex);
		}
		if (!flag.HasValue)
		{
			_context.Error.AddGeneralErrorTag(83150u, ULSCat.msoulscat_PS_PWAWorkflow, "ProjectPropertyContains", PSErrorID.WorkflowActivityInvalidArgument, string.Format(CultureInfo.InvariantCulture, "Project property not found: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}));
			flag = false;
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308292u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Compare, ProjectUsageLogging.Entity.ProjectProperty, "Workflow");
		return flag.Value;
	}

	public object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308293u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.ProjectProperty, "Workflow", projectId, "Propertyname", propertyName, "SiteId", _context.SiteId);
		if (!CheckProjectPermission(projectId, PSSecurityCategoryPermission.OpenProject))
		{
			return null;
		}
		object result = null;
		bool flag = false;
		try
		{
			IFieldAccess fieldAccess = GetFieldAccess(propertyName, ReadPropertyIntrinsicFields, mdPropUid);
			if (fieldAccess != null)
			{
				ProjectDataSet projectProperties = GetProjectProperties(projectId, propertyName, mdPropUid);
				result = fieldAccess.ReadProperty(projectProperties);
				flag = true;
			}
		}
		catch (ArgumentException ex)
		{
			_context.Error.SendEventWithExceptionTag(83153u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityFieldAccessFailed, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed ReadProjectProperty: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}), ex);
		}
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(83154u, ULSCat.msoulscat_PS_PWAWorkflow, "ReadProjectProperty", PSErrorID.WorkflowActivityInvalidArgument, string.Format(CultureInfo.InvariantCulture, "Project property not found: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}));
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308294u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Read, ProjectUsageLogging.Entity.ProjectProperty, "Workflow");
		return result;
	}

	public void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308295u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.ProjectProperty, "Workflow", projectId, "PropertyName", propertyName, "JobUid", jobUid, "SiteId", _context.SiteId);
		if (!CheckProjectPermissions(projectId, new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.SaveProject
		}))
		{
			return;
		}
		ProjectDataSet projectDataSet = null;
		try
		{
			IFieldAccess fieldAccess = GetFieldAccess(propertyName, UpdatePropertyIntrinsicFields, mdPropUid);
			ProjectDataSet projectProperties = GetProjectProperties(projectId, propertyName, mdPropUid);
			fieldAccess.UpdateProperty(projectProperties, propertyValue);
			projectDataSet = projectProperties;
		}
		catch (ArgumentException ex)
		{
			_context.Error.SendEventWithExceptionTag(83157u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityFieldAccessFailed, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed UpdateProjectProperty: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}), ex);
		}
		if (projectDataSet == null)
		{
			_context.Error.AddGeneralErrorTag(83158u, ULSCat.msoulscat_PS_PWAWorkflow, "UpdateProjectProperty", PSErrorID.WorkflowActivityInvalidArgument, string.Format(CultureInfo.InvariantCulture, "Project property could not be updated: propertyName = {0}, mdPropUid = {1}", new object[2]
			{
				string.IsNullOrEmpty(propertyName) ? "(null)" : propertyName,
				mdPropUid
			}));
		}
		if (!_context.Error.HasErrors)
		{
			Project project = new Project(_context);
			project.CheckOutProject(projectId, projectId, "Workflow update");
			if (!_context.Error.HasErrors)
			{
				project.QueueUpdateProject(jobUid, projectId, projectDataSet, validateOnly: false);
				project.QueueCheckInProject(jobUid, projectId, force: false, projectId, "Workflow update");
			}
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308296u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.ProjectProperty, "Workflow");
	}

	private ProjectDataSet GetProjectProperties(Guid projectId, string propertyName, Guid mdPropUid)
	{
		int num = 33;
		if ((propertyName == ProjectPropertyIntrinsicField.PercentComplete || propertyName == ProjectPropertyIntrinsicField.PercentCompleteWF4) && mdPropUid == Guid.Empty)
		{
			num |= 2;
		}
		Project project = new Project(_context);
		return project.ReadProjectEntities(projectId, num, DataStoreEnum.WorkingStore);
	}

	private IFieldAccess GetFieldAccess(string propertyName, IntrinsicFieldAccess[] intrinsicFields, Guid mdPropUid)
	{
		if (!string.IsNullOrEmpty(propertyName) && mdPropUid == Guid.Empty)
		{
			for (int i = 0; i < intrinsicFields.Length; i++)
			{
				if (propertyName == intrinsicFields[i].PropertyName)
				{
					return intrinsicFields[i];
				}
			}
			return null;
		}
		return new CustomFieldAccess(_context, mdPropUid);
	}

	public void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308297u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.ProjectStageStatus, "Workflow", projectId, "StatusInformation", statusInformation, "StageStatusValue", stageStatusValue, "Append", append, "SiteId", _context.SiteId);
		int stageStatusValue2 = stageStatusValue switch
		{
			1 => 1, 
			2 => 2, 
			3 => 3, 
			_ => -1, 
		};
		Workflow workflow = new Workflow(_context);
		workflow.SetWorkflowStageStatusInformation(projectId, stageId, statusInformation, stageStatusValue2, append);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308298u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.ProjectStageStatus, "Workflow");
	}

	public string[] ReadProjectSecurityGroupMembers(Guid projectId, Guid securityGroupUid, bool filterByDepartment)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308299u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.ReadProjectSecurityGroup, ProjectUsageLogging.Entity.ProjectSecurityGroup, "Workflow", projectId, "Securitygroupuid", securityGroupUid, "FilterByDepartment", filterByDepartment, "SiteId", _context.SiteId);
		Microsoft.Office.Project.Server.Library.Security.PermissionMode permissionMode = GetSecurityWorkerObject().ReadPermissionMode();
		if (permissionMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			_context.Error.SendTraceTag(1111176u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "ReadProjectSecurityGroupMembers always returns an empty group in non-ProjectServer security modes: projectId = {0}, SiteId = {1}, securityMode = {2}", projectId, _context.Site.ID, permissionMode);
			return null;
		}
		bool flag = false;
		SecurityGroupsDataSet securityGroupsDataSet = GetSecurityWorkerObject().ReadGroupMembers(securityGroupUid);
		if (securityGroupsDataSet == null || securityGroupsDataSet.GroupMembers.Count == 0)
		{
			return null;
		}
		Resource resource = new Resource(_context);
		IEnumerable<Guid> enumerable = from row in securityGroupsDataSet.GroupMembers.OfType<SecurityGroupsDataSet.GroupMembersRow>()
			select row.RES_UID;
		List<Guid> list = new List<Guid>();
		if (filterByDepartment)
		{
			Admin admin = new Admin(_context);
			DepartmentsDataSet departmentsDataSet = admin.ReadDepartmentsByEntity(projectId, new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), _context.LanguageCulture.LCID);
			List<Guid> list2 = (from row in departmentsDataSet.Departments.OfType<DepartmentsDataSet.DepartmentsRow>()
				select row.DEPARTMENT_UID).ToList();
			flag = list2.Count() > 0;
			list = (from row in resource.ReadResourceListByDepartment(null).Resources.OfType<ResourceDataSet.ResourcesRow>()
				where row.RES_TYPE < 100
				select row.RES_UID).ToList();
			if (flag)
			{
				foreach (Guid item in list2)
				{
					List<Guid> collection = (from row in resource.ReadResourceListByDepartment(item).Resources.OfType<ResourceDataSet.ResourcesRow>()
						where row.RES_TYPE < 100
						select row.RES_UID).ToList();
					list.AddRange(collection);
				}
			}
		}
		IEnumerable<Guid> enumerable2 = new List<Guid>();
		enumerable2 = ((!filterByDepartment) ? enumerable : enumerable.Intersect(list).ToList());
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		Filter filter = new Filter();
		filter.FilterTableName = resourceDataSet.Resources.TableName;
		filter.Fields.Add(new Filter.Field(resourceDataSet.Resources.TableName, "RES_UID"));
		filter.Fields.Add(new Filter.Field(resourceDataSet.Resources.TableName, "WRES_ACCOUNT"));
		Filter.FieldOperator[] array = enumerable2.Select((Guid item) => new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_UID", item)).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.Or, array);
		Filter.FieldOperator fieldOperator = new Filter.FieldOperator(Filter.FieldOperationType.LessThan, "RES_TYPE", (short)100);
		filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, filter.Criteria, fieldOperator);
		string xml = filter.GetXml();
		resourceDataSet = resource.ReadResources(xml, autoCheckOut: false);
		if (resourceDataSet.Resources.Count == 0)
		{
			return null;
		}
		bool useClaimsAuth = _context.Site.WebApplication.UseClaimsAuthentication;
		string[] result = resourceDataSet.Resources.OfType<ResourceDataSet.ResourcesRow>().Select(delegate(ResourceDataSet.ResourcesRow row)
		{
			string text = row.WRES_ACCOUNT;
			if (useClaimsAuth && !ClaimsHelper.IsEncodedClaim(text))
			{
				text = ClaimsHelper.ConvertAccountFormat(text);
			}
			return text;
		}).ToArray();
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308300u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.ReadProjectSecurityGroup, ProjectUsageLogging.Entity.ProjectSecurityGroup, "Workflow");
		return result;
	}

	public void EnterProjectStage(Guid projectId, Guid stageId)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308301u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Enter, ProjectUsageLogging.Entity.ProjectStage, "Workflow", projectId, "SiteId", _context.SiteId);
		if (CheckProjectPermissions(projectId, new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.SaveProject
		}))
		{
			Workflow workflow = new Workflow(_context);
			WorkflowDataSet dsWorkflow = workflow.ReadWorkflowStatus(projectId, readAllStagesAndPhases: false);
			bool ready = !CheckRequiredFields(projectId);
			FillLeaveProjectStageDataSet(projectId, ready, dsWorkflow, bUseWorkflowCompleted: false, _context.Error);
			if (!_context.Error.HasErrors && FillEnterProjectStageDataSet(projectId, stageId, dsWorkflow, _context.Error))
			{
				workflow.UpdateWorkflowStatus(dsWorkflow);
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6308302u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Enter, ProjectUsageLogging.Entity.ProjectStage, "Workflow");
			}
		}
	}

	public int ReadyToLeaveProjectStage(Guid projectId)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308303u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.ReadyToLeave, ProjectUsageLogging.Entity.ProjectStage, "Workflow", projectId, "SiteId", _context.SiteId);
		ReadyToLeaveProjectStageValue result = ReadyToLeaveProjectStageValue.Ready;
		if (CheckProjectPermission(projectId, PSSecurityCategoryPermission.OpenProject) && CheckRequiredFields(projectId, out var bCFMissings, out var bDriverMissings))
		{
			result = ((bDriverMissings && bCFMissings) ? ReadyToLeaveProjectStageValue.RequiresFieldsAndDrivers : ((!bDriverMissings) ? ReadyToLeaveProjectStageValue.RequiresFields : ReadyToLeaveProjectStageValue.RequiresDrivers));
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6308304u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.ReadyToLeave, ProjectUsageLogging.Entity.Project, "Workflow");
		return (int)result;
	}

	public void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6308305u, ULSCat.msoulscat_PS_PWAWorkflow, _context, ProjectUsageLogging.Action.Leave, ProjectUsageLogging.Entity.ProjectStage, "Workflow", projectId, "bUseWorkflowCompleted", bUseWorkflowCompleted, "SiteId", _context.SiteId);
		if (CheckProjectPermissions(projectId, new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.SaveProject
		}))
		{
			Workflow workflow = new Workflow(_context);
			WorkflowDataSet dsWorkflow = workflow.ReadWorkflowStatus(projectId, readAllStagesAndPhases: false);
			bool ready = !CheckRequiredFields(projectId);
			if (FillLeaveProjectStageDataSet(projectId, ready, dsWorkflow, bUseWorkflowCompleted, _context.Error))
			{
				workflow.UpdateWorkflowStatus(dsWorkflow);
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6308306u, ULSCat.msoulscat_PS_PWAWorkflow, ProjectUsageLogging.Action.Leave, ProjectUsageLogging.Entity.ProjectStage, "Workflow");
			}
		}
	}

	private bool CheckRequiredFields(Guid projectId)
	{
		bool bCFMissings;
		bool bDriverMissings;
		return CheckRequiredFields(projectId, out bCFMissings, out bDriverMissings);
	}

	private bool CheckRequiredFields(Guid projectId, out bool bCFMissings, out bool bDriverMissings)
	{
		Project project = new Project(_context);
		DataSet dataSet = project.ValidateRequiredProjectSummaryData(projectId, 255);
		bCFMissings = dataSet.Tables["CustomFields"] != null && dataSet.Tables["CustomFields"].Rows.Count > 0;
		bDriverMissings = dataSet.Tables["Drivers"] != null && dataSet.Tables["Drivers"].Rows.Count > 0;
		if (!bCFMissings)
		{
			return bDriverMissings;
		}
		return true;
	}

	internal bool FillEnterProjectStageDataSet(Guid projectId, Guid stageId, WorkflowDataSet dsWorkflow, IPSError error)
	{
		if (dsWorkflow.WorkflowStatus.Count == 0)
		{
			error.AddGeneralErrorTag(83170u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterProjectStage", PSErrorID.WorkflowNoWorkflowForProject, string.Format(CultureInfo.InvariantCulture, "Attempting to enter stage when there is no workflow status: projectId = {0}, stageId = {1}", new object[2] { projectId, stageId }));
			return false;
		}
		DataView defaultView = dsWorkflow.WorkflowStatus.DefaultView;
		defaultView.RowFilter = Microsoft.Office.Project.Server.Library.Workflow.InStageOrWithErrorRowFilterString;
		if (defaultView.Count != 0)
		{
			error.AddGeneralErrorTag(83171u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterProjectStage", PSErrorID.WorkflowNoStageInProgress, string.Format(CultureInfo.InvariantCulture, "There should not be any stages in progress: projectId = {0}, stages = {1}", new object[2] { projectId, defaultView.Count }));
			return false;
		}
		List<WorkflowDataSet.WorkflowStatusRow> list = (from wsr in dsWorkflow.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
			where wsr.PROJ_UID == projectId && wsr.STAGE_UID == stageId
			select wsr).ToList();
		if (list.Count != 1)
		{
			error.AddGeneralErrorTag(83200u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterProjectStage", PSErrorID.WorkflowActivityInvalidArgument, string.Format(CultureInfo.InvariantCulture, "There should be exactly 1 status row for the stage: projectId = {0}, stageId = {1}, rows = {2}", new object[3] { projectId, stageId, list.Count }));
			return false;
		}
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = list[0];
		workflowStatusRow.STAGE_STATUS = 1;
		workflowStatusRow.STAGE_ENTRY_DATE = DateTime.UtcNow;
		return true;
	}

	internal bool FillLeaveProjectStageDataSet(Guid projectId, bool ready, WorkflowDataSet dsWorkflow, bool bUseWorkflowCompleted, IPSError error)
	{
		if (dsWorkflow.WorkflowStatus.Count == 0)
		{
			error.AddGeneralErrorTag(83201u, ULSCat.msoulscat_PS_PWAWorkflow, "LeaveProjectStage", PSErrorID.WorkflowNoWorkflowForProject, string.Format(CultureInfo.InvariantCulture, "Attempting to leave stage when there is no workflow status: projectId = {0}", new object[1] { projectId }));
			return false;
		}
		DataView defaultView = dsWorkflow.WorkflowStatus.DefaultView;
		defaultView.RowFilter = Microsoft.Office.Project.Server.Library.Workflow.InStageOrWorkflowCompletedOrWithErrorRowFilterString;
		if (defaultView.Count != 1)
		{
			if (defaultView.Count != 0)
			{
				error.AddGeneralErrorTag(83202u, ULSCat.msoulscat_PS_PWAWorkflow, "LeaveProjectStage", PSErrorID.WorkflowMultipleStagesInProgress, string.Format(CultureInfo.InvariantCulture, "There should be exactly 1 stage in progress: projectId = {0}, stages = {1}", new object[2] { projectId, defaultView.Count }));
			}
			return false;
		}
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = defaultView[0].Row as WorkflowDataSet.WorkflowStatusRow;
		if (workflowStatusRow.STAGE_STATUS == 3 && !workflowStatusRow.IsSTAGE_INFONull() && workflowStatusRow.IsSTAGE_ENTRY_DATENull())
		{
			workflowStatusRow.SetSTAGE_INFONull();
		}
		if (ready)
		{
			if (bUseWorkflowCompleted)
			{
				workflowStatusRow.STAGE_STATUS = 6;
			}
			else
			{
				workflowStatusRow.STAGE_STATUS = 4;
			}
			workflowStatusRow.STAGE_COMPLETION_DATE = DateTime.UtcNow;
		}
		else
		{
			workflowStatusRow.STAGE_STATUS = 0;
			workflowStatusRow.SetSTAGE_ENTRY_DATENull();
			workflowStatusRow.SetSTAGE_COMPLETION_DATENull();
		}
		return true;
	}
}
