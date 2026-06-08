using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class TokenizedNameTable : NameTable
{
	internal const int NotTokenized = -1;

	private Dictionary<int, object> _tokenToAtom;

	private Dictionary<object, int> _atomToToken;

	private int _nextToken;

	private bool _readonly;

	internal TokenizedNameTable()
	{
		_tokenToAtom = new Dictionary<int, object>();
		_atomToToken = new Dictionary<object, int>();
	}

	internal TokenizedNameTable(EnhancedBinaryReader reader)
	{
		int num = reader.ReadCompressedInt();
		_tokenToAtom = new Dictionary<int, object>(num);
		_atomToToken = new Dictionary<object, int>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = reader.ReadCompressedInt();
			string text = base.Add(reader.ReadString());
			_tokenToAtom.Add(num2, text);
			_atomToToken.Add(text, num2);
		}
		_nextToken = num;
		_readonly = true;
	}

	internal void Serialize(EnhancedBinaryWriter writer)
	{
		int num = 0;
		writer.WriteCompressedInt(_nextToken);
		foreach (KeyValuePair<int, object> item in _tokenToAtom)
		{
			writer.WriteCompressedInt(item.Key);
			writer.Write((string)item.Value);
			num++;
		}
	}

	public override string Add(string array)
	{
		string text = base.Get(array);
		if (text == null)
		{
			if (_readonly)
			{
				throw new InvalidOperationException();
			}
			text = base.Add(array);
			_tokenToAtom.Add(_nextToken, text);
			_atomToToken.Add(text, _nextToken);
			_nextToken++;
		}
		return text;
	}

	public override string Add(char[] array, int offset, int length)
	{
		return Add(new string(array, offset, length));
	}

	public override string Get(string array)
	{
		return base.Get(array);
	}

	public override string Get(char[] array, int offset, int length)
	{
		return base.Get(array, offset, length);
	}

	internal string Get(int token)
	{
		return (string)_tokenToAtom[token];
	}

	internal int GetToken(string array)
	{
		string text = Get(array);
		if (string.IsNullOrEmpty(text))
		{
			return -1;
		}
		return _atomToToken[text];
	}
}
