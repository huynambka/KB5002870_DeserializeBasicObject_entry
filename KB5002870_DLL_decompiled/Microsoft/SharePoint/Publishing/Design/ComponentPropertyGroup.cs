using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ComponentPropertyGroup : IEnumerable<ComponentProperty>, IEnumerable
{
	private const string designerImportantPropertiesCategory = "Important";

	private List<ComponentProperty> propertyList;

	private string name;

	internal string Name => name;

	public static string DesignerImportantPropertiesCategory => "Important";

	internal ComponentPropertyGroup(string groupName, List<ComponentProperty> propertyList)
	{
		name = groupName;
		propertyList.Sort((ComponentProperty p1, ComponentProperty p2) => string.Compare(p1.PropertyDescriptor.DisplayName, p2.PropertyDescriptor.DisplayName, StringComparison.OrdinalIgnoreCase));
		this.propertyList = propertyList;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ComponentProperty> GetEnumerator()
	{
		return propertyList.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
