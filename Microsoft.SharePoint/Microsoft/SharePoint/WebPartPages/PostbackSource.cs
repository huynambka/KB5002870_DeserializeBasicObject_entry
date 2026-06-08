using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F2E RID: 12078
	internal enum PostbackSource
	{
		// Token: 0x04018832 RID: 100402
		Error = -1,
		// Token: 0x04018833 RID: 100403
		Unknown,
		// Token: 0x04018834 RID: 100404
		HeaderFindWebPart,
		// Token: 0x04018835 RID: 100405
		HeaderImport,
		// Token: 0x04018836 RID: 100406
		HeaderArrange = 4,
		// Token: 0x04018837 RID: 100407
		HeaderProperties,
		// Token: 0x04018838 RID: 100408
		HeaderAllUsers,
		// Token: 0x04018839 RID: 100409
		HeaderPersonal,
		// Token: 0x0401883A RID: 100410
		HeaderCreateContentEditorWebPart,
		// Token: 0x0401883B RID: 100411
		HeaderCreatePageViewerWebPart,
		// Token: 0x0401883C RID: 100412
		HeaderCreateImageWebPart,
		// Token: 0x0401883D RID: 100413
		ChromeProperties = 16,
		// Token: 0x0401883E RID: 100414
		ChromeWebPart,
		// Token: 0x0401883F RID: 100415
		ChromeExport,
		// Token: 0x04018840 RID: 100416
		ChromeRemove,
		// Token: 0x04018841 RID: 100417
		ChromeDLMinimize,
		// Token: 0x04018842 RID: 100418
		ChromeDLRestore,
		// Token: 0x04018843 RID: 100419
		ChromeDLClose,
		// Token: 0x04018844 RID: 100420
		ChromeRefresh,
		// Token: 0x04018845 RID: 100421
		TitlebarShow = 32,
		// Token: 0x04018846 RID: 100422
		TitlebarHide,
		// Token: 0x04018847 RID: 100423
		SettingsHide = 49,
		// Token: 0x04018848 RID: 100424
		SettingsFindWebPart,
		// Token: 0x04018849 RID: 100425
		SettingsImport,
		// Token: 0x0401884A RID: 100426
		SettingsProperties = 53,
		// Token: 0x0401884B RID: 100427
		SettingsAllUsers,
		// Token: 0x0401884C RID: 100428
		SettingsPersonal,
		// Token: 0x0401884D RID: 100429
		SettingsCreateContentEditorWebPart,
		// Token: 0x0401884E RID: 100430
		SettingsCreatePageViewerWebPart,
		// Token: 0x0401884F RID: 100431
		SettingsCreateImageWebPart,
		// Token: 0x04018850 RID: 100432
		SettingsGallery,
		// Token: 0x04018851 RID: 100433
		SettingsConnections,
		// Token: 0x04018852 RID: 100434
		GallerySiteCatalog = 64,
		// Token: 0x04018853 RID: 100435
		GalleryPersonalCatalog,
		// Token: 0x04018854 RID: 100436
		GalleryOfficeNET,
		// Token: 0x04018855 RID: 100437
		GalleryPageParts,
		// Token: 0x04018856 RID: 100438
		MiscBuilderClick = 128,
		// Token: 0x04018857 RID: 100439
		WebPartDefault
	}
}
