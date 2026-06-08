using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageResultSourcesControl : UserControl, IPostBackEventHandler
{
	internal int statDays = 30;

	protected ToolBarButton newSourceToolbarButton;

	protected SPGridView ResultSources;

	protected MenuTemplate sourceMenu;

	protected ToolBarButton searchScopesToolbarButton;

	protected ToolBar toolBar;

	private FederationManager manager;

	internal SearchObjectOwner objectOwner { get; set; }

	internal SearchServiceApplication ssa { get; set; }

	internal SearchServiceApplicationProxy ssaProxy { get; set; }

	internal string editPageWithLevel { get; set; }

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (objectOwner == null)
		{
			throw new InvalidOperationException("ObjectOwner is not set");
		}
		((Control)(object)searchScopesToolbarButton).Visible = false;
		if (objectOwner.Level == SearchObjectLevel.Ssa)
		{
			manager = new FederationManager(ssa);
			searchScopesToolbarButton.NavigateUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={{{2}}}", new object[3]
			{
				"viewscopes.aspx",
				"appid",
				((SPPersistedObject)ssa).Id.ToString()
			});
		}
		else
		{
			manager = new FederationManager(ssaProxy);
			if (objectOwner.Level != SearchObjectLevel.SPSite)
			{
				((Control)(object)searchScopesToolbarButton).Visible = false;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			RegisterScripts();
			using DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add(new DataColumn("GroupOrder"));
			dataTable.Columns.Add(new DataColumn("GroupName"));
			dataTable.Columns.Add(new DataColumn("SourceId"));
			dataTable.Columns.Add(new DataColumn("SourceDisplayName"));
			dataTable.Columns.Add(new DataColumn("NumberOfQueries"));
			dataTable.Columns.Add(new DataColumn("Clickthrough"));
			dataTable.Columns.Add(new DataColumn("CreationDate"));
			dataTable.Columns.Add(new DataColumn("IsDefaultImagePath"));
			dataTable.Columns.Add(new DataColumn("Status"));
			dataTable.Columns.Add(new DataColumn("HiddenMenuItemIdsFields"));
			dataTable.Columns.Add(new DataColumn("Url"));
			dataTable.Columns.Add(new DataColumn("ViewSource"));
			dataTable.Columns.Add(new DataColumn("EditSource"));
			dataTable.Columns.Add(new DataColumn("CopySource"));
			dataTable.Columns.Add(new DataColumn("EncodedSourceName"));
			dataTable.Columns.Add(new DataColumn("TestSource"));
			SearchObjectFilter searchObjectFilter = new SearchObjectFilter(objectOwner);
			searchObjectFilter.IncludeHigherLevel = true;
			objectOwner.Level.ToString();
			string navigateUrl = editPageWithLevel;
			newSourceToolbarButton.NavigateUrl = navigateUrl;
			Source defaultSource;
			IEnumerable<Source> enumerable = from source in manager.ListSourcesWithDefault(searchObjectFilter, includeInactive: true, out defaultSource)
				where !QueryRulesUtilities.IsGraphResultSource(source)
				select source;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			dictionary.Add(0, enumerable.Count((Source rs) => rs.Owner.Level == SearchObjectLevel.SPWeb && !rs.BuiltIn));
			dictionary.Add(1, enumerable.Count((Source rs) => rs.Owner.Level == SearchObjectLevel.SPSite && !rs.BuiltIn));
			dictionary.Add(2, enumerable.Count((Source rs) => rs.Owner.Level == SearchObjectLevel.SPSiteSubscription && !rs.BuiltIn));
			dictionary.Add(3, enumerable.Count((Source rs) => rs.Owner.Level == SearchObjectLevel.Ssa && !rs.BuiltIn));
			dictionary.Add(4, enumerable.Count((Source rs) => rs.BuiltIn));
			foreach (Source item in enumerable)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["SourceId"] = item.Id;
				dataRow["SourceDisplayName"] = item.Name;
				dataRow["CreationDate"] = GetTimeZone().UTCToLocalTime(item.CreatedDate);
				if (item.Id == defaultSource.Id)
				{
					dataRow["IsDefaultImagePath"] = "_layouts/15/images/bluecheckmark.png";
				}
				else
				{
					dataRow["IsDefaultImagePath"] = "_layouts/15/images/blank.gif";
				}
				bool active = item.Active;
				dataRow["Status"] = (active ? StringResourceManager.GetString(LocStringId.ManageResultSources_Active_Label) : StringResourceManager.GetString(LocStringId.ManageResultSources_Inactive_Label));
				dataRow["Url"] = string.Empty;
				if (item.BuiltIn)
				{
					dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_SharedBySharepoint_Text), new object[1] { dictionary[4] });
					dataRow["GroupOrder"] = 5;
				}
				else if (item.Owner.Level != objectOwner.Level)
				{
					switch (item.Owner.Level)
					{
					case SearchObjectLevel.SPWeb:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManageResultSources_CustomType_Label_Web), new object[1] { dictionary[0] });
						dataRow["GroupOrder"] = 1;
						break;
					case SearchObjectLevel.SPSite:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_SharedBySiteCollection_Text), new object[1] { dictionary[1] });
						dataRow["GroupOrder"] = 2;
						break;
					case SearchObjectLevel.SPSiteSubscription:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_SharedByTenant_Text), new object[1] { dictionary[2] });
						dataRow["GroupOrder"] = 3;
						break;
					case SearchObjectLevel.Ssa:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_SharedByServiceApplication_Text), new object[1] { dictionary[3] });
						dataRow["GroupOrder"] = 4;
						break;
					}
				}
				else
				{
					switch (item.Owner.Level)
					{
					case SearchObjectLevel.SPWeb:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesSite_Text), new object[1] { dictionary[0] });
						dataRow["GroupOrder"] = 1;
						break;
					case SearchObjectLevel.SPSite:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesSiteCollection_Text), new object[1] { dictionary[1] });
						dataRow["GroupOrder"] = 2;
						break;
					case SearchObjectLevel.SPSiteSubscription:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesTenant_Text), new object[1] { dictionary[2] });
						dataRow["GroupOrder"] = 3;
						break;
					case SearchObjectLevel.Ssa:
						dataRow["GroupName"] = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListQueryRules_LocalRulesSearchService_Text), new object[1] { dictionary[3] });
						dataRow["GroupOrder"] = 4;
						break;
					}
				}
				string empty = string.Empty;
				if (item.Owner.Level == objectOwner.Level && !item.BuiltIn)
				{
					string strUrl = editPageWithLevel;
					strUrl = (string)(dataRow["EditSource"] = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl, "sourceid", item.Id.ToString()));
					dataRow["Url"] = strUrl;
					empty = ((!(item.Id == defaultSource.Id)) ? (active ? "activateMenuItemTemplate,viewMenuItemTemplate" : "deactivateMenuItemTemplate,viewMenuItemTemplate") : (active ? "activateMenuItemTemplate,viewMenuItemTemplate,makeDefaultMenuItemTemplate" : "deactivateMenuItemTemplate,viewMenuItemTemplate,makeDefaultMenuItemTemplate"));
				}
				else
				{
					string strUrl2 = editPageWithLevel;
					strUrl2 = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl2, "sourceid", item.Id.ToString());
					strUrl2 = (string)(dataRow["ViewSource"] = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl2, "view", "1"));
					dataRow["Url"] = strUrl2;
					empty = ((!(item.Id == defaultSource.Id)) ? "editMenuItemTemplate,deleteMenuItemTemplate,activateMenuItemTemplate,deactivateMenuItemTemplate" : "editMenuItemTemplate,deleteMenuItemTemplate,activateMenuItemTemplate,deactivateMenuItemTemplate,makeDefaultMenuItemTemplate");
				}
				if (item.BuiltIn || !active || item.Owner.Level != objectOwner.Level)
				{
					empty += ",testMenuItemTemplate";
				}
				else
				{
					string strUrl3 = editPageWithLevel;
					strUrl3 = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl3, "sourceid", item.Id.ToString());
					strUrl3 = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl3, "test", "1");
					dataRow["TestSource"] = strUrl3;
				}
				dataRow["HiddenMenuItemIdsFields"] = empty;
				string strUrl4 = editPageWithLevel;
				strUrl4 = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl4, "sourceid", item.Id.ToString());
				strUrl4 = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl4, "copymode", "1");
				dataRow["CopySource"] = strUrl4;
				dataTable.Rows.Add(dataRow);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "GroupOrder ASC, SourceDisplayName ASC";
			((WebControl)(object)ResultSources).CssClass = "ms-qrgridview";
			((BaseDataBoundControl)(object)ResultSources).DataSource = defaultView;
			((Control)(object)ResultSources).DataBind();
			ResultSources.DataBoundHasBeenRaised = true;
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
	}

	private static SPTimeZone GetTimeZone()
	{
		SPContext current = SPContext.Current;
		return current.RegionalSettings.TimeZone;
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		try
		{
			int num = eventArgument.IndexOf(';');
			if (num != -1)
			{
				string text = eventArgument.Substring(0, num);
				string text2 = eventArgument.Substring(num + 1);
				if (!string.IsNullOrEmpty(text2))
				{
					switch (text)
					{
					case "DeleteSource":
					{
						string[] array3 = text2.Split(';');
						if (array3.Length != 1)
						{
							throw new InvalidOperationException("DeleteSource action doesn't have correct number of arguments");
						}
						Guid sourceId3 = new Guid(array3[0]);
						Source source2 = manager.GetSource(sourceId3, objectOwner);
						manager.RemoveSource(source2);
						break;
					}
					case "ActivateSource":
					{
						string[] array2 = text2.Split(';');
						if (array2.Length != 1)
						{
							throw new InvalidOperationException("ActivateSource action doesn't have correct number of arguments");
						}
						Guid sourceId2 = new Guid(array2[0]);
						Source source = manager.GetSource(sourceId2, objectOwner);
						source.Activate();
						break;
					}
					case "DeactivateSource":
					{
						string[] array4 = text2.Split(';');
						if (array4.Length != 1)
						{
							throw new InvalidOperationException("DeactivateSource action doesn't have correct number of arguments");
						}
						Guid sourceId4 = new Guid(array4[0]);
						Source source3 = manager.GetSource(sourceId4, objectOwner);
						source3.Deactivate();
						break;
					}
					case "MakeDefault":
					{
						string[] array = text2.Split(';');
						if (array.Length != 1)
						{
							throw new InvalidOperationException("MakeDefault action doesn't have correct number of arguments");
						}
						Guid sourceId = new Guid(array[0]);
						manager.UpdateDefaultSource(sourceId, objectOwner);
						break;
					}
					}
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
		SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
	}

	private void RegisterScripts()
	{
		string text = StringResourceManager.GetString(LocStringId.ManageResultSources_DeleteSourcePrompt);
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    function ConfirmDelete(action)\r\n                    {\r\n                        var deleteConfirmationMessagePattern =  \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		stringBuilder.Append("\"\r\n                        if(confirm(deleteConfirmationMessagePattern))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "action"));
		stringBuilder.Append(";\r\n                        }\r\n                    }\r\n\r\n                    function ActivateDeactivate(action)\r\n                    {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "action"));
		stringBuilder.Append(";\r\n                    }\r\n\r\n                    function MakeDefault(action)\r\n                    {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "action"));
		stringBuilder.Append(";\r\n                    }\r\n");
		SPPageContentManager.RegisterStartupScript((Control)this, GetType(), "__ManageResultSourcesScripts__", stringBuilder.ToString());
	}
}
