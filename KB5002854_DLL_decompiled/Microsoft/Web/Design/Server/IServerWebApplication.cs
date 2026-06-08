using System;
using System.Configuration;
using System.Resources;

namespace Microsoft.Web.Design.Server;

public interface IServerWebApplication
{
	IServerWebFolderProjectItem RootFolder { get; }

	string WebUrl { get; }

	IServerWebProjectItem GetProjectItemFromUrl(string url);

	void SetDesignerContext(string pageUrl);

	Configuration OpenWebConfiguration();

	IResourceReader GetResourceReader(string classKey);

	string GetPreviewsForEditableRegion(Uri pageUri, string editableRegionText, IServerDocumentDesigner serverDocumentDesigner);

	bool IsTypeAllowRemoteDesigner(Type type);

	bool IsUserControlAllowRemoteDesigner(string path);

	DateTime GetResourceModifiedTime(string classKey);

	bool CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager);

	void CheckTypeForSafeControls(Type controlType);

	IDisposable AddAllowUnsafeControlsOverride();
}
