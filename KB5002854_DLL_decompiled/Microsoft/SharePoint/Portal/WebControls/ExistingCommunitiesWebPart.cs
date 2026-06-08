using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExistingCommunitiesWebPart : ContentBySearchWebPart
{
	private const string CBSClientType = "ContentSearchExistingCommunities";

	private const string OOBCBSClientTypePropertyName = "OOBCBSClientType";

	private bool _includeSubSites;

	public override string Title
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	public override PartChromeType ChromeType
	{
		get
		{
			return PartChromeType.None;
		}
		set
		{
		}
	}

	public bool IncludeSubSites
	{
		get
		{
			return _includeSubSites;
		}
		set
		{
			_includeSubSites = value;
		}
	}

	public ExistingCommunitiesWebPart()
	{
		((ContentBySearchWebPart)this).BypassCBSFeatureCheck = true;
		_includeSubSites = true;
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private static ulong NowInTicks()
	{
		DateTime utcNow = DateTime.UtcNow;
		checked
		{
			ulong num = (ulong)utcNow.Second * 10000000;
			num += (ulong)utcNow.Minute * 600000000;
			num += (ulong)utcNow.Hour * 36000000000L;
			num += (ulong)utcNow.DayOfYear * 864000000000L;
			num += (ulong)utcNow.Year * 316224000000000L;
			if (utcNow.Month > 2 && !DateTime.IsLeapYear(utcNow.Year))
			{
				num += 864000000000L;
			}
			return num;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		if (((ResultScriptWebPart)this).DataProvider != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "[formula:((CommunityMembersCount*0.5)+CommunityTopicsCount+(CommunityRepliesCount*0.5))/(log(abs(Created-{0})+1)+log(abs(LastModifiedTime-{0})+1)+1)]", new object[1] { NowInTicks() });
			if (_includeSubSites)
			{
				((ResultScriptWebPart)this).DataProvider.QueryTemplate = "WebTemplate:Community";
			}
			else
			{
				((ResultScriptWebPart)this).DataProvider.QueryTemplate = "WebTemplate:Community AND contentclass:STS_Site";
			}
			((ResultScriptWebPart)this).DataProvider.SourceID = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";
			((ResultScriptWebPart)this).DataProvider.FallbackSort = new List<ResultSort>();
			((ResultScriptWebPart)this).DataProvider.FallbackSort.Add(new ResultSort(text, (SortDirection)1));
			((ResultScriptWebPart)this).DataProvider.Properties["OOBCBSClientType"] = "ContentSearchExistingCommunities";
		}
		((ResultScriptWebPart)this).ResultsPerPage = 30;
		((ScriptWebPart)this).RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Control_SearchResults.js";
		((ResultScriptWebPart)this).ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_CommunityPortal.js";
		((ResultScriptWebPart)this).ShowAdvancedLink = false;
		((ResultScriptWebPart)this).ShowPreferencesLink = false;
		((ResultScriptWebPart)this).ShowAlertMe = false;
		((ContentBySearchWebPart)this).ShouldHideControlWhenEmpty = false;
		((DisplayScriptWebPart)this).EmptyMessage = StringResourceManager.GetString((LocStringId)8093);
		((ContentBySearchWebPart)this).OnLoad(e);
	}

	private static void RenderTitle(HtmlTextWriter writer)
	{
		string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,CommunityPortal_WebPart_Title", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-chrome-title");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-titleText-withMenu ms-webpart-titleText");
		writer.AddAttribute(HtmlTextWriterAttribute.Title, localizedString);
		writer.RenderBeginTag(HtmlTextWriterTag.H2);
		writer.Write(localizedString);
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		RenderTitle(writer);
		((ContentBySearchWebPart)this).Render(writer);
	}
}
