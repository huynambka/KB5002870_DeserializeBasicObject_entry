using System;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Extensions;

namespace AngleSharp.Network;

public class MimeType : IEquatable<MimeType>
{
	private readonly string _general;

	private readonly string _media;

	private readonly string _suffix;

	private readonly string _params;

	public string Content
	{
		get
		{
			if (_media.Length != 0 || _suffix.Length != 0)
			{
				string text = _general + "/" + _media;
				string text2 = ((_suffix.Length > 0) ? ("+" + _suffix) : string.Empty);
				return text + text2;
			}
			return _general;
		}
	}

	public string GeneralType => _general;

	public string MediaType => _media;

	public string Suffix => _suffix;

	public IEnumerable<string> Keys => from m in _params.Split(';')
		where !string.IsNullOrEmpty(m)
		select (m.IndexOf('=') < 0) ? m : m.Substring(0, m.IndexOf('='));

	public MimeType(string value)
	{
		int i;
		for (i = 0; i < value.Length && value[i] != '/'; i++)
		{
		}
		int j;
		for (j = i; j < value.Length && value[j] != '+'; j++)
		{
		}
		int k;
		for (k = ((j < value.Length) ? j : i); k < value.Length && value[k] != ';'; k++)
		{
		}
		_general = value.Substring(0, i);
		_media = ((i < value.Length) ? value.Substring(i + 1, Math.Min(j, k) - i - 1) : string.Empty);
		_suffix = ((j < value.Length) ? value.Substring(j + 1, k - j - 1) : string.Empty);
		_params = ((k < value.Length) ? value.Substring(k + 1).StripLeadingTrailingSpaces() : string.Empty);
	}

	public string GetParameter(string key)
	{
		return (from m in _params.Split(';')
			where m.StartsWith(key + "=")
			select m.Substring(m.IndexOf('=') + 1)).FirstOrDefault();
	}

	public override string ToString()
	{
		if (_media.Length != 0 || _suffix.Length != 0 || _params.Length != 0)
		{
			string text = _general + "/" + _media;
			string text2 = ((_suffix.Length > 0) ? ("+" + _suffix) : string.Empty);
			string text3 = ((_params.Length > 0) ? (";" + _params) : string.Empty);
			return text + text2 + text3;
		}
		return _general;
	}

	public bool Equals(MimeType other)
	{
		if (_general.Isi(other._general) && _media.Isi(other._media))
		{
			return _suffix.Isi(other._suffix);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (this != obj)
		{
			MimeType mimeType = obj as MimeType;
			if (mimeType != null)
			{
				return Equals(mimeType);
			}
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return (_general.GetHashCode() << 2) ^ (_media.GetHashCode() << 1) ^ _suffix.GetHashCode();
	}

	public static bool operator ==(MimeType a, MimeType b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(MimeType a, MimeType b)
	{
		return !a.Equals(b);
	}
}
