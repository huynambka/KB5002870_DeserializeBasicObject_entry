using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class GoToLocationUrl : WebControl, INamingContainer, IPostBackEventHandler, ICompositeInputControl
{
	public delegate void GoToEventHandler(object sender, SMGoToEventArgs e);

	private ObjectSerializer currentObject;

	private static readonly object EventGoTo = new object();

	private string originalLocationUrl;

	protected InputFormTextBox assetLocationUrlTextBox;

	protected HyperLink linkForGoButton;

	internal ObjectSerializer CurrentObject
	{
		get
		{
			if (currentObject == null && !string.IsNullOrEmpty(LocationUrl))
			{
				currentObject = GetObjectFromUrl(LocationUrl);
			}
			return currentObject;
		}
	}

	public string LocationUrl
	{
		get
		{
			EnsureChildControls();
			return ((TextBox)(object)assetLocationUrlTextBox).Text;
		}
		set
		{
			EnsureChildControls();
			currentObject = null;
			((TextBox)(object)assetLocationUrlTextBox).Text = value;
		}
	}

	internal string OriginalRequestLocationUrl
	{
		get
		{
			if (string.IsNullOrEmpty(originalLocationUrl))
			{
				originalLocationUrl = LocationUrl;
			}
			return originalLocationUrl;
		}
	}

	public string CssTextBox
	{
		get
		{
			EnsureChildControls();
			return ((WebControl)(object)assetLocationUrlTextBox).CssClass;
		}
		set
		{
			EnsureChildControls();
			((WebControl)(object)assetLocationUrlTextBox).CssClass = value;
		}
	}

	public Control PrimaryInputControl
	{
		get
		{
			EnsureChildControls();
			return (Control)(object)assetLocationUrlTextBox;
		}
	}

	internal static string[] ValidInitialStringsForUrls => new string[14]
	{
		"http://", "https://", "file://", "file:\\\\", "ftp://", "mailto:", "msn:", "news:", "nntp:", "pnm://",
		"mms://", "outlook:", "#", "/"
	};

	public event GoToEventHandler GoTo
	{
		add
		{
			base.Events.AddHandler(EventGoTo, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventGoTo, value);
		}
	}

	internal void SetCurrentObject(ObjectSerializer newCurrentObject)
	{
		if (newCurrentObject != null)
		{
			string navLink = SmtUrlGenerator.GetNavLink(newCurrentObject);
			originalLocationUrl = LocationUrl;
			LocationUrl = navLink;
			ULS.SendTraceTag(913274742u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GoToLocationUrl.SetCurrentObject: Setting current object for LocationUrl to: {0} [{1}]", newCurrentObject.Id, navLink);
			currentObject = newCurrentObject;
		}
	}

	private void raiseGoTo(SMGoToEventArgs e)
	{
		((GoToEventHandler)base.Events[EventGoTo])?.Invoke(this, e);
	}

	protected override void CreateChildControls()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		assetLocationUrlTextBox = new InputFormTextBox();
		((Control)(object)assetLocationUrlTextBox).ID = "LocationUrl";
		((WebControl)(object)assetLocationUrlTextBox).CssClass = "ms-input";
		((WebControl)(object)assetLocationUrlTextBox).Attributes["dir"] = "ltr";
		((TextBox)(object)assetLocationUrlTextBox).Columns = 65;
		((WebControl)(object)assetLocationUrlTextBox).ToolTip = string.Empty;
		((WebControl)(object)assetLocationUrlTextBox).AccessKey = Resources.GetString("AssetPickerGotoLocationTextBoxAccessKey");
		Controls.Add((Control)(object)assetLocationUrlTextBox);
		linkForGoButton = new HyperLink();
		Image image = new Image();
		image.AlternateText = Resources.GetString("AssetPikcerGotoLocationButtonTooltip");
		if (string.Compare(SPResource.GetString("DirectionDirValue", new object[0]), "rtl", StringComparison.OrdinalIgnoreCase) == 0)
		{
			image.ImageUrl = ((SPUtility.ContextCompatibilityLevel < 15) ? "/_layouts/images/icongo01RTL.gif" : SPUrlUtility.CombineUrl(CommonUtilities.EnsureUrlStartsWithSlash(SPUtility.ContextLayoutsFolder), "images/apgotoRTL.png"));
		}
		else
		{
			image.ImageUrl = ((SPUtility.ContextCompatibilityLevel < 15) ? "/_layouts/images/icongo01.gif" : SPUrlUtility.CombineUrl(CommonUtilities.EnsureUrlStartsWithSlash(SPUtility.ContextLayoutsFolder), "images/apgoto.png"));
		}
		image.ImageAlign = ImageAlign.AbsMiddle;
		image.Style.Add(HtmlTextWriterStyle.MarginLeft, "5px");
		Controls.Add(linkForGoButton);
		linkForGoButton.Controls.Add(image);
		base.CreateChildControls();
	}

	private string PostBackEventForGoToAction()
	{
		string format = "APD_GoToUrlHook('{0}'); ";
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(Page.ClientScript.GetPostBackEventReference(this, "GoToUrl")) });
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CssRegistration.Register("Themable/portal.css");
		EnsureChildControls();
		((WebControl)(object)assetLocationUrlTextBox).Attributes["onkeydown"] = "if(event.keyCode == 13) { " + PostBackEventForGoToAction() + "; }";
		linkForGoButton.NavigateUrl = string.Format(CultureInfo.InvariantCulture, "javascript:{0}", new object[1] { PostBackEventForGoToAction() });
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		ULS.SendTraceTag(895759154u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GoToLocationUrl.RaisePostBackEvent start with event arg: '{0}'", eventArgument);
		SetCurrentObject(GetObjectFromUrl(((TextBox)(object)assetLocationUrlTextBox).Text));
		if (currentObject != null)
		{
			SMGoToEventArgs e = new SMGoToEventArgs(CurrentObject.Id);
			e.TargetUrl = ((TextBox)(object)assetLocationUrlTextBox).Text;
			raiseGoTo(e);
			ULS.SendTraceTag(913274743u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GoToLocationUrl.RaisePostBackEvent GoTo '{0}' for object '{1}'", e.TargetUrl, CurrentObject.Id);
		}
		else
		{
			ULS.SendTraceTag(913274744u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GoToLocationUrl.RaisePostBackEvent could not go to an object for the URL in the AssetPicker: {0}", ((TextBox)(object)assetLocationUrlTextBox).Text);
			SMGoToEventArgs e2 = new SMGoToEventArgs(string.Empty);
			e2.TargetUrl = ((TextBox)(object)assetLocationUrlTextBox).Text;
			raiseGoTo(e2);
		}
		ULS.SendTraceTag(895759155u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GoToLocationUrl.RaisePostBackEvent finished");
	}

	internal static bool IsInternalUrlFragment(string urlToTest)
	{
		if (!string.IsNullOrEmpty(urlToTest))
		{
			return urlToTest.StartsWith("#", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsUrlProtocolOnly(string urlToTest)
	{
		if (string.IsNullOrEmpty(urlToTest) || string.IsNullOrEmpty(urlToTest.Trim()))
		{
			return false;
		}
		string[] validInitialStringsForUrls = ValidInitialStringsForUrls;
		foreach (string strB in validInitialStringsForUrls)
		{
			if (string.Compare(urlToTest.Trim(), strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static ObjectSerializer GetObjectFromUrl(string inputUrl)
	{
		//IL_0161: Expected O, but got Unknown
		//IL_0520: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Invalid comparison between Unknown and I4
		string text = inputUrl;
		if (!string.IsNullOrEmpty(inputUrl))
		{
			text = inputUrl.Trim();
		}
		if (!CommonUtilities.IsLinkUrlValid(text) || IsInternalUrlFragment(text))
		{
			return null;
		}
		SPSite val = null;
		SPWeb val2 = null;
		SPList val3 = null;
		SPFolder val4 = null;
		ObjectSerializer result = null;
		bool flag = false;
		string text2 = string.Empty;
		Uri uri = null;
		try
		{
			try
			{
				Uri currentUri = CommonUtilities.CurrentUri;
				uri = new Uri(currentUri, text);
				text2 = uri.AbsoluteUri;
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(913274745u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Could not get a full URI from the input Asset URL: [{0}]\n{1}", text, ex.ToString());
			}
			if (null == uri || string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(913274746u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Could not get a full URI from the input Asset URL: {0}", text);
				return null;
			}
			try
			{
				Guid guid;
				try
				{
					SPSite val5 = new SPSite(text2);
					try
					{
						guid = val5.ID;
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
				catch (FileNotFoundException)
				{
					guid = Guid.Empty;
				}
				val = SPContext.Current.Site;
				if (val != null && val.ID == guid)
				{
					SPSecurity.CatchAccessDeniedException = false;
					val2 = val.OpenWeb();
				}
				else
				{
					val = null;
					val2 = null;
				}
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(913274929u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "URL may be external to SharePoint.  Could not get an SPSite from the input Asset URL: [{0}]\n{1}", text2, ex3.ToString());
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				ULS.SendTraceTag(913274930u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Could not get an SPWeb from the input Asset URL: [{0}]\n{1}", text2, ((object)ex5).ToString());
			}
			if (val2 == null || val == null)
			{
				return null;
			}
			try
			{
				val3 = val2.GetList(text2);
			}
			catch (FileNotFoundException ex6)
			{
				ULS.SendTraceTag(913274931u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Input Asset URL does not represent a list: [{0}]\n{1}", text2, ex6.ToString());
			}
			try
			{
				object fileOrFolderObject = val2.GetFileOrFolderObject(text2);
				SPFolder val6 = (SPFolder)((fileOrFolderObject is SPFolder) ? fileOrFolderObject : null);
				SPFile val7 = (SPFile)((fileOrFolderObject is SPFile) ? fileOrFolderObject : null);
				if (val7 != null)
				{
					val6 = val7.ParentFolder;
				}
				if (val6 != null && val3 != null && val6.Exists && (int)val3.BaseTemplate != 108 && string.Compare(val6.Name, "Forms", StringComparison.OrdinalIgnoreCase) != 0)
				{
					val3.Lists.IncludeRootFolder = true;
					SPFolder rootFolder = val3.RootFolder;
					if (rootFolder != null && rootFolder.Exists && rootFolder.UniqueId != val6.UniqueId)
					{
						val4 = val6;
					}
				}
			}
			catch (FileNotFoundException ex7)
			{
				ULS.SendTraceTag(913274932u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Input Asset URL does not represent a doc lib, folder or doc lib item: [{0}]\n{1}", text2, ex7.ToString());
			}
			if (val2 != null && val2.Exists)
			{
				ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(val2);
				ULS.SendTraceTag(947415912u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Storing owning web[{0}] for the input asset URL: [{1}]", objectSerializer.ToString(), text);
			}
		}
		catch (UnauthorizedAccessException ex8)
		{
			ULS.SendTraceTag(913274933u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Access denied exception resolving input Asset URL: [{0}] FoundWeb=[{1}]\n{2}", text, flag, ex8.ToString());
		}
		catch (Exception ex9)
		{
			ULS.SendTraceTag(913274934u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unexpected error resolving input Asset URL: [{0}]\n{1}", text, ex9.ToString());
			if (ex9 == null)
			{
				throw;
			}
		}
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			if (val4 != null && val4.Exists)
			{
				result = ObjectSerializer.GetObjectSerializer(val4);
				ULS.SendTraceTag(913274936u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Retrieved SPFolder [{0}] for URL: [{1}]", val4.UniqueId, text);
			}
			else if (val3 != null)
			{
				result = ObjectSerializer.GetObjectSerializer(val3);
				ULS.SendTraceTag(913274937u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Retrieved SPList [{0}] for URL: [{1}]", val3.Title, text);
			}
			else if (val2 != null)
			{
				result = ObjectSerializer.GetObjectSerializer(val2);
				ULS.SendTraceTag(913274977u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Retrieved SPWeb [{0}]{1} for URL: [{2}]", val2.Title, val2.ID, text);
			}
		}
		catch (UnauthorizedAccessException ex10)
		{
			ULS.SendTraceTag(913274978u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Access denied exception resolving input Asset URL: [{0}]\n{1}", text, ex10.ToString());
		}
		catch (PathTooLongException ex11)
		{
			ULS.SendTraceTag(946304890u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The path was too long for the input Asset URL: [{0}]\n{1}", text, ex11.ToString());
		}
		catch (NullReferenceException ex12)
		{
			ULS.SendTraceTag(946305072u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The no valid object was retrieved for the input Asset URL: [{0}]\n{1}", text, ex12.ToString());
		}
		catch (ArgumentException ex13)
		{
			ULS.SendTraceTag(946305073u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The object retrieved for the input Asset URL is an invalid argument: [{0}]\n{1}", text, ex13.ToString());
		}
		catch (SPException ex14)
		{
			SPException ex15 = ex14;
			ULS.SendTraceTag(946305074u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "There was an unexpected SPException returning the object for the input asset URL: [{0}]\n{1}", text, ((object)ex15).ToString());
		}
		return result;
	}
}
