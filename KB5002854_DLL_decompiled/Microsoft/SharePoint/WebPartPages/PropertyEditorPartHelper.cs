using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class PropertyEditorPartHelper
{
	internal delegate void UpdateTableDelegate(ref bool succeeded);

	internal UpdateTableDelegate UpdateTables;

	private HashSet _expandIndexes;

	private HashSet _expandNames;

	private List<PropertyGridTable> m_tableList;

	protected List<PropertyGridTable> TableList => m_tableList;

	internal static ArrayList GetCategoryNames()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(WebPartPageResource.GetString("Appearance"));
		arrayList.Add(WebPartPageResource.GetString("Layout"));
		arrayList.Add(WebPartPageResource.GetString("Advanced"));
		return arrayList;
	}

	internal void CreatePropertyGrid(SPEditorPartProperty[] propsCol, ControlCollection controlCollection, System.Web.UI.WebControls.WebParts.WebPart targetWebPart, string qualifier, Dictionary<string, ExtendedPropertyInfo> propInfos)
	{
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string text = WebPartPageResource.GetString("Miscellaneous");
		ArrayList categoryNames = GetCategoryNames();
		foreach (SPEditorPartProperty sPEditorPartProperty in propsCol)
		{
			string text2 = sPEditorPartProperty.Category;
			if (text2 == null || text2.Length == 0 || text2 == "Misc")
			{
				text2 = text;
			}
			if (categoryNames.Contains(text2))
			{
				text2 = text;
			}
			if (!hashtable.ContainsKey(text2))
			{
				arrayList.Add(text2);
				hashtable[text2] = new ArrayList();
			}
			((ArrayList)hashtable[text2]).Add(sPEditorPartProperty);
		}
		if (arrayList.Contains(text))
		{
			arrayList.Remove(text);
			arrayList.Add(text);
		}
		int num = 1;
		foreach (string item in arrayList)
		{
			PropertyGridTable propertyGridTable = new PropertyGridTable(targetWebPart, qualifier + "_TABLE_" + num);
			PropertySheetRow propertySheetRow = null;
			foreach (SPEditorPartProperty item2 in (ArrayList)hashtable[item])
			{
				propertySheetRow = propertyGridTable.AddRow(item2);
				if (propertySheetRow != null && propInfos != null && propInfos.TryGetValue(item2.Name, out var value))
				{
					propertySheetRow.SetBuilderData(targetWebPart, value);
				}
			}
			if (propertySheetRow != null)
			{
				propertySheetRow.ShowDivider = false;
			}
			AddTable(propertyGridTable);
			bool expandedByDefault = ShouldExpand(num - 1) || ShouldExpand(item);
			TPPanel child = new TPPanel(item, propertyGridTable, expandedByDefault);
			controlCollection.Add(child);
			num++;
		}
	}

	internal PropertyEditorPartHelper()
	{
		m_tableList = new List<PropertyGridTable>();
		_expandIndexes = new HashSet();
		_expandNames = new HashSet();
	}

	internal virtual bool ApplyChanges()
	{
		bool flag = true;
		foreach (PropertyGridTable table in m_tableList)
		{
			try
			{
				table.Commit();
			}
			catch (Exception ex)
			{
				if (ex is SecurityException || ex is PolicyException)
				{
					throw;
				}
				flag = false;
			}
		}
		if (!flag)
		{
			throw new Exception();
		}
		return flag;
	}

	internal virtual void SyncChanges()
	{
		if (UpdateTables != null)
		{
			bool succeeded = true;
			UpdateTables(ref succeeded);
			if (!succeeded)
			{
				HandlePropertyToControlException();
			}
		}
	}

	protected virtual void HandlePropertyToControlException()
	{
	}

	public void AddTable(PropertyGridTable table)
	{
		if (UpdateTables == null)
		{
			UpdateTables = table.UpdateUI;
		}
		else
		{
			UpdateTables = (UpdateTableDelegate)Delegate.Combine(UpdateTables, new UpdateTableDelegate(table.UpdateUI));
		}
		m_tableList.Add(table);
	}

	public bool ShouldExpand(int categoryIndex)
	{
		return _expandIndexes.Contains(categoryIndex);
	}

	public void Expand(int categoryIndex)
	{
		_expandIndexes.Add(categoryIndex);
	}

	public void Expand(string categoryName)
	{
		_expandNames.Add(categoryName);
	}

	public bool ShouldExpand(string categoryName)
	{
		return _expandNames.Contains(categoryName);
	}
}
