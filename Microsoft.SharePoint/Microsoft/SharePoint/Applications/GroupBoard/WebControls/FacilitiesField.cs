using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003577 RID: 13687
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FacilitiesField : MultipleLookupField
	{
		// Token: 0x1700A382 RID: 41858
		// (get) Token: 0x0601FD71 RID: 130417 RVA: 0x00B096BA File Offset: 0x00B078BA
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardFacilityField";
			}
		}

		// Token: 0x1700A383 RID: 41859
		// (get) Token: 0x0601FD72 RID: 130418 RVA: 0x00B096C4 File Offset: 0x00B078C4
		private SPListItemCollection FacilityItemCollection
		{
			get
			{
				if (this.m_FacilityItemCollection == null)
				{
					SPList lookupList = base.LookupList;
					if (lookupList != null)
					{
						this.m_FacilityItemCollection = lookupList.GetItems(new SPQuery
						{
							RowLimit = 2147483647U,
							ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"ContentTypeId\"/>"
						});
					}
				}
				return this.m_FacilityItemCollection;
			}
		}

		// Token: 0x1700A384 RID: 41860
		// (get) Token: 0x0601FD73 RID: 130419 RVA: 0x00B09714 File Offset: 0x00B07914
		internal override ICollection DataSource
		{
			get
			{
				if (this.m_dataSource == null)
				{
					if ((SPFieldLookup)this.Field == null)
					{
						ULS.SendTraceTag(912816437U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Field property of FacilitiesField returned null");
						return null;
					}
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					dataTable.Columns.Add(new DataColumn("ValueField", typeof(int)));
					dataTable.Columns.Add(new DataColumn("TextField", typeof(string)));
					dataTable.Columns.Add(new DataColumn("DescField", typeof(string)));
					dataTable.Columns.Add(new DataColumn("GroupField", typeof(string)));
					if (base.LookupList == null)
					{
						ULS.SendTraceTag(912816438U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LookupList is not yet specified or the referenced list is deleted");
						return null;
					}
					try
					{
						Dictionary<int, string> dictionary = new Dictionary<int, string>();
						foreach (object obj in this.FacilityItemCollection)
						{
							SPListItem splistItem = (SPListItem)obj;
							if (!splistItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.ResourceGroup))
							{
								DataRow dataRow = dataTable.NewRow();
								dataRow[0] = splistItem.ID;
								dataRow[1] = (string)splistItem["Title"];
								dataRow[2] = string.Empty;
								dataRow[3] = SPResource.GetString("AllFacilities", new object[0]);
								dataTable.Rows.Add(dataRow);
								dictionary[splistItem.ID] = (string)splistItem["Title"];
							}
						}
						foreach (object obj2 in this.FacilityItemCollection)
						{
							SPListItem splistItem2 = (SPListItem)obj2;
							if (splistItem2.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.ResourceGroup))
							{
								SPFieldLookupValueCollection spfieldLookupValueCollection = splistItem2.GetFieldValue("Facilities") as SPFieldLookupValueCollection;
								if (spfieldLookupValueCollection != null)
								{
									foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
									{
										DataRow dataRow2 = dataTable.NewRow();
										dataRow2[0] = spfieldLookupValue.LookupId;
										dataRow2[1] = dictionary[spfieldLookupValue.LookupId];
										dataRow2[2] = string.Empty;
										dataRow2[3] = (string)splistItem2["Title"];
										dataTable.Rows.Add(dataRow2);
									}
								}
							}
						}
					}
					catch (SPQueryThrottledException)
					{
						this.HandleThrottledError();
					}
					this.m_dataSource = new DataView(dataTable);
				}
				return this.m_dataSource;
			}
		}

		// Token: 0x0601FD74 RID: 130420 RVA: 0x00B09A74 File Offset: 0x00B07C74
		private void HandleThrottledError()
		{
			HtmlControl htmlControl = this.TemplateContainer.FindControl("ThrottoledError") as HtmlControl;
			if (htmlControl != null)
			{
				htmlControl.Visible = true;
			}
			string[] array = new string[] { "SelectGroup", "AddButton", "RemoveButton", "SelectResult", "SelectCandidate" };
			foreach (string text in array)
			{
				htmlControl = this.TemplateContainer.FindControl(text) as HtmlControl;
				if (htmlControl != null)
				{
					htmlControl.Disabled = true;
				}
			}
		}

		// Token: 0x04019FC4 RID: 106436
		private SPListItemCollection m_FacilityItemCollection;
	}
}
