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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FBE RID: 12222
	[Obsolete("Functionality has been superceded by the WebPartAdder class.")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class WebPartQuickAdd : WebControl, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x17009833 RID: 38963
		// (get) Token: 0x0601D960 RID: 121184 RVA: 0x00A31560 File Offset: 0x00A2F760
		// (set) Token: 0x0601D961 RID: 121185 RVA: 0x00A315D4 File Offset: 0x00A2F7D4
		public string GroupNames
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (string text in this.Groups)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					flag = false;
					stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
				}
				return stringBuilder.ToString();
			}
			set
			{
				this.Groups.Clear();
				if (value != null)
				{
					foreach (string text in value.Split(new char[] { ',' }))
					{
						this.Groups.Add(SPHttpUtility.HtmlDecode(text));
					}
				}
			}
		}

		// Token: 0x17009834 RID: 38964
		// (get) Token: 0x0601D962 RID: 121186 RVA: 0x00A31626 File Offset: 0x00A2F826
		private Collection<string> Groups
		{
			get
			{
				if (this.quickAddGroups == null)
				{
					this.quickAddGroups = new Collection<string>();
				}
				return this.quickAddGroups;
			}
		}

		// Token: 0x17009835 RID: 38965
		// (get) Token: 0x0601D963 RID: 121187 RVA: 0x00A31641 File Offset: 0x00A2F841
		// (set) Token: 0x0601D964 RID: 121188 RVA: 0x00A31649 File Offset: 0x00A2F849
		public bool ShowListsAndLibraries
		{
			get
			{
				return this.showListsAndLibraries;
			}
			set
			{
				this.showListsAndLibraries = value;
			}
		}

		// Token: 0x17009836 RID: 38966
		// (get) Token: 0x0601D965 RID: 121189 RVA: 0x00A31652 File Offset: 0x00A2F852
		// (set) Token: 0x0601D966 RID: 121190 RVA: 0x00A31672 File Offset: 0x00A2F872
		public string ButtonText
		{
			get
			{
				if (!string.IsNullOrEmpty(this.buttonText))
				{
					return this.buttonText;
				}
				return WebPartPageResource.GetString("WebPartQuickAdd_AddANewWebPart");
			}
			set
			{
				this.buttonText = value;
			}
		}

		// Token: 0x17009837 RID: 38967
		// (get) Token: 0x0601D967 RID: 121191 RVA: 0x00A3167B File Offset: 0x00A2F87B
		private SPWebPartManager SpWebPartManager
		{
			get
			{
				return WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			}
		}

		// Token: 0x0601D968 RID: 121192 RVA: 0x00A31690 File Offset: 0x00A2F890
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderControl(HtmlTextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			string text = null;
			if (current != null && current.CommandUIVisible)
			{
				text = "ms-SPButton ms-WPAddButton s4-die";
			}
			if (this.SpWebPartManager.PersonalizationMode && !this.SpWebPartManager.Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts))
			{
				return;
			}
			this.EnsureChildControls();
			List<string> list = new List<string>();
			foreach (string text2 in this.Groups)
			{
				list.Add(text2);
			}
			string dialogScriptReferenceForHtmlAttribute = this.getDialogScriptReferenceForHtmlAttribute(this.ParentZone.DisplayTitle, SPContext.Current.Web, this.Page, list, this.showListsAndLibraries, "QuickAddDialogCallback" + this.UniqueID);
			string text3 = string.Format(CultureInfo.CurrentCulture, WebPartPageResource.GetString("WebPartQuickAdd_AddANewWebPartAltTextFormat"), new object[] { this.ButtonText });
			output.AddAttribute(HtmlTextWriterAttribute.Onclick, dialogScriptReferenceForHtmlAttribute, false);
			output.AddAttribute("onmouseover", "this.className='ms-SPButton ms-WPAddButton ms-WPAddButtonHover';");
			output.AddAttribute("onmouseout", "this.className='ms-SPButton ms-WPAddButton';");
			if (string.IsNullOrEmpty(text))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPButton ms-WPAddButton");
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, text);
			}
			output.AddAttribute(HtmlTextWriterAttribute.Title, text3);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, this.Width.ToString());
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, text3);
			output.AddAttribute(HtmlTextWriterAttribute.Onclick, dialogScriptReferenceForHtmlAttribute + ";event.cancelBubble=true;", false);
			output.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, "none");
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.RenderBeginTag(HtmlTextWriterTag.Nobr);
			output.AddAttribute(HtmlTextWriterAttribute.Align, "middle");
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, text3);
			output.AddAttribute(HtmlTextWriterAttribute.Src, Utility.MakeLayoutsRootServerRelative("images/wpqaicon.gif"), false);
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.Write("&nbsp;");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(this.ButtonText));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x17009838 RID: 38968
		// (get) Token: 0x0601D969 RID: 121193 RVA: 0x00A3191C File Offset: 0x00A2FB1C
		public WebPartZone ParentZone
		{
			get
			{
				return this.Parent as WebPartZone;
			}
		}

		// Token: 0x0601D96A RID: 121194 RVA: 0x00A31929 File Offset: 0x00A2FB29
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.Page.PreRenderComplete += this.Page_PreRenderComplete;
		}

		// Token: 0x0601D96B RID: 121195 RVA: 0x00A31944 File Offset: 0x00A2FB44
		private void Page_PreRenderComplete(object sender, EventArgs e)
		{
			if (this.Visible)
			{
				SPPageContentManager.RegisterHiddenField(this.Page, "__spPickerHasReturnValue", "");
				SPPageContentManager.RegisterHiddenField(this.Page, "__spPickerReturnValueHolder", "");
				if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(WebPartQuickAdd), "CallBackScript"))
				{
					string text = "\r\nfunction QuickAddDialogCallback(uniqueId,result)\r\n{\r\n    if(result == null)\r\n    {\r\n        return;\r\n    }\r\n    if(result == 'OpenToolPane')\r\n    {\r\n        MSOTlPn_ShowToolPane2('Catalog');\r\n    }    \r\n    else\r\n    {\r\n        __doPostBack(uniqueId,result);\r\n    }\r\n}\n";
					SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "CallBackScript", text);
				}
				string text2 = string.Concat(new string[] { "function QuickAddDialogCallback", this.UniqueID, "(result) { QuickAddDialogCallback('", this.UniqueID, "',result); }\n" });
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(WebPartQuickAdd), "CallBackScript_" + this.UniqueID, text2);
			}
		}

		// Token: 0x0601D96C RID: 121196 RVA: 0x00A31A20 File Offset: 0x00A2FC20
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			try
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				string[] array = eventArgument.Split(new char[] { ',' });
				SPWeb web = SPContext.Current.Web;
				SPWeb rootWeb = SPContext.Current.Site.RootWeb;
				string text = "";
				for (int i = array.Length - 1; i >= 0; i--)
				{
					string text2 = SPHttpUtility.UrlKeyValueDecode(array[i]);
					string[] array2 = text2.Split(new char[] { ';' });
					try
					{
						WebPart webPart;
						if (text2.StartsWith("lvwpguid:"))
						{
							Guid guid = new Guid(SPHttpUtility.UrlKeyValueDecode(array2[0].Substring("lvwpguid:".Length)));
							SPList splist = web.Lists[guid];
							webPart = SearchSTS.CreateWebPartFromList(splist, web);
						}
						else if (text2.StartsWith("virtualserverwp:"))
						{
							string text3 = SPHttpUtility.UrlKeyValueDecode(array2[0].Substring("virtualserverwp:".Length));
							webPart = WebPartQuickAdd.ImportVirtualServerWebPart(text3, spwebPartManager, web);
						}
						else
						{
							Guid id = rootWeb.ID;
							string fileAsString = rootWeb.GetFileAsString(SPHttpUtility.UrlKeyValueDecode(array2[0]));
							using (StringReader stringReader = new StringReader(fileAsString))
							{
								WebPartImporter webPartImporter = WebPartImporter.Import(spwebPartManager, new XmlTextReader(stringReader)
								{
									DtdProcessing = DtdProcessing.Prohibit
								}, true, web);
								webPart = webPartImporter.ImportedWebPart;
							}
						}
						SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart, this.ParentZone.ID, 0);
						spwebPartManager.AddWebPartInternal(spsupersetWebPart);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943287157U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to add webpart {0}.  Exception {1}", new object[]
						{
							array[i],
							ex.ToString()
						}) });
						if (ex is NullReferenceException || ex is SEHException)
						{
							throw;
						}
						if (!string.IsNullOrEmpty(text))
						{
							text += "\\n";
						}
						string text4 = string.Empty;
						if (ex is WebPartPageUserException || ex is SPException || ex is FileLoadException)
						{
							text4 = ex.Message;
						}
						else if (ex is FileNotFoundException)
						{
							text4 = WebPartPageResource.GetString("WebpartGoneInGallery");
						}
						else
						{
							text4 = WebPartPageResource.GetString("GenericErrorText");
						}
						text += SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueDecode(array2[1]));
						text += ": ";
						text += SPHttpUtility.EcmaScriptStringLiteralEncode(text4);
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					text = WebPartPageResource.GetString("WebPartAdderError") + "\\n\\n" + text;
					SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), "WebPartAdderError script", "alert('" + text + "');");
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(943287158U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to add webparts.  Exception {0}", new object[] { ex2.ToString() }) });
				if (ex2 is NullReferenceException || ex2 is SEHException)
				{
					throw;
				}
			}
		}

		// Token: 0x0601D96D RID: 121197 RVA: 0x00A31DAC File Offset: 0x00A2FFAC
		internal static WebPart ImportVirtualServerWebPart(string filePath, SPWebPartManager manager, SPWeb currentWeb)
		{
			return WebPartQuickAdd.ImportVirtualServerWebPart(filePath, manager, currentWeb, null);
		}

		// Token: 0x0601D96E RID: 121198 RVA: 0x00A31DB8 File Offset: 0x00A2FFB8
		internal static WebPart ImportVirtualServerWebPart(string filePath, SPWebPartManager manager, SPWeb currentWeb, StringBuilder sbWebPartXml)
		{
			StreamReader streamReader = null;
			SecurityContext securityContext = SecurityContext.RevertToSelf();
			bool flag = false;
			WebPart importedWebPart;
			try
			{
				if (sbWebPartXml != null)
				{
					sbWebPartXml.Append(File.ReadAllText(filePath));
				}
				streamReader = new StreamReader(filePath, true);
				WebPartImporter webPartImporter = WebPartImporter.Import(manager, new XmlTextReader(streamReader)
				{
					DtdProcessing = DtdProcessing.Prohibit
				}, true, currentWeb);
				importedWebPart = webPartImporter.ImportedWebPart;
			}
			catch (FileNotFoundException)
			{
				WebPartQuickAdd.DisposeSecurityContext(securityContext, ref flag);
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebpartGoneInGallery"));
			}
			catch (Exception)
			{
				WebPartQuickAdd.DisposeSecurityContext(securityContext, ref flag);
				throw;
			}
			finally
			{
				WebPartQuickAdd.DisposeSecurityContext(securityContext, ref flag);
				if (streamReader != null)
				{
					streamReader.Close();
				}
			}
			return importedWebPart;
		}

		// Token: 0x0601D96F RID: 121199 RVA: 0x00A31E70 File Offset: 0x00A30070
		private static void DisposeSecurityContext(SecurityContext secCon, ref bool isSecurityContextDisposed)
		{
			if (secCon != null && !isSecurityContextDisposed)
			{
				isSecurityContextDisposed = true;
				secCon.Dispose();
			}
		}

		// Token: 0x0601D970 RID: 121200 RVA: 0x00A31E84 File Offset: 0x00A30084
		private string getDialogScriptReferenceForHtmlAttribute(string zoneDisplayName, SPWeb web, Page page, ICollection<string> quickAddGroups, bool showListsAndLibraries, string callbackName)
		{
			int count = this.SpWebPartManager.WebParts.Count;
			if (count >= Utility.ConfigSettings.MaxZoneParts)
			{
				return string.Format(CultureInfo.CurrentCulture, "alert('{0}')", new object[] { WebPartPageResource.GetString("WebPartQuickAdd_MaxWebPartsExceededMsg") });
			}
			string text = "resizable: yes; status: no; scroll: no; help: no;dialogWidth : 700px; dialogHeight : 700px;";
			if (!this.IsIE55Plus())
			{
				text = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width=700px,height=700px";
			}
			return string.Format(CultureInfo.InvariantCulture, "MSOLayout_ShowQuickAddDialog('{0}','{1}','{2}',{3},{4},{5},{6},'{7}','{8}','{9}');", new object[]
			{
				web.Site.ID,
				web.ID,
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(this.GroupNames)),
				showListsAndLibraries ? "true" : "false",
				count,
				Utility.ConfigSettings.MaxZoneParts,
				callbackName,
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(zoneDisplayName)),
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("webpartgallerypickerpage.aspx"), true)),
				text
			});
		}

		// Token: 0x0601D971 RID: 121201 RVA: 0x00A31F88 File Offset: 0x00A30188
		internal bool IsIE55Plus()
		{
			if (this.Context != null)
			{
				if (this.Context.Request == null)
				{
					return true;
				}
				HttpBrowserCapabilities browser = this.Context.Request.Browser;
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

		// Token: 0x04018BF2 RID: 101362
		internal const string ListViewWebPartGuidToken = "lvwpguid:";

		// Token: 0x04018BF3 RID: 101363
		internal const string VirtualServerWebPartToken = "virtualserverwp:";

		// Token: 0x04018BF4 RID: 101364
		private bool showListsAndLibraries = true;

		// Token: 0x04018BF5 RID: 101365
		private string buttonText;

		// Token: 0x04018BF6 RID: 101366
		private Collection<string> quickAddGroups;
	}
}
