using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal sealed class CrawledPropertyPageHelper
{
	private readonly ICrawledPropertyPage page;

	private readonly Control control;

	private readonly Func<string, string> formatUrlDelegate;

	private readonly SearchObjectLevel? level;

	public CrawledPropertyPageHelper(ICrawledPropertyPage page, Control control, Func<string, string> formatUrlDelegate, SearchObjectLevel? level)
	{
		this.page = page;
		this.control = control;
		this.formatUrlDelegate = formatUrlDelegate;
		this.level = level;
	}

	public void OnLoad()
	{
		page.SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledProperties);
		page.Property = ResolvePropertyFromRequest();
		if (page.Property == null)
		{
			return;
		}
		if (!control.Page.IsPostBack)
		{
			page.ParentUrlHiddenTextBox.Text = DetermineParentUri();
			page.PageTitle.Text = page.Title;
			page.PageHeader.Text = page.Title;
			page.NameAndInformation.Text = GetNameAndInfoLabelText();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ManagedPropertyInfo mappedManagedProperty in page.Property.MappedManagedProperties)
			{
				string asFriendlyName = SchemaUtilities.GetAsFriendlyName(mappedManagedProperty);
				page.MappedPropertiesListBox.Items.Add(new ListItem(asFriendlyName, mappedManagedProperty.Name));
				stringBuilder.Append("\"");
				stringBuilder.Append(mappedManagedProperty.Name);
				stringBuilder.Append("\" ");
			}
			page.MappingsHiddenTextBox.Text = stringBuilder.ToString();
			page.DeletedMappingsHiddenTextBox.Text = string.Empty;
			((CheckBox)(object)page.MapToContentCheckBox).Checked = page.Property.IsMappedToContents;
		}
		CreateClientScript();
		AttachClientScriptToControls();
		if (page.Property != null && page.Property.IsImplicit)
		{
			page.OkButton.Click += PromoteProperty;
		}
		else
		{
			page.OkButton.Click += UpdateMappings;
		}
	}

	public void DisplayError(string message, bool canRetry)
	{
		page.PageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(message);
		if (!canRetry)
		{
			page.MappedPropertiesListBox.Enabled = false;
			page.AddMappingButton.Enabled = false;
			page.RemoveMappingButton.Enabled = false;
			((WebControl)(object)page.MapToContentCheckBox).Enabled = false;
			page.OkButton.Enabled = false;
			page.CancelButton.OnClientClick = "history.back(); return false;";
		}
	}

	public CrawledPropertyInfo ResolvePropertyFromRequest()
	{
		HttpRequest request = HttpContext.Current.Request;
		string text = request.QueryString["propertyset"];
		string text2 = request.QueryString["property"];
		if (text == null || text2 == null)
		{
			DisplayError(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperty_Error_BadParameters_Text), canRetry: false);
			return null;
		}
		try
		{
			Guid propertySet = new Guid(text);
			return page.SchemaMgr.GetCrawledProperty(propertySet, text2, 0, includeManagedMappedProperties: true);
		}
		catch (SchemaException ex)
		{
			DisplayError(ex.Message, canRetry: false);
			return null;
		}
		catch (Exception)
		{
			DisplayError(StringResourceManager.GetString(LocStringId.Schema_UnknownError), canRetry: false);
			return null;
		}
	}

	public string DetermineParentUri()
	{
		Uri urlReferrer = HttpContext.Current.Request.UrlReferrer;
		if (!(urlReferrer != null) || !SPUtility.RedirectValidate(urlReferrer.ToString(), HttpContext.Current))
		{
			return formatUrlDelegate("listcrawledproperties.aspx?category=" + SPHttpUtility.UrlKeyValueEncode(page.Property.CategoryName));
		}
		return urlReferrer.ToString();
	}

	public string GetNameAndInfoLabelText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperty_NameAndInformation_PropertyName_Label));
		stringBuilder.Append("&nbsp;");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(page.Property.Name));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperty_NameAndInformation_Category_Label));
		stringBuilder.Append(SPHttpUtility.HtmlEncode(page.Property.CategoryName));
		stringBuilder.Append("<br/>");
		stringBuilder.Append(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperty_NameAndInformation_PropertySetID_Label));
		stringBuilder.Append(page.Property.Propset.ToString("D"));
		return stringBuilder.ToString();
	}

	public void CreateClientScript()
	{
		string value = SPHttpUtility.EcmaScriptStringLiteralEncode(page.MappedPropertiesListBox.ClientID);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(formatUrlDelegate("selectmanagedproperty.aspx"));
		stringBuilder.Append("&property=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(page.Property.Name));
		string text = stringBuilder.ToString();
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    function AddMappingCallback(returnValue)\r\n                    {\r\n                        if (returnValue != null) {\r\n                            document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("').options.add(new Option(returnValue[0], returnValue[1]));\r\n                            AdjustEnablementOfButtons();\r\n                            RecordListBoxItems();\r\n                        }\r\n                    }\r\n\r\n                    function pdialog(pagename)\r\n                    {\r\n                        var options = { width:495 };\r\n                        SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(pagename, options, pdialogCallback, null); });\r\n                    }\r\n\r\n                    function pdialogCallback(dialogResult, returnValue)\r\n                    {\r\n                        if (dialogResult == 1)\r\n                        {\r\n                            AddMappingCallback(returnValue);\r\n                        }\r\n                    }\r\n\r\n                    function AddMapping()\r\n                    {\r\n                        pdialog('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		stringBuilder.Append("');\r\n                    }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__AddMapping", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function RemoveMapping()\r\n                        {\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("');\r\n                            var i = listBox.selectedIndex;\r\n                            if (i != -1)\r\n                            {\r\n                                var li = listBox.options[i];\r\n                                //listBox.options.remove(i);\r\n                                listBox.options[i] = null;\r\n                                RecordListBoxItems();\r\n                                var deletedMappingsTextBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.DeletedMappingsHiddenTextBox.ClientID));
		stringBuilder.Append("');\r\n                                deletedMappingsTextBox.value = deletedMappingsTextBox.value + '\"' + li.value + '\" ';\r\n                                AdjustEnablementOfButtons();\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__RemoveMapping__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function RecordListBoxItems()\r\n                        {\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("');\r\n                            var mappingsTextBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.MappingsHiddenTextBox.ClientID));
		stringBuilder.Append("');\r\n                            mappingsTextBox.value = '';\r\n                            for (var i = 0; i < listBox.options.length; ++i)\r\n                            {\r\n                                mappingsTextBox.value = mappingsTextBox.value + '\"' + listBox.options[i].value + '\" ';\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__RecordListBoxItems__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function AdjustEnablementOfButtons()\r\n                        {");
		stringBuilder.Append(" var listBox = document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("');\r\n                                    var i = listBox.selectedIndex;\r\n                                    document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.RemoveMappingButton.ClientID));
		stringBuilder.Append("').disabled = (i == -1);");
		stringBuilder.Append("}");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__AdjustEnablementOfButtons__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function Cancel()\r\n                        {\r\n                            window.location = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.ParentUrlHiddenTextBox.ClientID));
		stringBuilder.Append("').value;\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__Cancel__", stringBuilder.ToString());
	}

	public void AttachClientScriptToControls()
	{
		page.AddMappingButton.OnClientClick = "AddMapping(); return false";
		page.RemoveMappingButton.OnClientClick = "RemoveMapping(); return false";
		page.CancelButton.OnClientClick = "Cancel(); return false";
	}

	public void SyncListBoxWithClient()
	{
		page.MappedPropertiesListBox.Items.Clear();
		string text = page.MappingsHiddenTextBox.Text;
		int num = text.IndexOf('"');
		while (num != -1)
		{
			num++;
			int num2 = text.IndexOf('"', num);
			string name = text.Substring(num, num2 - num);
			ManagedPropertyInfo property = page.Property.MappedManagedProperties.SingleOrDefault((ManagedPropertyInfo x) => x.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)) ?? page.SchemaMgr.GetManagedProperty(name);
			string asFriendlyName = SchemaUtilities.GetAsFriendlyName(property);
			page.MappedPropertiesListBox.Items.Add(new ListItem(asFriendlyName, name));
			num = text.IndexOf('"', num2 + 1);
		}
	}

	public void PromoteProperty(object sender, EventArgs e)
	{
		try
		{
			SyncListBoxWithClient();
			if (ShouldPromoteProperty())
			{
				ManagedPropertyInfo managedPropertyInfo = page.Property.MappedManagedProperties.SingleOrDefault();
				page.Property.MappedManagedProperties = new List<ManagedPropertyInfo>();
				for (int i = 0; i < page.MappedPropertiesListBox.Items.Count; i++)
				{
					if (managedPropertyInfo != null && page.MappedPropertiesListBox.Items[i].Value.Equals(managedPropertyInfo.Name))
					{
						page.Property.MappedManagedProperties.Add(managedPropertyInfo);
					}
					else
					{
						page.Property.MappedManagedProperties.Add(page.SchemaMgr.GetManagedProperty(page.MappedPropertiesListBox.Items[i].Value));
					}
				}
				page.Property.IsMappedToContents = ((CheckBox)(object)page.MapToContentCheckBox).Checked;
				page.SchemaMgr.PromoteImplicitCrawledProperty(page.Property);
			}
			RedirectToCrawledPropertyList();
		}
		catch (SchemaException ex)
		{
			DisplayError(ex.Message, canRetry: false);
		}
		catch (Exception ex2)
		{
			DisplayError(SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_Error_CouldNotSave_FormatText, ex2.Message), canRetry: false);
		}
	}

	public void UpdateMappings(object sender, EventArgs e)
	{
		try
		{
			SyncListBoxWithClient();
			List<string> list = new List<string>();
			string text = page.DeletedMappingsHiddenTextBox.Text;
			int num = text.IndexOf('"');
			while (num != -1)
			{
				num++;
				int num2 = text.IndexOf('"', num);
				string item = text.Substring(num, num2 - num);
				list.Add(item);
				num = text.IndexOf('"', num2 + 1);
			}
			foreach (string item3 in list)
			{
				ManagedPropertyInfo managedProperty = page.SchemaMgr.GetManagedProperty(item3);
				if (managedProperty.MappingDisallowed)
				{
					DisplayError(SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperty_Error_MappingDisallowed_FormatText, managedProperty.Name), canRetry: true);
					return;
				}
			}
			foreach (string item4 in list)
			{
				ManagedPropertyInfo managedProperty2 = page.SchemaMgr.GetManagedProperty(item4);
				IList<MappingInfo> managedPropertyMappings = page.SchemaMgr.GetManagedPropertyMappings(managedProperty2);
				page.SchemaMgr.SetManagedPropertyMappings(managedProperty2, managedPropertyMappings.Where((MappingInfo m) => m.CrawledPropset != page.Property.Propset || m.CrawledPropertyName != page.Property.Name || m.ManagedPid != managedProperty2.Pid));
			}
			foreach (ListItem item5 in page.MappedPropertiesListBox.Items)
			{
				ManagedPropertyInfo managedProperty3 = page.SchemaMgr.GetManagedProperty(item5.Value);
				if (!managedProperty3.MappingDisallowed)
				{
					IList<MappingInfo> managedPropertyMappings2 = page.SchemaMgr.GetManagedPropertyMappings(managedProperty3);
					List<MappingInfo> list2 = new List<MappingInfo>(managedPropertyMappings2);
					if (!managedPropertyMappings2.Any((MappingInfo m) => m.CrawledPropset == page.Property.Propset && m.CrawledPropertyName == page.Property.Name && m.ManagedPid == managedProperty3.Pid))
					{
						MappingInfo item2 = new MappingInfo(page.Property.Propset, page.Property.Name, managedProperty3.Pid);
						list2.Add(item2);
						page.SchemaMgr.SetManagedPropertyMappings(managedProperty3, list2);
					}
				}
			}
			page.Property.IsMappedToContents = ((CheckBox)(object)page.MapToContentCheckBox).Checked;
			page.SchemaMgr.UpdateCrawledProperty(page.Property);
			RedirectToCrawledPropertyList();
		}
		catch (SchemaException ex)
		{
			DisplayError(ex.Message, canRetry: false);
		}
		catch (Exception ex2)
		{
			DisplayError(SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_Error_CouldNotSave_FormatText, ex2.Message), canRetry: false);
		}
	}

	public void ApplyInputRestrictionPolicy()
	{
		SearchObjectLevel? searchObjectLevel = level;
		if (searchObjectLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && searchObjectLevel.HasValue)
		{
			page.MappedPropertiesListBox.Enabled = false;
			page.MappedPropertiesListBox.Attributes.Add("disabled", "disabled");
			page.AddMappingButton.Enabled = false;
			page.RemoveMappingButton.Enabled = false;
			page.OkButton.Enabled = false;
			((WebControl)(object)page.MapToContentCheckBox).Enabled = false;
		}
		if (level == SearchObjectLevel.SPSite || level == SearchObjectLevel.SPSiteSubscription)
		{
			((WebControl)(object)page.MapToContentCheckBox).Enabled = false;
		}
	}

	private void RedirectToCrawledPropertyList()
	{
		if (SPUtility.RedirectValidate(page.ParentUrlHiddenTextBox.Text, HttpContext.Current))
		{
			SPUtility.Redirect(page.ParentUrlHiddenTextBox.Text, (SPRedirectFlags)96, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect(formatUrlDelegate("listcrawledproperties.aspx?category=" + SPHttpUtility.UrlKeyValueEncode(page.Property.CategoryName)), (SPRedirectFlags)96, HttpContext.Current);
		}
	}

	private bool ShouldPromoteProperty()
	{
		if (page.MappedPropertiesListBox.Items.Count == page.Property.MappedManagedProperties.Count && (page.Property.MappedManagedProperties.Count < 1 || page.MappedPropertiesListBox.Items.FindByValue(AutoCreatedPropertyUtils.CrawledPropertyNameToManagedPropertyName(page.Property.Name)) != null))
		{
			return page.Property.IsMappedToContents != ((CheckBox)(object)page.MapToContentCheckBox).Checked;
		}
		return true;
	}
}
