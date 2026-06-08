using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200356A RID: 13674
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ItemQueryControl : PickerQueryControlBase
	{
		// Token: 0x0601FD27 RID: 130343 RVA: 0x00B06D0C File Offset: 0x00B04F0C
		protected override void OnLoad(EventArgs e)
		{
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "OnFilterChanged", ItemQueryControl.GetScriptForFilterChanged());
			this.EnsureChildControls();
			try
			{
				this.PopulateFilterList();
				this.SetInfoText();
				this.EnsureBdcEntity();
				if (this.bdcEntity.EstimatedInstanceCount <= 10000L)
				{
					if (!this.Page.IsPostBack)
					{
						this.IssueQuery(string.Empty, base.ColumnList.SelectedValue, 0, int.MaxValue);
					}
				}
				else if (base.ColumnList.Items.Count == 1)
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoFilters_Error", new object[0]);
					this.QueryButton.Enabled = false;
				}
				base.ColumnList.Attributes["onchange"] = "OnFilterChanged(this)";
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498738U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while initializing the Entity Picker " + ex.ToString());
				base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, this.systemInstance, this.bdcEntity, false);
			}
			base.OnLoad(e);
		}

		// Token: 0x0601FD28 RID: 130344 RVA: 0x00B06E3C File Offset: 0x00B0503C
		protected override int IssueQuery(string searchString, string filterName, int pageIndex, int pageSize)
		{
			ULS.SendTraceTag(892498740U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Entering ItemQueryControl::IssueQuery");
			DataTable dataTable = null;
			IEntityInstanceEnumerator entityInstanceEnumerator = null;
			int num;
			try
			{
				try
				{
					string text = searchString.Replace("\\", "\\\\").Replace("*", "\\*");
					this.EnsureBdcEntity();
					IFilterCollection defaultFinderFilters = this.bdcEntity.GetDefaultFinderFilters();
					this.SetFilters(text, filterName, defaultFinderFilters);
					entityInstanceEnumerator = this.bdcEntity.FindFiltered(defaultFinderFilters, this.systemInstance);
					EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(entityInstanceEnumerator, 201, true);
					dataTable = entityDataTableAdapter.EntitiesAsDataTable;
				}
				catch (AuthenticationException ex)
				{
					ULS.SendTraceTag(1701476403U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "AuthenticationException thrown while performing the BDC query in Entity Picker " + ex.ToString());
					base.PickerDialog.HtmlMessage = BdcClientUtil.GetAccessDeniedErrorString(ex, true, false, true);
					return 0;
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(1667391799U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex2.ToString());
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_TypeMismatch_Error", new object[0]);
					return 0;
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(1667838329U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex3.ToString());
					base.PickerDialog.ErrorMessage = ex3.Message;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(892498788U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex4.ToString());
					base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex4, this.systemInstance, this.bdcEntity, true);
					return 0;
				}
				int count = dataTable.Rows.Count;
				if (base.ColumnList.Items.Count == 1)
				{
					if (dataTable.Rows.Count > 200)
					{
						if (!string.IsNullOrEmpty(searchString))
						{
							base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoFilters_Warning", new object[0]);
						}
						PickerDialog pickerDialog = base.PickerDialog;
						pickerDialog.ErrorMessage += SPResource.GetString("BusinessDataItemPicker_TooManyResults_Error", new object[0]);
					}
					else if (!string.IsNullOrEmpty(searchString))
					{
						base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoFilters_Warning", new object[0]);
					}
				}
				else if (dataTable.Rows.Count > 200)
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_TooManyResults_Error", new object[0]);
				}
				if (dataTable.Rows.Count == 0 && !string.IsNullOrEmpty(searchString))
				{
					base.PickerDialog.ErrorMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataItemPicker_NoEntityInstancesFound", new object[0]), new object[] { searchString });
				}
				try
				{
					INamedPropertyDictionary properties = this.bdcEntity.GetProperties();
					if (properties.ContainsKey("Title"))
					{
						string text2 = properties["Title"].ToString();
						dataTable.DefaultView.Sort = text2;
					}
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(892498796U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while retrieving CanonicalNamePropertyName " + ex5.ToString());
					ULS.SendTraceTag(892498797U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Proceeding with out sorting the result set.");
				}
				base.PickerDialog.Results = dataTable.DefaultView.ToTable();
				ULS.SendTraceTag(892498798U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ItemQueryControl::IssueQuery");
				num = count;
			}
			finally
			{
				if (entityInstanceEnumerator != null)
				{
					entityInstanceEnumerator.Close();
				}
			}
			return num;
		}

		// Token: 0x0601FD29 RID: 130345 RVA: 0x00B07240 File Offset: 0x00B05440
		private void SetFilters(string searchString, string filterName, IFilterCollection filterCollection)
		{
			if (string.IsNullOrEmpty(filterName))
			{
				return;
			}
			for (int i = 0; i < filterCollection.Count; i++)
			{
				FilterBase filterBase = (FilterBase)filterCollection[i];
				LimitFilter limitFilter = filterBase as LimitFilter;
				if (limitFilter != null)
				{
					limitFilter.Value = Math.Min(201U, limitFilter.Value);
				}
				if (filterName.Equals(this.selectFilterText) || !(filterBase.Name != filterName))
				{
					WildcardFilter wildcardFilter = filterBase as WildcardFilter;
					ComparisonFilter comparisonFilter = filterBase as ComparisonFilter;
					if (wildcardFilter != null)
					{
						string text = "*";
						wildcardFilter.SystemIndependentValue = text + searchString + text;
					}
					else if (comparisonFilter != null)
					{
						Exception ex = null;
						try
						{
							object obj = BdcClientUtil.ChangeValueType(searchString, comparisonFilter.GetValueType(), CultureInfo.CurrentCulture);
							comparisonFilter.Value = obj;
						}
						catch (InvalidCastException ex2)
						{
							ex = ex2;
						}
						catch (FormatException ex3)
						{
							ex = ex3;
						}
						catch (OverflowException ex4)
						{
							ex = ex4;
						}
						if (ex != null && !string.IsNullOrEmpty(searchString))
						{
							ULS.SendTraceTag(1731211321U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, string.Concat(new string[]
							{
								"Exception while converting the search string '",
								searchString,
								"' to the datatype of filter '",
								filterBase.Name,
								"': ",
								ex.ToString()
							}));
						}
					}
				}
			}
		}

		// Token: 0x0601FD2A RID: 130346 RVA: 0x00B073B4 File Offset: 0x00B055B4
		private void SetInfoText()
		{
			string text = string.Empty;
			if (base.ColumnList.SelectedIndex != -1)
			{
				ListItem listItem = base.ColumnList.Items[base.ColumnList.SelectedIndex];
				text = listItem.Attributes["description"];
			}
			this.infoText.Text = SPHttpUtility.NoEncode("<DIV id=\"filterDescription\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncode(text) + "<DIV>");
		}

		// Token: 0x0601FD2B RID: 130347 RVA: 0x00B07427 File Offset: 0x00B05627
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.infoText = new LiteralControl();
			this.Controls.Add(this.infoText);
		}

		// Token: 0x0601FD2C RID: 130348 RVA: 0x00B0744C File Offset: 0x00B0564C
		public override PickerEntity GetEntity(DataRow dr)
		{
			if (dr == null)
			{
				throw new ArgumentException(SPResource.GetString("Exception_ItemQueryControl_cs0", new object[0]));
			}
			PickerEntity pickerEntity = new PickerEntity();
			try
			{
				pickerEntity.Key = dr["BdcIdentity"] as string;
				string primaryColumnName = ((ItemPickerDialog)base.PickerDialog).PrimaryColumnName;
				string text = string.Empty;
				if (!string.IsNullOrEmpty(primaryColumnName) && dr.Table.Columns.Contains(primaryColumnName) && dr[primaryColumnName] != null)
				{
					text = Convert.ToString(dr[primaryColumnName], CultureInfo.CurrentCulture);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = pickerEntity.Key;
				}
				pickerEntity.DisplayText = text;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498799U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception while reading data from the datatable. Possibly caused by an invalid column name " + ex.ToString());
				base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, this.systemInstance, this.bdcEntity, false);
				return null;
			}
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x0601FD2D RID: 130349 RVA: 0x00B07554 File Offset: 0x00B05754
		protected void PopulateFilterList()
		{
			try
			{
				this.EnsureBdcEntity();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498800U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception in PopulateFilterDropDown: " + ex.ToString(), new object[0]));
				base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, this.systemInstance, this.bdcEntity, false);
				return;
			}
			IFilterCollection defaultFinderFilters = this.bdcEntity.GetDefaultFinderFilters();
			base.ColumnList.Items.Clear();
			string text = string.Empty;
			List<ListItem> list = new List<ListItem>();
			foreach (IFilter filter in defaultFinderFilters)
			{
				FilterBase filterBase = (FilterBase)filter;
				if (filterBase is WildcardFilter || BdcClientUtil.FilterIsComparisonEqualsFilter(filterBase))
				{
					string text2 = string.Empty;
					INamedPropertyDictionary properties = filterBase.FilterDescriptor.GetProperties();
					if (properties.ContainsKey("CaseSensitive"))
					{
						object obj = properties["CaseSensitive"];
						bool flag = obj != null && obj.GetType() == typeof(bool);
						if (flag && (bool)obj)
						{
							text2 = SPResource.GetString("BusinessDataItemPicker_CaseSensitiveSearch_Text", new object[0]);
						}
					}
					string filterDisplayName = ItemQueryControl.GetFilterDisplayName(filterBase);
					ListItem listItem = new ListItem(filterDisplayName, filterBase.Name);
					listItem.Attributes["description"] = SPHttpUtility.HtmlEncode(text2);
					list.Add(listItem);
					if (!this.Page.IsPostBack && properties.ContainsKey("IsDefault"))
					{
						text = filterBase.Name;
					}
				}
			}
			list.Sort(new ListItemComparer());
			ListItem listItem2 = new ListItem(this.selectFilterText, this.selectFilterText);
			listItem2.Attributes["description"] = string.Empty;
			base.ColumnList.Items.Add(listItem2);
			foreach (ListItem listItem3 in list)
			{
				base.ColumnList.Items.Add(listItem3);
			}
			if (!string.IsNullOrEmpty(text))
			{
				base.ColumnList.SelectedValue = text;
				return;
			}
			base.ColumnList.SelectedValue = this.selectFilterText;
		}

		// Token: 0x0601FD2E RID: 130350 RVA: 0x00B077F4 File Offset: 0x00B059F4
		protected void EnsureBdcEntity()
		{
			ItemPickerDialog itemPickerDialog = (ItemPickerDialog)base.PickerDialog;
			if (this.bdcEntity == null)
			{
				this.bdcEntity = BdcClientUtil.GetEntity(itemPickerDialog.MetadataCatalog, itemPickerDialog.EntityNamespace, itemPickerDialog.EntityName);
			}
			if (this.systemInstance == null)
			{
				this.systemInstance = this.bdcEntity.GetLobSystem().GetLobSystemInstances()[itemPickerDialog.SystemInstanceName];
			}
		}

		// Token: 0x0601FD2F RID: 130351 RVA: 0x00B0785B File Offset: 0x00B05A5B
		private static string GetScriptForFilterChanged()
		{
			return "\r\n                   function OnFilterChanged(list)\r\n                   {\r\n                        var listItem = list.options[list.selectedIndex];\r\n                        var div = document.all.filterDescription;\r\n                        div.innerText = listItem.description;\r\n                   }\r\n                   ";
		}

		// Token: 0x0601FD30 RID: 130352 RVA: 0x00B07862 File Offset: 0x00B05A62
		private static string GetFilterDisplayName(FilterBase filter)
		{
			if (filter.FilterDescriptor.ContainsLocalizedDisplayName())
			{
				return filter.FilterDescriptor.GetLocalizedDisplayName();
			}
			return filter.FilterDescriptor.GetDefaultDisplayName();
		}

		// Token: 0x04019FA5 RID: 106405
		private const int maxRows = 200;

		// Token: 0x04019FA6 RID: 106406
		private const int maxEntityInstances = 10000;

		// Token: 0x04019FA7 RID: 106407
		protected LiteralControl infoText;

		// Token: 0x04019FA8 RID: 106408
		private ILobSystemInstance systemInstance;

		// Token: 0x04019FA9 RID: 106409
		private IEntity bdcEntity;

		// Token: 0x04019FAA RID: 106410
		private string selectFilterText = SPResource.GetString("BusinessDataItemPicker_SelectFilter_Text", new object[0]);
	}
}
