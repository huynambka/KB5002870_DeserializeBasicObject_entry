using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomNoInterfaceObject]
public interface ICssProperties : IEnumerable<ICssProperty>, IEnumerable
{
	string this[string propertyName] { get; }

	[DomName("length")]
	int Length { get; }

	[DomName("getPropertyValue")]
	string GetPropertyValue(string propertyName);

	[DomName("getPropertyPriority")]
	string GetPropertyPriority(string propertyName);

	[DomName("setProperty")]
	void SetProperty(string propertyName, string propertyValue, string priority = null);

	[DomName("removeProperty")]
	string RemoveProperty(string propertyName);
}
