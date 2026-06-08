using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class DialogManifest
{
	internal enum TemplateType
	{
		Simple,
		Complex
	}

	internal enum DataType
	{
		Client,
		Server
	}

	internal enum PageBackgroundType
	{
		SemiTransparentBlue,
		Transparent,
		SolidWhite
	}

	private string _dialogName;

	private TemplateType _template;

	private DataType _data;

	private PageBackgroundType _pageBackground;

	internal static Dictionary<string, TemplateType> TemplateTypes = GenerateTemplateType();

	internal static Dictionary<string, DataType> DataTypes = GenerateDataType();

	internal static Dictionary<string, PageBackgroundType> PageBackgroundTypes = GeneratePageBackgroundTypes();

	internal string DialogName => _dialogName;

	internal TemplateType Template => _template;

	internal DataType Data => _data;

	internal PageBackgroundType PageBackground => _pageBackground;

	internal DialogManifest(string dialogName, string pageBackground, string templateType, string dataType)
	{
		_dialogName = dialogName;
		_pageBackground = PageBackgroundTypes[pageBackground];
		_template = TemplateTypes[templateType];
		_data = DataTypes[dataType];
	}

	internal static DialogManifest GetDialogManifest(string dialogName)
	{
		foreach (DialogManifest dialogs in DialogsManifest.DialogsList)
		{
			if (dialogs.DialogName == dialogName)
			{
				return dialogs;
			}
		}
		return null;
	}

	private static Dictionary<string, TemplateType> GenerateTemplateType()
	{
		Dictionary<string, TemplateType> dictionary = new Dictionary<string, TemplateType>(StringComparer.Ordinal);
		dictionary.Add("Simple", TemplateType.Simple);
		dictionary.Add("Complex", TemplateType.Complex);
		return dictionary;
	}

	private static Dictionary<string, DataType> GenerateDataType()
	{
		Dictionary<string, DataType> dictionary = new Dictionary<string, DataType>(StringComparer.Ordinal);
		dictionary.Add("Client", DataType.Client);
		dictionary.Add("Server", DataType.Server);
		return dictionary;
	}

	private static Dictionary<string, PageBackgroundType> GeneratePageBackgroundTypes()
	{
		Dictionary<string, PageBackgroundType> dictionary = new Dictionary<string, PageBackgroundType>(StringComparer.Ordinal);
		dictionary.Add("SemiTransparentBlue", PageBackgroundType.SemiTransparentBlue);
		dictionary.Add("Transparent", PageBackgroundType.Transparent);
		dictionary.Add("SolidWhite", PageBackgroundType.SolidWhite);
		return dictionary;
	}
}
