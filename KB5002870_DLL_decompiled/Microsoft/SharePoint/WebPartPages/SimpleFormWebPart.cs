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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/SimpleForm")]
public sealed class SimpleFormWebPart : WebPart, IPostBackEventHandler, IRowProvider, IDesignTimeHtmlProvider
{
	private enum SelectState
	{
		ssClear,
		ssInSelect
	}

	private const string BeenClicked = "Clicked";

	private const string _rowProviderInterfaceName = "SFWPRowProviderInterface";

	private string _content;

	private bool _viewClicked;

	private bool _hasParsedForFields;

	private string[] _fields;

	private int _rowProviderConnectedCount;

	internal new SimpleFormWebPart WebPartDefault => (SimpleFormWebPart)base.WebPartDefault;

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.None)]
	public string Content
	{
		get
		{
			return _content;
		}
		set
		{
			Utility.SetMemberString(ref _content, value);
		}
	}

	[Resources("", "Advanced", "Content")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("Content", IsNullable = false)]
	public XmlNode ContentNode
	{
		get
		{
			XmlDocument xmlDocument = new XmlDocument();
			return xmlDocument.CreateCDataSection(Content);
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
			Content = text;
		}
	}

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event RowProviderInitEventHandler RowProviderInit;

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event RowReadyEventHandler RowReady;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public SimpleFormWebPart()
	{
		base.PreRender += OnPreRender;
		if (Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("DefaultSimpleFormWebPartTitle");
		}
		if (Description.Length == 0)
		{
			Description = WebPartPageResource.GetString("DefaultSimpleFormWebPartDescription");
		}
	}

	public bool ShouldSerializeContentNode()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._content != _content;
		}
		return true;
	}

	private string[] FormFields()
	{
		if (_content == null)
		{
			return null;
		}
		if (!_hasParsedForFields && _fields == null)
		{
			_hasParsedForFields = true;
			ArrayList arrayList = new ArrayList();
			int num = 0;
			while (num < _content.Length)
			{
				num = _content.IndexOf('<', num);
				if (num < 0)
				{
					break;
				}
				TagParser tagParser = new TagParser(_content, num);
				if (!tagParser.IsValidTag || tagParser.Type == TagParser.TagType.None)
				{
					num++;
					continue;
				}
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
								foreach (string item in arrayList)
								{
									if (CaseInsensitiveComparer.Default.Compare(item, text2) == 0)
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
				num = tagParser.EndPos + 1;
			}
			if (arrayList.Count > 0)
			{
				_fields = new string[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					_fields[i] = (string)arrayList[i];
				}
			}
		}
		return _fields;
	}

	private void RepopulateFormFields(StringBuilder output)
	{
		if (_content == null)
		{
			return;
		}
		int num = 0;
		SelectState selectState = SelectState.ssClear;
		string[] array = null;
		while (num < _content.Length)
		{
			int num2 = num;
			num = _content.IndexOf('<', num);
			if (num < 0)
			{
				output.Append(_content, num2, _content.Length - num2);
				break;
			}
			output.Append(_content, num2, num - num2);
			TagParser tagParser = new TagParser(_content, num);
			if (!tagParser.IsValidTag || tagParser.Type == TagParser.TagType.None)
			{
				output.Append('<');
				num++;
				continue;
			}
			if (TagParser.TagType.Begin == tagParser.Type || TagParser.TagType.Empty == tagParser.Type)
			{
				tagParser.ParseName();
				if (selectState == SelectState.ssClear)
				{
					if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "input") == 0 || CaseInsensitiveComparer.Default.Compare(tagParser.Name, "textarea") == 0)
					{
						tagParser.ParseAttributes();
						if (tagParser.ContainsAttribute("name"))
						{
							string a = (string)tagParser.Attributes["type"];
							string text = base.Qualifier + (string)tagParser.Attributes["name"];
							string value = SPRequestParameterUtility.GetValue<string>(Context.Request, text, SPRequestParameterSource.Form);
							tagParser.ModifyAttribute("name", text);
							if (!base.BrowserDesignMode)
							{
								if (CaseInsensitiveComparer.Default.Compare(a, "checkbox") == 0)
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
								else if (CaseInsensitiveComparer.Default.Compare(a, "radio") == 0)
								{
									if (value != null)
									{
										string text2 = null;
										if (tagParser.Attributes.Contains("value"))
										{
											text2 = (string)tagParser.Attributes["value"];
										}
										string text3 = value;
										bool flag = tagParser.Attributes.Contains("checked");
										if (text2 != null && text3 == text2)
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
								else if (CaseInsensitiveComparer.Default.Compare(a, "button") != 0 && value != null)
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
							string text4 = base.Qualifier + (string)tagParser.Attributes["name"];
							tagParser.ModifyAttribute("name", text4);
							if (!base.BrowserDesignMode)
							{
								string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, text4, SPRequestParameterSource.Form);
								if (value2 != null)
								{
									selectState = SelectState.ssInSelect;
									array = ((tagParser.Attributes["multiple"] != null) ? value2.Split(',') : new string[1] { value2 });
								}
							}
						}
					}
				}
				else if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "option") == 0)
				{
					tagParser.ParseAttributes();
					tagParser.RemoveAttribute("selected");
					if (SelectState.ssInSelect == selectState)
					{
						string text5 = null;
						if (tagParser.Attributes.Contains("value"))
						{
							text5 = (string)tagParser.Attributes["value"];
						}
						string[] array2 = array;
						foreach (string text6 in array2)
						{
							if (text5 != null && text6 == text5)
							{
								tagParser.AddAttribute("selected", null);
								break;
							}
							if (!(text6 == _content.Substring(tagParser.EndPos + 1, text6.Length)))
							{
								continue;
							}
							int num3 = tagParser.EndPos + 1 + text6.Length;
							while (num3 < _content.Length)
							{
								char c = _content[num3++];
								if (!char.IsWhiteSpace(c))
								{
									if (c == '<')
									{
										tagParser.AddAttribute("selected", null);
									}
									break;
								}
							}
						}
					}
				}
			}
			else if (selectState != SelectState.ssClear && TagParser.TagType.End == tagParser.Type)
			{
				tagParser.ParseName();
				if (CaseInsensitiveComparer.Default.Compare(tagParser.Name, "select") == 0)
				{
					selectState = SelectState.ssClear;
				}
			}
			output.Append(tagParser.TagText);
			num = tagParser.EndPos + 1;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (_content == null)
		{
			if (base.RenderMode == RenderMode.Preview)
			{
				writer.WriteLine("[<em>SimpleFormWebPart</em>]<hr/><img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/fpvwRTL.gif" : "images/fpvw.gif")) + "\"/>");
			}
			else if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
			{
				writer.Write(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, Utility.BrowserIsNetscape(Context.Request.Browser) ? "SimpleFormPartDefaultMessageDownLevel" : "SimpleFormPartDefaultMessage")));
			}
			return;
		}
		string text = null;
		if (base.RenderMode == RenderMode.Browse)
		{
			StringBuilder stringBuilder = new StringBuilder(_content.Length * 2);
			RepopulateFormFields(stringBuilder);
			text = stringBuilder.ToString();
		}
		else
		{
			text = _content;
		}
		if (Page != null)
		{
			text = text.Replace("_SFSUBMIT_", Page.ClientScript.GetPostBackEventReference(this, "true"));
			text = text.Replace("_SFRESET_", Page.ClientScript.GetPostBackEventReference(this, "false"));
		}
		writer.Write(SPHttpUtility.NoEncode(text));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}

	private void OnPreRender(object sender, EventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		bool flag = false;
		if (base.WebPartManager != null)
		{
			flag = base.WebPartManager.CustomizationMode;
		}
		if ((flag || Utility.CheckForCustomToolpane(Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
		{
			SimpleFormToolPart simpleFormToolPart = new SimpleFormToolPart();
			simpleFormToolPart.AllowMinimize = !Utility.CheckForCustomToolpane(Page);
			return new ToolPart[2] { simpleFormToolPart, webPartToolPart };
		}
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		return new ToolPart[2]
		{
			new MessageToolPart(WebPartPageResource.GetString("SimpleFormToolPartCaption"), WebPartPageResource.GetString("SimpleFormToolPartNoRights")),
			webPartToolPart
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArg)
	{
		if (eventArg == "true")
		{
			_viewClicked = true;
		}
		else
		{
			_viewClicked = false;
		}
		ViewState["Clicked"] = _viewClicked;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void EnsureInterfaces()
	{
		if (FormFields() != null && FormFields().Length > 0)
		{
			RegisterInterface("SFWPRowProviderInterface", "IRowProvider", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("SimpleFormWebPartRowDataProviderGroupLabel"), WebPartPageResource.GetString("SimpleFormWebPartRowDataProviderGroupDescription"), allowCrossPageConnection: true);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override InitEventArgs GetInitEventArgs(string interfaceName)
	{
		string text;
		if ((text = interfaceName) != null && text == "SFWPRowProviderInterface")
		{
			RowProviderInitEventArgs e = new RowProviderInitEventArgs();
			e.FieldList = FormFields();
			return e;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		if (runAt != CanRunAt())
		{
			throw new Exception();
		}
		string text;
		if ((text = interfaceName) != null && text == "SFWPRowProviderInterface")
		{
			_rowProviderConnectedCount++;
			return;
		}
		throw new Exception();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationInit()
	{
		if (_rowProviderConnectedCount > 0)
		{
			if (this.RowProviderInit == null)
			{
				throw new Exception();
			}
			string[] array = FormFields();
			if (array != null && array.Length > 0)
			{
				RowProviderInitEventArgs e = new RowProviderInitEventArgs();
				e.FieldList = array;
				this.RowProviderInit(this, e);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationMain()
	{
		if (this.RowReady == null)
		{
			return;
		}
		RowReadyEventArgs e = new RowReadyEventArgs();
		string[] array = FormFields();
		if (ViewState != null && ViewState["Clicked"] != null)
		{
			_viewClicked = (bool)ViewState["Clicked"];
		}
		if (!_viewClicked || array == null)
		{
			e.SelectionStatus = "None";
			e.Rows = null;
		}
		else
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			e.SelectionStatus = "Standard";
			string[] array2 = array;
			foreach (string columnName in array2)
			{
				dataTable.Columns.Add(new DataColumn(columnName, typeof(string)));
			}
			DataRow dataRow = dataTable.NewRow();
			DataRow[] array3 = new DataRow[1] { dataRow };
			int num = array.Length;
			for (int j = 0; j < num; j++)
			{
				object value = SPRequestParameterUtility.GetValue<string>(Context.Request, base.Qualifier + array[j], SPRequestParameterSource.Form);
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
