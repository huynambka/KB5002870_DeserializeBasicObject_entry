using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class NameValidatorImpl : INameValidator
{
	private const string DIFFERENTIATOR_FORMAT_NOT_SPACED = "{0}{1}";

	private const string DIFFERENTIATOR_FORMAT_SPACED = "{0} {1}";

	private List<string> existingNames = new List<string>();

	private string invalidCharacters = string.Empty;

	private string invalidCharactersRegex;

	private bool spacedDifferentiator = true;

	private string differentiatorFormatString = "{0} {1}";

	public bool AllowNamesToStartWithReservedPrefix { get; set; }

	public int MaximumLength { get; set; }

	public string InvalidCharacters
	{
		get
		{
			return invalidCharacters;
		}
		set
		{
			invalidCharacters = value;
			if (!string.IsNullOrEmpty(invalidCharacters))
			{
				StringBuilder stringBuilder = new StringBuilder("[");
				string text = invalidCharacters;
				foreach (char value2 in text)
				{
					stringBuilder.Append("\\");
					stringBuilder.Append(value2);
				}
				stringBuilder.Append(']');
				invalidCharactersRegex = stringBuilder.ToString();
			}
			else
			{
				invalidCharactersRegex = null;
			}
		}
	}

	public bool CaseSensitive { get; set; }

	public bool SpacedDifferentiator
	{
		get
		{
			return spacedDifferentiator;
		}
		set
		{
			spacedDifferentiator = value;
			if (spacedDifferentiator)
			{
				differentiatorFormatString = "{0} {1}";
			}
			else
			{
				differentiatorFormatString = "{0}{1}";
			}
		}
	}

	public NameValidatorImpl()
	{
		CaseSensitive = true;
	}

	public void AddExistingNames(IEnumerable<string> nameList)
	{
		existingNames.AddRange(nameList);
	}

	public void AddExistingNames<T>(IEnumerable<T> objectList) where T : IDataModelingObject
	{
		existingNames.AddRange(objectList.Select((T item) => item.Name));
	}

	public bool IsNameValid(string name, out NameValidationError error)
	{
		if (!string.IsNullOrEmpty(name))
		{
			name = name.Trim();
		}
		if (string.IsNullOrEmpty(name))
		{
			error = NameValidationError.EmptyName;
			return false;
		}
		if (MaximumLength > 0 && name.Length > MaximumLength)
		{
			error = NameValidationError.NameTooLong;
			return false;
		}
		if (!string.IsNullOrEmpty(invalidCharactersRegex) && Regex.IsMatch(name, invalidCharactersRegex))
		{
			error = NameValidationError.InvalidCharacter;
			return false;
		}
		if (!AllowNamesToStartWithReservedPrefix && name.StartsWith("__XL_Count ", StringComparison.Ordinal))
		{
			error = NameValidationError.ReservedPrefix;
			return false;
		}
		if (Enumerable.Any(predicate: (!CaseSensitive) ? ((Func<string, bool>)((string existingName) => string.Compare(name, existingName, StringComparison.OrdinalIgnoreCase) == 0)) : ((Func<string, bool>)((string existingName) => string.Compare(name, existingName, StringComparison.Ordinal) == 0)), source: existingNames))
		{
			error = NameValidationError.DuplicatedName;
			return false;
		}
		error = NameValidationError.None;
		return true;
	}

	public bool IsRenameValid(string oldName, string newName, out NameValidationError error)
	{
		if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
		{
			error = NameValidationError.EmptyName;
			return false;
		}
		if (string.CompareOrdinal(oldName, newName) == 0)
		{
			error = NameValidationError.None;
			return true;
		}
		return IsNameValid(newName, out error);
	}

	public string MakeValidName(string baseName, bool considerBaseName)
	{
		return MakeValidInternal(null, baseName, considerBaseName, delegate(string name)
		{
			IsNameValid(name, out var error);
			return error;
		});
	}

	public string MakeValidRename(string oldName, string baseName, bool considerBaseName)
	{
		return MakeValidInternal(oldName, baseName, considerBaseName, delegate(string name)
		{
			IsRenameValid(oldName, name, out var error);
			return error;
		});
	}

	public void AddInvalidNames(IEnumerable<string> names)
	{
		AddExistingNames(names);
	}

	private string MakeValidInternal(string oldName, string baseName, bool considerBaseName, Func<string, NameValidationError> validator)
	{
		string text = baseName;
		NameValidationError nameValidationError = validator(text);
		if (nameValidationError == NameValidationError.DuplicatedName && string.Compare(oldName, text, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return baseName;
		}
		int num;
		switch (nameValidationError)
		{
		case NameValidationError.DuplicatedName:
			num = 2;
			break;
		default:
			num = 0;
			break;
		case NameValidationError.None:
			if (!considerBaseName)
			{
				num = 1;
				break;
			}
			return baseName;
		}
		while (text.Length > 0 && num <= 99999)
		{
			string text2 = ((num <= 0) ? text : string.Format(CultureInfo.InvariantCulture, differentiatorFormatString, text, num));
			switch (validator(text2))
			{
			case NameValidationError.None:
				return text2;
			case NameValidationError.DuplicatedName:
				num++;
				if (num == 1)
				{
					num = 2;
				}
				break;
			case NameValidationError.NameTooLong:
				text = text.Substring(0, text.Length - 1);
				num = 0;
				break;
			case NameValidationError.InvalidCharacter:
				text = Regex.Replace(text, invalidCharactersRegex, string.Empty);
				num = 0;
				break;
			default:
				return oldName;
			}
		}
		return oldName;
	}
}
