using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.DocumentManagement;

public abstract class DocIdLookup
{
	private const string SitePropSearchScope = "docidlookup_searchscope";

	public static void SetSearchScope(SPSite site, string scope)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb == null || site.RootWeb.Properties == null)
		{
			throw new ArgumentException("site.RootWeb.Properties");
		}
		((StringDictionary)(object)site.RootWeb.Properties)["docidlookup_searchscope"] = scope;
		site.RootWeb.Properties.Update();
	}

	public static string GetSearchScope(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb == null || site.RootWeb.Properties == null)
		{
			throw new ArgumentException("site.RootWeb.Properties");
		}
		return ((StringDictionary)(object)site.RootWeb.Properties)["docidlookup_searchscope"];
	}

	internal static string GetDocIdFilter(string docId)
	{
		return string.Format(CultureInfo.InvariantCulture, "docid:{0} OR dlcdocid:{1}", new object[2] { docId, docId });
	}

	public static string[] DoSearch(SPSite site, string docId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		List<string> list = new List<string>();
		try
		{
			if ((SPPersistedObject)(object)CommonUtility.GetSearchApplicationProxy(site) != (SPPersistedObject)null)
			{
				int num = 1;
				KeywordQuery val = new KeywordQuery(site);
				SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (site.RootWeb == null)
					{
						throw new ArgumentException("site.RootWeb");
					}
					if (site.RootWeb.AllProperties.ContainsKey("docidlookup_searchscope"))
					{
						val.HiddenConstraints = " scope:\"" + (string)site.RootWeb.AllProperties["docidlookup_searchscope"] + '"';
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				((Query)val).QueryText = GetDocIdFilter(docId);
				((Query)val).KeywordInclusion = (KeywordInclusion)1;
				if ((num & 1) != 0)
				{
					((Query)val).ResultTypes = (ResultType)(((Query)val).ResultTypes | 1);
				}
				((Query)val).TrimDuplicates = false;
				if (!SPKillSwitch.IsActivated(new Guid("{9ECFF2B7-F515-4AE8-9EB1-AE1C83137BBF}"), "10/09/2017", "LocalSharePointSourceGuid"))
				{
					Guid sourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
					((Query)val).SourceId = sourceId;
				}
				ResultTableCollection val3 = ((Query)val).Execute();
				if ((num & 1) != 0)
				{
					ResultTable val4 = val3[(ResultType)1];
					while (val4.Read())
					{
						string text = null;
						for (int i = 0; i < val4.FieldCount; i++)
						{
							string name = val4.GetName(i);
							switch (name.ToUpperInvariant())
							{
							case "DAV:HREF":
							case "PATH":
								text = val4.GetString(i);
								break;
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8914909u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Default search by doc id failed with exception: {0}. Stacktrace: {1}.", ex2.Message, ex2.StackTrace);
		}
		return list.ToArray();
	}
}
