using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.DocumentManagement.Internal;

public class DocIdWorkitem
{
	internal const string sitePropLastScheduled = "docid_diwi_ls";

	internal const string sitePropLastFinished = "docid_diwi_lf";

	internal static Guid ScopedDocIdWorkItemKillSwitchId = new Guid("83271772-3249-4DDC-A36F-B99DF1228B24");

	public bool fOverwriteExisting;

	public long Cookie;

	public object[] ExtraInfo;

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public static void StartWorkitem(SPSite site, bool overwriteExistingIds)
	{
		if (SPKillSwitch.IsActivated(ScopedDocIdWorkItemKillSwitchId, "05/18/2017", "Scoped DocId WorkItem Killswitch"))
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site == null || site.RootWeb == null || site.RootWeb.CurrentUser == null)
			{
				throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_MissingProps));
			}
			long result = 0L;
			string text = ((StringDictionary)(object)site.RootWeb.Properties)["docid_diwi_ls"];
			if (!string.IsNullOrEmpty(text))
			{
				long.TryParse(text, out result);
			}
			result++;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DocIdWorkitem));
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			DocIdWorkitem docIdWorkitem = new DocIdWorkitem();
			docIdWorkitem.fOverwriteExisting = overwriteExistingIds;
			docIdWorkitem.Cookie = result;
			xmlSerializer.Serialize(stringWriter, docIdWorkitem);
			string text2 = stringWriter.ToString();
			stringWriter.Dispose();
			site.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), DocIdWorkItemJobDefinition.DocIdWIType, site.RootWeb.ID, site.ID, 1, false, Guid.Empty, Guid.Empty, ((SPMember)site.RootWeb.CurrentUser).ID, (byte[])null, text2, Guid.Empty);
			((StringDictionary)(object)site.RootWeb.Properties)["docid_diwi_ls"] = result.ToString(CultureInfo.InvariantCulture);
			site.RootWeb.Properties.Update();
		}
		else
		{
			ValidateSite(site);
			ScheduleWorkItem(site, overwriteExistingIds, null, delegate(SPSite spSite, string payload)
			{
				spSite.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), DocIdWorkItemJobDefinition.DocIdWIType, spSite.RootWeb.ID, spSite.ID, 1, false, Guid.Empty, Guid.Empty, ((SPMember)spSite.RootWeb.CurrentUser).ID, (byte[])null, payload, Guid.Empty);
			});
		}
	}

	internal static void StartScopedWorkItem(SPSite site, ScopedDocIdWorkItemPayload requestPayload)
	{
		ValidateSite(site);
		if (requestPayload == null)
		{
			throw new ArgumentNullException("requestPayload");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DocIdWorkItem_StartWorkItemInternal", TaggingUtilities.ReserveTag(23400867u), TaggingUtilities.ReserveTag(23400896u), TaggingUtilities.ReserveTag(23400897u), (SPLogType)0);
		try
		{
			ULS.SendTraceTag(23400898u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Adding new DocId WorkItem");
			ScheduleWorkItem(site, overwriteExistingIds: true, requestPayload, delegate(SPSite spSite, string txtPayload)
			{
				spSite.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), DocIdWorkItemJobDefinition.DocIdWIType, spSite.RootWeb.ID, spSite.ID, 1, false, Guid.Empty, Guid.Empty, ((SPMember)spSite.RootWeb.CurrentUser).ID, (byte[])null, txtPayload, Guid.Empty);
			});
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23400899u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Failure:{0} when attempting to add new DocIdWorkItem", ex.Message);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23400900u), ex);
			throw;
		}
	}

	private static void ScheduleWorkItem(SPSite site, bool overwriteExistingIds, ScopedDocIdWorkItemPayload extraPayload, Action<SPSite, string> workItemScheduler)
	{
		long result = 0L;
		string text = ((StringDictionary)(object)site.RootWeb.Properties)["docid_diwi_ls"];
		if (!string.IsNullOrEmpty(text))
		{
			long.TryParse(text, out result);
		}
		result++;
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DocIdWorkitem), new Type[1] { typeof(ScopedDocIdWorkItemPayload) });
		DocIdWorkitem docIdWorkitem = new DocIdWorkitem();
		docIdWorkitem.fOverwriteExisting = overwriteExistingIds;
		docIdWorkitem.Cookie = result;
		docIdWorkitem.ExtraInfo = ((extraPayload != null) ? new object[1] { extraPayload } : null);
		string arg = string.Empty;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			xmlSerializer.Serialize(stringWriter, docIdWorkitem);
			arg = stringWriter.ToString();
		}
		workItemScheduler(site, arg);
		((StringDictionary)(object)site.RootWeb.Properties)["docid_diwi_ls"] = result.ToString(CultureInfo.InvariantCulture);
		site.RootWeb.Properties.Update();
	}

	private static void ValidateSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site == null || site.RootWeb == null || site.RootWeb.CurrentUser == null)
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_MissingProps));
		}
	}
}
