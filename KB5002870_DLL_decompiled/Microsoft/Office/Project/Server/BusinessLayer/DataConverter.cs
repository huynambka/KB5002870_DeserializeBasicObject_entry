using System;
using Microsoft.JScript;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class DataConverter
{
	internal static bool TryConvertToWorkerData(IPlatformContext context, EntityType entityType, Guid entityGuid, string propertyId, object data, Func<Guid, CustomFieldDefinition> localCfRetriever, ref int winProjPid, ref BaseValue workerData, TextConverter textConv = null)
	{
		Property property = GetProperty(context, entityType, propertyId);
		if (property == null)
		{
			return false;
		}
		if (PCSTypeConverter<LookUpTableConverter>.Instance.IsValid(property, context, localCfRetriever))
		{
			workerData = PCSTypeConverter<LookUpTableConverter>.Instance.Convert(data);
		}
		else
		{
			workerData = TryConvertToWorkerData(data, textConv, ref property);
		}
		winProjPid = property.WinprojPid;
		if (data != null)
		{
			return workerData != null;
		}
		return true;
	}

	internal static BaseValue TryConvertToWorkerData(object data, TextConverter textConv, ref Property property)
	{
		if (PCSTypeConverter<ResourceNamesConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<ResourceNamesConverter>.Instance.Convert(data);
		}
		if (PCSTypeConverter<LinkConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<LinkConverter>.Instance.Convert(data);
		}
		if (PCSTypeConverter<DateConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<DateConverter>.Instance.Convert(textConv, ref property, data);
		}
		if (PCSTypeConverter<DurationConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<DurationConverter>.Instance.Convert(textConv, ref property, data);
		}
		if (PCSTypeConverter<DoubleConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<DoubleConverter>.Instance.Convert(textConv, ref property, data);
		}
		if (PCSTypeConverter<LongConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<LongConverter>.Instance.Convert(textConv, ref property, data);
		}
		if (PCSTypeConverter<BooleanConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<BooleanConverter>.Instance.Convert(textConv, ref property, data);
		}
		if (PCSTypeConverter<GuidConverter>.Instance.IsValid(property))
		{
			return PCSTypeConverter<GuidConverter>.Instance.Convert(textConv, ref property, data);
		}
		return PCSTypeConverter<StringConverter>.Instance.Convert(data);
	}

	internal static bool TryConvertToWorkerData(IPlatformContext context, EntityType entityType, Guid entityGuid, string propertyId, Prop jsGridData, Func<Guid, CustomFieldDefinition> localCfRetriever, ref int winProjPid, ref BaseValue workerData, TextConverter textConv = null)
	{
		object data = ExtractDataFromJSGridData(jsGridData);
		return TryConvertToWorkerData(context, entityType, entityGuid, propertyId, data, localCfRetriever, ref winProjPid, ref workerData, textConv);
	}

	private static Property GetProperty(IPlatformContext context, EntityType entityType, string propertyId)
	{
		Property result = null;
		int propId = 0;
		int secondaryPropId = 0;
		CustomFields customFields = new CustomFields(context);
		if (customFields.TryParse(propertyId, out propId, out secondaryPropId, out var convType))
		{
			PropertyType propertyType = GetPropertyType(convType);
			switch (entityType)
			{
			case EntityType.Project:
			case EntityType.Resource:
			case EntityType.Task:
				result = new Property(propertyType, propId, propertyId);
				break;
			case EntityType.Assignment:
				result = new Property(propertyType, secondaryPropId, propertyId);
				break;
			default:
				ULS.SendTraceTag(542617u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, string.Concat("Engine : GetProperty : Entity type: ", entityType, " is not supported by the Worker"));
				break;
			}
		}
		else
		{
			switch (entityType)
			{
			case EntityType.Project:
				result = EntityCollection.Entities.ProjectEntity.GetProperty("MSP_PROJECTS." + propertyId);
				break;
			case EntityType.Task:
				result = propertyId switch
				{
					"PREDS" => EntityCollection.Entities.TaskEntity.GetProperty(188743727), 
					"SUCCESSORS" => EntityCollection.Entities.TaskEntity.GetProperty(188743728), 
					"RES_NAMES" => EntityCollection.Entities.TaskEntity.GetProperty(188743729), 
					"StatusManager" => EntityCollection.Entities.TaskEntity.GetProperty(188745086), 
					_ => EntityCollection.Entities.TaskEntity.GetProperty("MSP_TASKS." + propertyId), 
				};
				break;
			case EntityType.Resource:
				result = EntityCollection.Entities.ResourceEntity.GetProperty("MSP_PROJECT_RESOURCES." + propertyId);
				break;
			case EntityType.Assignment:
				result = EntityCollection.Entities.AssignmentEntity.GetProperty("MSP_ASSIGNMENTS." + propertyId);
				break;
			case EntityType.Constraint:
				result = EntityCollection.Entities.ConstraintEntity.GetProperty("MSP_LINKS." + propertyId);
				break;
			default:
				ULS.SendTraceTag(542618u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, string.Concat("Engine : GetProperty : Entity type: ", entityType, " is not supported by the Worker"));
				break;
			}
		}
		return result;
	}

	private static PropertyType GetPropertyType(ConversionType convType)
	{
		return convType switch
		{
			ConversionType.Cost => PropertyType.CostEng96, 
			ConversionType.Number => PropertyType.DoubleEng96, 
			ConversionType.YesNo => PropertyType.BoolEng96, 
			ConversionType.Date => PropertyType.DateEng96, 
			ConversionType.Duration => PropertyType.DurationEng96, 
			ConversionType.String => PropertyType.StringEng96, 
			_ => PropertyType.StringEng96, 
		};
	}

	private static object ExtractDataFromJSGridData(Prop jsGridData)
	{
		if (jsGridData.HasDataValue && jsGridData.DataValue != null)
		{
			if (jsGridData.DataValue is string)
			{
				return GlobalObject.unescape(jsGridData.DataValue as string);
			}
			return jsGridData.DataValue;
		}
		return jsGridData.LocalizedValue;
	}
}
