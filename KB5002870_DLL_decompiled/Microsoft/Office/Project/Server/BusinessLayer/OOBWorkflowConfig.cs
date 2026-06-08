using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OOBWorkflowConfig
{
	public static void ConfigureCustomFieldsAndLookupTables(IPlatformContext context)
	{
		CreateOOBWorklowLookupTables(context);
		CreateOOBWorkflowCustomFields(context);
	}

	private static void CreateOOBWorkflowCustomFields(IPlatformContext context)
	{
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(context.DefaultLCID);
		CustomFields customFieldsProxy = new CustomFields(context);
		ExistingCustomFields instance = ExistingCustomFields.GetInstance(customFieldsProxy);
		WorkflowConfigMetaData instance2 = WorkflowConfigMetaData.GetInstance(cultureInfo);
		foreach (CustomFieldData customField in instance2.CustomFields)
		{
			if (instance.CustomFieldAlreadyExists(customField.PropUid))
			{
				context.Error.SendTraceTag(1664628838u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Out of the box workflow custom field {0} already exists.", customField.Name);
			}
			else
			{
				CreateOOBWorkflowCustomField(context, customField, customFieldsProxy);
			}
		}
	}

	private static void CreateOOBWorkflowCustomField(IPlatformContext context, CustomFieldData customField, CustomFields customFieldsProxy)
	{
		if (context.Error.HasErrors)
		{
			context.Error.SendTraceTag(1664628839u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "An error has occurred; the out of the box workflow custom field {0} will not be created.", customField.Name);
			return;
		}
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		AddCustomFieldRow(context, customFieldDataSet, customField);
		context.Error.SendTraceTag(1664628840u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Creating out of the box workflow custom field {0}.", customField.Name);
		customFieldsProxy.CreateCustomFields(customFieldDataSet, validateOnly: false, autoCheckIn: true);
		if (context.Error.HasErrors)
		{
			if (PSErrorID.CustomFieldInvalidUID == context.Error.LastError)
			{
				context.Error.SendTraceTag(1664628841u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "The out of the box workflow custom field {0} was previously deleted on this system and will not be recreated.", customField.Name);
				context.Error.ClearAllErrors();
			}
			else
			{
				context.Error.SendTraceTag(1664628842u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "An error ({0}) has occurred creating the out of the box workflow custom field {1}.", context.Error.LastError, customField.Name);
			}
		}
	}

	private static void AddCustomFieldRow(IPlatformContext context, CustomFieldDataSet workflowCustomFields, CustomFieldData customField)
	{
		context.Error.SendTraceTag(1664628843u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Configuring OOB workflow custom field " + customField.Name + ".");
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = workflowCustomFields.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = customField.PropUid;
		customFieldsRow.SetMD_PROP_IDNull();
		customFieldsRow.SetMD_PROP_UID_SECONDARYNull();
		customFieldsRow.SetMD_PROP_ID_SECONDARYNull();
		customFieldsRow.MD_PROP_NAME = customField.Name;
		customFieldsRow.MD_PROP_DESCRIPTION = customField.Description;
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = customField.FieldType;
		if (WorkflowCustomFieldShouldBeMultiLine(customField))
		{
			customFieldsRow.MD_PROP_IS_MULTILINE_TEXT = true;
		}
		if (customField.MaxValues.HasValue)
		{
			customFieldsRow.MD_PROP_MAX_VALUES = customField.MaxValues.Value;
		}
		if (customField.LookupTableUid.HasValue)
		{
			customFieldsRow.MD_LOOKUP_TABLE_UID = customField.LookupTableUid.Value;
		}
		if (System.Convert.ToByte(CustomField.Type.FLAG, CultureInfo.InvariantCulture) == customField.FieldType)
		{
			customFieldsRow.MD_PROP_IS_WORKFLOW_CONTROLLED = false;
		}
		else
		{
			customFieldsRow.MD_PROP_IS_WORKFLOW_CONTROLLED = true;
		}
		workflowCustomFields.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static bool WorkflowCustomFieldShouldBeMultiLine(CustomFieldData customField)
	{
		if (System.Convert.ToByte(CustomField.Type.TEXT, CultureInfo.InvariantCulture) != customField.FieldType)
		{
			return false;
		}
		if (customField.LookupTableUid.HasValue)
		{
			return false;
		}
		return true;
	}

	private static void CreateOOBWorklowLookupTables(IPlatformContext context)
	{
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(context.DefaultLCID);
		LookupTableConfig.CreateLookupTables(context, true, new PrimaryObjectiveLookupTable(cultureInfo), new AreasImpactedLookupTable(cultureInfo));
	}
}
