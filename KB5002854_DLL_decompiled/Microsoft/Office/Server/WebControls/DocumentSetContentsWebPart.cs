using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DocumentSetContentsWebPart")]
public class DocumentSetContentsWebPart : DocumentSetBaseWebPart, IWebPartPageComponentProvider
{
	private const string VideoPlayerPageView = "VideoPlayerPageView";

	private const string BaseViewID = "1";

	private const string DefaultViewXslLink = "main.xsl";

	private const uint VideoPlayerPageViewRowLimit = 3u;

	private XsltListViewWebPart m_contentsPart;

	public WebPartContextualInfo WebPartContextualInfo
	{
		get
		{
			if (m_contentsPart == null)
			{
				return null;
			}
			WebPartContextualInfo webPartContextualInfo = ((BaseXsltListWebPart)m_contentsPart).WebPartContextualInfo;
			if (webPartContextualInfo != null)
			{
				webPartContextualInfo.ConvertableToNormalTab = true;
			}
			return webPartContextualInfo;
		}
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (base.DocumentSetFolder == null)
		{
			writer.Write("<div style=\"width:75%\">");
			writer.Write(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_ContentsWP_Usage, CultureInfo.CurrentUICulture));
			writer.Write("</div>");
			writer.Write("<br/>");
		}
		((WebPart)this).RenderWebPart(writer);
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		((Control)(object)this).OnLoad(e);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	protected override void CreateChildControls()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (base.DocumentSetFolder == null)
		{
			return;
		}
		XsltListViewWebPart val = new XsltListViewWebPart();
		((Control)(object)val).ID = "idDocSetListViewWebPart";
		SPView val2 = null;
		if (VideoSet.IsVideoSet(base.DocumentSetItem.ContentType.Id))
		{
			try
			{
				val2 = base.DocumentSetParentList.Views["VideoPlayerPageView"];
			}
			catch (ArgumentException)
			{
				AddVideoPlayerPageView();
			}
			val.InplaceSearchEnabled = false;
		}
		if (val2 == null)
		{
			DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(base.DocumentSetItem.ContentType);
			SPView welcomePageView = documentSetTemplate.WelcomePageView;
			val2 = ((welcomePageView != null) ? welcomePageView : base.DocumentSetParentList.DefaultView);
		}
		val.ViewFlag = "1";
		((DataFormWebPart)val).XmlDefinition = val2.HtmlSchemaXml;
		((BaseXsltListWebPart)val).ViewGuid = val2.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		((DataFormWebPart)val).ListDisplayName = base.DocumentSetParentList.Title;
		((DataFormWebPart)val).ListUrl = SPUrlUtility.CombineUrl(base.DocumentSetParentList.ParentWeb.ServerRelativeUrl, base.DocumentSetParentList.RootFolder.Url);
		val.DisableViewSelectorMenu = true;
		((Part)(object)val).ChromeType = PartChromeType.None;
		((Control)(object)this).Controls.Add((Control)(object)val);
		m_contentsPart = val;
		SPUserEngagement.WriteLog("DocumentSetRendered", (Dictionary<string, object>)null);
	}

	private void AddVideoPlayerPageView()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		bool isViewCreated = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			SPSite val = new SPSite(base.DocumentSetParentList.ParentWeb.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(base.DocumentSetParentList.ParentWeb.ID);
				try
				{
					SPList val3 = val2.Lists[base.DocumentSetParentList.ID];
					SPView val4 = null;
					foreach (SPView item in (SPBaseCollection)val3.Views)
					{
						SPView val5 = item;
						if (val5.BaseViewID.Equals("1", StringComparison.OrdinalIgnoreCase))
						{
							val4 = val5;
							break;
						}
					}
					bool allowUnsafeUpdates = val2.AllowUnsafeUpdates;
					try
					{
						val2.AllowUnsafeUpdates = true;
						val4 = ((val4 != null) ? val4.Clone("VideoPlayerPageView", 3u, true, false) : val3.Views.Add("VideoPlayerPageView", new StringCollection(), string.Empty, 3u, true, false));
						SPViewFieldCollection viewFields = val4.ViewFields;
						viewFields.DeleteAll();
						viewFields.Add("DocIcon");
						viewFields.Add("LinkFilename");
						val4.XslLink = "main.xsl";
						val4.Hidden = true;
						val4.Update();
						isViewCreated = true;
					}
					finally
					{
						val2.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (isViewCreated)
		{
			SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)1, HttpContext.Current);
		}
	}
}
