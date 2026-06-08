using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceNamesConverter : PCSTypeConverter<ResourceNamesConverter>
{
	private ResourceNamesConverter()
	{
	}

	internal override BaseValue Convert(object inputValue)
	{
		AssignedResourcesValue assignedResourcesValue = new AssignedResourcesValue();
		assignedResourcesValue.data = inputValue as IList<AssignedResource>;
		return assignedResourcesValue;
	}

	internal override bool IsValid(Property property)
	{
		if (property.WinprojPid == 188743729)
		{
			return true;
		}
		return false;
	}
}
