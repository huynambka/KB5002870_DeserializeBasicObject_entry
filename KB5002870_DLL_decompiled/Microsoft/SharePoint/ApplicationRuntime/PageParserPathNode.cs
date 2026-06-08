using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class PageParserPathNode
{
	internal const string TagName = "PageParserPath";

	internal const string VirtualPathAttributeName = "VirtualPath";

	internal const string PhysicalPathAttributeName = "PhysicalPath";

	internal const string CompilationModeAttributeName = "CompilationMode";

	internal const string AllowServerSideScriptAttributeName = "AllowServerSideScript";

	internal const string AllowUnsafeControlsAttributeName = "AllowUnsafeControls";

	internal const string IncludeSubFoldersAttributeName = "IncludeSubFolders";

	private string m_virtualPath;

	private string m_physicalPath;

	private bool m_includeSubFoldersAttributeSet;

	private bool m_includeSubFolders;

	private CompilationMode m_compilationMode;

	private bool m_allowServerSideScript;

	private bool m_allowUnsafeControls;

	internal string VirtualPath => m_virtualPath;

	internal string PhysicalPath => m_physicalPath;

	internal CompilationMode CompilationMode => m_compilationMode;

	internal bool AllowServerSideScript => m_allowServerSideScript;

	internal bool AllowUnsafeControls => m_allowUnsafeControls;

	internal bool IncludeSubFolders => m_includeSubFolders;

	internal bool IncludeSubFoldersAttributeSet => m_includeSubFoldersAttributeSet;

	internal PageParserPathNode(string virtualPath, string physicalPath, CompilationMode compilationMode, bool allowServerSideScript, bool allowUnsafeControls, bool includeSubFolders, bool includeSubFoldersAttributeSet)
	{
		m_virtualPath = virtualPath;
		m_physicalPath = physicalPath;
		m_compilationMode = compilationMode;
		m_allowServerSideScript = allowServerSideScript;
		m_allowUnsafeControls = allowUnsafeControls;
		m_includeSubFolders = includeSubFolders;
		m_includeSubFoldersAttributeSet = includeSubFoldersAttributeSet;
	}
}
