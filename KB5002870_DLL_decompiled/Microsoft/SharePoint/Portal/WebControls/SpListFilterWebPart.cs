using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SpListFilterWebPart : MultiValuedUserInputFilterWebPart
{
	private PersistableSharePointUri listUri;

	private Guid valueFieldGuid;

	private Guid descriptionFieldGuid;

	private Guid viewGuid;

	private SpListFilterValuesPicker picker;

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected override bool AutoPostBack
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return picker.AutoPostBack;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			picker.AutoPostBack = value;
		}
	}

	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ListUrl
	{
		get
		{
			if (listUri != null)
			{
				return listUri.PersistableUrl.ToString();
			}
			return string.Empty;
		}
		set
		{
			listUri = PersistableSharePointUri.Create(value);
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public Guid ValueFieldGuid
	{
		get
		{
			return valueFieldGuid;
		}
		set
		{
			valueFieldGuid = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public Guid ViewGuid
	{
		get
		{
			return viewGuid;
		}
		set
		{
			viewGuid = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public Guid DescriptionFieldGuid
	{
		get
		{
			return descriptionFieldGuid;
		}
		set
		{
			descriptionFieldGuid = value;
		}
	}

	public override bool FilterConfigured
	{
		get
		{
			if (listUri != null && valueFieldGuid != Guid.Empty)
			{
				return base.FilterConfigured;
			}
			return false;
		}
	}

	protected override string UpdateSelectedValuesScript
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return picker.UpdatePickerValuesScriptFunction;
		}
	}

	public override void ClearCachedState()
	{
		((Control)(object)this).EnsureChildControls();
		picker.SelectedItems.Clear();
		base.ClearCachedState();
	}

	internal static SPView GetSelectedView(SPList list, Guid viewId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val = item;
			if (val.ID == viewId)
			{
				return val;
			}
		}
		return null;
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		ListUrlEditor listUrlEditor = new ListUrlEditor();
		ListViewEditor listViewEditor = new ListViewEditor(listUrlEditor);
		controlCollection.Add(listUrlEditor);
		controlCollection.Add(listViewEditor);
		controlCollection.Add(new ListValueColumnEditor(listViewEditor));
		controlCollection.Add(new ListDescriptionColumnEditor(listViewEditor));
		ControlCollection controlCollection2 = customEditorPart.EnsureGrouping(StringResourceManager.GetString((LocStringId)2164));
		controlCollection2.Add(new DefaultValueEditor());
		controlCollection2.Add(new ShowEmptyEditor());
		controlCollection2.Add(new AllowMultipleSelectionsEditor());
	}

	protected override string[] GetUserSelectedValues()
	{
		((Control)(object)this).EnsureChildControls();
		return FilterValues.PairsToValues(picker.SelectedItems);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		picker = new SpListFilterValuesPicker();
		picker.ID = "SpListPicker";
		picker.OnValueChangedClientScript = "SetApplyFiltersToActiveIfPresent();";
		base.Controls.Add(picker);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		if (FilterConfigured)
		{
			picker.Width = base.FilterMainControlWidth;
			SpListFilterValuesPickerContext configuration = picker.Configuration;
			configuration.ListUrl = listUri.AlternateAccessUrl.ToString();
			configuration.ViewGuid = ViewGuid;
			configuration.ValueFieldGuid = ValueFieldGuid;
			configuration.DescriptionFieldGuid = DescriptionFieldGuid;
			configuration.ShowEmptyValue = ShowEmptyValue;
			configuration.MultiValue = AllowMultipleSelections;
			EnsureDefaultPickerValues(picker.SelectedItems);
		}
		base.OnPreRender(e);
	}

	protected override ResolutionResult GetResolutionValueProvider(out ResolutionValueProvider provider)
	{
		provider = null;
		SPSite site;
		SPList listFromUrl = GetListFromUrl(ListUrl, out site);
		if (listFromUrl == null)
		{
			return ResolutionResult.Error;
		}
		try
		{
			Guid displayGuid = DescriptionFieldGuid;
			if (displayGuid == Guid.Empty)
			{
				displayGuid = ValueFieldGuid;
			}
			SPField valueField = listFromUrl.Fields[ValueFieldGuid];
			SPField displayField = listFromUrl.Fields[displayGuid];
			SPView selectedView = GetSelectedView(listFromUrl, ViewGuid);
			IEnumerable enumerable = null;
			if (selectedView == null)
			{
				SPField[] fields = (SPField[])(object)((valueField != displayField) ? new SPField[2] { valueField, displayField } : new SPField[1] { valueField });
				enumerable = GetListItems(listFromUrl, fields);
			}
			else
			{
				enumerable = (IEnumerable)listFromUrl.GetItems(selectedView);
			}
			IEnumerator e = enumerable.GetEnumerator();
			provider = delegate(out string value, out string description)
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected O, but got Unknown
				if (e.MoveNext())
				{
					SPListItem val = (SPListItem)e.Current;
					value = valueField.GetFieldValueAsText(val[ValueFieldGuid]);
					description = displayField.GetFieldValueAsText(val[displayGuid]);
					return true;
				}
				value = (description = null);
				return false;
			};
			return ResolutionResult.Success;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(930642540u, ULSCat.msoulscat_SPS_BusinessData, ex);
			return ResolutionResult.Error;
		}
		finally
		{
			site.Close();
		}
	}

	internal static List<SPListItem> GetListItems(SPList kpiList, params SPField[] fields)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		if (kpiList == null)
		{
			return null;
		}
		List<SPListItem> list = new List<SPListItem>();
		if (kpiList.ItemCount >= 0)
		{
			SPQuery val = new SPQuery();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPField val2 in fields)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\"/>", new object[1] { val2.InternalName }));
			}
			val.ViewFields = stringBuilder.ToString();
			val.RowLimit = 200u;
			val.ViewAttributes = "Scope=\"Recursive\"";
			string query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
			val.Query = query;
			int num = 200;
			while (num == 200)
			{
				SPListItemCollection items = kpiList.GetItems(val);
				val.ListItemCollectionPosition = items.ListItemCollectionPosition;
				foreach (SPListItem item2 in (SPBaseCollection)items)
				{
					SPListItem item = item2;
					list.Add(item);
				}
				num = ((SPBaseCollection)items).Count;
			}
		}
		return list;
	}

	protected override string SerializeConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ListUrl=" + ListUrl + ";");
		stringBuilder.Append(string.Concat("DescriptionFieldGuid=", DescriptionFieldGuid, ";"));
		stringBuilder.Append(string.Concat("ValueFieldGuid=", ValueFieldGuid, ";"));
		return stringBuilder.ToString();
	}

	internal static SPList GetListFromUrl(string url, out SPSite site)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		site = null;
		SPList val = null;
		Exception ex = null;
		if (!string.IsNullOrEmpty(url))
		{
			SPWeb val2 = null;
			try
			{
				PersistableSharePointUri persistableSharePointUri = PersistableSharePointUri.Create(url);
				site = new SPSite(persistableSharePointUri.AlternateAccessUrl.ToString());
				val2 = site.OpenWeb();
				try
				{
					val = val2.GetList(url);
				}
				catch (Exception ex2)
				{
					ex = ex2;
					try
					{
						val = val2.GetListFromUrl(url);
					}
					catch
					{
						object obj2 = val2.GetObject(url);
						if (obj2 != null)
						{
							if (obj2 is SPList)
							{
								val = (SPList)obj2;
							}
							else if (obj2 is SPFolder)
							{
								val = val2.Lists[((SPFolder)obj2).ContainingDocumentLibrary];
							}
							else if (obj2 is SPListItem)
							{
								val = ((SPListItem)obj2).ParentList;
							}
							else if (obj2 is SPFile)
							{
								val = ((SPFile)obj2).Item.ParentList;
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ex = ex3;
			}
			if (val == null)
			{
				if (site != null)
				{
					site.Close();
					site = null;
				}
				string text = "Could not get the list for URL " + url;
				if (ex != null)
				{
					text = text + " -- an exception occurred: " + ex.ToString();
				}
				ULS.SendTraceTag(930642541u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, text);
			}
		}
		return val;
	}
}
