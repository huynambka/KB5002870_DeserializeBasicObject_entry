using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LookUpTableConverter : PCSTypeConverter<LookUpTableConverter>
{
	private bool isMultiValueCf;

	private LookUpTableConverter()
	{
	}

	internal override BaseValue Convert(object inputValue)
	{
		LookUpTableValue lookUpTableValue = new LookUpTableValue();
		lookUpTableValue.data = new List<Guid>();
		object createdObject2;
		if (isMultiValueCf)
		{
			if (PSUtility.DeserializeObjectFromJson<List<Guid>>(inputValue.ToString(), null, out var createdObject))
			{
				IEnumerable source = createdObject;
				source.OfType<Guid>().Apply(delegate(Guid guidValue)
				{
					lookUpTableValue.AddValue(guidValue);
				});
			}
			else
			{
				IEnumerable source2 = inputValue as IEnumerable;
				source2.OfType<LookupTableValueData>().Apply(delegate(LookupTableValueData ltValue)
				{
					lookUpTableValue.AddValue(ltValue.LTGuid);
				});
			}
		}
		else if (ObjectDeserializer.Deserialize(ConversionType.Guid, inputValue.ToString(), out createdObject2))
		{
			Guid? guid = createdObject2 as Guid?;
			if (guid.HasValue)
			{
				lookUpTableValue.AddValue(guid.Value);
			}
		}
		else
		{
			LookupTableValueData? lookupTableValueData = inputValue as LookupTableValueData?;
			if (lookupTableValueData.HasValue)
			{
				lookUpTableValue.AddValue(lookupTableValueData.Value.LTGuid);
			}
		}
		return lookUpTableValue;
	}

	internal bool IsValid(Property property, IPlatformContext context, Func<Guid, CustomFieldDefinition> localCfRetriever)
	{
		return CustomFieldUtil.IsLookupTableType(context, localCfRetriever, property.DatabaseColumnName, out isMultiValueCf);
	}
}
