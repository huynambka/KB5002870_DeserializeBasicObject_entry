using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "e63bb8d3-d1fa-4987-9661-dcbe25d46935", ValueObject = true, Name = "RenderListDataOptions")]
[Flags]
public enum SPRenderListDataOptions
{
	None = 0,
	ContextInfo = 1,
	ListData = 2,
	ListSchema = 4,
	MenuView = 8,
	ListContentType = 0x10,
	FileSystemItemId = 0x20,
	ClientFormSchema = 0x40,
	QuickLaunch = 0x80,
	Spotlight = 0x100,
	Visualization = 0x200,
	ViewMetadata = 0x400,
	DisableAutoHyperlink = 0x800,
	EnableMediaTAUrls = 0x1000,
	ParentInfo = 0x2000,
	PageContextInfo = 0x4000,
	ClientSideComponentManifest = 0x8000
}
