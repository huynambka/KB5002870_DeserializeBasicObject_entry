using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;

namespace Microsoft.Office.Access.Services.Database;

internal static class PasswordManager
{
	private class PasswordValidator
	{
		private bool containsLowerCaseLetter;

		private bool containsUpperCaseLetter;

		private bool containsDigit;

		private bool containsSymbol;

		public bool IsValid => 3 <= (containsLowerCaseLetter ? 1 : 0) + (containsUpperCaseLetter ? 1 : 0) + (containsDigit ? 1 : 0) + (containsSymbol ? 1 : 0);

		public void Append(char passwordCharacter)
		{
			if (!containsLowerCaseLetter)
			{
				containsLowerCaseLetter = "abcdefghijklmnopqrstuvwxyz".Contains(passwordCharacter);
			}
			if (!containsUpperCaseLetter)
			{
				containsUpperCaseLetter = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Contains(passwordCharacter);
			}
			if (!containsDigit)
			{
				containsDigit = "0123456789".Contains(passwordCharacter);
			}
			if (!containsSymbol)
			{
				containsSymbol = "#$%^&-_+<.>/:".Contains(passwordCharacter);
			}
		}
	}

	public const int DefaultLength = 16;

	public const int MinLength = 16;

	public const int MaxLength = 128;

	private const int MaxValidationRetryCount = 5;

	private const string LowerCaseLetters = "abcdefghijklmnopqrstuvwxyz";

	private const string UpperCaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private const string Digits = "0123456789";

	private const string Symbols = "#$%^&-_+<.>/:";

	private const string Characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789#$%^&-_+<.>/:";

	private static readonly RNGCryptoServiceProvider CryptoService = new RNGCryptoServiceProvider();

	public static SecureString ToSecureString(string insecureString)
	{
		if (string.IsNullOrEmpty(insecureString))
		{
			throw new ArgumentNullException("insecureString");
		}
		SecureString secureString = new SecureString();
		foreach (char c in insecureString)
		{
			secureString.AppendChar(c);
		}
		secureString.MakeReadOnly();
		return secureString;
	}

	public static SecureString GeneratePassword()
	{
		return GeneratePassword(16);
	}

	public static SecureString GeneratePassword(int length)
	{
		if (16 > length || 128 < length)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		int num = 0;
		SecureString secureString;
		PasswordValidator passwordValidator;
		do
		{
			if (5 < ++num)
			{
				throw new InvalidOperationException();
			}
			secureString = new SecureString();
			passwordValidator = new PasswordValidator();
			for (int i = 1; i < length; i++)
			{
				char c = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789#$%^&-_+<.>/:"[GetRandomNumber("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789#$%^&-_+<.>/:".Length)];
				secureString.AppendChar(c);
				passwordValidator.Append(c);
			}
		}
		while (!passwordValidator.IsValid);
		return secureString;
	}

	private static int GetRandomNumber(int max)
	{
		if (0 > max)
		{
			throw new ArgumentOutOfRangeException("max");
		}
		if (max == 0)
		{
			return 0;
		}
		byte[] array = new byte[4];
		CryptoService.GetBytes(array);
		return (int)(BitConverter.ToUInt32(array, 0) % (uint)max);
	}

	public static string SecureStringToString(SecureString value)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToGlobalAllocUnicode(value);
			return Marshal.PtrToStringUni(intPtr);
		}
		finally
		{
			Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
		}
	}
}
