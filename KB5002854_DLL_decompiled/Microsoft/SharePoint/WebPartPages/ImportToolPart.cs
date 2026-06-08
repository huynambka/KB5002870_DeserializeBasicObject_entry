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

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ImportToolPart : ToolPart
{
	private class ImportResultTable : SearchResultTable
	{
		private SPWeb _spWeb;

		protected ImportResult _result;

		public override string Title => WebPartPageResource.GetString("ImportedWebPart");

		public ImportResult Result
		{
			get
			{
				return _result;
			}
			set
			{
				EnsureChildControls();
				_result = value;
				SearchResult[] results = new SearchResult[1] { _result };
				SetResults(results);
			}
		}

		public ImportResultTable(SPWeb spWeb)
		{
			_spWeb = spWeb;
		}

		protected override void OnPreRender(object sender, EventArgs e)
		{
			base.Style["display"] = ((base.DisplayedResultCount > 0) ? "" : "none");
			base.OnPreRender(sender, e);
		}

		public override int BrowseWebParts(int maxResults, int startAt)
		{
			return 0;
		}

		public override int FindWebParts(string keywords, int maxResults, int startAt)
		{
			return 0;
		}

		protected override SearchResult CreateResult(string str)
		{
			return new ImportResult(str, _spWeb);
		}

		public override System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
		{
			ImportResult importResult = (ImportResult)result;
			SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
			Uri webPartPageUri = (ParentToolPane.InCustomToolPane ? new Uri(sPWebPartManager.Web.Url) : SPAlternateUrl.ContextUri);
			System.Web.UI.WebControls.WebParts.WebPart importedWebPart;
			bool isIncludedFilterChanged;
			using (StringReader input = new StringReader(importResult.DWP))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				WebPartImporter webPartImporter = WebPartImporter.Import(sPWebPartManager, xmlTextReader, clearConnections: true, webPartPageUri, _spWeb);
				if (!SPWebPartManager.CanUserScript(_spWeb))
				{
					sPWebPartManager.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPartImporter.ImportedWebPart);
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
					SPPageContentManager.RegisterStartupScript(Page, typeof(ImportToolPart), "MsoIsIncludedFilterChanged", "alert(\"" + WebPartPageResource.GetString("IsIncludedFilterChanged", SPWebPartManager.RuntimeFilterStrings[0]) + "\");");
				}
				sPWebPartManager.SetIsClosed(importedWebPart, isClosed: false, validate: false);
			}
			return importedWebPart;
		}

		protected override void LoadResultsFromViewState()
		{
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "ImportedDwp", SPRequestParameterSource.Form)))
			{
				SetResults(new SearchResult[1] { CreateResult(SPRequestParameterUtility.GetValue<string>(Page.Request, "ImportedDwp", SPRequestParameterSource.Form)) });
			}
			else
			{
				SetResults(null);
			}
		}

		internal void ClearSearchResults()
		{
			EnsureChildControls();
			SetResults(null);
		}
	}

	internal class ImportResult : SearchResult
	{
		protected string _dwp;

		public string DWP => _dwp;

		public ImportResult(string dwp, SPWeb spWeb)
		{
			_dwp = dwp;
			_resultType = SearchResultType.Import;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(_dwp))
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
			try
			{
				xmlTextReader.MoveToContent();
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				string assembly = string.Empty;
				string typeName = string.Empty;
				bool flag4 = false;
				bool flag5 = false;
				string text = string.Empty;
				bool flag6 = false;
				ImportExtension importExtension = ImportExtension.Unknown;
				bool flag7 = false;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.NodeType != XmlNodeType.Element || !xmlTextReader.IsStartElement())
					{
						continue;
					}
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
					if (ImportExtension.WebPart == importExtension)
					{
						switch (xmlTextReader.Name)
						{
						case "type":
							if (!flag6)
							{
								text = xmlTextReader.GetAttribute("name");
								flag6 = true;
							}
							break;
						case "property":
							switch (xmlTextReader.GetAttribute("name"))
							{
							case "Title":
								if (!flag)
								{
									base.Title = xmlTextReader.ReadString();
									flag = true;
								}
								break;
							case "Description":
								if (!flag2)
								{
									base.Description = xmlTextReader.ReadString();
									flag2 = true;
								}
								break;
							case "CatalogIconImageUrl":
								if (!flag3)
								{
									string text2 = xmlTextReader.ReadString();
									if (text2.Length != 0)
									{
										base.PartImageLink = text2;
									}
									flag3 = true;
								}
								break;
							}
							break;
						}
					}
					else if (ImportExtension.Dwp == importExtension)
					{
						switch (xmlTextReader.Name)
						{
						case "Assembly":
							if (!flag4)
							{
								assembly = xmlTextReader.ReadString();
								flag4 = true;
							}
							break;
						case "TypeName":
							if (!flag5)
							{
								typeName = xmlTextReader.ReadString();
								flag5 = true;
							}
							break;
						case "Title":
							if (!flag)
							{
								base.Title = xmlTextReader.ReadString();
								flag = true;
							}
							break;
						case "Description":
							if (!flag2)
							{
								base.Description = xmlTextReader.ReadString();
								flag2 = true;
							}
							break;
						case "PartImageLarge":
							if (!flag3)
							{
								string text3 = xmlTextReader.ReadString();
								if (text3.Length != 0)
								{
									base.PartImageLink = text3;
								}
								flag3 = true;
							}
							break;
						}
					}
					if (flag6 && !string.IsNullOrEmpty(text))
					{
						int num = text.IndexOf(",");
						if (-1 == num)
						{
							typeName = text;
							assembly = null;
						}
						else
						{
							typeName = text.Substring(0, num);
							assembly = text.Substring(num + 1).TrimStart();
						}
					}
					base.PartImageLink = Utility.ReplaceClassResourcePathTokens(base.PartImageLink, assembly, typeName);
					if (flag && flag2 && flag3 && flag4 && flag5)
					{
						break;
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

		public override string Serialize()
		{
			return _dwp;
		}
	}

	private const string _addButtonId = "addBtn";

	private const string _uploadButtonId = "UploadButton";

	private const string _ImportPanelFileEditBoxId = "ImportPanelFileEditBox";

	private const string DownLevelStartUpScript = "MSOImport_focus";

	private const string _importHiddenField = "ImportedDwp";

	private HtmlInputFile _inputFile;

	private ImportResultTable _resultTable;

	private DropDownList _zoneChooser;

	private Button _downLevelButton;

	private bool _registerClickEvent;

	private SPWeb _spWeb;

	public WebPartZone SelectedZone
	{
		get
		{
			WebPartZone result = null;
			if (_zoneChooser != null && base.WebPartManager.Zones != null && base.WebPartManager.Zones.Count > 0)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPartZone zone in base.WebPartManager.Zones)
				{
					if (zone.ID == _zoneChooser.SelectedItem.Value)
					{
						result = zone as WebPartZone;
						break;
					}
				}
			}
			return result;
		}
	}

	public ImportToolPart(SPWeb spWeb)
	{
		_spWeb = spWeb;
		Title = WebPartPageResource.GetString("ImportToolPartTitle");
		base.PreRender += OnImportPreRender;
	}

	protected override void CreateChildControls()
	{
		_zoneChooser = ToolPane.CreateZoneDropdown(base.WebPartManager as SPWebPartManager);
		_zoneChooser.ID = "MSOGallery_ZoneDD";
		base.ParentToolPane.ParentForm.Enctype = "multipart/form-data";
		_inputFile = new HtmlInputFile();
		_inputFile.Attributes["tabindex"] = "0";
		_inputFile.ID = "ImportPanelFileEditBox";
		_inputFile.Attributes["class"] = "UserButton";
		if (Utility.BrowserIsIE(Context.Request.Browser))
		{
			_inputFile.Attributes["style"] = "height:1.8em;width:100%";
		}
		LabelTagControl labelTagControl = new LabelTagControl(_inputFile, string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImportToolPartInstruction")), new object[1] { "<span class='ms-bold'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Browse")) + "</span>" }) + "<br/>");
		labelTagControl.RenderEncoded = false;
		Controls.Add(new LiteralControl("<div class='UserGeneric'>"));
		Controls.Add(new LiteralControl("<div class='UserSectionHead'>"));
		Controls.Add(labelTagControl);
		Controls.Add(new LiteralControl("</div><div class='UserSectionBody'><div class='UserControlGroup'>"));
		Controls.Add(_inputFile);
		Controls.Add(new LiteralControl("</div></div><div class='UserSectionHead'>" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ClickImport")), new object[1] { "<span class='ms-bold'>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Upload")) + "</span>" }) + "</div><div class='UserSectionBody'><div class='UserControlGroup'>"));
		_resultTable = new ImportResultTable(_spWeb);
		_resultTable.ParentToolPane = base.ParentToolPane;
		Button button = new Button();
		button.Text = WebPartPageResource.GetString("Upload");
		button.EnableViewState = false;
		button.Click += OnImportClick;
		button.ToolTip = WebPartPageResource.GetString("Upload");
		button.CssClass = "UserButton";
		button.ID = "UploadButton";
		Controls.Add(button);
		Controls.Add(new LiteralControl("</div></div></div>"));
		Controls.Add(new LiteralControl("<div class='ms-ToolPartSpacing'></div>"));
		if (!Utility.BrowserIsIE(Context.Request.Browser))
		{
			if (base.WebPartManager.Zones == null || base.WebPartManager.Zones.Count < 1)
			{
				return;
			}
			_zoneChooser = ToolPane.CreateZoneDropdown(base.WebPartManager as SPWebPartManager);
			_zoneChooser.ID = "MSOGallery_ZoneDD";
			Controls.Add(new LiteralControl("<table><tr><td><nobr>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AddTo")) + "</nobr></td><td>"));
			Controls.Add(_zoneChooser);
			Controls.Add(new LiteralControl("</td><td>"));
			_downLevelButton = new Button();
			_downLevelButton.Text = WebPartPageResource.GetString("Import");
			_downLevelButton.ID = "addBtn";
			_downLevelButton.CssClass = "UserButton";
			_downLevelButton.Click += base.ParentToolPane.OnApplyButtonClick;
			_downLevelButton.ToolTip = WebPartPageResource.GetString("AddToolTip");
			Controls.Add(_downLevelButton);
			_registerClickEvent = true;
			Controls.Add(new LiteralControl("</td></tr></table>"));
		}
		Controls.Add(_resultTable);
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		try
		{
			EnsureChildControls();
			WebPartZone zone = ((!Utility.BrowserIsIE(Context.Request.Browser)) ? SelectedZone : base.ParentToolPane.SelectedZone);
			_resultTable.AddSelectedParts(zone, (SPWebPartManager)base.WebPartManager);
		}
		catch (PropertySizeLimitException)
		{
			base.ParentToolPane.ErrorText = WebPartPageResource.GetString("PropertySizeLimit");
		}
		catch (Exception ex2)
		{
			base.ParentToolPane.ErrorText = WebPartPageResource.GetString("WebPartAdderError") + "  ";
			if (ex2 is WebPartPageUserException || ex2 is SPException || ex2 is FileLoadException)
			{
				base.ParentToolPane.ErrorText += ex2.Message;
				return;
			}
			if (ex2 is SecurityException || ex2 is PolicyException)
			{
				throw;
			}
			base.ParentToolPane.ErrorText += WebPartPageResource.GetString("GenericErrorText");
		}
	}

	internal void OnImportClick(object sender, EventArgs e)
	{
		try
		{
			if (_inputFile.PostedFile == null || _inputFile.PostedFile.ContentLength == 0)
			{
				if (_inputFile.PostedFile != null && _inputFile.PostedFile.FileName == "")
				{
					_resultTable.ClearSearchResults();
					throw new WebPartPageUserException(WebPartPageResource.GetString("FileNotEntered"));
				}
				_resultTable.ClearSearchResults();
				throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
			}
			StreamReader streamReader = null;
			try
			{
				streamReader = new StreamReader(_inputFile.PostedFile.InputStream);
			}
			catch (Exception)
			{
				_resultTable.ClearSearchResults();
				throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
			}
			string text = streamReader.ReadToEnd();
			ImportResult result = new ImportResult(text, _spWeb);
			_resultTable.Result = result;
			SPPageContentManager.RegisterHiddenField(Page, "ImportedDwp", SPHttpUtility.NoEncode(text));
		}
		catch (Exception ex2)
		{
			if (ex2 is WebPartPageUserException || ex2 is SPException)
			{
				base.ParentToolPane.ErrorText = ex2.Message;
			}
			else
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("GenericErrorText");
			}
		}
	}

	internal void OnImportPreRender(object sender, EventArgs e)
	{
		if (!Utility.BrowserIsIE(Context.Request.Browser))
		{
			Control control = FindControl("addBtn");
			_zoneChooser.Enabled = _resultTable.Result != null;
			((Button)control).Enabled = _resultTable.Result != null;
			ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
			ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MSOImport_focus");
			scriptFunction.AddStatement("document.getElementById('" + _inputFile.ClientID + "').focus();");
			SPPageContentManager.RegisterStartupScript(Page, typeof(ImportToolPart), "MSOImport_StartUpScript", scriptBuilder.ScriptText);
			if (!Utility.PlatformIsMac(Context.Request.Browser))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(ImportToolPart), "MSOImport_FocusScript", SPHttpUtility.XhtmlScriptBlock(string.Empty, "window.addEventListener(\"load\", MSOImport_focus, false );", string.Empty));
			}
		}
		else
		{
			base.ParentToolPane.ZoneChooser.Enabled = _resultTable.Result != null;
			string script = Utility.GenerateAttachEventScript("window", "onload", "new Function(\"document.getElementById('" + _inputFile.ClientID + "').focus();\")");
			SPPageContentManager.RegisterStartupScript(Page, typeof(ImportToolPart), "MSOImport_FocusScript", script);
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "ImportedDwp") && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "ImportedDwp", SPRequestParameterSource.Form)))
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "ImportedDwp", SPRequestParameterSource.Form);
			SPPageContentManager.RegisterHiddenField(Page, "ImportedDwp", value);
		}
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		if (!Utility.BrowserIsIE(Context.Request.Browser) && _registerClickEvent)
		{
			string value = "javascript:this.disabled='true';" + Page.ClientScript.GetPostBackEventReference(_downLevelButton, "Click", registerForEventValidation: true) + ";return true;";
			_downLevelButton.Attributes["onclick"] = value;
		}
		base.RenderControl(writer);
	}
}
