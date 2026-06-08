using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class WordOcsHelper : IWordOcsHelper
{
	public const string ActiveTrafficFolderOverrideGuid = "B846C697AED34DC1801CC2244F3FE095";

	private readonly IWordOcsHelperSettings _settings;

	public static WordOcsHelper Instance = new WordOcsHelper();

	public WordOcsHelper(IWordOcsHelperSettings settings = null)
	{
		_settings = settings ?? WordOcsHelperSettings.Instance;
	}

	public bool FileContainsActiveTrafficGuidOverride(string fileName, string folderName)
	{
		if (!_settings.ActiveTrafficFolderOverrideIsEnabled)
		{
			return false;
		}
		if (fileName != null && fileName.IndexOf("B846C697AED34DC1801CC2244F3FE095", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (folderName != null && folderName.IndexOf("B846C697AED34DC1801CC2244F3FE095", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	public bool ShouldSendMergeReplaysOnErrorDueToOcsGuidOverride(BaseDocument baseDoc)
	{
		if (!Config.GetValue("WordEditorGraphMergeErrorBackupForOcsRejectionsBehindGuid", defaultValue: false))
		{
			return false;
		}
		if (baseDoc == null)
		{
			return false;
		}
		if (!baseDoc.IsChecked)
		{
			Log.TraceTag(37257757u, (LogCategory)690, Log.Level.Warning, "WordOcsHelper: BaseDoc was not checked");
			return false;
		}
		return FileContainsActiveTrafficGuidOverride(baseDoc.FileName, baseDoc.BreadcrumbFolderName);
	}
}
