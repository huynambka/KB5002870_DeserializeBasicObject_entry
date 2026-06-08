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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FacilitiesField : MultipleLookupField
{
	private SPListItemCollection m_FacilityItemCollection;

	protected override string DefaultTemplateName => "GroupBoardFacilityField";

	private SPListItemCollection FacilityItemCollection
	{
		get
		{
			if (m_FacilityItemCollection == null)
			{
				SPList lookupList = base.LookupList;
				if (lookupList != null)
				{
					SPQuery sPQuery = new SPQuery();
					sPQuery.RowLimit = 2147483647u;
					sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"ContentTypeId\"/>";
					m_FacilityItemCollection = lookupList.GetItems(sPQuery);
				}
			}
			return m_FacilityItemCollection;
		}
	}

	internal override ICollection DataSource
	{
		get
		{
			if (m_dataSource == null)
			{
				SPFieldLookup sPFieldLookup = (SPFieldLookup)Field;
				if (sPFieldLookup == null)
				{
					ULS.SendTraceTag(912816437u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Field property of FacilitiesField returned null");
					return null;
				}
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add(new DataColumn("ValueField", typeof(int)));
				dataTable.Columns.Add(new DataColumn("TextField", typeof(string)));
				dataTable.Columns.Add(new DataColumn("DescField", typeof(string)));
				dataTable.Columns.Add(new DataColumn("GroupField", typeof(string)));
				SPList lookupList = base.LookupList;
				if (lookupList == null)
				{
					ULS.SendTraceTag(912816438u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "LookupList is not yet specified or the referenced list is deleted");
					return null;
				}
				try
				{
					Dictionary<int, string> dictionary = new Dictionary<int, string>();
					foreach (SPListItem item in FacilityItemCollection)
					{
						if (!item.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.ResourceGroup))
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[0] = item.ID;
							dataRow[1] = (string)item["Title"];
							dataRow[2] = string.Empty;
							dataRow[3] = SPResource.GetString("AllFacilities");
							dataTable.Rows.Add(dataRow);
							dictionary[item.ID] = (string)item["Title"];
						}
					}
					foreach (SPListItem item2 in FacilityItemCollection)
					{
						if (!item2.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.ResourceGroup) || !(item2.GetFieldValue("Facilities") is SPFieldLookupValueCollection sPFieldLookupValueCollection))
						{
							continue;
						}
						foreach (SPFieldLookupValue item3 in sPFieldLookupValueCollection)
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2[0] = item3.LookupId;
							dataRow2[1] = dictionary[item3.LookupId];
							dataRow2[2] = string.Empty;
							dataRow2[3] = (string)item2["Title"];
							dataTable.Rows.Add(dataRow2);
						}
					}
				}
				catch (SPQueryThrottledException)
				{
					HandleThrottledError();
				}
				m_dataSource = new DataView(dataTable);
			}
			return m_dataSource;
		}
	}

	private void HandleThrottledError()
	{
		if (TemplateContainer.FindControl("ThrottoledError") is HtmlControl htmlControl)
		{
			htmlControl.Visible = true;
		}
		string[] array = new string[5] { "SelectGroup", "AddButton", "RemoveButton", "SelectResult", "SelectCandidate" };
		string[] array2 = array;
		foreach (string id in array2)
		{
			if (TemplateContainer.FindControl(id) is HtmlControl htmlControl2)
			{
				htmlControl2.Disabled = true;
			}
		}
	}
}
