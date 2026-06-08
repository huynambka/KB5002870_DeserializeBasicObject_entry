using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ED9 RID: 11993
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/SimpleForm")]
	[SupportsAttributeMarkup(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SimpleFormWebPart : WebPart, IPostBackEventHandler, IRowProvider, IDesignTimeHtmlProvider
	{
		// Token: 0x140000CD RID: 205
		// (add) Token: 0x0601CFEC RID: 118764 RVA: 0x009EBDEC File Offset: 0x009E9FEC
		// (remove) Token: 0x0601CFED RID: 118765 RVA: 0x009EBE24 File Offset: 0x009EA024
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event RowProviderInitEventHandler RowProviderInit;

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x0601CFEE RID: 118766 RVA: 0x009EBE5C File Offset: 0x009EA05C
		// (remove) Token: 0x0601CFEF RID: 118767 RVA: 0x009EBE94 File Offset: 0x009EA094
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event RowReadyEventHandler RowReady;

		// Token: 0x0601CFF0 RID: 118768 RVA: 0x009EBECC File Offset: 0x009EA0CC
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public SimpleFormWebPart()
		{
			base.PreRender += this.OnPreRender;
			if (this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("DefaultSimpleFormWebPartTitle");
			}
			if (this.Description.Length == 0)
			{
				this.Description = WebPartPageResource.GetString("DefaultSimpleFormWebPartDescription");
			}
		}

		// Token: 0x170095F3 RID: 38387
		// (get) Token: 0x0601CFF1 RID: 118769 RVA: 0x009EBF2B File Offset: 0x009EA12B
		internal new SimpleFormWebPart WebPartDefault
		{
			get
			{
				return (SimpleFormWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x170095F4 RID: 38388
		// (get) Token: 0x0601CFF3 RID: 118771 RVA: 0x009EBF46 File Offset: 0x009EA146
		// (set) Token: 0x0601CFF2 RID: 118770 RVA: 0x009EBF38 File Offset: 0x009EA138
		[DefaultValue("")]
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				Utility.SetMemberString(ref this._content, value);
			}
		}

		// Token: 0x170095F5 RID: 38389
		// (get) Token: 0x0601CFF4 RID: 118772 RVA: 0x009EBF50 File Offset: 0x009EA150
		// (set) Token: 0x0601CFF5 RID: 118773 RVA: 0x009EBF74 File Offset: 0x009EA174
		[XmlElement("Content", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		[Resources("", "Advanced", "Content")]
		public XmlNode ContentNode
		{
			get
			{
				XmlDocument xmlDocument = new XmlDocument();
				return xmlDocument.CreateCDataSection(this.Content);
			}
			set
			{
				string text;
				if (value == null)
				{
					text = string.Empty;
				}
				else
				{
					text = value.InnerText;
					if (text != null && text.StartsWith("<![CDATA[") && text.EndsWith("]]>"))
					{
						text = text.Substring(9, text.Length - 12);
					}
				}
				this.Content = text;
			}
		}

		// Token: 0x0601CFF6 RID: 118774 RVA: 0x009EBFC9 File Offset: 0x009EA1C9
		public bool ShouldSerializeContentNode()
		{
			return base.SerializeAll || this.WebPartDefault._content != this._content;
		}

		// Token: 0x0601CFF7 RID: 118775 RVA: 0x009EBFEC File Offset: 0x009EA1EC
		private string[] FormFields()
		{
			if (this._content == null)
			{
				return null;
			}
			if (!this._hasParsedForFields && this._fields == null)
			{
				this._hasParsedForFields = true;
				ArrayList arrayList = new ArrayList();
				int i = 0;
				while (i < this._content.Length)
				{
					i = this._content.IndexOf('<', i);
					if (i < 0)
					{
						break;
					}
					TagParser tagParser = new TagParser(this._content, i);
					if (!tagParser.IsValidTag || tagParser.Type == TagParser.TagType.None)
					{
						i++;
					}
					else
					{
						if (TagParser.TagType.Begin == tagParser.Type || TagParser.TagType.Empty == tagParser.Type)
						{
							tagParser.ParseName();
							if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "input") == 0 || CaseInsensitiveComparer.Default.Compare(tagParser.Name, "textarea") == 0 || CaseInsensitiveComparer.Default.Compare(tagParser.Name, "select") == 0)
							{
								tagParser.ParseAttributes();
								if (tagParser.Attributes != null && tagParser.Attributes.Contains("name"))
								{
									string text = (string)tagParser.Attributes["type"];
									if (text == null || CaseInsensitiveComparer.Default.Compare(text, "button") != 0)
									{
										string text2 = (string)tagParser.Attributes["name"];
										bool flag = true;
										foreach (object obj in arrayList)
										{
											string text3 = (string)obj;
											if (CaseInsensitiveComparer.Default.Compare(text3, text2) == 0)
											{
												flag = false;
												break;
											}
										}
										if (flag)
										{
											arrayList.Add(text2);
										}
									}
								}
							}
						}
						i = tagParser.EndPos + 1;
					}
				}
				if (arrayList.Count > 0)
				{
					this._fields = new string[arrayList.Count];
					for (int j = 0; j < arrayList.Count; j++)
					{
						this._fields[j] = (string)arrayList[j];
					}
				}
			}
			return this._fields;
		}

		// Token: 0x0601CFF8 RID: 118776 RVA: 0x009EC208 File Offset: 0x009EA408
		private void RepopulateFormFields(StringBuilder output)
		{
			if (this._content == null)
			{
				return;
			}
			int i = 0;
			SimpleFormWebPart.SelectState selectState = SimpleFormWebPart.SelectState.ssClear;
			string[] array = null;
			while (i < this._content.Length)
			{
				int num = i;
				i = this._content.IndexOf('<', i);
				if (i < 0)
				{
					output.Append(this._content, num, this._content.Length - num);
					return;
				}
				output.Append(this._content, num, i - num);
				TagParser tagParser = new TagParser(this._content, i);
				if (!tagParser.IsValidTag || tagParser.Type == TagParser.TagType.None)
				{
					output.Append('<');
					i++;
				}
				else
				{
					if (TagParser.TagType.Begin == tagParser.Type || TagParser.TagType.Empty == tagParser.Type)
					{
						tagParser.ParseName();
						if (selectState == SimpleFormWebPart.SelectState.ssClear)
						{
							if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "input") == 0 || CaseInsensitiveComparer.Default.Compare(tagParser.Name, "textarea") == 0)
							{
								tagParser.ParseAttributes();
								if (tagParser.ContainsAttribute("name"))
								{
									string text = (string)tagParser.Attributes["type"];
									string text2 = base.Qualifier + (string)tagParser.Attributes["name"];
									string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, text2, SPRequestParameterSource.Form);
									tagParser.ModifyAttribute("name", text2);
									if (!base.BrowserDesignMode)
									{
										if (CaseInsensitiveComparer.Default.Compare(text, "checkbox") == 0)
										{
											if (value != null)
											{
												if (!tagParser.Attributes.Contains("checked"))
												{
													tagParser.AddAttribute("checked", null);
												}
												else
												{
													tagParser.ModifyAttribute("checked", null);
												}
											}
											else if (tagParser.Attributes.Contains("checked"))
											{
												tagParser.RemoveAttribute("checked");
											}
										}
										else if (CaseInsensitiveComparer.Default.Compare(text, "radio") == 0)
										{
											if (value != null)
											{
												string text3 = null;
												if (tagParser.Attributes.Contains("value"))
												{
													text3 = (string)tagParser.Attributes["value"];
												}
												string text4 = value;
												bool flag = tagParser.Attributes.Contains("checked");
												if (text3 != null && text4 == text3)
												{
													if (!flag)
													{
														tagParser.AddAttribute("checked", null);
													}
												}
												else if (flag)
												{
													tagParser.RemoveAttribute("checked");
												}
											}
										}
										else if (CaseInsensitiveComparer.Default.Compare(text, "button") != 0 && value != null)
										{
											if (tagParser.ContainsAttribute("value"))
											{
												tagParser.ModifyAttribute("value", SPHttpUtility.HtmlEncode(value));
											}
											else
											{
												tagParser.AddAttribute("value", SPHttpUtility.HtmlEncode(value));
											}
										}
									}
								}
							}
							else if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "select") == 0)
							{
								tagParser.ParseAttributes();
								if (tagParser.Attributes != null && tagParser.Attributes.Contains("name"))
								{
									string text5 = base.Qualifier + (string)tagParser.Attributes["name"];
									tagParser.ModifyAttribute("name", text5);
									if (!base.BrowserDesignMode)
									{
										string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, text5, SPRequestParameterSource.Form);
										if (value2 != null)
										{
											selectState = SimpleFormWebPart.SelectState.ssInSelect;
											if (tagParser.Attributes["multiple"] != null)
											{
												array = value2.Split(new char[] { ',' });
											}
											else
											{
												array = new string[] { value2 };
											}
										}
									}
								}
							}
						}
						else if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "option") == 0)
						{
							tagParser.ParseAttributes();
							tagParser.RemoveAttribute("selected");
							if (SimpleFormWebPart.SelectState.ssInSelect == selectState)
							{
								string text6 = null;
								if (tagParser.Attributes.Contains("value"))
								{
									text6 = (string)tagParser.Attributes["value"];
								}
								foreach (string text7 in array)
								{
									if (text6 != null && text7 == text6)
									{
										tagParser.AddAttribute("selected", null);
										break;
									}
									if (text7 == this._content.Substring(tagParser.EndPos + 1, text7.Length))
									{
										int k = tagParser.EndPos + 1 + text7.Length;
										while (k < this._content.Length)
										{
											char c = this._content[k++];
											if (!char.IsWhiteSpace(c))
											{
												if (c == '<')
												{
													tagParser.AddAttribute("selected", null);
													break;
												}
												break;
											}
										}
									}
								}
							}
						}
					}
					else if (selectState != SimpleFormWebPart.SelectState.ssClear && TagParser.TagType.End == tagParser.Type)
					{
						tagParser.ParseName();
						if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "select") == 0)
						{
							selectState = SimpleFormWebPart.SelectState.ssClear;
						}
					}
					output.Append(tagParser.TagText);
					i = tagParser.EndPos + 1;
				}
			}
		}

		// Token: 0x0601CFF9 RID: 118777 RVA: 0x009EC74C File Offset: 0x009EA94C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			if (this._content == null)
			{
				if (base.RenderMode == RenderMode.Preview)
				{
					writer.WriteLine("[<em>SimpleFormWebPart</em>]<hr/><img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/fpvwRTL.gif" : "images/fpvw.gif")) + "\"/>");
					return;
				}
				if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
				{
					writer.Write(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, Utility.BrowserIsNetscape(this.Context.Request.Browser) ? "SimpleFormPartDefaultMessageDownLevel" : "SimpleFormPartDefaultMessage")));
					return;
				}
			}
			else
			{
				string text;
				if (base.RenderMode == RenderMode.Browse)
				{
					StringBuilder stringBuilder = new StringBuilder(this._content.Length * 2);
					this.RepopulateFormFields(stringBuilder);
					text = stringBuilder.ToString();
				}
				else
				{
					text = this._content;
				}
				if (this.Page != null)
				{
					text = text.Replace("_SFSUBMIT_", this.Page.ClientScript.GetPostBackEventReference(this, "true"));
					text = text.Replace("_SFRESET_", this.Page.ClientScript.GetPostBackEventReference(this, "false"));
				}
				writer.Write(SPHttpUtility.NoEncode(text));
			}
		}

		// Token: 0x0601CFFA RID: 118778 RVA: 0x009EC877 File Offset: 0x009EAA77
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601CFFB RID: 118779 RVA: 0x009EC87F File Offset: 0x009EAA7F
		private void OnPreRender(object sender, EventArgs e)
		{
		}

		// Token: 0x0601CFFC RID: 118780 RVA: 0x009EC884 File Offset: 0x009EAA84
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x0601CFFD RID: 118781 RVA: 0x009EC8A0 File Offset: 0x009EAAA0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			bool flag = false;
			if (base.WebPartManager != null)
			{
				flag = base.WebPartManager.CustomizationMode;
			}
			if ((flag || Utility.CheckForCustomToolpane(this.Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
			{
				return new ToolPart[]
				{
					new SimpleFormToolPart
					{
						AllowMinimize = !Utility.CheckForCustomToolpane(this.Page)
					},
					webPartToolPart
				};
			}
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[]
			{
				new MessageToolPart(WebPartPageResource.GetString("SimpleFormToolPartCaption"), WebPartPageResource.GetString("SimpleFormToolPartNoRights")),
				webPartToolPart
			};
		}

		// Token: 0x0601CFFE RID: 118782 RVA: 0x009EC95E File Offset: 0x009EAB5E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArg)
		{
			if (eventArg == "true")
			{
				this._viewClicked = true;
			}
			else
			{
				this._viewClicked = false;
			}
			this.ViewState["Clicked"] = this._viewClicked;
		}

		// Token: 0x0601CFFF RID: 118783 RVA: 0x009EC998 File Offset: 0x009EAB98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void EnsureInterfaces()
		{
			if (this.FormFields() != null && this.FormFields().Length > 0)
			{
				base.RegisterInterface("SFWPRowProviderInterface", "IRowProvider", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("SimpleFormWebPartRowDataProviderGroupLabel"), WebPartPageResource.GetString("SimpleFormWebPartRowDataProviderGroupDescription"), true);
			}
		}

		// Token: 0x0601D000 RID: 118784 RVA: 0x009EC9E5 File Offset: 0x009EABE5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601D001 RID: 118785 RVA: 0x009EC9E8 File Offset: 0x009EABE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override InitEventArgs GetInitEventArgs(string interfaceName)
		{
			if (interfaceName != null && interfaceName == "SFWPRowProviderInterface")
			{
				return new RowProviderInitEventArgs
				{
					FieldList = this.FormFields()
				};
			}
			return null;
		}

		// Token: 0x0601D002 RID: 118786 RVA: 0x009ECA1C File Offset: 0x009EAC1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			if (runAt != this.CanRunAt())
			{
				throw new Exception();
			}
			if (interfaceName != null && interfaceName == "SFWPRowProviderInterface")
			{
				this._rowProviderConnectedCount++;
				return;
			}
			throw new Exception();
		}

		// Token: 0x0601D003 RID: 118787 RVA: 0x009ECA60 File Offset: 0x009EAC60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationInit()
		{
			if (this._rowProviderConnectedCount > 0)
			{
				if (this.RowProviderInit == null)
				{
					throw new Exception();
				}
				string[] array = this.FormFields();
				if (array != null && array.Length > 0)
				{
					RowProviderInitEventArgs e = new RowProviderInitEventArgs();
					e.FieldList = array;
					this.RowProviderInit(this, e);
					return;
				}
			}
		}

		// Token: 0x0601D004 RID: 118788 RVA: 0x009ECAB0 File Offset: 0x009EACB0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationMain()
		{
			if (this.RowReady != null)
			{
				RowReadyEventArgs e = new RowReadyEventArgs();
				string[] array = this.FormFields();
				if (this.ViewState != null && this.ViewState["Clicked"] != null)
				{
					this._viewClicked = (bool)this.ViewState["Clicked"];
				}
				if (!this._viewClicked || array == null)
				{
					e.SelectionStatus = "None";
					e.Rows = null;
				}
				else
				{
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					e.SelectionStatus = "Standard";
					foreach (string text in array)
					{
						dataTable.Columns.Add(new DataColumn(text, typeof(string)));
					}
					DataRow dataRow = dataTable.NewRow();
					DataRow[] array3 = new DataRow[] { dataRow };
					int num = array.Length;
					for (int j = 0; j < num; j++)
					{
						object value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, base.Qualifier + array[j], SPRequestParameterSource.Form);
						if (value != null)
						{
							array3[0][j] = value;
						}
						else
						{
							array3[0][j] = "off";
						}
					}
					e.Rows = array3;
				}
				this.RowReady(this, e);
			}
		}

		// Token: 0x040181FD RID: 98813
		private const string BeenClicked = "Clicked";

		// Token: 0x040181FE RID: 98814
		private const string _rowProviderInterfaceName = "SFWPRowProviderInterface";

		// Token: 0x040181FF RID: 98815
		private string _content;

		// Token: 0x04018200 RID: 98816
		private bool _viewClicked;

		// Token: 0x04018201 RID: 98817
		private bool _hasParsedForFields;

		// Token: 0x04018202 RID: 98818
		private string[] _fields;

		// Token: 0x04018203 RID: 98819
		private int _rowProviderConnectedCount;

		// Token: 0x02002EDA RID: 11994
		private enum SelectState
		{
			// Token: 0x04018207 RID: 98823
			ssClear,
			// Token: 0x04018208 RID: 98824
			ssInSelect
		}
	}
}
