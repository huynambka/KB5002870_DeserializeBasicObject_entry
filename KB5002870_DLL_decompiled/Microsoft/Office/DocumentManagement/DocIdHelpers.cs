using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement;

internal abstract class DocIdHelpers
{
	public const int MaxWebsPerSite = 1;

	public const int MaxListsPerWeb = 40;

	public const int MaxDoclibsPerWeb = 20;

	public static bool IsSiteTooBig(SPSite site)
	{
		return IsSiteTooBig(site, 1, 40, 20);
	}

	public static bool IsSiteTooBig(SPSite site, int maxWebs, int maxListsPerWeb, int maxDoclibsPerWeb)
	{
		int num = 0;
		int maxListsFound = 0;
		int maxDocLibsFound = 0;
		num = ((SPBaseCollection)site.AllWebs).Count;
		if (num > maxWebs)
		{
			ULS.SendTraceTag(1681011301u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/IsSiteTooBig: Site '{0}' - Too many webs, {1} > {2}", site.Url, num, maxWebs);
			return true;
		}
		ContentIterator ci = new ContentIterator();
		ci.ProcessSite(site, delegate(SPWeb web)
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected O, but got Unknown
			int num2 = 0;
			int count = ((SPBaseCollection)web.Lists).Count;
			if (count > maxListsPerWeb)
			{
				ULS.SendTraceTag(1681011302u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/IsSiteTooBig: Site '{0}' - too many lists in web '{1}', {2} > {3}", site.Url, web.Url, count, maxListsPerWeb);
				ci.Cancel = true;
			}
			foreach (SPList item in (SPBaseCollection)web.Lists)
			{
				SPList val = item;
				if (val is SPDocumentLibrary)
				{
					num2++;
					if (num2 > maxDoclibsPerWeb)
					{
						ULS.SendTraceTag(1681011303u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/IsSiteTooBig: Site '{0}' - too many doclibs in web '{1}', {2} > {3}", site.Url, web.Url, num2, maxDoclibsPerWeb);
						ci.Cancel = true;
					}
				}
			}
			if (count > maxListsFound)
			{
				maxListsFound = count;
			}
			if (num2 > maxDocLibsFound)
			{
				maxDocLibsFound = num2;
			}
		}, null);
		if (ci.Cancelled)
		{
			return true;
		}
		ULS.SendTraceTag(1681011304u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/IsSiteTooBig: Site '{0}' is SMALL (MAX: {1} webs, {2} lists, {3} doclibs)", site.Url, num, maxListsFound, maxDocLibsFound);
		return false;
	}
}
