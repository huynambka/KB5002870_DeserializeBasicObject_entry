using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class CustomFieldDataFactory : ICustomFieldDataFactory
{
	private Dictionary<Guid, CustomFieldData> customFieldDataObjectsCache = new Dictionary<Guid, CustomFieldData>();

	private IODataContext context;

	private Dictionary<Guid, CfInfo> secondaryCustomFieldToPrimaryCache = new Dictionary<Guid, CfInfo>();

	protected CustomFieldDataFactory(IODataContext currentContext)
	{
		context = currentContext;
	}

	internal static CustomFieldDataFactory GetInstance(IODataContext context)
	{
		context.Error.SendTraceTag(1832481140u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Instantiating CustomFieldDataFactory");
		CustomFieldDataFactory customFieldDataFactory = new CustomFieldDataFactory(context);
		List<CustomField> allCustomFieldsDataSortedByEntityType = customFieldDataFactory.GetAllCustomFieldsDataSortedByEntityType();
		if (allCustomFieldsDataSortedByEntityType.Count == 0)
		{
			context.Error.SendTraceTag(1832481141u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "No custom fields were returned");
		}
		if (allCustomFieldsDataSortedByEntityType.Count > 0)
		{
			customFieldDataFactory.BuildCustomFieldsDataCache(allCustomFieldsDataSortedByEntityType);
		}
		context.Error.SendTraceTag(1832481142u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully instantiated CustomFieldDataFactory");
		return customFieldDataFactory;
	}

	public bool TryGetCustomFieldData(Guid entityTypeUid, out ICustomFieldData cfData)
	{
		cfData = null;
		if (!customFieldDataObjectsCache.TryGetValue(entityTypeUid, out var value))
		{
			return false;
		}
		cfData = value;
		return true;
	}

	protected virtual List<CustomField> GetAllCustomFieldsDataSortedByEntityType()
	{
		context.Error.SendTraceTag(1832481143u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Loading all custom fields information");
		try
		{
			List<CustomField> allCustomFieldsInfo = context.GetAllCustomFieldsInfo();
			if (allCustomFieldsInfo == null)
			{
				context.Error.SendTraceTag(1832481144u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "GetAllCustomFieldsData() call returned null");
			}
			context.Error.SendTraceTag(1832481145u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully loaded all custom fields information (count={0}). Sorting by EntityName... ", allCustomFieldsInfo.Count);
			SortAllCustomFieldsDataByEntityType(allCustomFieldsInfo);
			return allCustomFieldsInfo;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1832481146u, ULSCat.msoulscat_PS_OData, ex, "Failed to get Custom Field Data from the database.");
			throw;
		}
	}

	protected void SortAllCustomFieldsDataByEntityType(List<CustomField> allCustomFields)
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Sorting the list of customfields " + context.TrackingId.ToString(string.Empty, CultureInfo.InvariantCulture));
		try
		{
			allCustomFields.Sort((CustomField left, CustomField right) => string.Compare(left.ParentEntityName, right.ParentEntityName, StringComparison.OrdinalIgnoreCase));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void BuildCustomFieldsDataCache(List<CustomField> allCustomFields)
	{
		try
		{
			BuildSecondaryCustomFieldToPrimaryCache(allCustomFields);
			foreach (List<CustomField> item in SplitByParentEntity(allCustomFields))
			{
				string parentEntityName = item[0].ParentEntityName;
				Guid parentEntityTypeGuid = item[0].m_parentEntityTypeGuid;
				context.Error.SendTraceTag(1832481328u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating and adding to cache CustomFieldData instance for '{0}' entity ({1})", parentEntityName, parentEntityTypeGuid);
				customFieldDataObjectsCache.Add(parentEntityTypeGuid, CustomFieldData.GetInstance(parentEntityName, item.OrderBy((CustomField cf) => cf.m_createdDate).ToList(), context, secondaryCustomFieldToPrimaryCache));
				context.Error.SendTraceTag(1832481329u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully added to cache CustomFieldData instance for '{0}' entity ({1})", parentEntityName, parentEntityTypeGuid);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1832481330u, ULSCat.msoulscat_PS_OData, ex, "Failed to instantiate CustomFieldDataFactory");
			throw;
		}
	}

	protected IEnumerable<List<CustomField>> SplitByParentEntity(List<CustomField> allCustomFields)
	{
		int currentIndex = 0;
		for (int i = 1; i < allCustomFields.Count; i++)
		{
			if (allCustomFields[i].m_parentEntityTypeGuid != allCustomFields[i - 1].m_parentEntityTypeGuid)
			{
				yield return allCustomFields.GetRange(currentIndex, i - currentIndex);
				currentIndex = i;
			}
		}
		yield return allCustomFields.GetRange(currentIndex, allCustomFields.Count - currentIndex);
	}

	protected void BuildSecondaryCustomFieldToPrimaryCache(List<CustomField> allCustomFields)
	{
		foreach (CustomField allCustomField in allCustomFields)
		{
			_ = allCustomField.m_secondaryCustomFieldGuid;
			if (allCustomField.m_secondaryCustomFieldGuid != Guid.Empty)
			{
				secondaryCustomFieldToPrimaryCache.Add(allCustomField.m_secondaryCustomFieldGuid, CfInfo.GetInstance(allCustomField));
			}
		}
	}
}
