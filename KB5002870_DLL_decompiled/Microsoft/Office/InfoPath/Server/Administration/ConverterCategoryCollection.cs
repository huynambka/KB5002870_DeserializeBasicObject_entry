using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

public sealed class ConverterCategoryCollection : IEnumerable<ConverterCategory>, IEnumerable
{
	private bool _populatedFromList;

	private List<ConverterCategory> _conversionCategories;

	public int Count => _conversionCategories.Count;

	public ConverterCategory this[int index] => _conversionCategories[index];

	public ConverterCategoryCollection()
	{
		_conversionCategories = new List<ConverterCategory>();
	}

	internal static ConverterCategoryCollection BuildConverterCategoryCollection()
	{
		ConverterCategoryCollection converterCategoryCollection = new ConverterCategoryCollection();
		ConverterLogEntry.ConverterCategoryInfo[] array = ConverterLogEntry.BuidConverterCategoryInfo();
		foreach (ConverterLogEntry.ConverterCategoryInfo categoryInfo in array)
		{
			converterCategoryCollection.Add(new ConverterCategory(categoryInfo));
		}
		converterCategoryCollection._populatedFromList = true;
		return converterCategoryCollection;
	}

	public void Add(ConverterCategory category)
	{
		EnsureWritable();
		_conversionCategories.Add(category);
	}

	public IEnumerator<ConverterCategory> GetEnumerator()
	{
		return _conversionCategories.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _conversionCategories.GetEnumerator();
	}

	private void EnsureWritable()
	{
		if (_populatedFromList)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	internal void Serialize(XmlWriter writer)
	{
		writer.WriteStartElement("Categories", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
		using (IEnumerator<ConverterCategory> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ConverterCategory current = enumerator.Current;
				current.Serialize(writer);
			}
		}
		writer.WriteEndElement();
	}
}
