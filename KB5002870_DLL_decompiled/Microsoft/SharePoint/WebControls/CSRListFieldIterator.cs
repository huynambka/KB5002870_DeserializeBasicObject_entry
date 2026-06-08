using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CSRListFieldIterator : ListFieldIterator
{
	protected override string DefaultTemplateName => "CSRListFieldIterator";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (base.ClientFormManager != null)
		{
			base.ClientFormManager.PureCSRForm = true;
		}
	}

	protected override bool IsFieldExcluded(SPField field)
	{
		if (base.IsFieldExcluded(field))
		{
			return true;
		}
		return !field.HasClientFieldTemplate;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (base.ItemContext == null || base.ItemContext.FormContext == null || base.ItemContext.FormContext.ClientFormManager == null)
		{
			return;
		}
		if (ControlTemplate == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "CSRListFieldIteratorNotFound"));
		}
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		int count = base.Fields.Count;
		for (int i = 0; i < count; i++)
		{
			SPField sPField = base.Fields[i];
			if (!IsFieldExcluded(sPField))
			{
				string internalName = sPField.InternalName;
				string text = base.ControlMode.ToString();
				string key = internalName + text;
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = true;
					TemplateContainer templateContainer = new TemplateContainer();
					Controls.Add(templateContainer);
					templateContainer.FieldName = internalName;
					templateContainer.ItemContext = base.ItemContext;
					templateContainer.ControlMode = base.ControlMode;
					ControlTemplate.InstantiateIn(templateContainer);
				}
			}
		}
		switch (base.ItemContext.FormContext.FormMode)
		{
		default:
			base.ItemContext.FormContext.IsMixedModeForm = true;
			break;
		case SPControlMode.Display:
			break;
		case SPControlMode.New:
			return;
		}
		string text2 = SPControlMode.Display.ToString();
		string[] array = new string[4] { "Author", "Editor", "Created", "Modified" };
		foreach (string text3 in array)
		{
			string key2 = text3 + text2;
			if (!dictionary.ContainsKey(key2))
			{
				TemplateContainer templateContainer2 = new TemplateContainer();
				Controls.Add(templateContainer2);
				templateContainer2.ControlMode = SPControlMode.Display;
				templateContainer2.FieldName = text3;
				templateContainer2.ItemContext = base.ItemContext;
				ControlTemplate.InstantiateIn(templateContainer2);
			}
		}
	}

	internal bool FieldEnabledForClientForm(SPField fld)
	{
		return !IsFieldExcluded(fld);
	}
}
