using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement;

internal class DocIdSearcher
{
	private static Guid s_guidUseSPResourcePath = new Guid("{0DC553E3-3A62-42EE-959D-12471F31B6DB}");

	[PoundPercentUnsafe("Use DocIdMatchesHintPath(SPWeb web, string docId, SPResourcePath hintPath) instead", "58e500df-5623-4cd5-b399-91c1306f552e")]
	[SuppressPoundPercentUnsafeRef(new string[] { "58e500df-5623-4cd5-b399-91c1306f552e" })]
	public bool DocIdMatchesHintUrl(SPWeb web, string docId, string hintUrl)
	{
		if (string.IsNullOrEmpty(hintUrl))
		{
			throw new ArgumentNullException("hintUrl");
		}
		SPResourcePath hintPath = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocIdSearcher.DocIdMatchesHintUrlKillSwitch")) ? SPResourcePath.FromLegacyUrl(hintUrl) : SPResourcePath.FromDecodedUrl(hintUrl));
		return DocIdMatchesHintPath(web, docId, hintPath);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	public bool DocIdMatchesHintPath(SPWeb web, string docId, SPResourcePath hintPath)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(docId))
		{
			throw new ArgumentNullException("docId");
		}
		if (SPResourcePath.IsNullOrEmpty(hintPath))
		{
			throw new ArgumentNullException("hintPath");
		}
		bool flag = false;
		SPFile val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocIdSearcher.DocIdMatchesHintPathKillSwitchId")) ? web.GetFile(hintPath.DecodedUrl) : web.GetFile(hintPath));
		if (val.Item == null)
		{
			return false;
		}
		string strA = ((SPItem)val.Item)["_dlc_DocId"] as string;
		return string.Compare(strA, docId, StringComparison.OrdinalIgnoreCase) == 0;
	}

	public string[] FindUrlsById(SPSite site, string docId)
	{
		return DocumentId.FindUrlsById(site, docId);
	}

	public void RedirectToSearchUrl(string docId)
	{
		if (string.IsNullOrEmpty(docId))
		{
			throw new ArgumentNullException("docId");
		}
		SPUtility.Redirect(GetSearchUrl(SPControl.GetContextWeb(HttpContext.Current), docId), (SPRedirectFlags)5, HttpContext.Current);
	}

	private static string GetSearchUrl(SPWeb web, string docId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		string text = "OSSSearchResults.aspx";
		string text2 = DocIdLookup.GetSearchScope(web.Site);
		if (string.IsNullOrEmpty(text2))
		{
			try
			{
				SPServiceContext current = SPServiceContext.Current;
				if (current != (SPServiceContext)null)
				{
					RemoteScopes val = new RemoteScopes(current);
					Scope val2 = ((ScopesManager)val).AllScopes[1];
					text2 = val2.Name;
				}
			}
			catch (KeyNotFoundException)
			{
				ULS.SendTraceTag(19728011u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "The All Sites scope does not exist.");
			}
		}
		string docIdFilter = DocIdLookup.GetDocIdFilter(docId);
		if (text2 != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}?k={1}&s={2}", new object[3]
			{
				text,
				SPHttpUtility.UrlKeyValueEncode(docIdFilter),
				SPHttpUtility.UrlKeyValueEncode(text2)
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}?k={1}", new object[2]
		{
			text,
			SPHttpUtility.UrlKeyValueEncode(docIdFilter)
		});
	}
}
