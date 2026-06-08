using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AbsBlobStore;

[AutoRandomUsingConstructor]
public class Error : ErrorBase
{
	private static readonly Regex ParseRegEx = new Regex("^\\s*([_a-zA-Z][_a-zA-Z0-9]*)(?:\\s+\\(\\s*(Win32|HRESULT)=0x([a-fA-F0-9]+)\\s*\\))?");

	private readonly ErrorCodes _errorCodes;

	public ErrorCodes ErrorCodes => _errorCodes;

	public ErrorBase ChainedError { get; set; }

	public int RawErrorCodes => (int)_errorCodes;

	[AutoRandomConstructor]
	public Error(ErrorCodes errorValue)
		: this(errorValue, null)
	{
	}

	public Error(ErrorCodes errorValue, string message)
		: base(message)
	{
		_errorCodes = errorValue;
	}

	public static Error FromString(string errorString)
	{
		Match match = ParseRegEx.Match(errorString);
		if (match.Success)
		{
			try
			{
				ErrorCodes errorValue = (ErrorCodes)Enum.Parse(typeof(ErrorCodes), match.Groups[1].ToString(), ignoreCase: true);
				Error error = new Error(errorValue);
				Group obj = match.Groups[2];
				if (!string.IsNullOrEmpty(obj.ToString()))
				{
					uint errorValue2 = uint.Parse(match.Groups[3].ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					if (obj.ToString().Equals("Win32", StringComparison.InvariantCultureIgnoreCase))
					{
						error.ChainedError = new Win32Error(errorValue2, "");
					}
					else if (obj.ToString().Equals("HRESULT", StringComparison.InvariantCultureIgnoreCase))
					{
						error.ChainedError = new HResultError(errorValue2, "");
					}
				}
				return error;
			}
			catch (FormatException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		return new Error(ErrorCodes.Unknown, "Could not convert string based error");
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return IsEqual((Error)right);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(Error compare1, Error compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.IsEqual(compare2);
	}

	public static bool operator !=(Error compare1, Error compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.IsEqual(compare2);
	}

	public bool IsEqual(Error error)
	{
		return _errorCodes == error._errorCodes;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_errorCodes);
		if (ChainedError != null)
		{
			stringBuilder.AppendFormat(" ({0})", ChainedError);
		}
		return stringBuilder.ToString();
	}

	public override string ToNumericalString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((uint)_errorCodes);
		if (ChainedError != null)
		{
			stringBuilder.AppendFormat(" ({0})", ChainedError.ToNumericalString());
		}
		return stringBuilder.ToString();
	}
}
