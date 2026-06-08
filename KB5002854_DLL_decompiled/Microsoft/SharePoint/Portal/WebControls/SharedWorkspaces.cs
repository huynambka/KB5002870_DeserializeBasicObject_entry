using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:myworkspaceswebpart")]
public class SharedWorkspaces : WebPartLoc
{
	internal class LastModifiedWebDescending : IComparer
	{
		public int Compare(object x, object y)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			SPWeb val = (SPWeb)x;
			SPWeb val2 = (SPWeb)y;
			int num = val.LastItemModifiedDate.CompareTo(val2.LastItemModifiedDate);
			return checked(num * -1);
		}
	}

	private bool m_bShowDetails = true;

	private string m_strDetailsLink;

	private LocStringId lsidNone = (LocStringId)4427;

	private SPSite m_objSite;

	private SPWeb m_objRootWeb;

	[DefaultValue(true)]
	[Resources("MyPage_SharedWorkspaces_ShowDetails_Text", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowDetails
	{
		get
		{
			return m_bShowDetails;
		}
		set
		{
			m_bShowDetails = value;
		}
	}

	public SharedWorkspaces()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)4455);
		((Control)(object)this).PreRender += PreRenderControl;
	}

	private void PreRenderControl(object sender, EventArgs e)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Control)(object)this).Page is IPersonalPage))
		{
			if (PortalContext.Current == null)
			{
				lsidNone = (LocStringId)4428;
				m_objSite = SPControl.GetContextSite(HttpContext.Current);
				m_objRootWeb = SPControl.GetContextWeb(HttpContext.Current);
				m_strDetailsLink = PersonalSpaceGlobal.EnsureTrailingSlash(m_objSite.ServerRelativeUrl) + "_layouts/" + m_objRootWeb.Language.ToString(CultureInfo.CurrentCulture) + "/mngsubwebs.aspx";
				((WebPart)(object)this).TitleUrl = m_strDetailsLink;
			}
			else
			{
				lsidNone = (LocStringId)4470;
			}
			return;
		}
		if (!((IPersonalPage)((Control)(object)this).Page).IsPersonal)
		{
			if (((IPersonalPage)((Control)(object)this).Page).IsProfileError || ((IPersonalPage)((Control)(object)this).Page).PersonalSite == null)
			{
				((WebPart)(object)this).Hidden = true;
			}
			else
			{
				lsidNone = (LocStringId)4428;
			}
		}
		m_objSite = ((IPersonalPage)((Control)(object)this).Page).PersonalSite;
		m_objRootWeb = ((IPersonalPage)((Control)(object)this).Page).PersonalWeb;
		m_strDetailsLink = ((IPersonalPage)((Control)(object)this).Page).PersonalSiteLayoutsUrl + "mngsubwebs.aspx";
		((WebPart)(object)this).TitleUrl = m_strDetailsLink;
	}

	private void RenderError(HtmlTextWriter output, LocStringId id)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		string value = (m_bShowDetails ? " colspan=3" : "");
		output.Write("<tr><td width=1></td><td");
		output.Write(value);
		output.Write(" class=\"ms-vb\">");
		output.Write(StringResourceManager.GetString(id));
		output.Write("</td></tr>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		StopProcessingRequestIfNotNeeded();
		if (!((Control)(object)this).Visible)
		{
			return;
		}
		output.WriteLine("<table cellspacing=1 cellpadding=1 width=\"100%\">");
		try
		{
			if (m_objSite == null)
			{
				RenderError(output, lsidNone);
			}
			else
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				ArrayList arrayList3 = new ArrayList();
				foreach (SPWeb item in (SPBaseCollection)m_objRootWeb.GetSubwebsForCurrentUser())
				{
					SPWeb val = item;
					string webTemplate = val.WebTemplate;
					if (webTemplate.Equals("STS", StringComparison.OrdinalIgnoreCase) && val.Configuration == 2)
					{
						arrayList.Add(val);
					}
					else if (webTemplate.StartsWith("MPS", StringComparison.OrdinalIgnoreCase))
					{
						arrayList2.Add(val);
					}
					else if (!val.IsRootWeb)
					{
						arrayList3.Add(val);
					}
				}
				if (arrayList.Count == 0 && arrayList2.Count == 0 && arrayList3.Count == 0)
				{
					RenderError(output, lsidNone);
				}
				else
				{
					if (arrayList.Count > 0)
					{
						RenderSection(output, arrayList, "d", (LocStringId)4459, bShowHeadings: true);
					}
					if (arrayList2.Count > 0)
					{
						RenderSection(output, arrayList2, "m", (LocStringId)4460, arrayList.Count == 0);
					}
					if (arrayList3.Count > 0)
					{
						RenderSection(output, arrayList3, "s", (LocStringId)4461, arrayList.Count == 0 && arrayList2.Count == 0);
					}
					if (arrayList.Count > 5 || arrayList2.Count > 5 || arrayList3.Count > 5)
					{
						RenderShowAll(output);
					}
				}
			}
		}
		catch (Exception)
		{
			RenderError(output, lsidNone);
		}
		output.WriteLine("</table>");
	}

	private void RenderShowAll(HtmlTextWriter output)
	{
		string strDetailsLink = m_strDetailsLink;
		string value = (m_bShowDetails ? " colspan=3" : "");
		output.Write("<tr><td></td><td");
		output.Write(value);
		output.Write(">");
		output.Write("<table cellspacing=0 cellpadding=0><tr><td width=0 class=\"ms-pvtbicon\"><img src=\"/_layouts/images/trans.gif\" alt=\"\" /></td>");
		output.Write("<td class=\"ms-pvtbbutton\">");
		output.Write("<a href=\"");
		SPHttpUtility.HtmlUrlAttributeEncode(strDetailsLink, (TextWriter)output);
		output.Write("\">");
		output.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4456)));
		output.Write("</a>");
		output.Write("</td></tr></table>");
		output.Write("</td></tr>");
	}

	private void RenderSection(HtmlTextWriter output, ArrayList objWorkspaces, string strAccessKey, LocStringId header, bool bShowHeadings)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		RenderHeader(output, header, bShowHeadings);
		IComparer comparer = new LastModifiedWebDescending();
		objWorkspaces.Sort(comparer);
		int num = 0;
		foreach (SPWeb objWorkspace in objWorkspaces)
		{
			SPWeb val = objWorkspace;
			num = checked(num + 1);
			string text = ((val.Title.Length > 0) ? val.Title : val.Name);
			output.Write("<tr><td width=1></td><td>");
			output.Write("<table width=\"100%\" cellspacing=0 cellpadding=0 style=\"table-layout: fixed;\"><tr><td class=\"ms-vb\" style=\"word-wrap: break-word;\"><a href=\"");
			SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(val.Url, false, true), (TextWriter)output);
			output.Write("\"");
			if (num == 1)
			{
				output.Write(" accesskey=\"");
				output.Write(HttpEncodingUtility.HtmlAttributeEncode(strAccessKey));
				output.Write("\"");
			}
			output.Write(">");
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
			output.WriteLine("</a></td></tr></table></td>");
			if (m_bShowDetails)
			{
				string text2 = "";
				string text3 = "";
				try
				{
					text2 = SPUtility.TimeDeltaAsString(val.LastItemModifiedDate, DateTime.Now.ToUniversalTime());
					text3 = SPUtility.FormatDate(m_objRootWeb, val.Created, (SPDateFormat)0);
				}
				catch (Exception)
				{
				}
				output.Write("<td class=\"ms-vb\" nowrap>");
				SPHttpUtility.HtmlEncode(text2, (TextWriter)output);
				output.Write("</td>");
				output.Write("<td class=\"ms-vb\" nowrap>");
				SPHttpUtility.HtmlEncode(text3, (TextWriter)output);
				output.Write("</td>");
				output.WriteLine("</tr>");
			}
			if (num >= 5)
			{
				break;
			}
		}
	}

	private void RenderHeader(HtmlTextWriter output, LocStringId id, bool bShowHeadings)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		output.Write("<tr><td></td><td class=\"ms-vb ms-announcementtitle\" nowrap>");
		output.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(id)));
		output.Write("</td>");
		if (bShowHeadings && m_bShowDetails)
		{
			output.Write("<td class=\"ms-vb ms-announcementtitle\" nowrap>");
			output.Write("<img src=\"/_layouts/images/trans.gif\" alt=\"\" align=left width=1 height=1 />");
			output.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4458)));
			output.Write("</td>");
			output.Write("<td class=\"ms-vb ms-announcementtitle\" nowrap>");
			output.Write("<img src=\"/_layouts/images/trans.gif\" alt=\"\" align=left width=1 height=1 />");
			output.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4457)));
			output.Write("</td>");
		}
		output.WriteLine("</tr>");
	}
}
