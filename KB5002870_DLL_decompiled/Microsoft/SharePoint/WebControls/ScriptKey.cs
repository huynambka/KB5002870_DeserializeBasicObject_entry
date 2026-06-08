using System;
using System.Reflection;

namespace Microsoft.SharePoint.WebControls;

internal class ScriptKey
{
	private Type _type;

	private string _key;

	private bool _isInclude;

	private bool _isResource;

	public Assembly Assembly
	{
		get
		{
			if (!(_type == null))
			{
				return _type.Assembly;
			}
			return null;
		}
	}

	public bool IsResource => _isResource;

	public string Key => _key;

	internal ScriptKey(Type type, string key)
		: this(type, key, isInclude: false, isResource: false)
	{
	}

	internal ScriptKey(Type type, string key, bool isInclude, bool isResource)
	{
		_type = type;
		if (string.IsNullOrEmpty(key))
		{
			key = null;
		}
		_key = key;
		_isInclude = isInclude;
		_isResource = isResource;
	}

	internal static int CombineHashCodes(int h1, int h2)
	{
		return ((h1 << 5) + h1) ^ h2;
	}

	internal static int CombineHashCodes(int h1, int h2, int h3)
	{
		return CombineHashCodes(CombineHashCodes(h1, h2), h3);
	}

	public override int GetHashCode()
	{
		return CombineHashCodes(_type.GetHashCode(), _key.GetHashCode(), _isInclude.GetHashCode());
	}

	public override bool Equals(object o)
	{
		ScriptKey scriptKey = (ScriptKey)o;
		if (scriptKey._type == _type && scriptKey._key == _key)
		{
			return scriptKey._isInclude == _isInclude;
		}
		return false;
	}
}
