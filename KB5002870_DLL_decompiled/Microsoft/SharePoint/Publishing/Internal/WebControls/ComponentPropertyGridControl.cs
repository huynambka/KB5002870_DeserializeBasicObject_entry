using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentPropertyGridControl : ComponentControl
{
	internal class CaseSensitiveStringComparer : IEqualityComparer<string>
	{
		public bool Equals(string s1, string s2)
		{
			if (s1 == null || s2 == null)
			{
				return false;
			}
			return s1.Equals(s2, StringComparison.Ordinal);
		}

		public int GetHashCode(string s)
		{
			return s.GetHashCode();
		}
	}

	internal const string PropertyValueString = "ComponentPropertyValue_";

	private string componentName;

	private TextBox customMarkupBox;

	private string customMarkupText = string.Empty;

	internal bool IsCustomMarkup { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		componentName = DesignUtilities.FetchReqiredParamFromQueryString(Page.Request, "ComponentName", "ComponentConfigureControls");
		if (string.Compare(componentName, "CustomMarkup", StringComparison.OrdinalIgnoreCase) == 0)
		{
			IsCustomMarkup = true;
		}
		EnsureChildControls();
		base.OnInit(e);
	}

	internal static void SetOverrideValues(HttpRequest request, Component component)
	{
		foreach (string key in request.Form.Keys)
		{
			if (key.StartsWith("ComponentPropertyValue_", StringComparison.OrdinalIgnoreCase))
			{
				ParsePropertyName(key, out var fullPropertyComponentName, out var _, out var propertyListName);
				if (IsNewValue(request, fullPropertyComponentName, propertyListName))
				{
					component.OverrideValues.Add(new KeyValuePair<string, string>(fullPropertyComponentName, propertyListName), request.Form[key]);
				}
			}
		}
	}

	internal static bool IsNewValue(string id)
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			string formValue = GetFormValue(HttpContext.Current.Request, id);
			if (!string.IsNullOrWhiteSpace(formValue))
			{
				return formValue.Equals("1", StringComparison.Ordinal);
			}
		}
		return false;
	}

	internal static bool IsNewValue(HttpRequest request, string fullPropertyComponentName, string propertyListName)
	{
		string formValue = GetFormValue(request, fullPropertyComponentName, propertyListName);
		if (!string.IsNullOrWhiteSpace(formValue))
		{
			return formValue.Equals("1", StringComparison.Ordinal);
		}
		return false;
	}

	internal static string GetFormValue(HttpRequest request, string fullPropertyComponentName, string propertyListName)
	{
		return GetFormValue(request, fullPropertyComponentName + ":" + propertyListName);
	}

	internal static string GetFormValue(HttpRequest request, string id)
	{
		return request.Form["sys_changed:" + id];
	}

	internal static void HandlePostback(Page page, Component componentObjInMaster, string[] changeValues)
	{
		if (!page.IsPostBack)
		{
			return;
		}
		HttpRequest request = page.Request;
		foreach (string key in request.Form.Keys)
		{
			if (!key.StartsWith("ComponentPropertyValue_", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			ParsePropertyName(key, out var fullPropertyComponentName, out var propertyComponentName, out var propertyListName);
			if (string.IsNullOrWhiteSpace(GetFormValue(request, fullPropertyComponentName, propertyListName)) || !changeValues.Contains(GetFormValue(request, fullPropertyComponentName, propertyListName), new CaseSensitiveStringComparer()))
			{
				continue;
			}
			foreach (XElement item in from c in componentObjInMaster.MarkupTree.DescendantNodesAndSelf().OfType<XElement>().AsParallel()
				where c.Name.LocalName.Equals(propertyComponentName, StringComparison.OrdinalIgnoreCase)
				select c)
			{
				XAttribute xAttribute = null;
				using (IEnumerator<XAttribute> enumerator3 = (from t in item.Attributes().OfType<XAttribute>().AsParallel()
					where t.Name.LocalName.Equals(propertyListName, StringComparison.OrdinalIgnoreCase)
					select t).GetEnumerator())
				{
					if (enumerator3.MoveNext())
					{
						XAttribute current2 = enumerator3.Current;
						xAttribute = current2;
					}
				}
				xAttribute?.Remove();
				item.SetAttributeValue(propertyListName, request.Form[key]);
			}
		}
	}

	internal static void ParsePropertyName(string key, out string fullPropertyComponentName, out string propertyComponentName, out string propertyListName)
	{
		checked
		{
			fullPropertyComponentName = key.Substring("ComponentPropertyValue_".Length, key.IndexOf(':') - "ComponentPropertyValue_".Length);
			propertyComponentName = fullPropertyComponentName.Substring(fullPropertyComponentName.LastIndexOf(".", StringComparison.OrdinalIgnoreCase) + 1);
			propertyListName = key.Substring(key.IndexOf(":", StringComparison.OrdinalIgnoreCase) + 1);
		}
	}

	private void AddGridControl(ComponentPropertyGroupCollection groupCollection)
	{
		Literal literal = new Literal();
		literal.Text = "<h2>" + Resources.GetFormattedString("HtmlDesignGridViewHeader", base.Component.Name, groupCollection.Control.GetType().Name) + "</h2><br/>";
		Controls.Add(literal);
		GridView gridView = new PropertyGridView();
		gridView.DataSource = groupCollection;
		gridView.DataBind();
		Controls.Add(gridView);
		Literal literal2 = new Literal();
		literal2.Text = "<br/>";
		Controls.Add(literal2);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		bool flag = IsCustomMarkup;
		if (IsCustomMarkup)
		{
			Panel panel = new Panel();
			customMarkupBox = new TextBox();
			customMarkupBox.Rows = 10;
			customMarkupBox.Columns = 50;
			customMarkupBox.ID = "CustomMarkupTextArea";
			customMarkupBox.CssClass = "ms-textbox-cusomsnippet";
			customMarkupBox.TextMode = TextBoxMode.MultiLine;
			customMarkupBox.Text = customMarkupText;
			panel.Controls.Add(customMarkupBox);
			Controls.Add(panel);
		}
		else
		{
			IList<ComponentPropertyGroupCollection> propertyGroupCollection = base.Component.GetPropertyGroupCollection();
			if (propertyGroupCollection.Count > 0)
			{
				flag = true;
				Controls.Add(new HtmlGenericControl("br"));
				AddButton(Resources.GetString("HtmlDesignGridViewGenerate"), updateAction: true);
				AddButton(Resources.GetString("HtmlDesignGridViewReset"), updateAction: false);
				Controls.Add(new HtmlGenericControl("br"));
			}
			foreach (ComponentPropertyGroupCollection item in propertyGroupCollection)
			{
				AddGridControl(item);
			}
			if (propertyGroupCollection.Count == 0)
			{
				Literal literal = new Literal();
				literal.Text = "<br/><br/><h3 class=\"ms-standardheader ms-sectionheader ms-htmldesign-propertyname\">" + Resources.GetString("HtmlDesignGridViewNoCustomization") + "</h3>";
				Controls.Add(literal);
			}
		}
		if (flag)
		{
			AddButton(Resources.GetString("HtmlDesignGridViewGenerate"), updateAction: true);
			AddButton(Resources.GetString("HtmlDesignGridViewReset"), updateAction: false);
		}
	}

	internal void AddButton(string text, bool updateAction)
	{
		HtmlInputSubmit htmlInputSubmit = new HtmlInputSubmit();
		if (updateAction)
		{
			htmlInputSubmit.Name = "Update";
			htmlInputSubmit.Attributes["onclick"] = "document.getElementById('ComponentSnippetTextBox').disabled = true; document.getElementById('MsCopyButtonDiv').style.display = 'none'; return true;";
		}
		else
		{
			htmlInputSubmit.Name = "Reset";
			htmlInputSubmit.Attributes["onclick"] = "window.location = window.location; return false;";
		}
		htmlInputSubmit.Value = text;
		Controls.Add(htmlInputSubmit);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (Page.IsPostBack && IsCustomMarkup)
		{
			HttpRequest request = Page.Request;
			foreach (string key in request.Form.Keys)
			{
				if (key.EndsWith("CustomMarkupTextArea", StringComparison.OrdinalIgnoreCase))
				{
					customMarkupText = request.Form[key];
					base.Component.Snippet = DesignUtilities.FixupCustomMarkupSnippet(customMarkupText, base.Component.Name);
				}
			}
		}
		base.OnLoad(e);
	}
}
