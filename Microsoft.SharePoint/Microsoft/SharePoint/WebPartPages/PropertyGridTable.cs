using System;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EB1 RID: 11953
	internal class PropertyGridTable : Panel, INamingContainer
	{
		// Token: 0x170095AF RID: 38319
		// (get) Token: 0x0601CE7A RID: 118394 RVA: 0x009E13A0 File Offset: 0x009DF5A0
		public bool Empty
		{
			get
			{
				this.EnsureChildControls();
				foreach (object obj in this.propTable.Rows)
				{
					TableRow tableRow = (TableRow)obj;
					if (tableRow.Visible)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x170095B0 RID: 38320
		// (get) Token: 0x0601CE7B RID: 118395 RVA: 0x009E140C File Offset: 0x009DF60C
		public TableRowCollection Rows
		{
			get
			{
				if (this.propTable == null)
				{
					return null;
				}
				return this.propTable.Rows;
			}
		}

		// Token: 0x0601CE7C RID: 118396 RVA: 0x009E1424 File Offset: 0x009DF624
		public void EnsureExpanded()
		{
			TPPanel tppanel = this.Parent as TPPanel;
			tppanel.Expanded = true;
		}

		// Token: 0x0601CE7D RID: 118397 RVA: 0x009E1444 File Offset: 0x009DF644
		public PropertyGridTable(WebPart targetPart, string id)
		{
			this._targetWebPart = targetPart;
			base.Attributes["id"] = id;
			this.CssClass = "ms-propGridTable";
			base.EnableViewState = false;
			base.PreRender += this.PropertyGridTablePreRender;
		}

		// Token: 0x0601CE7E RID: 118398 RVA: 0x009E1493 File Offset: 0x009DF693
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsurePropTable();
		}

		// Token: 0x0601CE7F RID: 118399 RVA: 0x009E14A2 File Offset: 0x009DF6A2
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.EnsurePropTable();
		}

		// Token: 0x0601CE80 RID: 118400 RVA: 0x009E14B0 File Offset: 0x009DF6B0
		private void EnsurePropTable()
		{
			if (this.propTable == null)
			{
				this.propTable = new Table();
				this.propTable.BorderWidth = PropertyGridTable.TableBorderWidth;
				this.propTable.CellSpacing = 0;
				this.propTable.Width = PropertyGridTable.TableWidth;
				this.Controls.Add(this.propTable);
			}
		}

		// Token: 0x0601CE81 RID: 118401 RVA: 0x009E1510 File Offset: 0x009DF710
		private void PropertyGridTablePreRender(object sender, EventArgs eventArgs)
		{
			int i = this.Rows.Count;
			while (i > 0)
			{
				if (this.Rows[i - 1].Visible)
				{
					if (this.Rows[i - 1] is PropertySheetRow)
					{
						((PropertySheetRow)this.Rows[i - 1]).ShowDivider = false;
						return;
					}
					break;
				}
				else
				{
					i--;
				}
			}
		}

		// Token: 0x0601CE82 RID: 118402 RVA: 0x009E1578 File Offset: 0x009DF778
		public void Commit()
		{
			bool flag = false;
			for (int i = 0; i < this.propTable.Rows.Count; i++)
			{
				if (this.propTable.Rows[i] is PropertySheetRow)
				{
					PropertySheetRow propertySheetRow = (PropertySheetRow)this.propTable.Rows[i];
					if (propertySheetRow.Enabled && propertySheetRow.Visible)
					{
						try
						{
							propertySheetRow.Commit();
						}
						catch (Exception ex)
						{
							if (ex is SecurityException || ex is PolicyException)
							{
								throw;
							}
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				throw new Exception();
			}
		}

		// Token: 0x0601CE83 RID: 118403 RVA: 0x009E161C File Offset: 0x009DF81C
		private void AddUpdatePropertiesDelegate(PropertySheetRow row)
		{
			if (this.UpdateProperties == null)
			{
				this.UpdateProperties = new PropertySheetRow.UpdatePropertyRowDelegate(row.UpdateUI);
				return;
			}
			this.UpdateProperties = (PropertySheetRow.UpdatePropertyRowDelegate)Delegate.Combine(this.UpdateProperties, new PropertySheetRow.UpdatePropertyRowDelegate(row.UpdateUI));
		}

		// Token: 0x0601CE84 RID: 118404 RVA: 0x009E165C File Offset: 0x009DF85C
		internal PropertySheetRow AddRow(SPEditorPartProperty psp)
		{
			this.EnsurePropTable();
			PropertySheetRow propertySheetRow = PropertySheetRow.CreatePropertyRow(psp);
			this.AddRow(propertySheetRow);
			return propertySheetRow;
		}

		// Token: 0x0601CE85 RID: 118405 RVA: 0x009E167E File Offset: 0x009DF87E
		internal void AddRow(PropertySheetRow row)
		{
			this.EnsurePropTable();
			this.propTable.Rows.Add(row);
			this.AddUpdatePropertiesDelegate(row);
		}

		// Token: 0x0601CE86 RID: 118406 RVA: 0x009E169F File Offset: 0x009DF89F
		internal void UpdateUI(ref bool succeeded)
		{
			if (this.UpdateProperties != null)
			{
				this.UpdateProperties(ref succeeded);
			}
		}

		// Token: 0x0401811A RID: 98586
		private static readonly Unit TableWidth = Unit.Percentage(100.0);

		// Token: 0x0401811B RID: 98587
		private static readonly Unit TableBorderWidth = Unit.Pixel(0);

		// Token: 0x0401811C RID: 98588
		private PropertySheetRow.UpdatePropertyRowDelegate UpdateProperties;

		// Token: 0x0401811D RID: 98589
		private Table propTable;

		// Token: 0x0401811E RID: 98590
		protected WebPart _targetWebPart;
	}
}
