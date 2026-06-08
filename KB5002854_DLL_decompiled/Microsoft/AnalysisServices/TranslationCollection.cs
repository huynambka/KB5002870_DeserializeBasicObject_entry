using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("2F2699BD-B28C-4d39-A0B1-D76EEF27B7E1")]
public class TranslationCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(Translation);

	public new Translation this[int index] => (Translation)base[index];

	internal TranslationCollection(ModelComponent parent)
		: base(parent)
	{
	}

	public int Add(Translation item)
	{
		return base.Add(item);
	}

	public Translation Add(int language)
	{
		Translation translation = new Translation(language);
		base.Add(translation);
		return translation;
	}

	public void Insert(int index, Translation item)
	{
		base.Insert(index, item);
	}

	public Translation Insert(int index, int language)
	{
		if (index < 0 || index > base.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Translation translation = new Translation(language);
		base.Insert(index, translation);
		return translation;
	}

	public void Remove(Translation item)
	{
		Remove((IModelComponent)item, cleanUp: true);
	}

	public void Remove(Translation item, bool cleanUp)
	{
		Remove((IModelComponent)item, cleanUp);
	}

	public void Remove(int language)
	{
		Remove(language.ToString(CultureInfo.InvariantCulture), cleanUp: true);
	}

	public void Remove(int language, bool cleanUp)
	{
		Remove(language.ToString(CultureInfo.InvariantCulture), cleanUp);
	}

	public new Translation Move(int fromIndex, int toIndex)
	{
		return (Translation)base.Move(fromIndex, toIndex);
	}

	public void Move(Translation item, int toIndex)
	{
		Move((IModelComponent)item, toIndex);
	}

	public bool Contains(Translation item)
	{
		return Contains((IModelComponent)item);
	}

	public bool Contains(int language)
	{
		return Contains(language.ToString(CultureInfo.InvariantCulture));
	}

	public int IndexOf(Translation item)
	{
		return IndexOf((IModelComponent)item);
	}

	public int IndexOf(int language)
	{
		return IndexOf(language.ToString(CultureInfo.InvariantCulture));
	}

	public Translation GetByLanguage(int language)
	{
		return (Translation)GetItem(language.ToString(CultureInfo.InvariantCulture), throwIfNotFound: true, "Language");
	}

	public Translation FindByLanguage(int language)
	{
		return (Translation)GetItem(language.ToString(CultureInfo.InvariantCulture), throwIfNotFound: false, null);
	}

	public Translation Add(int language, string caption)
	{
		Translation translation = new Translation(language, caption);
		Add(translation);
		return translation;
	}
}
