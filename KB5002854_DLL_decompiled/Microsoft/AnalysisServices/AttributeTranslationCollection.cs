using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("135BA853-5642-47d1-ABB6-AA9E8D612F0A")]
public sealed class AttributeTranslationCollection : TranslationCollection
{
	protected override Type ItemsType => typeof(AttributeTranslation);

	public AttributeTranslation this[int index] => (AttributeTranslation)(object)((TranslationCollection)this)[index];

	internal AttributeTranslationCollection(DimensionAttribute parent)
		: base((ModelComponent)(object)parent)
	{
	}

	internal AttributeTranslationCollection(ScalarMiningStructureColumn parent)
		: base((ModelComponent)(object)parent)
	{
	}

	public int Add(AttributeTranslation item)
	{
		return ((TranslationCollection)this).Add((Translation)(object)item);
	}

	public AttributeTranslation Add(int language)
	{
		AttributeTranslation attributeTranslation = new AttributeTranslation(language);
		((TranslationCollection)this).Add((Translation)(object)attributeTranslation);
		return attributeTranslation;
	}

	public void Insert(int index, AttributeTranslation item)
	{
		((TranslationCollection)this).Insert(index, (Translation)(object)item);
	}

	public AttributeTranslation Insert(int index, int language)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AttributeTranslation attributeTranslation = new AttributeTranslation(language);
		((TranslationCollection)this).Insert(index, (Translation)(object)attributeTranslation);
		return attributeTranslation;
	}

	public void Remove(AttributeTranslation item)
	{
		((TranslationCollection)this).Remove((Translation)(object)item, true);
	}

	public void Remove(AttributeTranslation item, bool cleanUp)
	{
		((TranslationCollection)this).Remove((Translation)(object)item, cleanUp);
	}

	public AttributeTranslation Move(int fromIndex, int toIndex)
	{
		return (AttributeTranslation)(object)((TranslationCollection)this).Move(fromIndex, toIndex);
	}

	public void Move(AttributeTranslation item, int toIndex)
	{
		((TranslationCollection)this).Move((Translation)(object)item, toIndex);
	}

	public bool Contains(AttributeTranslation item)
	{
		return ((TranslationCollection)this).Contains((Translation)(object)item);
	}

	public int IndexOf(AttributeTranslation item)
	{
		return ((TranslationCollection)this).IndexOf((Translation)(object)item);
	}

	public AttributeTranslation GetByLanguage(int languageId)
	{
		return (AttributeTranslation)(object)((TranslationCollection)this).GetByLanguage(languageId);
	}

	public AttributeTranslation Add(int language, string caption)
	{
		AttributeTranslation attributeTranslation = new AttributeTranslation(language, caption);
		Add(attributeTranslation);
		return attributeTranslation;
	}
}
