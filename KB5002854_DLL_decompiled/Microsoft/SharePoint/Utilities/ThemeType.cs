using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[SubsetCallableType]
public enum ThemeType
{
	InvalidTheme,
	GalleryTheme,
	UnmanagedTheme,
	DetachedTheme
}
