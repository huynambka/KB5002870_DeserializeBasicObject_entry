using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal class XmlElementValueCollection : IEnumerable<XmlElementValue>, IEnumerable
{
	internal sealed class MissingXmlElementValue : XmlElementValue
	{
		internal static readonly MissingXmlElementValue Instance = new MissingXmlElementValue();

		internal override object UntypedValue => null;

		internal override bool IsUsed => false;

		private MissingXmlElementValue()
			: base(null, null)
		{
		}
	}

	private static readonly XmlElementValueCollection empty = new XmlElementValueCollection(new XmlElementValue[0], new XmlElementValue[0].ToLookup((XmlElementValue value) => value.Name));

	private readonly IList<XmlElementValue> values;

	private ILookup<string, XmlElementValue> nameLookup;

	internal XmlTextValue FirstText => values.OfText().FirstOrDefault() ?? XmlTextValue.Missing;

	internal XmlElementValue this[string elementName] => EnsureLookup()[elementName].FirstOrDefault() ?? MissingXmlElementValue.Instance;

	private XmlElementValueCollection(IList<XmlElementValue> list, ILookup<string, XmlElementValue> nameMap)
	{
		values = list;
		nameLookup = nameMap;
	}

	public IEnumerator<XmlElementValue> GetEnumerator()
	{
		return values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return values.GetEnumerator();
	}

	internal static XmlElementValueCollection FromList(IList<XmlElementValue> values)
	{
		if (values == null || values.Count == 0)
		{
			return empty;
		}
		return new XmlElementValueCollection(values, null);
	}

	internal IEnumerable<XmlElementValue> FindByName(string elementName)
	{
		return EnsureLookup()[elementName];
	}

	internal IEnumerable<XmlElementValue<TResult>> FindByName<TResult>(string elementName) where TResult : class
	{
		return FindByName(elementName).OfResultType<TResult>();
	}

	private ILookup<string, XmlElementValue> EnsureLookup()
	{
		return nameLookup ?? (nameLookup = values.ToLookup((XmlElementValue value) => value.Name));
	}
}
