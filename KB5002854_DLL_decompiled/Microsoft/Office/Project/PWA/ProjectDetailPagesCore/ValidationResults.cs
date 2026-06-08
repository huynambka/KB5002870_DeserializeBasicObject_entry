using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ValidationResults : IValidationResults
{
	internal struct InvalidCustomField
	{
		public readonly Guid Uid;

		public readonly string Name;

		public InvalidCustomField(Guid customFieldUid, string displayName)
		{
			Uid = customFieldUid;
			Name = displayName;
		}
	}

	private List<PDPWebPartValidator> webPartValidators;

	private List<PDPCustomFieldValidator> customFieldValidators;

	private PDPUnassignedCustomFieldValidator customFieldWithoutPageValidator;

	private PDPStrategicImpactValidation strategicImpactPageValidation;

	public bool IsSuccessful
	{
		get
		{
			foreach (PDPCustomFieldValidator customFieldValidator in customFieldValidators)
			{
				if (customFieldValidator.PageHasValidationErrors)
				{
					return false;
				}
			}
			foreach (PDPWebPartValidator webPartValidator in webPartValidators)
			{
				if (webPartValidator.PageHasValidationErrors)
				{
					return false;
				}
			}
			if (customFieldWithoutPageValidator.PageHasValidationErrors || strategicImpactPageValidation.PageHasValidationErrors)
			{
				return false;
			}
			return true;
		}
	}

	public IValidationPage InvalidDriverPage => strategicImpactPageValidation.GetValidationErrors();

	public static ValidationResults GetInstance(DataSet validationResults, PJContext context, Guid projUid)
	{
		List<InvalidCustomField> invalidCustomFields = new List<InvalidCustomField>();
		List<string> invalidDrivers = new List<string>();
		List<PDPCustomFieldValidator> cfValidators = new List<PDPCustomFieldValidator>();
		PDPStrategicImpactValidation siValidator = null;
		List<PDPWebPartValidator> wpValidators = new List<PDPWebPartValidator>();
		GetPageValidators(context, projUid, cfValidators, wpValidators, ref siValidator);
		if (validationResults != null)
		{
			if (validationResults.Tables["CustomFields"] != null && validationResults.Tables["CustomFields"].Rows.Count > 0)
			{
				GetRequiredFieldsErrorInfo(validationResults.Tables["CustomFields"], invalidCustomFields);
			}
			if (validationResults.Tables["Drivers"] != null && validationResults.Tables["Drivers"].Rows.Count > 0)
			{
				GetInvalidRequiredDriverRatings(validationResults.Tables["Drivers"], invalidDrivers);
			}
		}
		return new ValidationResults(invalidCustomFields, invalidDrivers, cfValidators, wpValidators, siValidator);
	}

	private static void GetInvalidRequiredDriverRatings(DataTable dtDrivers, List<string> invalidDrivers)
	{
		foreach (DataRow row in dtDrivers.Rows)
		{
			invalidDrivers.Add(PSDataTable.GetColumnAsString(row, "DRIVER_NAME"));
		}
	}

	private static void GetRequiredFieldsErrorInfo(DataTable dtCustomFields, List<InvalidCustomField> invalidCustomFields)
	{
		foreach (DataRow row in dtCustomFields.Rows)
		{
			Guid columnAsGuid = PSDataTable.GetColumnAsGuid(row, "MD_PROP_UID");
			string columnAsString = PSDataTable.GetColumnAsString(row, "MD_PROP_NAME");
			invalidCustomFields.Add(new InvalidCustomField(columnAsGuid, columnAsString));
		}
	}

	private static void GetPageValidators(PJContext context, Guid projUid, List<PDPCustomFieldValidator> cfValidators, List<PDPWebPartValidator> webPartValidators, ref PDPStrategicImpactValidation siValidator)
	{
		Guid[] array = (from item in context.PSI.PWAWebService.WorkflowReadPDPsForProject(projUid)
			select item.Id).ToArray();
		SPList pDPListObject = PJUtility.GetPDPListObject(context);
		if (pDPListObject == null)
		{
			return;
		}
		Guid[] array2 = array;
		foreach (Guid guid in array2)
		{
			SPListItem itemByUniqueId = pDPListObject.GetItemByUniqueId(guid);
			if (itemByUniqueId != null)
			{
				PDPCustomFieldValidator instance = PDPCustomFieldValidator.GetInstance(itemByUniqueId);
				if (instance != null)
				{
					cfValidators.Add(instance);
				}
				PDPWebPartValidator instance2 = PDPWebPartValidator.GetInstance(itemByUniqueId);
				if (instance2 != null)
				{
					webPartValidators.Add(instance2);
				}
				if (siValidator == null)
				{
					siValidator = PDPStrategicImpactValidation.GetInstance(itemByUniqueId);
				}
			}
		}
	}

	protected ValidationResults(List<InvalidCustomField> invalidCustomFields, List<string> invalidDrivers, List<PDPCustomFieldValidator> cfValidators, List<PDPWebPartValidator> wpValidators, PDPStrategicImpactValidation siValidator)
	{
		webPartValidators = wpValidators;
		customFieldValidators = cfValidators;
		customFieldWithoutPageValidator = PDPUnassignedCustomFieldValidator.GetInstance();
		if (siValidator != null)
		{
			strategicImpactPageValidation = siValidator;
		}
		else
		{
			strategicImpactPageValidation = PDPUnassignedStrategicImpactValidation.GetInstance();
		}
		HandleRequiredFieldsErrorInfo(invalidCustomFields);
		HandleRequiredDriverRatingsErrorInfo(invalidDrivers);
	}

	private void HandleRequiredDriverRatingsErrorInfo(List<string> invalidDrivers)
	{
		foreach (string invalidDriver in invalidDrivers)
		{
			strategicImpactPageValidation.HandleInvalidStrategicImpactDriver(invalidDriver);
		}
	}

	private void HandleRequiredFieldsErrorInfo(List<InvalidCustomField> invalidCustomFields)
	{
		foreach (InvalidCustomField invalidCustomField in invalidCustomFields)
		{
			bool flag = false;
			foreach (PDPCustomFieldValidator customFieldValidator in customFieldValidators)
			{
				flag |= customFieldValidator.HandleInvalidField(invalidCustomField.Uid, invalidCustomField.Name);
			}
			if (!flag)
			{
				customFieldWithoutPageValidator.HandleInvalidField(invalidCustomField.Name);
			}
		}
	}

	public IValidationPage[] InvalidFieldPages()
	{
		List<IValidationPage> list = new List<IValidationPage>();
		foreach (PDPCustomFieldValidator customFieldValidator in customFieldValidators)
		{
			if (customFieldValidator.PageHasValidationErrors)
			{
				list.Add(customFieldValidator.GetValidationErrors());
			}
		}
		if (customFieldWithoutPageValidator.PageHasValidationErrors)
		{
			list.Add(customFieldWithoutPageValidator.GetValidationErrors());
		}
		return list.ToArray();
	}

	public IValidationPage[] InvalidWebPartPages()
	{
		List<IValidationPage> list = new List<IValidationPage>();
		foreach (PDPWebPartValidator webPartValidator in webPartValidators)
		{
			if (webPartValidator.PageHasValidationErrors)
			{
				list.Add(webPartValidator.GetValidationErrors());
			}
		}
		return list.ToArray();
	}
}
