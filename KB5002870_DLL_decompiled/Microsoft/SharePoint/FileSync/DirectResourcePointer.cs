using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class DirectResourcePointer : ISyncResourcePointer
{
	public Guid ResourceID { get; private set; }

	public DirectResourcePointer(Guid resourceId)
	{
		ResourceID = resourceId;
	}

	public static DirectResourcePointer Parse(string resourceId)
	{
		if (!Guid.TryParse(resourceId, out var result))
		{
			ULS.SendTraceTag(6087636u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Failed to parse resourceId [{0}]", resourceId);
			throw new SyncResourceNotFoundException("SyncQueryHelper.GetItemByPtr: Invalid Guid Format");
		}
		return new DirectResourcePointer(result);
	}

	public SPListItem GetItemFromList(SPList list, ISyncView view)
	{
		if (view == null)
		{
			throw new SyncArgumentNullException("view");
		}
		if (list == null)
		{
			throw new SyncArgumentNullException("list");
		}
		ULS.SendTraceTag(6087637u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Fetching resource by direct pointer ('{0}')", ResourceID);
		using (new SPMonitoredScope("DirectResourcePointer.GetItemFromList"))
		{
			try
			{
				return list.GetItemByUniqueId(ResourceID, view.ViewFieldsXml, bDatesInUtc: false, bExpandQuery: false, bExpandUserField: false, SyncUtils.EnableViewFieldsOnly);
			}
			catch (ArgumentException innerException)
			{
				ULS.SendTraceTag(6087638u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Failed to get item from list. ResourceId:[{0}]; ViewFieldsXml:[{1}]", ResourceID, view.ViewFieldsXml);
				throw new SyncResourceNotFoundException("Failed to get item from list.", innerException);
			}
		}
	}

	public bool IsResourcePtrRootFolder(SPList list)
	{
		if (list == null)
		{
			throw new SyncArgumentNullException("list");
		}
		if (!(ResourceID == list.ID))
		{
			return ResourceID == list.RootFolder.UniqueId;
		}
		return true;
	}

	public override string ToString()
	{
		return ResourceID.ToString("n");
	}
}
