using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class Base64Enumerator
{
	internal enum Mode
	{
		NoExtraCharacters,
		IgnoreInvalidCharacters,
		XsdCompatibleVerifcation
	}

	internal delegate bool HandleException(Exception e);

	private class CharacterReader
	{
		private int _currentPosition;

		private Mode _mode;

		private int _lastChar;

		private string _base64Value;

		internal bool HasData => _currentPosition < _base64Value.Length;

		internal CharacterReader(string base64Value, Mode mode)
		{
			_mode = mode;
			_base64Value = base64Value;
		}

		internal int NextCharValue()
		{
			if (_lastChar != -1)
			{
				_lastChar = -1;
				while (_currentPosition < _base64Value.Length)
				{
					char c = _base64Value[_currentPosition];
					_currentPosition++;
					if (c >= Base64CharsInverse.Length)
					{
						continue;
					}
					int num = Base64CharsInverse[(uint)c];
					if (num >= 0)
					{
						_lastChar = num;
						break;
					}
					if (_mode == Mode.XsdCompatibleVerifcation)
					{
						if (!char.IsWhiteSpace(c))
						{
							_lastChar = -1;
							break;
						}
						continue;
					}
					if (_mode == Mode.NoExtraCharacters)
					{
						_lastChar = -1;
						break;
					}
					_ = _mode;
					_ = 1;
				}
			}
			return _lastChar;
		}
	}

	private const int InvalidCharacter = -1;

	private const int EqualSign = 64;

	private static int[] Base64CharsInverse = new int[128]
	{
		-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
		-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
		-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
		-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
		-1, -1, -1, 62, -1, -1, -1, 63, 52, 53,
		54, 55, 56, 57, 58, 59, 60, 61, -1, -1,
		-1, 64, -1, -1, -1, 0, 1, 2, 3, 4,
		5, 6, 7, 8, 9, 10, 11, 12, 13, 14,
		15, 16, 17, 18, 19, 20, 21, 22, 23, 24,
		25, -1, -1, -1, -1, -1, -1, 26, 27, 28,
		29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
		39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
		49, 50, 51, -1, -1, -1, -1, -1
	};

	internal static bool TryComputeByteLength(string base64Value, Mode mode, out int byteLength)
	{
		bool result = true;
		byteLength = 0;
		IEnumerable<byte> enumerable = Create(base64Value, mode, delegate(Exception e)
		{
			if (e is InvalidDataException)
			{
				result = false;
				return true;
			}
			return false;
		});
		using (IEnumerator<byte> enumerator = enumerable.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				byteLength++;
			}
		}
		return result;
	}

	internal static IEnumerable<byte> Create(string base64Str, Mode mode, HandleException handleError)
	{
		CharacterReader reader = new CharacterReader(base64Str, mode);
		while (reader.HasData)
		{
			int n0 = reader.NextCharValue();
			int n1 = reader.NextCharValue();
			int n2 = reader.NextCharValue();
			int n3 = reader.NextCharValue();
			if (n0 == 64 || n1 == 64 || n3 == -1)
			{
				ReportInvalidData(handleError);
				break;
			}
			if (n2 == 64 && n3 != 64)
			{
				ReportInvalidData(handleError);
				break;
			}
			int b0 = (n0 << 2) | (n1 >> 4);
			int b1 = ((n1 & 0xF) << 4) | (n2 >> 2);
			int b2 = ((n2 & 3) << 6) | n3;
			yield return (byte)b0;
			if (n2 != 64)
			{
				yield return (byte)b1;
			}
			if (n3 != 64)
			{
				yield return (byte)b2;
				continue;
			}
			break;
		}
	}

	private static void ReportInvalidData(HandleException handleError)
	{
		Exception ex = new InvalidDataException();
		if (handleError != null && handleError(ex))
		{
			return;
		}
		throw ex;
	}
}
