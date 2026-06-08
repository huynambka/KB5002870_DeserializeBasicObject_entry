using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class ImageObjectHandler : SystemTableHandler
{
	public ImageObjectHandler(SPWeb web)
		: base(web, null)
	{
	}

	public override UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item)
	{
		return new UniqueList<Dependency>();
	}

	public override void ItemAdding(MSysAsoItem item)
	{
	}

	public override void ItemUpdating(MSysAsoItem oldItem, MSysAsoItem newItem)
	{
	}

	public override void ItemDeleting(MSysAsoItem item)
	{
	}

	public override void CompileItem(MSysAsoItem item)
	{
	}

	internal static SPFolder GetDocumentLibraryFolder(SPWeb web)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPDocumentLibrary val = null;
		try
		{
			val = (SPDocumentLibrary)web.Lists["AppImages"];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1701276212u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "Images document library does not exist.");
			throw;
		}
		return ((SPList)val).RootFolder;
	}
}
