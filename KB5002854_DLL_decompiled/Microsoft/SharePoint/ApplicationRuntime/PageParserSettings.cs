using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class PageParserSettings
{
	private CompilationMode m_compilationMode;

	private bool m_allowServerSideScript;

	private bool m_allowUnsafeControls;

	private string m_settingsHash;

	private static PageParserSettings s_ghostedPageDefaultSettings;

	private static PageParserSettings s_ghostedSafePageDefaultSettings;

	private static PageParserSettings s_ghostedAppWebPageDefaultSettings;

	private static PageParserSettings s_defaultSettings;

	internal CompilationMode CompilationMode => m_compilationMode;

	internal bool AllowServerSideScript => m_allowServerSideScript;

	internal bool AllowUnsafeControls => m_allowUnsafeControls;

	internal string SettingsHash
	{
		get
		{
			if (m_settingsHash == null)
			{
				StringBuilder stringBuilder = new StringBuilder(20);
				stringBuilder.Append("c");
				stringBuilder.Append(CompilationMode.ToString());
				stringBuilder.Append("s");
				stringBuilder.Append(AllowServerSideScript ? "1" : "0");
				stringBuilder.Append("u");
				stringBuilder.Append(AllowUnsafeControls ? "1" : "0");
				m_settingsHash = stringBuilder.ToString();
			}
			return m_settingsHash;
		}
	}

	internal static PageParserSettings GhostedPageDefaultSettings
	{
		get
		{
			if (s_ghostedPageDefaultSettings == null)
			{
				s_ghostedPageDefaultSettings = new PageParserSettings(CompilationMode.Always, allowServerSideScript: true, allowUnsafeControls: true);
			}
			return s_ghostedPageDefaultSettings;
		}
	}

	internal static PageParserSettings GhostedPageSafeSettings
	{
		get
		{
			if (s_ghostedSafePageDefaultSettings == null)
			{
				s_ghostedSafePageDefaultSettings = new PageParserSettings(CompilationMode.Always, allowServerSideScript: false, allowUnsafeControls: false);
			}
			return s_ghostedSafePageDefaultSettings;
		}
	}

	internal static PageParserSettings GhostedAppWebPageDefaultSettings
	{
		get
		{
			if (s_ghostedAppWebPageDefaultSettings == null)
			{
				s_ghostedAppWebPageDefaultSettings = new PageParserSettings(CompilationMode.Always, allowServerSideScript: false, allowUnsafeControls: false);
			}
			return s_ghostedAppWebPageDefaultSettings;
		}
	}

	internal static PageParserSettings DefaultSettings
	{
		get
		{
			if (s_defaultSettings == null)
			{
				s_defaultSettings = new PageParserSettings(CompilationMode.Never, allowServerSideScript: false, allowUnsafeControls: false);
			}
			return s_defaultSettings;
		}
	}

	internal PageParserSettings(PageParserPathNode pageParserPathNode)
	{
		m_compilationMode = pageParserPathNode.CompilationMode;
		m_allowServerSideScript = pageParserPathNode.AllowServerSideScript;
		m_allowUnsafeControls = pageParserPathNode.AllowUnsafeControls;
	}

	internal PageParserSettings(CompilationMode compilationmode, bool allowServerSideScript, bool allowUnsafeControls)
	{
		m_compilationMode = compilationmode;
		m_allowServerSideScript = allowServerSideScript;
		m_allowUnsafeControls = allowUnsafeControls;
	}

	internal static PageParserSettings MergeEntries(PageParserSettings entry1, PageParserSettings entry2)
	{
		PageParserSettings result = null;
		if (entry1 != null && entry2 != null && entry1.CompilationMode == entry2.CompilationMode && entry1.AllowServerSideScript == entry2.AllowServerSideScript && entry1.AllowUnsafeControls == entry2.AllowUnsafeControls)
		{
			result = entry1;
		}
		return result;
	}
}
