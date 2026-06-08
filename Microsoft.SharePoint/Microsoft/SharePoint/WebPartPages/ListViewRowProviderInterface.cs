using System;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E6C RID: 11884
	internal class ListViewRowProviderInterface : ListPartInterfaceBase, IRowProvider
	{
		// Token: 0x17009512 RID: 38162
		// (get) Token: 0x0601CBA8 RID: 117672 RVA: 0x009CCA94 File Offset: 0x009CAC94
		// (set) Token: 0x0601CBA9 RID: 117673 RVA: 0x009CCA9C File Offset: 0x009CAC9C
		public string RowSchemaXml
		{
			get
			{
				return this._rowSchemaXml;
			}
			set
			{
				this._rowSchemaXml = value;
			}
		}

		// Token: 0x17009513 RID: 38163
		// (get) Token: 0x0601CBAA RID: 117674 RVA: 0x009CCAA5 File Offset: 0x009CACA5
		// (set) Token: 0x0601CBAB RID: 117675 RVA: 0x009CCAAD File Offset: 0x009CACAD
		public string RowDataXml
		{
			get
			{
				return this._rowDataXml;
			}
			set
			{
				this._rowDataXml = value;
			}
		}

		// Token: 0x0601CBAC RID: 117676 RVA: 0x009CCAB6 File Offset: 0x009CACB6
		public void SetDataTable(DataTable dt)
		{
			this.dataTable = dt;
		}

		// Token: 0x0601CBAD RID: 117677 RVA: 0x009CCABF File Offset: 0x009CACBF
		private bool NeedVirtualDocUrlField()
		{
			return this.list.BaseType == SPBaseType.DocumentLibrary;
		}

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x0601CBAE RID: 117678 RVA: 0x009CCAD0 File Offset: 0x009CACD0
		// (remove) Token: 0x0601CBAF RID: 117679 RVA: 0x009CCB08 File Offset: 0x009CAD08
		public event RowProviderInitEventHandler RowProviderInit;

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x0601CBB0 RID: 117680 RVA: 0x009CCB40 File Offset: 0x009CAD40
		// (remove) Token: 0x0601CBB1 RID: 117681 RVA: 0x009CCB78 File Offset: 0x009CAD78
		public event RowReadyEventHandler RowReady;

		// Token: 0x0601CBB2 RID: 117682 RVA: 0x009CCBB0 File Offset: 0x009CADB0
		public ListViewRowProviderInterface(WebPart parentWebPart)
		{
			if (parentWebPart != null)
			{
				this.myParentWebPart = parentWebPart;
				base.InterfaceName = "ListViewRowProvider_WPQ_";
				base.InterfaceType = "IRowProvider";
				base.InterfaceParameter = "ROWCONNECT";
				base.MenuName = WebPartPageResource.GetString("RowProviderMenuName");
				base.Description = WebPartPageResource.GetString("RowProviderDescription");
				this.maxConnections = -1;
			}
		}

		// Token: 0x0601CBB3 RID: 117683 RVA: 0x009CCC18 File Offset: 0x009CAE18
		internal static void GetDocumentUrlFieldInfo(SPList list, out string name, out string display)
		{
			name = "";
			display = "";
			string @string = WebPartPageResource.GetString("DocumentUrlExtraFieldId");
			int num = 0;
			while (string.IsNullOrEmpty(name) && num < 100)
			{
				string text = "";
				if (num > 0)
				{
					text = num.ToString(CultureInfo.InvariantCulture);
				}
				string text2 = string.Format(CultureInfo.InvariantCulture, "DocUrl {0}", new object[] { text }).Trim();
				if (!list.Fields.ContainsField(text2))
				{
					name = text2;
				}
				display = string.Format(CultureInfo.InvariantCulture, @string, new object[] { text }).Trim();
				foreach (object obj in list.Fields)
				{
					SPField spfield = (SPField)obj;
					if (spfield.Title == display)
					{
						name = "";
						break;
					}
				}
				num++;
			}
			if (num == 100 && string.IsNullOrEmpty(name))
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17009514 RID: 38164
		// (get) Token: 0x0601CBB4 RID: 117684 RVA: 0x009CCD44 File Offset: 0x009CAF44
		private RowProviderInitEventArgs InitArgs
		{
			get
			{
				if (this.rowProviderInitArgs != null)
				{
					return this.rowProviderInitArgs;
				}
				if (this.viewFieldsCache == null)
				{
					return null;
				}
				int num = this.viewFieldsCache.Count;
				int num2 = 0;
				if (num == 0)
				{
					return null;
				}
				foreach (object obj in this.viewFieldsCache)
				{
					string text = (string)obj;
					if (ListPartInterfaceBase.FieldShouldBeHidden(text))
					{
						num--;
					}
				}
				bool flag = this.NeedVirtualDocUrlField();
				this.rowProviderInitArgs = new RowProviderInitEventArgs();
				if (flag)
				{
					num++;
				}
				this.rowProviderInitArgs.FieldList = new string[num];
				this.rowProviderInitArgs.FieldDisplayList = new string[num];
				if (flag)
				{
					string text2;
					string text3;
					ListViewRowProviderInterface.GetDocumentUrlFieldInfo(this.list, out text2, out text3);
					this.rowProviderInitArgs.FieldList[0] = text2;
					this.rowProviderInitArgs.FieldDisplayList[0] = text3;
					num2++;
				}
				foreach (object obj2 in this.viewFieldsCache)
				{
					string text4 = (string)obj2;
					if (!ListPartInterfaceBase.FieldShouldBeHidden(text4))
					{
						SPField field = this.list.Fields.GetField(text4);
						this.rowProviderInitArgs.FieldList[num2] = field.InternalName;
						this.rowProviderInitArgs.FieldDisplayList[num2] = field.Title;
						num2++;
					}
				}
				return this.rowProviderInitArgs;
			}
		}

		// Token: 0x0601CBB5 RID: 117685 RVA: 0x009CCEDC File Offset: 0x009CB0DC
		public override InitEventArgs GetInitEventArgs()
		{
			return this.InitArgs;
		}

		// Token: 0x0601CBB6 RID: 117686 RVA: 0x009CCEE4 File Offset: 0x009CB0E4
		public override void FireInitIfAppropriate()
		{
			if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server)
			{
				this.RowProviderInit(this, this.InitArgs);
			}
		}

		// Token: 0x0601CBB7 RID: 117687 RVA: 0x009CCF0C File Offset: 0x009CB10C
		public override void FireMainIfAppropriate()
		{
			if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server && !this.rowReadyFired)
			{
				RowReadyEventArgs e = new RowReadyEventArgs();
				string selectedID = ((ListViewWebPart)this.myParentWebPart).SelectedID;
				e.SelectionStatus = "None";
				e.Rows = null;
				if (this.dataTable != null && selectedID != null)
				{
					int i = this.dataTable.Rows.Count;
					if (i > 0)
					{
						e.Rows = new DataRow[1];
						while (i > 0)
						{
							i--;
							if (this.dataTable.Rows[i][ListViewRowProviderInterface._owsIDColName].ToString() == selectedID)
							{
								base.MatchViewToData(ref this.dataTable);
								e.SelectionStatus = "Standard";
								if (!this.NeedVirtualDocUrlField())
								{
									e.Rows[0] = this.dataTable.Rows[i];
									break;
								}
								DataTable dataTable = new DataTable();
								dataTable.Locale = this.dataTable.Locale;
								string text;
								string text2;
								ListViewRowProviderInterface.GetDocumentUrlFieldInfo(this.list, out text, out text2);
								DataColumn dataColumn = new DataColumn(text, typeof(string));
								dataColumn.Caption = text2;
								dataTable.Columns.Add(dataColumn);
								foreach (object obj in this.dataTable.Columns)
								{
									DataColumn dataColumn2 = (DataColumn)obj;
									DataColumn dataColumn3 = new DataColumn(dataColumn2.ColumnName, dataColumn2.DataType);
									dataColumn3.Caption = dataColumn2.Caption;
									dataTable.Columns.Add(dataColumn3);
								}
								DataRow dataRow = dataTable.NewRow();
								int num;
								if (!int.TryParse(selectedID, out num))
								{
									throw new InvalidOperationException();
								}
								string text3 = base.List.ParentWeb.ServerRelativeUrl;
								if (!text3.EndsWith("/"))
								{
									text3 += "/";
								}
								dataRow[0] = text3 + base.List.GetItemById(num).Url;
								for (int j = 1; j <= this.dataTable.Columns.Count; j++)
								{
									dataRow[j] = this.dataTable.Rows[i][j - 1];
								}
								e.Rows[0] = dataRow;
								break;
							}
						}
					}
				}
				this.RowReady(this, e);
				this.rowReadyFired = true;
			}
		}

		// Token: 0x0601CBB8 RID: 117688 RVA: 0x009CD1AC File Offset: 0x009CB3AC
		public override void EnsureNecessaryFields()
		{
			if (base.ConnectionCount == 1 && base.RunAt == ConnectionRunAt.Server)
			{
				((ListViewWebPart)this.myParentWebPart).ShowSelectFieldInView();
			}
		}

		// Token: 0x04017F74 RID: 98164
		internal const string ListViewRowProviderId = "ListViewRowProvider_WPQ_";

		// Token: 0x04017F75 RID: 98165
		private string _rowSchemaXml;

		// Token: 0x04017F76 RID: 98166
		private string _rowDataXml;

		// Token: 0x04017F77 RID: 98167
		private DataTable dataTable;

		// Token: 0x04017F78 RID: 98168
		private static string _owsIDColName = "ID";

		// Token: 0x04017F79 RID: 98169
		private bool rowReadyFired;

		// Token: 0x04017F7C RID: 98172
		private RowProviderInitEventArgs rowProviderInitArgs;
	}
}
