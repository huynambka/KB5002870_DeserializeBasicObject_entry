using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class LightboxPage : UnsecuredLayoutsPageBase
{
	private static readonly Regex isdlgrx = new Regex("[?&]IsDlg=1", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	protected override bool AllowAnonymousAccess => true;

	protected internal static bool IsLightboxEnabled => false;

	protected internal SPWeb Web
	{
		get
		{
			SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
			return val.Web;
		}
	}

	protected internal SPFile File { get; set; }

	protected internal SPListItem Item { get; private set; }

	protected internal SPList List { get; private set; }

	protected internal string FolderUrl => Web.Site.MakeFullUrl(File.ParentFolder.ServerRelativeUrl);

	protected internal string FileName => Path.GetFileName(File.Name);

	protected internal string FileExtension
	{
		get
		{
			string extension = Path.GetExtension(File.Name);
			if (extension.Length <= 0 || extension[0] != '.')
			{
				return string.Empty;
			}
			return extension.Substring(1).ToUpperInvariant();
		}
	}

	protected internal string FileUrl => File.Item[SPBuiltInFieldId.EncodedAbsUrl] as string;

	protected internal string CanonicalUrl
	{
		get
		{
			if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
			{
				return isdlgrx.Replace(SPAlternateUrl.ContextUri.ToString(), string.Empty);
			}
			return GetLayoutsPageUrl("Lightbox.aspx", abs: true) + "?url=" + File.ServerRelativeUrl;
		}
	}

	protected internal void Open(string url)
	{
		SPFile val = (SPKillSwitch.IsActivated(new Guid("27252559-342C-4BF4-8259-5740DF72632C"), "09/05/2016", "Use SPResourcePath KillSwitch") ? Web.GetFile(url) : Web.GetFile(SPResourcePath.FromDecodedUrl(url)));
		if (val == null)
		{
			ULS.SendTraceTag(4985615u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Lightbox: failed to load target file. [URL: {0}]", new object[1] { SPAlternateUrl.ContextUri });
			SPUtility.TransferToErrorPage(string.Empty);
		}
		File = val;
		Item = val.Item;
		List = Item.ParentList;
	}

	protected string GetLayoutsPageUrl(string path, bool abs)
	{
		SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
		string text = SPUrlUtility.CombineUrl("/", SPUtility.GetLayoutsFolder(val.Site));
		string text2 = SPUrlUtility.CombineUrl(text, path);
		if (abs)
		{
			return SPUrlUtility.CombineUrl(Web.Url, text2);
		}
		return text2;
	}

	private void ValidateUrl(string url)
	{
		string text = SPEncode.UrlEncode(url);
		if (!Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out var result))
		{
			ULS.SendTraceTag(4985616u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Lightbox: Specified URL is not valid [URL:{0}]", new object[1] { text });
			SPUtility.TransferToErrorPage(string.Empty);
		}
		if (result.IsAbsoluteUri && !new Uri(Web.Url).IsBaseOf(result))
		{
			ULS.SendTraceTag(5251930u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Lightbox: Specified URL is external to the web [URL:{0}]", new object[1] { text });
			SPUtility.TransferToErrorPage(string.Empty);
		}
	}

	private void RedirectToFile()
	{
		SPUtility.Redirect(FileUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private void EnsureLightboxEnabled()
	{
		if (!IsLightboxEnabled)
		{
			ULS.SendTraceTag(4985617u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Lightbox: The Lightbox experiment is not enabled. Redirecting to source file. [URL:{0}]", new object[1] { File.Url });
			RedirectToFile();
		}
	}

	private void TrackView()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(1);
		dictionary.Add("FileExtension", FileExtension);
		Dictionary<string, object> dictionary2 = dictionary;
		SPUserEngagement.WriteLog("OpenLightbox", dictionary2);
	}

	private void Handle404()
	{
		((Page)this).Response.StatusCode = 404;
		((Page)this).Response.Clear();
		((Page)this).Response.Flush();
		((Page)this).Response.End();
	}

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(540913987u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Lightbox: Specified endpoint has been deprecated");
		Handle404();
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "url");
		ValidateUrl(value);
		Open(value);
		EnsureLightboxEnabled();
		TrackView();
	}

	private void RegisterResources()
	{
		CssRegistration.Register("corev15.css", false);
		ScriptLink.Register((Page)(object)this, "init.js", false, false);
		ScriptLink.RegisterOnDemand((Page)(object)this, "SP.Core.js", false);
		ScriptLink.RegisterOnDemand((Page)(object)this, "SP.js", false);
		ScriptLink.RegisterOnDemand((Page)(object)this, "sharing.js", false);
		ScriptLink.RegisterOnDemand((Page)(object)this, "lightbox.js", false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		RegisterResources();
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnUnload(EventArgs e)
	{
		File = null;
		Item = null;
		List = null;
		((Control)this).OnUnload(e);
	}
}
