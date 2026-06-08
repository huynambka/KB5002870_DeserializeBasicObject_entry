using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EC2 RID: 11970
	[SupportsAttributeMarkup(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ScriptEditorWebPart : WebPart
	{
		// Token: 0x0601CF33 RID: 118579 RVA: 0x009E5B8C File Offset: 0x009E3D8C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public ScriptEditorWebPart()
		{
			if (this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("DefaultScriptEditorWebPartTitle");
			}
			if (this.Description.Length == 0)
			{
				this.Description = WebPartPageResource.GetString("DefaultScriptEditorWebPartDescription");
			}
		}

		// Token: 0x170095CE RID: 38350
		// (get) Token: 0x0601CF35 RID: 118581 RVA: 0x009E5BF6 File Offset: 0x009E3DF6
		// (set) Token: 0x0601CF34 RID: 118580 RVA: 0x009E5BE4 File Offset: 0x009E3DE4
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value ?? string.Empty;
			}
		}

		// Token: 0x0601CF36 RID: 118582 RVA: 0x009E5C00 File Offset: 0x009E3E00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.Controls.Add(this._renderRegion);
			base.OnLoad(e);
			if (this.Page != null && this.Page.IsPostBack && !SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
			}
			this.Context.Response.AddHeader("X-XSS-Protection", "0");
			SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
			string hiddenFieldName = this.GetHiddenFieldName();
			bool flag = spwebPartManager != null && spwebPartManager.IsAllowedToScript(this);
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, hiddenFieldName, SPRequestParameterSource.Form);
			if (value != null && this._content != value)
			{
				try
				{
					if (spwebPartManager != null && flag)
					{
						this._content = value;
						Guid storageKey = spwebPartManager.GetStorageKey(this);
						spwebPartManager.SaveChanges(storageKey);
					}
				}
				catch (Exception ex)
				{
					Label label = new Label();
					label.Text = ex.Message;
					this.Controls.Add(label);
					ULS.SendTraceTag(70936U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Exception thrown while saving the contents of the ScriptEditorWebPart. Details: {0}", new object[] { ex.ToString() });
				}
			}
			string text = string.Empty;
			if (this._content != null)
			{
				int num = Math.Min(this._content.Length, 500);
				text = this._content.Substring(0, num);
			}
			SPUserEngagement.WriteLog("ScriptEditorWebPartOnLoad", new Dictionary<string, object> { { "Content", text } });
			this._renderRegion.TagName = "DIV";
			this._renderRegion.Attributes["class"] = "ms-rte-embedcode ms-rte-embedwp";
			this._renderRegion.InnerHtml = this._content;
			if (this.ShowScriptEditable(spwebPartManager))
			{
				SPPageContentManager.RegisterHiddenField(this.Page, hiddenFieldName, this._content);
				ScriptLink.RegisterScriptAfterUI(this.Page, "SP.UI.Rte.js", false);
				ScriptLink.RegisterScriptAfterUI(this.Page, "SP.js", false);
				ScriptLink.RegisterScriptAfterUI(this.Page, "SP.Runtime.js", false);
				this._renderRegion.Attributes["InputField"] = hiddenFieldName;
				if (!flag)
				{
					this._renderRegion.Attributes["EditEnabled"] = "False";
				}
				string text2 = string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded( \r\n                                        function()\r\n                                        {{\r\n                                            RTE.EmbeddingMethods.moveBoxToEdit('{0}');\r\n                                        }}, \"{1}\");", new object[]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(this._renderRegion.ClientID),
					"SP.UI.Rte.js"
				});
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "edit" + this._renderRegion.ClientID, text2);
			}
		}

		// Token: 0x0601CF37 RID: 118583 RVA: 0x009E5EB8 File Offset: 0x009E40B8
		private bool InEditMode(SPWebPartManager manager)
		{
			if (manager == null || base.IsStandalone)
			{
				return false;
			}
			WebPartDisplayMode displayMode = manager.GetDisplayMode();
			return displayMode.AllowPageDesign;
		}

		// Token: 0x0601CF38 RID: 118584 RVA: 0x009E5EDF File Offset: 0x009E40DF
		private bool ShowScriptEditable(SPWebPartManager manager)
		{
			return SPContext.Current.Web.UIVersion > 4 && this.InEditMode(manager);
		}

		// Token: 0x0601CF39 RID: 118585 RVA: 0x009E5EFC File Offset: 0x009E40FC
		private string GetHiddenFieldName()
		{
			string text = this.ID.Substring(this.ID.Length - 36);
			return text.Replace('_', '-') + "scriptcontent";
		}

		// Token: 0x170095CF RID: 38351
		// (get) Token: 0x0601CF3A RID: 118586 RVA: 0x009E602C File Offset: 0x009E422C
		internal static string WebPartAdderId
		{
			get
			{
				bool flag = false;
				string scriptWebPartId2;
				try
				{
					object wpIdsLock;
					Monitor.Enter(wpIdsLock = ScriptEditorWebPart._wpIdsLock, ref flag);
					string scriptWebPartId;
					try
					{
						SPSite site = SPContext.Current.Site;
						if (!ScriptEditorWebPart.wpIds.TryGetValue(site.ID, out scriptWebPartId))
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								using (SPSite spsite = new SPSite(site.ID))
								{
									using (SPWeb rootWeb = spsite.RootWeb)
									{
										SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)rootWeb.GetCatalog(SPListTemplateType.WebPartCatalog);
										SPFile file = rootWeb.GetFile(SPResourcePath.Concat(spdocumentLibrary.RootFolder.ServerRelativePath, SPResourcePath.FromDecodedUrl("/msscripteditor.webpart")));
										if (file != null && file.Exists && file.Item != null)
										{
											scriptWebPartId = spdocumentLibrary.ID + "=" + file.Item.UniqueId;
										}
										else
										{
											ULS.SendTraceTag(70937U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Unable to locate the WebPartAdderId for the ScriptEditorWebPart.");
										}
									}
								}
							});
							if (!string.IsNullOrEmpty(scriptWebPartId))
							{
								ScriptEditorWebPart.wpIds[site.ID] = scriptWebPartId;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(70938U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Unable to locate the WebPartAdderId for the ScriptEditorWebPart. Details: {0}", new object[] { ex.ToString() });
						throw;
					}
					scriptWebPartId2 = scriptWebPartId;
				}
				finally
				{
					if (flag)
					{
						object wpIdsLock;
						Monitor.Exit(wpIdsLock);
					}
				}
				return scriptWebPartId2;
			}
		}

		// Token: 0x04018195 RID: 98709
		private const string HiddenFieldSuffix = "scriptcontent";

		// Token: 0x04018196 RID: 98710
		private const string DisableXssAuditorHeaderName = "X-XSS-Protection";

		// Token: 0x04018197 RID: 98711
		private const string DisableXssAuditorHeaderValue = "0";

		// Token: 0x04018198 RID: 98712
		private string _content;

		// Token: 0x04018199 RID: 98713
		private HtmlGenericControl _renderRegion = new HtmlGenericControl();

		// Token: 0x0401819A RID: 98714
		private static object _wpIdsLock = new object();

		// Token: 0x0401819B RID: 98715
		private static Dictionary<Guid, string> wpIds = new Dictionary<Guid, string>();
	}
}
