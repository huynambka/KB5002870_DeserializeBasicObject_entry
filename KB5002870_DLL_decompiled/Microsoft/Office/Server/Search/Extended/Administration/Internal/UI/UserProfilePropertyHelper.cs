using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class UserProfilePropertyHelper
{
	private List<Property> _userProp;

	private DataTable _userPropTable;

	public DataTable UserProfilePropertyTable => _userPropTable;

	public List<Property> UserProperties => _userProp;

	public UserProfilePropertyHelper()
	{
		UserContextManagement fASTUserContextManagement = GetSearchServiceApplicationProxy().FASTUserContextManagement;
		_userProp = fASTUserContextManagement.UserContextProperties;
		_userPropTable = PopulateUserProfilePropertyTable();
	}

	private DataTable PopulateUserProfilePropertyTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.AddRange(new DataColumn[1]
		{
			new DataColumn("Name")
		});
		if (_userProp != null)
		{
			foreach (Property item in _userProp)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = item.Name;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	private static SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		SearchServiceApplicationProxy searchServiceApplicationProxy = null;
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			return SearchServiceApplicationProxy.GetProxy(current) as SearchServiceApplicationProxy;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684896056u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	public DataTable GetContextPropertyList(string searchKey, string searchValue)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.AddRange(new DataColumn[2]
		{
			new DataColumn("Text", typeof(string)),
			new DataColumn("Value", typeof(string))
		});
		Property property = null;
		foreach (Property item in _userProp)
		{
			if (string.Compare(item.Name, searchKey, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
			{
				property = item;
				break;
			}
		}
		if (property == null)
		{
			return dataTable;
		}
		string[] array = null;
		ULS.SendTraceTag(1698116980u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Begin getting master list for property {0} ", new object[1] { property.Name }));
		if (property.ChoiceType == ChoiceTypes.Open || property.ChoiceType == ChoiceTypes.Closed)
		{
			array = (string.IsNullOrEmpty(searchValue) ? property.ChoiceList.GetAllTerms(refresh: true) : property.ChoiceList.FindTerms(searchValue, ChoiceListSearchOption.Contains));
			DataRow dataRow = null;
			string[] array2 = array;
			foreach (string text in array2)
			{
				dataRow = dataTable.NewRow();
				DataRow dataRow2 = dataRow;
				object value = (dataRow["Text"] = text);
				dataRow2["Value"] = value;
				dataTable.Rows.Add(dataRow);
				ULS.SendTraceTag(1698116981u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "choice value : {0}", new object[1] { text }));
			}
		}
		ULS.SendTraceTag(1684896305u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End getting master list for property {0} ", new object[1] { property.Name }));
		return dataTable;
	}
}
