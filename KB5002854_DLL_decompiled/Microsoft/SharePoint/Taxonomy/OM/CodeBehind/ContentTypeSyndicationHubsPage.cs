using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Hybrid;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ContentTypeSyndicationHubsPage : LayoutsPageBase
{
	protected CheckBox checkboxRefresh;

	protected string logListUrl;

	private static readonly Guid ContentTypeRemoteHubInUiKillSwitch = new Guid("15BF39CB-B5B4-4949-8E8A-996F3FAD03FA");

	protected override void OnLoad(EventArgs e)
	{
		SPFeature val = SPContext.Current.Site.Features[FeatureIds.Taxonomy];
		if (val == null)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorFeatureNotActivated"));
		}
		logListUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/Lists/ContentTypeSyncLog");
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			checkboxRefresh.Checked = false;
		}
		checkboxRefresh.Focus();
	}

	protected void OKButton_Click(object sender, EventArgs e)
	{
		SPUtility.ValidateFormDigest();
		if (checkboxRefresh.Checked)
		{
			Subscriber.RemoveAllTimeStamps(SPContext.Current.Site);
		}
		SPUtility.Redirect(SPContext.Current.Site.Url + "/" + SPUtility.ContextLayoutsFolder + "/settings.aspx", (SPRedirectFlags)0, HttpContext.Current);
	}

	public static string RenderHubs()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		StringBuilder response = new StringBuilder();
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		Dictionary<Guid, List<SPContentType>> dictionary = new Dictionary<Guid, List<SPContentType>>();
		SPSite val = null;
		ContentTypePublisher contentTypePublisher = null;
		List<SPContentType> list = new List<SPContentType>();
		ContentTypeReplicationTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SPFarm.Local.TimerService).JobDefinitions).GetValue<ContentTypeReplicationTimerJobDefinition>(ContentTypeReplicationTimerJobDefinition.TimerJobName);
		TermStore termStore = null;
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			try
			{
				termStore = TermStoreFactory.GetLocalTermStoreById(value.LocalSiteUrl, value.LocalTermStoreId);
			}
			catch
			{
				termStore = null;
			}
		}
		try
		{
			if (!IsContentTypeRemoteHubInUiKillSwitchActivated() && termStore != null)
			{
				Uri contentTypePublishingHub = termStore.ContentTypePublishingHub;
				if (SPSite.Exists(contentTypePublishingHub))
				{
					val = new SPSite(contentTypePublishingHub.AbsoluteUri, SPContext.Current.Site.SystemAccount.UserToken);
					contentTypePublisher = new ContentTypePublisher(val);
				}
			}
			foreach (SPContentType item in (SPBaseCollection)SPContext.Current.Site.RootWeb.ContentTypes)
			{
				SPContentType val2 = item;
				SubscriberUtility.GetSharedInfo(val2, out var termStoreId, out var _);
				if (!(termStoreId != Guid.Empty))
				{
					continue;
				}
				List<SPContentType> value2 = null;
				if (!dictionary.TryGetValue(termStoreId, out value2))
				{
					value2 = (dictionary[termStoreId] = new List<SPContentType>());
				}
				if (!IsContentTypeRemoteHubInUiKillSwitchActivated())
				{
					if (contentTypePublisher == null || contentTypePublisher.IsPublished(val2))
					{
						value2.Add(val2);
					}
					else
					{
						list.Add(val2);
					}
				}
				else
				{
					value2.Add(val2);
				}
			}
			bool firstrow = true;
			if (!IsContentTypeRemoteHubInUiKillSwitchActivated())
			{
				TaxonomyReplicationParameters taxonomyReplicationParameters = null;
				string text = null;
				string text2 = null;
				if (termStore != null)
				{
					taxonomyReplicationParameters = termStore.SharedServiceProxy.GetTaxonomyReplicationParameters(termStore.PartitionId);
				}
				if (taxonomyReplicationParameters != null && !string.IsNullOrWhiteSpace(taxonomyReplicationParameters.RemoteHubUrl))
				{
					text = Resources.GetString("ContentTypesFromLocalSharedServiceProxy");
					text2 = (SPFarm.IsSPO ? Resources.GetString("ContentTypesFromPrimaryTenant") : Resources.GetString("ContentTypesFromSharePointOnline"));
				}
				else
				{
					text = "{0}";
				}
				foreach (TermStore termStore2 in taxonomySession.TermStores)
				{
					List<SPContentType> value3 = null;
					dictionary.TryGetValue(termStore2.Id, out value3);
					RenderHub(ref response, ref firstrow, string.Format(CultureInfo.CurrentCulture, text, new object[1] { termStore2.Name }), termStore2.ContentTypePublishingHub, value3);
				}
				if (!string.IsNullOrEmpty(text2))
				{
					RenderHub(ref response, ref firstrow, text2, new Uri(taxonomyReplicationParameters.RemoteHubUrl), list);
				}
			}
			else
			{
				foreach (TermStore termStore3 in taxonomySession.TermStores)
				{
					List<SPContentType> value4 = null;
					dictionary.TryGetValue(termStore3.Id, out value4);
					RenderHub(ref response, ref firstrow, termStore3.Name, termStore3.ContentTypePublishingHub, value4);
				}
			}
			return response.ToString();
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private static void RenderHub(ref StringBuilder response, ref bool firstrow, string name, Uri hubUri, List<SPContentType> contentTypeNames)
	{
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		if (firstrow)
		{
			firstrow = false;
		}
		else
		{
			response.Append("<br/><br/><br/>");
		}
		response.Append("<TABLE border=\"0\" cellpadding=\"1\" cellspacing=\"0\" width=\"100%\" class=\"ms-authoringcontrols\">");
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		response.Append("<TR><TD colspan=\"2\" style=\"white-space: nowrap\"><B>");
		response.Append(name);
		response.Append("</B></TD></TR>");
		if (hubUri != null)
		{
			string text = hubUri.AbsoluteUri;
			string text2 = hubUri.ToString();
			if (!text2.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text += "/";
				text2 += "/";
			}
			Uri uri = new Uri(rootWeb.Url);
			string text3 = uri.AbsoluteUri;
			if (!text3.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text3 += "/";
			}
			string value = text2 + CommonUtilities.RelativeLayoutsVersionUrl + "mngctype.aspx";
			response.Append("<tr><td colspan=\"2\" style=\"white-space: nowrap\"><a href=\"");
			response.Append(text + CommonUtilities.RelativeLayoutsVersionUrl + "mngctype.aspx");
			response.Append("\">");
			response.Append(value);
			response.Append("</a>");
			response.Append("</td></tr>");
			response.Append("<tr><td colspan=\"2\">");
			response.Append(GetBlankImageHtml(1, 11, text3));
			response.Append("</td></tr>");
			response.Append("<tr><td>");
			response.Append(GetBlankImageHtml(22, 1, text3));
			response.Append("</td><td>");
			response.Append("<table border=\"0\" cellpadding=\"1\" cellspacing=\"0\" width=\"100%\" class=\"ms-authoringcontrols\">");
			response.Append("<tr><td style=\"white-space: nowrap\"><b>");
			response.Append(Resources.GetString("SubscribedContentTypeHeader"));
			response.Append("</b></td><td>");
			response.Append(GetBlankImageHtml(22, 1, text3));
			response.Append("</td><td style=\"white-space: nowrap\"><b>");
			response.Append(Resources.GetString("ContentTypeGroupHeader"));
			response.Append("</b></td></tr>");
			if (contentTypeNames == null || contentTypeNames.Count == 0)
			{
				response.Append("<tr><td colspan=\"3\" class=\"ms-alternating\">");
				response.Append(Resources.GetString("SubscribedNoContentTypes"));
				response.Append("</td></tr>");
			}
			else
			{
				bool flag = true;
				foreach (SPContentType contentTypeName in contentTypeNames)
				{
					if (flag)
					{
						response.Append("<tr class=\"ms-alternating\">");
					}
					else
					{
						response.Append("<tr>");
					}
					flag = !flag;
					response.Append("<td style=\"white-space: nowrap\"><a href=\"");
					response.Append(text3 + CommonUtilities.RelativeLayoutsVersionUrl + "ManageContentType.aspx?ctype=" + ((object)contentTypeName.Id/*cast due to .constrained prefix*/).ToString());
					response.Append("\">");
					response.Append(contentTypeName.Name);
					response.Append("</a></td><td>&nbsp;</td><td style=\"white-space: nowrap\">");
					response.Append(contentTypeName.Group);
					response.Append("</td></tr>");
				}
			}
			response.Append("</table></td></tr>");
		}
		else
		{
			response.Append("<tr><td>");
			response.Append(Resources.GetString("SubscribedNoHubDefined"));
			response.Append("</td></tr>");
		}
		response.Append("</TABLE>");
	}

	private static string GetBlankImageHtml(int width, int height, string rootWebUrl)
	{
		return string.Format(CultureInfo.InvariantCulture, "<img alt=\"\" height=\"{0}\" width=\"{1}\" src=\"{2}\"/>", new object[3]
		{
			height,
			width,
			rootWebUrl + CommonUtilities.RelativeLayoutsVersionUrl + "images/blank.gif"
		});
	}

	private static bool IsContentTypeRemoteHubInUiKillSwitchActivated()
	{
		return SPKillSwitch.IsActivated(ContentTypeRemoteHubInUiKillSwitch, "3/8/2017", "SOX_ContentTypeRemoteHubInUiKillSwitch");
	}
}
