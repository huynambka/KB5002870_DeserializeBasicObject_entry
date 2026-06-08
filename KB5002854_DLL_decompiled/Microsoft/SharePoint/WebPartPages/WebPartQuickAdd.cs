using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[Obsolete("Functionality has been superceded by the WebPartAdder class.")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class WebPartQuickAdd : WebControl, IPostBackEventHandler, INamingContainer
{
	internal const string ListViewWebPartGuidToken = "lvwpguid:";

	internal const string VirtualServerWebPartToken = "virtualserverwp:";

	private bool showListsAndLibraries = true;

	private string buttonText;

	private Collection<string> quickAddGroups;

	public string GroupNames
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (string group in Groups)
			{
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				flag = false;
				stringBuilder.Append(SPHttpUtility.HtmlEncode(group));
			}
			return stringBuilder.ToString();
		}
		set
		{
			Groups.Clear();
			if (value != null)
			{
				string[] array = value.Split(',');
				foreach (string valueToDecode in array)
				{
					Groups.Add(SPHttpUtility.HtmlDecode(valueToDecode));
				}
			}
		}
	}

	private Collection<string> Groups
	{
		get
		{
			if (quickAddGroups == null)
			{
				quickAddGroups = new Collection<string>();
			}
			return quickAddGroups;
		}
	}

	public bool ShowListsAndLibraries
	{
		get
		{
			return showListsAndLibraries;
		}
		set
		{
			showListsAndLibraries = value;
		}
	}

	public string ButtonText
	{
		get
		{
			if (!string.IsNullOrEmpty(buttonText))
			{
				return buttonText;
			}
			return WebPartPageResource.GetString("WebPartQuickAdd_AddANewWebPart");
		}
		set
		{
			buttonText = value;
		}
	}

	private SPWebPartManager SpWebPartManager => WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;

	public WebPartZone ParentZone => Parent as WebPartZone;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderControl(HtmlTextWriter output)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		string value = null;
		if (current != null && current.CommandUIVisible)
		{
			value = "ms-SPButton ms-WPAddButton s4-die";
		}
		if (SpWebPartManager.PersonalizationMode && !SpWebPartManager.Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts))
		{
			return;
		}
		EnsureChildControls();
		List<string> list = new List<string>();
		foreach (string group in Groups)
		{
			list.Add(group);
		}
		string dialogScriptReferenceForHtmlAttribute = getDialogScriptReferenceForHtmlAttribute(ParentZone.DisplayTitle, SPContext.Current.Web, Page, list, showListsAndLibraries, "QuickAddDialogCallback" + UniqueID);
		string value2 = string.Format(CultureInfo.CurrentCulture, WebPartPageResource.GetString("WebPartQuickAdd_AddANewWebPartAltTextFormat"), new object[1] { ButtonText });
		output.AddAttribute(HtmlTextWriterAttribute.Onclick, dialogScriptReferenceForHtmlAttribute, fEncode: false);
		output.AddAttribute("onmouseover", "this.className='ms-SPButton ms-WPAddButton ms-WPAddButtonHover';");
		output.AddAttribute("onmouseout", "this.className='ms-SPButton ms-WPAddButton';");
		if (string.IsNullOrEmpty(value))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPButton ms-WPAddButton");
		}
		else
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, value);
		}
		output.AddAttribute(HtmlTextWriterAttribute.Title, value2);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString());
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, value2);
		output.AddAttribute(HtmlTextWriterAttribute.Onclick, dialogScriptReferenceForHtmlAttribute + ";event.cancelBubble=true;", fEncode: false);
		output.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, "none");
		output.RenderBeginTag(HtmlTextWriterTag.A);
		output.RenderBeginTag(HtmlTextWriterTag.Nobr);
		output.AddAttribute(HtmlTextWriterAttribute.Align, "middle");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Alt, value2);
		output.AddAttribute(HtmlTextWriterAttribute.Src, Utility.MakeLayoutsRootServerRelative("images/wpqaicon.gif"), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Img);
		output.RenderEndTag();
		output.Write("&nbsp;");
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.Write(SPHttpUtility.HtmlEncode(ButtonText));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		Page.PreRenderComplete += Page_PreRenderComplete;
	}

	private void Page_PreRenderComplete(object sender, EventArgs e)
	{
		if (Visible)
		{
			SPPageContentManager.RegisterHiddenField(Page, "__spPickerHasReturnValue", "");
			SPPageContentManager.RegisterHiddenField(Page, "__spPickerReturnValueHolder", "");
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(WebPartQuickAdd), "CallBackScript"))
			{
				string script = "\r\nfunction QuickAddDialogCallback(uniqueId,result)\r\n{\r\n    if(result == null)\r\n    {\r\n        return;\r\n    }\r\n    if(result == 'OpenToolPane')\r\n    {\r\n        MSOTlPn_ShowToolPane2('Catalog');\r\n    }    \r\n    else\r\n    {\r\n        __doPostBack(uniqueId,result);\r\n    }\r\n}\n";
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CallBackScript", script);
			}
			string script2 = "function QuickAddDialogCallback" + UniqueID + "(result) { QuickAddDialogCallback('" + UniqueID + "',result); }\n";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(WebPartQuickAdd), "CallBackScript_" + UniqueID, script2);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		try
		{
			SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
			string[] array = eventArgument.Split(',');
			SPWeb web = SPContext.Current.Web;
			SPWeb rootWeb = SPContext.Current.Site.RootWeb;
			string text = "";
			for (int num = array.Length - 1; num >= 0; num--)
			{
				string text2 = SPHttpUtility.UrlKeyValueDecode(array[num]);
				string[] array2 = text2.Split(';');
				try
				{
					System.Web.UI.WebControls.WebParts.WebPart webPart;
					if (text2.StartsWith("lvwpguid:"))
					{
						Guid uniqueID = new Guid(SPHttpUtility.UrlKeyValueDecode(array2[0].Substring("lvwpguid:".Length)));
						SPList list = web.Lists[uniqueID];
						webPart = SearchSTS.CreateWebPartFromList(list, web);
					}
					else if (text2.StartsWith("virtualserverwp:"))
					{
						string filePath = SPHttpUtility.UrlKeyValueDecode(array2[0].Substring("virtualserverwp:".Length));
						webPart = ImportVirtualServerWebPart(filePath, sPWebPartManager, web);
					}
					else
					{
						_ = rootWeb.ID;
						string fileAsString = rootWeb.GetFileAsString(SPHttpUtility.UrlKeyValueDecode(array2[0]));
						using StringReader input = new StringReader(fileAsString);
						XmlTextReader xmlTextReader = new XmlTextReader(input);
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						WebPartImporter webPartImporter = WebPartImporter.Import(sPWebPartManager, xmlTextReader, clearConnections: true, web);
						webPart = webPartImporter.ImportedWebPart;
					}
					SPSupersetWebPart superset = new SPSupersetWebPart(webPart, ParentZone.ID, 0);
					sPWebPartManager.AddWebPartInternal(superset);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943287157u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to add webpart {0}.  Exception {1}", new object[2]
					{
						array[num],
						ex.ToString()
					}));
					if (ex is NullReferenceException || ex is SEHException)
					{
						throw;
					}
					if (!string.IsNullOrEmpty(text))
					{
						text += "\\n";
					}
					string empty = string.Empty;
					empty = ((ex is WebPartPageUserException || ex is SPException || ex is FileLoadException) ? ex.Message : ((!(ex is FileNotFoundException)) ? WebPartPageResource.GetString("GenericErrorText") : WebPartPageResource.GetString("WebpartGoneInGallery")));
					text += SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueDecode(array2[1]));
					text += ": ";
					text += SPHttpUtility.EcmaScriptStringLiteralEncode(empty);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = WebPartPageResource.GetString("WebPartAdderError") + "\\n\\n" + text;
				SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), "WebPartAdderError script", "alert('" + text + "');");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(943287158u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to add webparts.  Exception {0}", new object[1] { ex2.ToString() }));
			if (ex2 is NullReferenceException || ex2 is SEHException)
			{
				throw;
			}
		}
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart ImportVirtualServerWebPart(string filePath, SPWebPartManager manager, SPWeb currentWeb)
	{
		return ImportVirtualServerWebPart(filePath, manager, currentWeb, null);
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart ImportVirtualServerWebPart(string filePath, SPWebPartManager manager, SPWeb currentWeb, StringBuilder sbWebPartXml)
	{
		StreamReader streamReader = null;
		WebPartImporter webPartImporter = null;
		SecurityContext secCon = SecurityContext.RevertToSelf();
		bool isSecurityContextDisposed = false;
		try
		{
			sbWebPartXml?.Append(File.ReadAllText(filePath));
			streamReader = new StreamReader(filePath, detectEncodingFromByteOrderMarks: true);
			XmlTextReader xmlTextReader = new XmlTextReader(streamReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			webPartImporter = WebPartImporter.Import(manager, xmlTextReader, clearConnections: true, currentWeb);
			return webPartImporter.ImportedWebPart;
		}
		catch (FileNotFoundException)
		{
			DisposeSecurityContext(secCon, ref isSecurityContextDisposed);
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebpartGoneInGallery"));
		}
		catch (Exception)
		{
			DisposeSecurityContext(secCon, ref isSecurityContextDisposed);
			throw;
		}
		finally
		{
			DisposeSecurityContext(secCon, ref isSecurityContextDisposed);
			streamReader?.Close();
		}
	}

	private static void DisposeSecurityContext(SecurityContext secCon, ref bool isSecurityContextDisposed)
	{
		if (secCon != null && !isSecurityContextDisposed)
		{
			isSecurityContextDisposed = true;
			secCon.Dispose();
		}
	}

	private string getDialogScriptReferenceForHtmlAttribute(string zoneDisplayName, SPWeb web, Page page, ICollection<string> quickAddGroups, bool showListsAndLibraries, string callbackName)
	{
		int count = SpWebPartManager.WebParts.Count;
		if (count >= Utility.ConfigSettings.MaxZoneParts)
		{
			return string.Format(CultureInfo.CurrentCulture, "alert('{0}')", new object[1] { WebPartPageResource.GetString("WebPartQuickAdd_MaxWebPartsExceededMsg") });
		}
		string text = "resizable: yes; status: no; scroll: no; help: no;dialogWidth : 700px; dialogHeight : 700px;";
		if (!IsIE55Plus())
		{
			text = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width=700px,height=700px";
		}
		return string.Format(CultureInfo.InvariantCulture, "MSOLayout_ShowQuickAddDialog('{0}','{1}','{2}',{3},{4},{5},{6},'{7}','{8}','{9}');", web.Site.ID, web.ID, SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(GroupNames)), showListsAndLibraries ? "true" : "false", count, Utility.ConfigSettings.MaxZoneParts, callbackName, SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(zoneDisplayName)), SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("webpartgallerypickerpage.aspx"), allowHashParameter: true)), text);
	}

	internal bool IsIE55Plus()
	{
		if (Context != null)
		{
			if (Context.Request == null)
			{
				return true;
			}
			HttpBrowserCapabilities browser = Context.Request.Browser;
			if (browser == null)
			{
				return true;
			}
			if (browser.Type.IndexOf("IE") >= 0 && browser.Win32 && (browser.MajorVersion >= 6 || (browser.MajorVersion >= 5 && browser.MinorVersion >= 0.5)))
			{
				return true;
			}
		}
		return false;
	}
}
