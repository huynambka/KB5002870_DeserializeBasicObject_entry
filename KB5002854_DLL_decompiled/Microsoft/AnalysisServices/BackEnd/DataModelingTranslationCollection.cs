using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingTranslationCollection : DataModelingObjectCollection<DataModelingTranslation>
{
	private readonly ITranslatableObject owningObject;

	private TranslationCollection amoTranslations;

	public bool IsReadOnly => true;

	public IList<int> ExistingLocales
	{
		get
		{
			IList<int> list = new List<int>();
			using IEnumerator<DataModelingTranslation> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				DataModelingTranslation current = enumerator.Current;
				list.Add(current.Language);
			}
			return list;
		}
	}

	public DataModelingTranslationCollection(DataModelingSandbox inputSandbox, ITranslatableObject owningObject, TranslationCollection amoTranslations)
		: base(inputSandbox)
	{
		this.owningObject = owningObject;
		this.amoTranslations = amoTranslations;
		Load();
	}

	public DataModelingTranslationCollection(DataModelingTranslationCollection translations)
		: this(translations.Sandbox, translations.owningObject, translations.amoTranslations)
	{
	}

	public void Add(int language)
	{
		Add(language, null, null);
	}

	public void Add(int language, string name)
	{
		Add(language, name, null);
	}

	public void Add(int language, string name, string description)
	{
		DataModelingTranslation item = new DataModelingTranslation(this, language, name, description);
		Add(item);
		UpdateServer();
	}

	public bool Contains(int language)
	{
		return base.Items.Any((DataModelingTranslation t) => t.Language == language);
	}

	public DataModelingTranslation GetTranslationForLanguage(int language)
	{
		return base.Items.First((DataModelingTranslation t) => t.Language == language);
	}

	public void CopyFrom(TranslationCollection amoTranslations)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		Clear();
		foreach (Translation item in (ModelComponentCollection)amoTranslations)
		{
			Translation val = item;
			Add(val.Language, val.Caption, val.Description);
		}
	}

	public void CopyFrom(DataModelingTranslationCollection source)
	{
		Clear();
		foreach (DataModelingTranslation item in source)
		{
			Add(item.Language, item.Name, item.Description);
		}
	}

	public void CopyTo(TranslationCollection amoTranslations)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		bool flag = false;
		((ModelComponentCollection)amoTranslations).Clear();
		if (((object)amoTranslations).GetType() == typeof(AttributeTranslationCollection))
		{
			flag = true;
		}
		using IEnumerator<DataModelingTranslation> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			DataModelingTranslation current = enumerator.Current;
			Translation val = (Translation)(flag ? new AttributeTranslation(current.Language) : new Translation(current.Language));
			val.Caption = current.Name;
			val.Description = current.Description;
			amoTranslations.Add(val);
		}
	}

	public IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		IDictionary<string, IDictionary<int, string>> dictionary = new Dictionary<string, IDictionary<int, string>>();
		foreach (DataModelingTranslation item in base.Items)
		{
			AddTranslationToDictionary(dictionary, TranslatableProperty.Name.ToString(), item.Language, item.Name);
			AddTranslationToDictionary(dictionary, TranslatableProperty.Description.ToString(), item.Language, item.Description);
		}
		return dictionary;
	}

	public void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed)
	{
		foreach (string key in translationFeed.Keys)
		{
			WriteTranslationToModel(translationFeed[key], key);
		}
		RemoveEmptyTranslations();
		if (amoTranslations != null)
		{
			CopyTo(amoTranslations);
		}
		owningObject.UpdateNowOrLater();
	}

	private void AddTranslationToDictionary(IDictionary<string, IDictionary<int, string>> dictionary, string propertyName, int lcid, string value)
	{
		if (!string.IsNullOrEmpty(value) && !dictionary.ContainsKey(propertyName))
		{
			IDictionary<int, string> value2 = new Dictionary<int, string>();
			dictionary.Add(propertyName, value2);
		}
		if (!string.IsNullOrEmpty(value))
		{
			dictionary[propertyName].Add(lcid, value);
		}
	}

	private void WriteTranslationToModel(IDictionary<int, string> dictionary, string propertyName)
	{
		TranslatableProperty translatableProperty = TranslatableProperty.NONE;
		try
		{
			translatableProperty = (TranslatableProperty)Enum.Parse(typeof(TranslatableProperty), propertyName);
		}
		catch (ArgumentException)
		{
		}
		foreach (int key in dictionary.Keys)
		{
			if (!Contains(key))
			{
				DataModelingTranslation item = new DataModelingTranslation(this, key);
				Add(item);
			}
			DataModelingTranslation translationForLanguage = GetTranslationForLanguage(key);
			switch (translatableProperty)
			{
			case TranslatableProperty.Name:
				translationForLanguage.Name = dictionary[key];
				break;
			case TranslatableProperty.Description:
				translationForLanguage.Description = dictionary[key];
				break;
			default:
				throw new ArgumentException();
			}
		}
	}

	private void RemoveEmptyTranslations()
	{
		List<DataModelingTranslation> list = new List<DataModelingTranslation>();
		foreach (DataModelingTranslation item in base.Items)
		{
			if (string.IsNullOrEmpty(item.Name) && string.IsNullOrEmpty(item.Description))
			{
				list.Add(item);
			}
		}
		foreach (DataModelingTranslation item2 in list)
		{
			Remove(item2);
		}
	}

	protected override void WriteToServer(bool updateAmo)
	{
	}

	protected override IEnumerable<DataModelingTranslation> ReadFromServer()
	{
		if (amoTranslations == null)
		{
			yield break;
		}
		foreach (Translation item in (ModelComponentCollection)amoTranslations)
		{
			Translation trans = item;
			yield return new DataModelingTranslation(this, trans.Language, trans.Caption, trans.Description);
		}
	}
}
