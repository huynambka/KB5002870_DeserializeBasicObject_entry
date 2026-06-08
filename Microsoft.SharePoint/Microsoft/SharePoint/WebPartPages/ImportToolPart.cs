using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E3C RID: 11836
	internal sealed class ImportToolPart : ToolPart
	{
		// Token: 0x170094A8 RID: 38056
		// (get) Token: 0x0601CA0B RID: 117259 RVA: 0x009C5B78 File Offset: 0x009C3D78
		public WebPartZone SelectedZone
		{
			get
			{
				WebPartZone webPartZone = null;
				if (this._zoneChooser != null && base.WebPartManager.Zones != null && base.WebPartManager.Zones.Count > 0)
				{
					foreach (object obj in base.WebPartManager.Zones)
					{
						WebPartZone webPartZone2 = (WebPartZone)obj;
						if (webPartZone2.ID == this._zoneChooser.SelectedItem.Value)
						{
							webPartZone = webPartZone2 as WebPartZone;
							break;
						}
					}
				}
				return webPartZone;
			}
		}

		// Token: 0x0601CA0C RID: 117260 RVA: 0x009C5C24 File Offset: 0x009C3E24
		public ImportToolPart(SPWeb spWeb)
		{
			this._spWeb = spWeb;
			this.Title = WebPartPageResource.GetString("ImportToolPartTitle");
			base.PreRender += this.OnImportPreRender;
		}

		// Token: 0x0601CA0D RID: 117261 RVA: 0x009C5C58 File Offset: 0x009C3E58
		protected override void CreateChildControls()
		{
			this._zoneChooser = ToolPane.CreateZoneDropdown(base.WebPartManager as SPWebPartManager);
			this._zoneChooser.ID = "MSOGallery_ZoneDD";
			base.ParentToolPane.ParentForm.Enctype = "multipart/form-data";
			this._inputFile = new HtmlInputFile();
			this._inputFile.Attributes["tabindex"] = "0";
			this._inputFile.ID = "ImportPanelFileEditBox";
			this._inputFile.Attributes["class"] = "UserButton";
			if (Utility.BrowserIsIE(this.Context.Request.Browser))
			{
				this._inputFile.Attributes["style"] = "height:1.8em;width:100%";
			}
			LabelTagControl labelTagControl = new LabelTagControl(this._inputFile, string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImportToolPartInstruction")), new object[] { "<span class='ms-bold'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Browse")) + "</span>" }) + "<br/>");
			labelTagControl.RenderEncoded = false;
			this.Controls.Add(new LiteralControl("<div class='UserGeneric'>"));
			this.Controls.Add(new LiteralControl("<div class='UserSectionHead'>"));
			this.Controls.Add(labelTagControl);
			this.Controls.Add(new LiteralControl("</div><div class='UserSectionBody'><div class='UserControlGroup'>"));
			this.Controls.Add(this._inputFile);
			this.Controls.Add(new LiteralControl("</div></div><div class='UserSectionHead'>" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ClickImport")), new object[] { "<span class='ms-bold'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Upload")) + "</span>" }) + "</div><div class='UserSectionBody'><div class='UserControlGroup'>"));
			this._resultTable = new ImportToolPart.ImportResultTable(this._spWeb);
			this._resultTable.ParentToolPane = base.ParentToolPane;
			Button button = new Button();
			button.Text = WebPartPageResource.GetString("Upload");
			button.EnableViewState = false;
			button.Click += this.OnImportClick;
			button.ToolTip = WebPartPageResource.GetString("Upload");
			button.CssClass = "UserButton";
			button.ID = "UploadButton";
			this.Controls.Add(button);
			this.Controls.Add(new LiteralControl("</div></div></div>"));
			this.Controls.Add(new LiteralControl("<div class='ms-ToolPartSpacing'></div>"));
			if (!Utility.BrowserIsIE(this.Context.Request.Browser))
			{
				if (base.WebPartManager.Zones == null || base.WebPartManager.Zones.Count < 1)
				{
					return;
				}
				this._zoneChooser = ToolPane.CreateZoneDropdown(base.WebPartManager as SPWebPartManager);
				this._zoneChooser.ID = "MSOGallery_ZoneDD";
				this.Controls.Add(new LiteralControl("<table><tr><td><nobr>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AddTo")) + "</nobr></td><td>"));
				this.Controls.Add(this._zoneChooser);
				this.Controls.Add(new LiteralControl("</td><td>"));
				this._downLevelButton = new Button();
				this._downLevelButton.Text = WebPartPageResource.GetString("Import");
				this._downLevelButton.ID = "addBtn";
				this._downLevelButton.CssClass = "UserButton";
				this._downLevelButton.Click += base.ParentToolPane.OnApplyButtonClick;
				this._downLevelButton.ToolTip = WebPartPageResource.GetString("AddToolTip");
				this.Controls.Add(this._downLevelButton);
				this._registerClickEvent = true;
				this.Controls.Add(new LiteralControl("</td></tr></table>"));
			}
			this.Controls.Add(this._resultTable);
			base.CreateChildControls();
		}

		// Token: 0x0601CA0E RID: 117262 RVA: 0x009C6054 File Offset: 0x009C4254
		public sealed override void ApplyChanges()
		{
			try
			{
				this.EnsureChildControls();
				WebPartZone webPartZone;
				if (Utility.BrowserIsIE(this.Context.Request.Browser))
				{
					webPartZone = base.ParentToolPane.SelectedZone;
				}
				else
				{
					webPartZone = this.SelectedZone;
				}
				this._resultTable.AddSelectedParts(webPartZone, (SPWebPartManager)base.WebPartManager);
			}
			catch (PropertySizeLimitException)
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("PropertySizeLimit");
			}
			catch (Exception ex)
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("WebPartAdderError") + "  ";
				if (ex is WebPartPageUserException || ex is SPException || ex is FileLoadException)
				{
					ToolPane parentToolPane = base.ParentToolPane;
					parentToolPane.ErrorText += ex.Message;
				}
				else
				{
					if (ex is SecurityException || ex is PolicyException)
					{
						throw;
					}
					ToolPane parentToolPane2 = base.ParentToolPane;
					parentToolPane2.ErrorText += WebPartPageResource.GetString("GenericErrorText");
				}
			}
		}

		// Token: 0x0601CA0F RID: 117263 RVA: 0x009C6170 File Offset: 0x009C4370
		internal void OnImportClick(object sender, EventArgs e)
		{
			try
			{
				if (this._inputFile.PostedFile == null || this._inputFile.PostedFile.ContentLength == 0)
				{
					if (this._inputFile.PostedFile != null && this._inputFile.PostedFile.FileName == "")
					{
						this._resultTable.ClearSearchResults();
						throw new WebPartPageUserException(WebPartPageResource.GetString("FileNotEntered"));
					}
					this._resultTable.ClearSearchResults();
					throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
				}
				else
				{
					StreamReader streamReader = null;
					try
					{
						streamReader = new StreamReader(this._inputFile.PostedFile.InputStream);
					}
					catch (Exception)
					{
						this._resultTable.ClearSearchResults();
						throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
					}
					string text = streamReader.ReadToEnd();
					ImportToolPart.ImportResult importResult = new ImportToolPart.ImportResult(text, this._spWeb);
					this._resultTable.Result = importResult;
					SPPageContentManager.RegisterHiddenField(this.Page, "ImportedDwp", SPHttpUtility.NoEncode(text));
				}
			}
			catch (Exception ex)
			{
				if (ex is WebPartPageUserException || ex is SPException)
				{
					base.ParentToolPane.ErrorText = ex.Message;
				}
				else
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("GenericErrorText");
				}
			}
		}

		// Token: 0x0601CA10 RID: 117264 RVA: 0x009C62C0 File Offset: 0x009C44C0
		internal void OnImportPreRender(object sender, EventArgs e)
		{
			if (!Utility.BrowserIsIE(this.Context.Request.Browser))
			{
				Control control = this.FindControl("addBtn");
				this._zoneChooser.Enabled = this._resultTable.Result != null;
				((Button)control).Enabled = this._resultTable.Result != null;
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MSOImport_focus");
				scriptFunction.AddStatement("document.getElementById('" + this._inputFile.ClientID + "').focus();");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ImportToolPart), "MSOImport_StartUpScript", scriptBuilder.ScriptText);
				if (!Utility.PlatformIsMac(this.Context.Request.Browser))
				{
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(ImportToolPart), "MSOImport_FocusScript", SPHttpUtility.XhtmlScriptBlock(string.Empty, "window.addEventListener(\"load\", MSOImport_focus, false );", string.Empty));
				}
			}
			else
			{
				base.ParentToolPane.ZoneChooser.Enabled = this._resultTable.Result != null;
				string text = Utility.GenerateAttachEventScript("window", "onload", "new Function(\"document.getElementById('" + this._inputFile.ClientID + "').focus();\")");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ImportToolPart), "MSOImport_FocusScript", text);
			}
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, "ImportedDwp") && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ImportedDwp", SPRequestParameterSource.Form)))
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ImportedDwp", SPRequestParameterSource.Form);
				SPPageContentManager.RegisterHiddenField(this.Page, "ImportedDwp", value);
			}
		}

		// Token: 0x0601CA11 RID: 117265 RVA: 0x009C6488 File Offset: 0x009C4688
		public override void RenderControl(HtmlTextWriter writer)
		{
			if (!Utility.BrowserIsIE(this.Context.Request.Browser) && this._registerClickEvent)
			{
				string text = "javascript:this.disabled='true';" + this.Page.ClientScript.GetPostBackEventReference(this._downLevelButton, "Click", true) + ";return true;";
				this._downLevelButton.Attributes["onclick"] = text;
			}
			base.RenderControl(writer);
		}

		// Token: 0x04017EA0 RID: 97952
		private const string _addButtonId = "addBtn";

		// Token: 0x04017EA1 RID: 97953
		private const string _uploadButtonId = "UploadButton";

		// Token: 0x04017EA2 RID: 97954
		private const string _ImportPanelFileEditBoxId = "ImportPanelFileEditBox";

		// Token: 0x04017EA3 RID: 97955
		private const string DownLevelStartUpScript = "MSOImport_focus";

		// Token: 0x04017EA4 RID: 97956
		private const string _importHiddenField = "ImportedDwp";

		// Token: 0x04017EA5 RID: 97957
		private HtmlInputFile _inputFile;

		// Token: 0x04017EA6 RID: 97958
		private ImportToolPart.ImportResultTable _resultTable;

		// Token: 0x04017EA7 RID: 97959
		private DropDownList _zoneChooser;

		// Token: 0x04017EA8 RID: 97960
		private Button _downLevelButton;

		// Token: 0x04017EA9 RID: 97961
		private bool _registerClickEvent;

		// Token: 0x04017EAA RID: 97962
		private SPWeb _spWeb;

		// Token: 0x02002E3E RID: 11838
		private class ImportResultTable : SearchResultTable
		{
			// Token: 0x170094B3 RID: 38067
			// (get) Token: 0x0601CA3C RID: 117308 RVA: 0x009C78FA File Offset: 0x009C5AFA
			public override string Title
			{
				get
				{
					return WebPartPageResource.GetString("ImportedWebPart");
				}
			}

			// Token: 0x0601CA3D RID: 117309 RVA: 0x009C7906 File Offset: 0x009C5B06
			public ImportResultTable(SPWeb spWeb)
			{
				this._spWeb = spWeb;
			}

			// Token: 0x170094B4 RID: 38068
			// (get) Token: 0x0601CA3E RID: 117310 RVA: 0x009C7915 File Offset: 0x009C5B15
			// (set) Token: 0x0601CA3F RID: 117311 RVA: 0x009C7920 File Offset: 0x009C5B20
			public ImportToolPart.ImportResult Result
			{
				get
				{
					return this._result;
				}
				set
				{
					this.EnsureChildControls();
					this._result = value;
					SearchResult[] array = new SearchResult[] { this._result };
					base.SetResults(array);
				}
			}

			// Token: 0x0601CA40 RID: 117312 RVA: 0x009C7953 File Offset: 0x009C5B53
			protected override void OnPreRender(object sender, EventArgs e)
			{
				base.Style["display"] = ((base.DisplayedResultCount > 0) ? "" : "none");
				base.OnPreRender(sender, e);
			}

			// Token: 0x0601CA41 RID: 117313 RVA: 0x009C7982 File Offset: 0x009C5B82
			public override int BrowseWebParts(int maxResults, int startAt)
			{
				return 0;
			}

			// Token: 0x0601CA42 RID: 117314 RVA: 0x009C7985 File Offset: 0x009C5B85
			public override int FindWebParts(string keywords, int maxResults, int startAt)
			{
				return 0;
			}

			// Token: 0x0601CA43 RID: 117315 RVA: 0x009C7988 File Offset: 0x009C5B88
			protected override SearchResult CreateResult(string str)
			{
				return new ImportToolPart.ImportResult(str, this._spWeb);
			}

			// Token: 0x0601CA44 RID: 117316 RVA: 0x009C7998 File Offset: 0x009C5B98
			public override WebPart LoadWebPart(SearchResult result)
			{
				ImportToolPart.ImportResult importResult = (ImportToolPart.ImportResult)result;
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				Uri uri = (this.ParentToolPane.InCustomToolPane ? new Uri(spwebPartManager.Web.Url) : SPAlternateUrl.ContextUri);
				WebPart importedWebPart;
				bool isIncludedFilterChanged;
				using (StringReader stringReader = new StringReader(importResult.DWP))
				{
					WebPartImporter webPartImporter = WebPartImporter.Import(spwebPartManager, new XmlTextReader(stringReader)
					{
						DtdProcessing = DtdProcessing.Prohibit
					}, true, uri, this._spWeb);
					if (!SPWebPartManager.CanUserScript(this._spWeb))
					{
						spwebPartManager.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPartImporter.ImportedWebPart);
					}
					importedWebPart = webPartImporter.ImportedWebPart;
					isIncludedFilterChanged = webPartImporter.IsIncludedFilterChanged;
				}
				if (importedWebPart is ListViewWebPart)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CannotImportListViewWebPart"));
				}
				if (importedWebPart is WebPart)
				{
					if (SPWebPartManager.RuntimeFilter != null && isIncludedFilterChanged)
					{
						SPPageContentManager.RegisterStartupScript(this.Page, typeof(ImportToolPart), "MsoIsIncludedFilterChanged", "alert(\"" + WebPartPageResource.GetString("IsIncludedFilterChanged", new object[] { SPWebPartManager.RuntimeFilterStrings[0] }) + "\");");
					}
					spwebPartManager.SetIsClosed(importedWebPart, false, false);
				}
				return importedWebPart;
			}

			// Token: 0x0601CA45 RID: 117317 RVA: 0x009C7AE4 File Offset: 0x009C5CE4
			protected override void LoadResultsFromViewState()
			{
				if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ImportedDwp", SPRequestParameterSource.Form)))
				{
					base.SetResults(new SearchResult[] { this.CreateResult(SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ImportedDwp", SPRequestParameterSource.Form)) });
					return;
				}
				base.SetResults(null);
			}

			// Token: 0x0601CA46 RID: 117318 RVA: 0x009C7B43 File Offset: 0x009C5D43
			internal void ClearSearchResults()
			{
				this.EnsureChildControls();
				base.SetResults(null);
			}

			// Token: 0x04017EBF RID: 97983
			private SPWeb _spWeb;

			// Token: 0x04017EC0 RID: 97984
			protected ImportToolPart.ImportResult _result;
		}

		// Token: 0x02002E40 RID: 11840
		internal class ImportResult : SearchResult
		{
			// Token: 0x170094BE RID: 38078
			// (get) Token: 0x0601CA5D RID: 117341 RVA: 0x009C8185 File Offset: 0x009C6385
			public string DWP
			{
				get
				{
					return this._dwp;
				}
			}

			// Token: 0x0601CA5E RID: 117342 RVA: 0x009C8190 File Offset: 0x009C6390
			public ImportResult(string dwp, SPWeb spWeb)
			{
				this._dwp = dwp;
				this._resultType = SearchResultType.Import;
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this._dwp));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				try
				{
					xmlTextReader.MoveToContent();
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					string text = string.Empty;
					string text2 = string.Empty;
					bool flag4 = false;
					bool flag5 = false;
					string text3 = string.Empty;
					bool flag6 = false;
					ImportExtension importExtension = ImportExtension.Unknown;
					bool flag7 = false;
					while (xmlTextReader.Read())
					{
						if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement())
						{
							if (!flag7)
							{
								if (SPUtility.StsCompareStrings(xmlTextReader.NamespaceURI, "http://schemas.microsoft.com/WebPart/v2"))
								{
									importExtension = ImportExtension.Dwp;
								}
								else if (SPUtility.StsCompareStrings(xmlTextReader.NamespaceURI, "http://schemas.microsoft.com/WebPart/v3"))
								{
									importExtension = ImportExtension.WebPart;
								}
								flag7 = true;
							}
							string name2;
							if (ImportExtension.WebPart == importExtension)
							{
								string name;
								if ((name = xmlTextReader.Name) != null)
								{
									if (!(name == "type"))
									{
										if (name == "property")
										{
											string attribute;
											if ((attribute = xmlTextReader.GetAttribute("name")) != null)
											{
												if (!(attribute == "Title"))
												{
													if (!(attribute == "Description"))
													{
														if (attribute == "CatalogIconImageUrl")
														{
															if (!flag3)
															{
																string text4 = xmlTextReader.ReadString();
																if (text4.Length != 0)
																{
																	base.PartImageLink = text4;
																}
																flag3 = true;
															}
														}
													}
													else if (!flag2)
													{
														base.Description = xmlTextReader.ReadString();
														flag2 = true;
													}
												}
												else if (!flag)
												{
													base.Title = xmlTextReader.ReadString();
													flag = true;
												}
											}
										}
									}
									else if (!flag6)
									{
										text3 = xmlTextReader.GetAttribute("name");
										flag6 = true;
									}
								}
							}
							else if (ImportExtension.Dwp == importExtension && (name2 = xmlTextReader.Name) != null)
							{
								if (!(name2 == "Assembly"))
								{
									if (!(name2 == "TypeName"))
									{
										if (!(name2 == "Title"))
										{
											if (!(name2 == "Description"))
											{
												if (name2 == "PartImageLarge")
												{
													if (!flag3)
													{
														string text5 = xmlTextReader.ReadString();
														if (text5.Length != 0)
														{
															base.PartImageLink = text5;
														}
														flag3 = true;
													}
												}
											}
											else if (!flag2)
											{
												base.Description = xmlTextReader.ReadString();
												flag2 = true;
											}
										}
										else if (!flag)
										{
											base.Title = xmlTextReader.ReadString();
											flag = true;
										}
									}
									else if (!flag5)
									{
										text2 = xmlTextReader.ReadString();
										flag5 = true;
									}
								}
								else if (!flag4)
								{
									text = xmlTextReader.ReadString();
									flag4 = true;
								}
							}
							if (flag6 && !string.IsNullOrEmpty(text3))
							{
								int num = text3.IndexOf(",");
								if (-1 == num)
								{
									text2 = text3;
									text = null;
								}
								else
								{
									text2 = text3.Substring(0, num);
									text = text3.Substring(num + 1).TrimStart(new char[0]);
								}
							}
							base.PartImageLink = Utility.ReplaceClassResourcePathTokens(base.PartImageLink, text, text2);
							if (flag && flag2 && flag3 && flag4 && flag5)
							{
								break;
							}
						}
					}
					xmlTextReader.Close();
				}
				catch (Exception)
				{
					xmlTextReader.Close();
					throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
				}
			}

			// Token: 0x0601CA5F RID: 117343 RVA: 0x009C84B4 File Offset: 0x009C66B4
			public override string Serialize()
			{
				return this._dwp;
			}

			// Token: 0x04017ECB RID: 97995
			protected string _dwp;
		}
	}
}
