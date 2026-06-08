using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Review;

internal class ReviewFeatureReceiver : SPFeatureReceiver
{
	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(((object)this).GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null || properties.Feature == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		Uri uri = new Uri(val.Url);
		string reviewCenterUrl = SPComplianceUtility.GetReviewCenterUrl(val.RootWeb);
		if (reviewCenterUrl != null)
		{
			Uri uri2 = null;
			try
			{
				uri2 = new Uri(reviewCenterUrl);
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(21598618u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Review center with ill formatted url {0} will be replaced by {1}. Exception: {2}", reviewCenterUrl, val.Url, ex.ToString());
			}
			if (uri2 != null)
			{
				if (uri2 != uri)
				{
					if (SPSite.Exists(uri2))
					{
						ULS.SendTraceTag(21598619u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error creating review center. It already exists at: {0}", reviewCenterUrl);
						throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.IP_ReviewCenterAlreadyExists, reviewCenterUrl));
					}
					ULS.SendTraceTag(21598620u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Non existed review center url at: {0} will be overwrote by {1}.", reviewCenterUrl, val.Url);
				}
				else
				{
					ULS.SendTraceTag(21598621u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Review center with same url already exists at: {0}", reviewCenterUrl);
				}
			}
		}
		ULS.SendTraceTag(21598622u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Creating review center at: {0}", reviewCenterUrl);
		CommonUtility.AddEventHandler(val.EventReceivers, typeof(ReviewSiteEventReceiver).Name, typeof(ReviewSiteEventReceiver), (SPEventReceiverType)201, 65535, (SPEventReceiverSynchronization)1);
		try
		{
			string url = EcmCommonUrls.GetUrl(val.RootWeb, EcmCommonUrls.Id.ReviewItemsList);
			SPFolder rootFolder = val.RootWeb.RootFolder;
			rootFolder.WelcomePage = url;
			rootFolder.Update();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21763552u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error setting the welcome page: {0}", ex2.ToString());
		}
		try
		{
			SPList list = EcmCommonUrls.GetList(val.RootWeb, EcmCommonUrls.Id.ReviewItemsList);
			list.EnableFolderCreation = true;
			list.Update();
			list.EnableThrottling = false;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(21763553u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error enabling folder creation: {0}", ex3.ToString());
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties == null || properties.Feature == null || properties.Feature.Parent == null || upgradeActionName == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			Log.ErrorTag(23392655u, upgradeActionName + ": Feature parent site is null");
			return;
		}
		if (val.RootWeb == null)
		{
			Log.ErrorTag(23392656u, upgradeActionName + ": Feature parent site RootWeb is null.");
			return;
		}
		if (upgradeActionName == "AddDocIdFieldAsIndexed")
		{
			AddDocIdFieldAsIndexed(val.RootWeb);
		}
		if (upgradeActionName == "FixBadContentTypeId")
		{
			FixBadContentTypeId(val.RootWeb);
		}
	}

	public void AddDocIdFieldAsIndexed(SPWeb web)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPList list = EcmCommonUrls.GetList(web, EcmCommonUrls.Id.ReviewItemsList);
			SPField val = list.Fields[IPFieldIds.ReviewItem_OriginalItemDocId];
			if (val == null)
			{
				string text = "Cannot  not find docid  field  " + list.RootFolderUrl;
				throw new SPException(text);
			}
			if (!val.Indexed)
			{
				val.Indexed = true;
				val.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23392657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error fixing review list in review center: {0}. Exception {1}", web.Url, ex.ToString());
			Log.ErrorTag(23392658u, $"Error update index for docid field. Exception {ex.ToString()}");
		}
	}

	public void FixBadContentTypeId(SPWeb web)
	{
		//IL_0239: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Invalid comparison between Unknown and I4
		try
		{
			SPList list = EcmCommonUrls.GetList(web, EcmCommonUrls.Id.ReviewItemsList);
			if (list == null)
			{
				Log.ErrorTag(23459158u, "FixBadContentTypeId: Feature list is null");
				return;
			}
			string rootFolderUrl = list.RootFolderUrl;
			SPContentType val = list.ContentTypes["System"];
			if (val == null)
			{
				return;
			}
			ULS.SendTraceTag(23459159u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fixing content type for review center at: {0}", rootFolderUrl);
			SPContentType val2 = list.ContentTypes["Item"];
			if (val2 == null)
			{
				SPContentType val3 = web.ContentTypes["Item"];
				val2 = list.ContentTypes.Add(val3);
			}
			SPContentType val4 = list.ContentTypes["Item"];
			if (val4 == null)
			{
				SPContentType val5 = web.ContentTypes["Folder"];
				val4 = list.ContentTypes.Add(val5);
			}
			SPQuery val6 = new SPQuery();
			val6.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ContentTypeId\"/>";
			val6.ViewAttributes = "Scope=\"RecursiveAll\"";
			string query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy>";
			val6.Query = query;
			try
			{
				SPListItemCollection items = list.GetItems(val6);
				int count = ((SPBaseCollection)items).Count;
				if (count > 0)
				{
					ULS.SendTraceTag(23459160u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fixing content type for review center at: {0}, ItemCount {1}", rootFolderUrl, count);
					foreach (SPListItem item in (SPBaseCollection)items)
					{
						SPListItem val7 = item;
						SPListItem itemByIdSelectedFields = list.GetItemByIdSelectedFields(((SPItem)val7).ID, new string[1] { "ContentType" });
						if ((int)itemByIdSelectedFields.FileSystemObjectType == 0)
						{
							((SPItem)itemByIdSelectedFields)["ContentType"] = "Item";
						}
						else if ((int)val7.FileSystemObjectType == 1)
						{
							((SPItem)itemByIdSelectedFields)["ContentType"] = "Folder";
						}
						((SPItem)itemByIdSelectedFields).Update();
					}
				}
				list.ContentTypes.Delete(val.Id);
				list.Update();
				list.EnableThrottling = false;
				ULS.SendTraceTag(23459161u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fixing content type for review center at: {0}, Remove bad CT", rootFolderUrl, count);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				string output = "Failed Fix the Review list " + list.RootFolderUrl + " Error " + ((object)ex2).ToString();
				ULS.SendTraceTag(23459162u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, output);
				throw;
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(23459163u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error fixing review list in review center: {0}. Exception {1}", web.Url, ex3.ToString());
			Log.ErrorTag(23459164u, $"Error update index for docid field. Exception {ex3.ToString()}");
		}
	}
}
