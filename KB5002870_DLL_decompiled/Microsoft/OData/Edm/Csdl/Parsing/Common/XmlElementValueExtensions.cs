using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal static class XmlElementValueExtensions
{
	internal static IEnumerable<XmlElementValue<T>> OfResultType<T>(this IEnumerable<XmlElementValue> elements) where T : class
	{
		foreach (XmlElementValue element in elements)
		{
			if (element is XmlElementValue<T> result)
			{
				yield return result;
			}
			else if (element.UntypedValue is T)
			{
				yield return new XmlElementValue<T>(element.Name, element.Location, element.ValueAs<T>());
			}
		}
	}

	internal static IEnumerable<T> ValuesOfType<T>(this IEnumerable<XmlElementValue> elements) where T : class
	{
		return from ev in elements.OfResultType<T>()
			select ev.Value;
	}

	internal static IEnumerable<XmlTextValue> OfText(this IEnumerable<XmlElementValue> elements)
	{
		foreach (XmlElementValue element in elements)
		{
			if (element.IsText)
			{
				yield return (XmlTextValue)element;
			}
		}
	}
}
