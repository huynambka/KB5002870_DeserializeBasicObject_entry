using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class OptionCollection<TOption> where TOption : Option, ICloneable
{
	private Dictionary<Type, TOption> _options = new Dictionary<Type, TOption>();

	public IEnumerable<TOption> TheOptions => _options.Values.AsReadOnlyCollection();

	public bool HasOption<T>() where T : TOption
	{
		return _options.ContainsKey(typeof(T));
	}

	public T Option<T>() where T : TOption
	{
		return (T)Option(typeof(T), createIfNotExist: true);
	}

	public T OptionOrNull<T>() where T : TOption
	{
		return (T)Option(typeof(T));
	}

	public TOption GetOption(Type optionType)
	{
		return Option(optionType);
	}

	public void SetFromCopy(OptionCollection<TOption> source)
	{
		_options = new Dictionary<Type, TOption>();
		foreach (KeyValuePair<Type, TOption> option in source._options)
		{
			Dictionary<Type, TOption> options = _options;
			Type key = option.Key;
			TOption value = option.Value;
			options[key] = (TOption)value.Clone();
		}
	}

	public void SetInputFromCopy(OptionCollection<TOption> source)
	{
		_options = new Dictionary<Type, TOption>();
		foreach (KeyValuePair<Type, TOption> option in source._options)
		{
			TOption value = option.Value;
			TOption value2 = (TOption)Activator.CreateInstance(value.GetType());
			TOption value3 = option.Value;
			value2.InputObject = (InputData)value3.InputObject.Clone();
			_options[option.Key] = value2;
		}
	}

	protected TOption Option(Type optionsType, bool createIfNotExist = false)
	{
		if (!_options.TryGetValue(optionsType, out var value))
		{
			if (createIfNotExist)
			{
				value = (TOption)Activator.CreateInstance(optionsType);
				_options.Add(optionsType, value);
			}
			else
			{
				value = null;
			}
		}
		return value;
	}
}
