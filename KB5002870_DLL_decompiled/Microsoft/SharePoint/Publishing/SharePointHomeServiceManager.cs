using System;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SharePointHomeServiceManager", ServerTypeId = "{F99172B0-755C-4C90-A30A-1A216DD51803}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
public class SharePointHomeServiceManager
{
	[ClientCallableType(Name = "AcronymInformation", ServerTypeId = "{DF8F1D94-C876-4325-8584-95861846041C}", ValueObject = true, IsBeta = true)]
	public class AcronymInformation
	{
		[ClientCallable]
		internal string Text { get; set; }

		[ClientCallable]
		internal int Lcid { get; set; }

		[ClientCallable]
		internal string Acronym { get; set; }

		[ClientCallable]
		internal string Color { get; set; }
	}

	[ClientCallableType(Name = "TextValueWithLanguage", ServerTypeId = "{545721CC-4296-4516-9050-7A718496B415}", ValueObject = true, IsBeta = true)]
	public class TextValueWithLanguage
	{
		[ClientCallable]
		internal string Text { get; set; }

		[ClientCallable]
		internal int Lcid { get; set; }

		[ClientCallable]
		internal string ColorSeed { get; set; }
	}

	private static readonly string DefaultAcronymString = string.Empty;

	[ClientCallable(IsBeta = true)]
	internal SharePointHomeServiceManager()
	{
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None, IsBeta = true)]
	public AcronymInformation[] GetAcronymsAndColors(TextValueWithLanguage[] labels)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		AcronymInformation[] result = new AcronymInformation[labels.Length];
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			using WordBreakerContext context = WordBreakerService.Instance.CreateWordBreakerContext();
			for (int i = 0; i < labels.Length; i = checked(i + 1))
			{
				result[i] = new AcronymInformation();
				result[i].Text = labels[i].Text ?? string.Empty;
				result[i].Lcid = labels[i].Lcid;
				result[i].Acronym = SPWebLogoUtility.GenerateAcronym(result[i].Text, result[i].Lcid, context);
				string text = ((!string.IsNullOrEmpty(labels[i].ColorSeed)) ? labels[i].ColorSeed : result[i].Text);
				if (Guid.TryParse(text, out var result2))
				{
					text = result2.ToString("D").ToLowerInvariant();
				}
				result[i].Color = GenerateBackgroundColor(text);
			}
		});
		return result;
	}

	internal static string GenerateBackgroundColor(string text)
	{
		return SPWebLogoUtility.CalculateSiteLogoBackgroundColor(text);
	}

	private static bool UseSingleCharacter(int lcid)
	{
		int num = lcid & 0x3FF;
		if (num == 4 || num == 17 || num == 18)
		{
			return true;
		}
		return false;
	}

	private static bool IsValidAcronymCharacter(char v)
	{
		if (char.IsLetter(v))
		{
			if (v >= ' ' && v <= 'ʯ')
			{
				return true;
			}
			if (v >= 'Ѐ' && v <= 'ԯ')
			{
				return true;
			}
			if (v >= 'Ḁ' && v <= 'ỿ')
			{
				return true;
			}
		}
		return false;
	}

	public static string GenerateSimpleAcronym(string text)
	{
		string text2 = string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return text2;
		}
		string[] array = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
		int num = Math.Min(array.Length, 2);
		for (int i = 0; i < num && IsValidAcronymCharacter(array[i][0]); i = checked(i + 1))
		{
			text2 += array[i][0];
		}
		return text2;
	}
}
