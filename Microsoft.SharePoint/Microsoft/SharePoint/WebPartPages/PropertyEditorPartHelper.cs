using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EAF RID: 11951
	internal class PropertyEditorPartHelper
	{
		// Token: 0x0601CE6A RID: 118378 RVA: 0x009E0FD4 File Offset: 0x009DF1D4
		internal static ArrayList GetCategoryNames()
		{
			return new ArrayList
			{
				WebPartPageResource.GetString("Appearance"),
				WebPartPageResource.GetString("Layout"),
				WebPartPageResource.GetString("Advanced")
			};
		}

		// Token: 0x0601CE6B RID: 118379 RVA: 0x009E101C File Offset: 0x009DF21C
		internal void CreatePropertyGrid(SPEditorPartProperty[] propsCol, ControlCollection controlCollection, WebPart targetWebPart, string qualifier, Dictionary<string, ExtendedPropertyInfo> propInfos)
		{
			ArrayList arrayList = new ArrayList();
			Hashtable hashtable = new Hashtable();
			string @string = WebPartPageResource.GetString("Miscellaneous");
			ArrayList categoryNames = PropertyEditorPartHelper.GetCategoryNames();
			foreach (SPEditorPartProperty speditorPartProperty in propsCol)
			{
				string text = speditorPartProperty.Category;
				if (text == null || text.Length == 0 || text == "Misc")
				{
					text = @string;
				}
				if (categoryNames.Contains(text))
				{
					text = @string;
				}
				if (!hashtable.ContainsKey(text))
				{
					arrayList.Add(text);
					hashtable[text] = new ArrayList();
				}
				((ArrayList)hashtable[text]).Add(speditorPartProperty);
			}
			if (arrayList.Contains(@string))
			{
				arrayList.Remove(@string);
				arrayList.Add(@string);
			}
			int num = 1;
			foreach (object obj in arrayList)
			{
				string text2 = (string)obj;
				PropertyGridTable propertyGridTable = new PropertyGridTable(targetWebPart, qualifier + "_TABLE_" + num);
				PropertySheetRow propertySheetRow = null;
				foreach (object obj2 in ((ArrayList)hashtable[text2]))
				{
					SPEditorPartProperty speditorPartProperty2 = (SPEditorPartProperty)obj2;
					propertySheetRow = propertyGridTable.AddRow(speditorPartProperty2);
					ExtendedPropertyInfo extendedPropertyInfo;
					if (propertySheetRow != null && propInfos != null && propInfos.TryGetValue(speditorPartProperty2.Name, out extendedPropertyInfo))
					{
						propertySheetRow.SetBuilderData(targetWebPart, extendedPropertyInfo);
					}
				}
				if (propertySheetRow != null)
				{
					propertySheetRow.ShowDivider = false;
				}
				this.AddTable(propertyGridTable);
				bool flag = this.ShouldExpand(num - 1) || this.ShouldExpand(text2);
				TPPanel tppanel = new TPPanel(text2, propertyGridTable, flag);
				controlCollection.Add(tppanel);
				num++;
			}
		}

		// Token: 0x0601CE6C RID: 118380 RVA: 0x009E121C File Offset: 0x009DF41C
		internal PropertyEditorPartHelper()
		{
			this.m_tableList = new List<PropertyGridTable>();
			this._expandIndexes = new HashSet();
			this._expandNames = new HashSet();
		}

		// Token: 0x0601CE6D RID: 118381 RVA: 0x009E1248 File Offset: 0x009DF448
		internal virtual bool ApplyChanges()
		{
			bool flag = true;
			foreach (PropertyGridTable propertyGridTable in this.m_tableList)
			{
				try
				{
					propertyGridTable.Commit();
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

		// Token: 0x170095AE RID: 38318
		// (get) Token: 0x0601CE6E RID: 118382 RVA: 0x009E12CC File Offset: 0x009DF4CC
		protected List<PropertyGridTable> TableList
		{
			get
			{
				return this.m_tableList;
			}
		}

		// Token: 0x0601CE6F RID: 118383 RVA: 0x009E12D4 File Offset: 0x009DF4D4
		internal virtual void SyncChanges()
		{
			if (this.UpdateTables != null)
			{
				bool flag = true;
				this.UpdateTables(ref flag);
				if (!flag)
				{
					this.HandlePropertyToControlException();
				}
			}
		}

		// Token: 0x0601CE70 RID: 118384 RVA: 0x009E1301 File Offset: 0x009DF501
		protected virtual void HandlePropertyToControlException()
		{
		}

		// Token: 0x0601CE71 RID: 118385 RVA: 0x009E1304 File Offset: 0x009DF504
		public void AddTable(PropertyGridTable table)
		{
			if (this.UpdateTables == null)
			{
				this.UpdateTables = new PropertyEditorPartHelper.UpdateTableDelegate(table.UpdateUI);
			}
			else
			{
				this.UpdateTables = (PropertyEditorPartHelper.UpdateTableDelegate)Delegate.Combine(this.UpdateTables, new PropertyEditorPartHelper.UpdateTableDelegate(table.UpdateUI));
			}
			this.m_tableList.Add(table);
		}

		// Token: 0x0601CE72 RID: 118386 RVA: 0x009E135B File Offset: 0x009DF55B
		public bool ShouldExpand(int categoryIndex)
		{
			return this._expandIndexes.Contains(categoryIndex);
		}

		// Token: 0x0601CE73 RID: 118387 RVA: 0x009E136E File Offset: 0x009DF56E
		public void Expand(int categoryIndex)
		{
			this._expandIndexes.Add(categoryIndex);
		}

		// Token: 0x0601CE74 RID: 118388 RVA: 0x009E1382 File Offset: 0x009DF582
		public void Expand(string categoryName)
		{
			this._expandNames.Add(categoryName);
		}

		// Token: 0x0601CE75 RID: 118389 RVA: 0x009E1391 File Offset: 0x009DF591
		public bool ShouldExpand(string categoryName)
		{
			return this._expandNames.Contains(categoryName);
		}

		// Token: 0x04018116 RID: 98582
		internal PropertyEditorPartHelper.UpdateTableDelegate UpdateTables;

		// Token: 0x04018117 RID: 98583
		private HashSet _expandIndexes;

		// Token: 0x04018118 RID: 98584
		private HashSet _expandNames;

		// Token: 0x04018119 RID: 98585
		private List<PropertyGridTable> m_tableList;

		// Token: 0x02002EB0 RID: 11952
		// (Invoke) Token: 0x0601CE77 RID: 118391
		internal delegate void UpdateTableDelegate(ref bool succeeded);
	}
}
