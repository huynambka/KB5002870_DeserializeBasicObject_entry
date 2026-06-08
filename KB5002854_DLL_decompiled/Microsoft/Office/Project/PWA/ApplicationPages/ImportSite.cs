using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ImportSite : PJWebPage, ICallbackEventHandler
{
	protected const string KEY_COLUMN = "Key";

	private const string WEB_COLUMN = "Web";

	protected const string NEWPROJECT_NAME_COLUMN = "NewProjectName";

	protected const string LISTNAME_COLUMN = "ListName";

	protected const string HASMPP_COLUMN = "HASMPP";

	protected JSGrid _jsGrid;

	protected Literal literalMsgPart2;

	private Dictionary<Guid, PSErrorID[]> _failures;

	private SPException exc;

	private List<Guid> _mppEnabledLists = new List<Guid>();

	public string InvalidCharactersRegExp
	{
		get
		{
			char[] array = Microsoft.Office.Project.Server.Library.Project.InvalidCharacters();
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = $"\\u{System.Convert.ToUInt32(array[i]):X4}";
			}
			return string.Join("|", array2);
		}
	}

	public string MPP_ListString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Guid mppEnabledList in _mppEnabledLists)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0:d}\":1, ", new object[1] { mppEnabledList });
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return stringBuilder.ToString();
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageTitle = PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_TITLE");
		if (base.PjContext.ContextInfo.PWAWebId != Guid.Empty)
		{
			if (!KillSwitch.ImportSitesUrlEncodeKillSwitch_IsActivated)
			{
				literalMsgPart2.Text = PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_COMPLETION_MESSAGE_PART_2", HttpUtility.HtmlEncode(base.PjContext.GetWebPartPageUrl("projects.aspx")));
			}
			else
			{
				literalMsgPart2.Text = PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_COMPLETION_MESSAGE_PART_2", base.PjContext.GetWebPartPageUrl("projects.aspx"));
			}
		}
		else
		{
			literalMsgPart2.Visible = false;
		}
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[2] { "RibbonPage", "ImportSite" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false);
		if (!((Page)(object)this).IsPostBack)
		{
			_jsGrid.JSControllerClassName = "PJ.ImportSitesGrid";
			PopulateAvailableWebs();
			_jsGrid.JsInitObject = new Dictionary<string, object>
			{
				{ "PWASitePath", "" },
				{ "WebServiceName", "PWA.ASMX" }
			};
			string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "arg", "OnSuccessCallback", "context");
			string text = "function CallServer(arg, context) { " + callbackEventReference + ";}";
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "CallServer", text);
		}
		LogUserEngagement("ImportSite");
	}

	private DataTable PopulateAvailableWebs()
	{
		Guid[] usedWorkspaces = base.PjContext.PSI.PWAWebService.AdminGetUsedWorkspacesIds();
		Dictionary<Guid, Guid> visibleLists = GetVisibleLists(usedWorkspaces);
		DataTable importableWebs = GetImportableWebs(visibleLists);
		if (importableWebs.Rows.Count > 0)
		{
			MakeProjectNamesUnique(importableWebs);
		}
		return importableWebs;
	}

	private DataTable GetImportableWebs(Dictionary<Guid, Guid> candidateWebs)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Invalid comparison between Unknown and I4
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Key", typeof(string));
		dataTable.Columns.Add("Web", typeof(Hyperlink));
		dataTable.Columns.Add("NewProjectName", typeof(string));
		dataTable.Columns.Add("ListName", typeof(Guid));
		List<LookupTypeItem> list = new List<LookupTypeItem>();
		List<LookupTypeInfo> list2 = new List<LookupTypeInfo>();
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			foreach (KeyValuePair<Guid, Guid> candidateWeb in candidateWebs)
			{
				try
				{
					SPWeb val2 = SPContext.Current.Site.OpenWeb(candidateWeb.Key);
					try
					{
						if (!((SPSecurableObject)val2).DoesUserHavePermissions((SPBasePermissions)131072))
						{
							continue;
						}
						List<LookupTypeItem> list3 = new List<LookupTypeItem>();
						string text = (string.IsNullOrEmpty(val2.Title) ? val2.Name : val2.Title);
						DataRow dataRow = dataTable.NewRow();
						dataRow["Key"] = val2.ID;
						Hyperlink val3 = new Hyperlink();
						val3.Address = val2.Url;
						val3.Display = text;
						dataRow["Web"] = val3;
						dataRow["NewProjectName"] = text;
						dataRow["ListName"] = candidateWeb.Value.ToString("N", CultureInfo.InvariantCulture);
						for (int i = 0; i < ((SPBaseCollection)val2.Lists).Count; i++)
						{
							try
							{
								SPList val4 = val2.Lists[i];
								if ((int)val4.BaseTemplate == 171 && ((SPSecurableObject)val4).DoesUserHavePermissions((SPBasePermissions)1))
								{
									LookupTypeItem val5 = new LookupTypeItem((object)val4.ID, val4.Title);
									if (AdminProjectSiteAllocator.HasMppInDocLib(val4))
									{
										_mppEnabledLists.Add(val4.ID);
										val5.ImageUrl = PJUtility.PWAImagePath("projicon.gif");
									}
									list3.Add(val5);
									list.Add(val5);
								}
							}
							catch (ArgumentException)
							{
							}
						}
						if (list3.Count > 0)
						{
							dataTable.Rows.Add(dataRow);
							LookupTypeInfo val6 = new LookupTypeInfo("LIST_" + val2.ID.ToString(null, CultureInfo.InvariantCulture), (IEnumerable<LookupTypeItem>)list3);
							val6.ShowImage = true;
							list2.Add(val6);
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(4580943u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "Error validating web {0} with error {1}", candidateWeb.Key, ex3);
				}
			}
			JSGrid jsGrid = _jsGrid;
			string[] obj = new string[1] { "Web" };
			bool[] array = new bool[1];
			jsGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dataTable, "Key", new FieldOrderCollection((IEnumerable<string>)obj, (IEnumerable<bool>)array), (IEnumerable<GridField>)GetGridFields(dataTable), (IEnumerable<GridColumn>)GetGridColumns());
			foreach (LookupTypeInfo item in list2)
			{
				_jsGrid.GridDataSerializer.RegisterPropLookupType(item);
			}
			GridSerializer gridDataSerializer = _jsGrid.GridDataSerializer;
			LookupTypeInfo val7 = new LookupTypeInfo("LISTS_ALL", (IEnumerable<LookupTypeItem>)list);
			val7.ShowImage = false;
			gridDataSerializer.RegisterPropLookupType(val7);
			return dataTable;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Dictionary<Guid, Guid> GetVisibleLists(Guid[] usedWorkspaces)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Dictionary<Guid, Guid> visibleLists = new Dictionary<Guid, Guid>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			SPSite val = new SPSite(SPContext.Current.Site.ID, SPContext.Current.Site.Zone);
			try
			{
				DoActionForChildWebs(val, delegate(SPWeb web)
				{
					//IL_0087: Expected O, but got Unknown
					try
					{
						if (!usedWorkspaces.Contains(web.ID))
						{
							IEnumerable<SPList> source = from item in ((IEnumerable)web.Lists).OfType<SPList>()
								where (int)item.BaseTemplate == 171
								select item;
							SPList val2 = source.OrderBy((SPList item) => item.Created).FirstOrDefault();
							if (val2 != null)
							{
								visibleLists.Add(web.ID, val2.ID);
							}
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(4580944u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "Error getting list s for web {0} with error {1}, skipping web", web.Name, ex2);
					}
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return visibleLists;
	}

	private void MakeProjectNamesUnique(DataTable dt)
	{
		string[] array = new string[dt.Rows.Count];
		for (int i = 0; i < dt.Rows.Count; i++)
		{
			array[i] = dt.Rows[i]["NewProjectName"] as string;
		}
		string[] array2 = base.PjContext.PSI.PWAWebService.ProjectMakeProjectNamesUnique(array);
		for (int j = 0; j < dt.Rows.Count; j++)
		{
			dt.Rows[j]["NewProjectName"] = array2[j];
		}
	}

	private void DoActionForChildWebs(SPSite site, Action<SPWeb> action)
	{
		IEnumerable<SPWeb> enumerable = null;
		enumerable = ((((Page)(object)this).Request.QueryString["SubWebsOnly"] == null) ? site.SafeEnumerateWebs() : GetAllSubWebsForCurrentUser(SPContext.Current.Web));
		foreach (SPWeb item in enumerable)
		{
			action(item);
		}
	}

	private IEnumerable<SPWeb> GetAllSubWebsForCurrentUser(SPWeb web)
	{
		foreach (SPWeb item in (SPBaseCollection)web.GetSubwebsForCurrentUser())
		{
			SPWeb subweb = item;
			foreach (SPWeb subweb2 in GetAllSubWebsForCurrentUser(subweb))
			{
				SPWeb val = subweb2;
				try
				{
					yield return subweb2;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		yield return web;
	}

	private IList<GridColumn> GetGridColumns()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		GridColumn val = new GridColumn();
		val.FieldKey = "Key";
		((BaseGridColumn)val).Name = string.Empty;
		val.IsVisible = false;
		list.Add(val);
		GridColumn val2 = new GridColumn();
		val2.FieldKey = "Web";
		((BaseGridColumn)val2).Name = PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_WEB_COLUMN_NAME");
		val2.IsSortable = true;
		val2.IsHidable = false;
		((BaseGridColumn)val2).Width = 250;
		list.Add(val2);
		GridColumn val3 = new GridColumn();
		val3.FieldKey = "NewProjectName";
		((BaseGridColumn)val3).Name = PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_NEW_PROJECT_COLUMN_NAME");
		val3.IsSortable = true;
		val3.IsHidable = false;
		((BaseGridColumn)val3).Width = 250;
		list.Add(val3);
		GridColumn val4 = new GridColumn();
		val4.FieldKey = "ListName";
		((BaseGridColumn)val4).Name = PJUtility.GetLocalizedString("IMPORT_SITE_PAGE_LIST_COLUMN_NAME");
		val4.IsSortable = true;
		val4.IsHidable = true;
		((BaseGridColumn)val4).Width = 120;
		list.Add(val4);
		return list;
	}

	private IList<GridField> GetGridFields(DataTable table)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		List<GridField> list = new List<GridField>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Key", "String");
		dictionary.Add("Web", "Hyperlink");
		dictionary.Add("NewProjectName", "ProjectName");
		dictionary.Add("ListName", "LISTS_ALL");
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			GridField val = new GridField();
			val.FieldKey = item.Key;
			val.SerializeDataValue = true;
			val.SerializeLocalizedValue = false;
			if (item.Key == "NewProjectName")
			{
				val.EditMode = (EditMode)3;
				val.SerializeLocalizedValue = true;
			}
			else if (item.Key == "ListName")
			{
				val.EditMode = (EditMode)1;
			}
			else
			{
				val.EditMode = (EditMode)0;
			}
			val.PropertyTypeId = item.Value;
			val.Localizer = (ValueLocalizer)delegate(DataRow row, object toConvert)
			{
				if (toConvert is Guid guid)
				{
					return guid.ToString("N", CultureInfo.InvariantCulture);
				}
				return (toConvert != null) ? toConvert.ToString() : "";
			};
			list.Add(val);
		}
		return list;
	}

	string ICallbackEventHandler.GetCallbackResult()
	{
		if (_failures == null && exc == null)
		{
			return "S";
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("ROOT");
		xmlDocument.AppendChild(xmlElement);
		if (exc != null)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement("ENTRY");
			xmlElement2.SetAttribute("errorID", 26031.ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		if (_failures != null)
		{
			foreach (KeyValuePair<Guid, PSErrorID[]> failure in _failures)
			{
				XmlElement xmlElement3 = xmlDocument.CreateElement("ENTRY");
				xmlElement3.SetAttribute("webID", failure.Key.ToString(null, CultureInfo.InvariantCulture));
				StringBuilder stringBuilder = new StringBuilder();
				PSErrorID[] value = failure.Value;
				foreach (PSErrorID pSErrorID in value)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0},", new object[1] { (int)pSErrorID });
				}
				if (failure.Value.Length > 0)
				{
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				xmlElement3.SetAttribute("errorID", stringBuilder.ToString());
				xmlElement.AppendChild(xmlElement3);
			}
		}
		return xmlDocument.OuterXml;
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			exc = ex2;
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlReader reader = XmlReader.Create(new StringReader(eventArgument));
		xmlDocument.Load(reader);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//WORKSPACE");
		List<TaskListImportInfo> list = new List<TaskListImportInfo>();
		foreach (XmlNode item2 in xmlNodeList)
		{
			TaskListImportInfo item = new TaskListImportInfo
			{
				ProjectName = item2.InnerText.Trim(),
				WebUniqueId = new Guid(item2.Attributes["webId"].Value)
			};
			XmlAttribute xmlAttribute = item2.Attributes["listId"];
			if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
			{
				item.ListUniqueId = new Guid(xmlAttribute.Value);
			}
			list.Add(item);
		}
		ULS.SendTraceTag(3672223u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Creating a project from NewProjectDialog - Add existing Sharepoint Site to Project Web App");
		ImportResult[] array = base.PjContext.PSI.PWAWebService.QueueImportTaskLists(list.ToArray());
		ProjectUsageLogging.ProjectUsageLogTag(6051661u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "ImportSite", list[0].ListUniqueId, "JobUID", array[0].JobUid);
		bool flag = false;
		_failures = new Dictionary<Guid, PSErrorID[]>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].JobUid == Guid.Empty)
			{
				_failures.Add(list[i].WebUniqueId, array[i].ErrorList);
				flag = true;
			}
		}
		if (!flag)
		{
			_failures = null;
		}
	}
}
