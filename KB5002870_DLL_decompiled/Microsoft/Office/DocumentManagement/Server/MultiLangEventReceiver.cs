using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.DocumentManagement.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MultiLangEventReceiver : SPItemEventReceiver
{
	private const string LANGUAGE = "Language";

	private const string BaseDocumentVersion = "TranslationBaseDocumentVersion";

	private const string TranslationStatus = "Translation Status";

	private const string TaskPlaceholderDocListItemID = "PlaceholderDocListItemID";

	private const string TaskStatus = "TaskStatus";

	private const string TaskStatusCancelled = "Cancelled";

	private const int SYSTEM_ACCOUNT_ID = 1073741823;

	private static Guid s_guidUseSPResourcePath = new Guid("{9C42F3C0-7EA7-4259-BC92-D7C8D9A81CE3}");

	private static readonly Guid WorkflowTemplateBaseID = new Guid("B4154DF4-CC53-4C4F-ADEF-1ECF0B7417F6");

	public static void Register(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.EventReceivers == null)
		{
			throw new ArgumentException("list");
		}
		list.EventReceivers.Add((SPEventReceiverType)10009, Utility.PolicyAssemblyFullyQualifiedName, typeof(MultiLangEventReceiver).FullName);
		list.EventReceivers.Add((SPEventReceiverType)3, Utility.PolicyAssemblyFullyQualifiedName, typeof(MultiLangEventReceiver).FullName);
		list.EventReceivers.Add((SPEventReceiverType)10002, Utility.PolicyAssemblyFullyQualifiedName, typeof(MultiLangEventReceiver).FullName);
	}

	public override void ItemFileMoved(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.ListItem == null)
		{
			throw new ArgumentNullException("properties.ListIem");
		}
		try
		{
			SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "MultiLangEventReceiver.ItemFileMovedKillSwitchId");
			SPWeb web = properties.ListItem.Web;
			SPFile file;
			string fileName;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "MultiLangEventReceiver.ItemFileMovedKillSwitchId"))
			{
				SPResourcePath val = FixPath(web, properties.BeforePath);
				file = web.GetFile(val);
				fileName = Path.GetFileName(val.DecodedUrl);
			}
			else
			{
				string text = FixUrl(web, properties.BeforeUrl);
				file = web.GetFile(text);
				fileName = Path.GetFileName(text);
			}
			if (!file.Exists)
			{
				SPFile file2;
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "MultiLangEventReceiver.ItemFileMovedKillSwitchId"))
				{
					SPResourcePath val2 = FixPath(web, properties.AfterPath);
					file2 = web.GetFile(val2);
				}
				else
				{
					string text2 = FixUrl(web, properties.AfterUrl);
					file2 = web.GetFile(text2);
				}
				SPListItem item = file2.Item;
				string name = file2.Name;
				if (string.Compare((string)((SPItem)item)["TranslationBaseDocument"], fileName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					SPList parentList = properties.ListItem.ParentList;
					UpdateItemsForBaseDoc(fileName, name, web, parentList, file2.ParentFolder);
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			EventReceiverUtility.RunItemEventReceiver("MultiLangEventReceiver.ItemDeleting", properties, delegate(SPListItem item)
			{
				SPFile file = item.File;
				if (file.Exists)
				{
					SPListItem baseDocListItem = GetBaseDocListItem(item.Web, file);
					if (baseDocListItem != null)
					{
						SPWorkflow runningTranslationWorkflow = GetRunningTranslationWorkflow(item.Web.Site, baseDocListItem);
						if (runningTranslationWorkflow != null)
						{
							SPWorkflowTaskCollection tasks = runningTranslationWorkflow.Tasks;
							for (int num = ((SPBaseCollection)tasks).Count - 1; num >= 0; num--)
							{
								SPWorkflowTask val = tasks[num];
								Hashtable extendedPropertiesAsHashtable = SPWorkflowTask.GetExtendedPropertiesAsHashtable((SPListItem)(object)val);
								int num2 = 0;
								try
								{
									num2 = int.Parse((string)extendedPropertiesAsHashtable["PlaceholderDocListItemID"], CultureInfo.InvariantCulture);
								}
								catch (Exception ex3)
								{
									if (!(ex3 is ArgumentNullException) && !(ex3 is FormatException) && !(ex3 is OverflowException))
									{
										throw;
									}
									num2 = 0;
								}
								if (num2 == ((SPItem)item).ID)
								{
									SPWorkflowTask.AlterTask((SPListItem)(object)val, new Hashtable { ["TaskStatus"] = "Cancelled" }, true);
								}
							}
						}
					}
				}
			});
		}
		catch (SPException)
		{
		}
		catch (ArgumentException)
		{
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.CurrentUserId == 1073741823 || (properties.BeforeProperties != null && string.IsNullOrEmpty((string)properties.BeforeProperties["vti_sourcecontrolcheckedoutby"])))
		{
			return;
		}
		if (properties.ListItem == null)
		{
			throw new ArgumentNullException("properties.ListItem");
		}
		try
		{
			SPWeb val = properties.OpenWeb();
			SPSite site = val.Site;
			SPFile file = properties.ListItem.File;
			if (!file.Exists)
			{
				return;
			}
			SPListItem baseDocListItem = GetBaseDocListItem(val, file);
			if (baseDocListItem == null)
			{
				return;
			}
			SPWorkflow val2 = GetRunningTranslationWorkflow(site, baseDocListItem);
			if (val2 == null)
			{
				val2 = GetLastCompletedTranslationWorkflow(site, baseDocListItem);
				if (val2 != null && file.CheckedOutDate > val2.Modified)
				{
					val2 = null;
				}
			}
			if (val2 == null || properties.BeforeProperties == null)
			{
				return;
			}
			SPListItem listItem = properties.ListItem;
			if (listItem != null)
			{
				object obj = properties.BeforeProperties["Translation Status"];
				object obj2 = properties.BeforeProperties["TranslationBaseDocumentVersion"];
				if (obj != null)
				{
					((SPItem)listItem)["Translation Status"] = obj;
				}
				if (obj2 != null)
				{
					((SPItem)listItem)["TranslationBaseDocumentVersion"] = obj2;
				}
				((SPEventReceiverBase)this).EventFiringEnabled = false;
				listItem.SystemUpdate();
			}
		}
		catch (SPException)
		{
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
		}
	}

	private static SPListItem GetBaseDocListItem(SPWeb web, SPFile filePlaceholderDoc)
	{
		SPListItem item = filePlaceholderDoc.Item;
		string text = (string)((SPItem)item)["TranslationBaseDocument"];
		if (string.IsNullOrEmpty(text) || string.Equals(text, filePlaceholderDoc.Name, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string decodedUrl = item.Path.DecodedUrl;
		string text2 = decodedUrl.Substring(0, decodedUrl.LastIndexOf('/') + 1) + text;
		SPFile file = web.GetFile(SPResourcePath.FromDecodedUrl(text2));
		return file.Item;
	}

	private static SPWorkflow GetRunningTranslationWorkflow(SPSite site, SPListItem item)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		SPWorkflow result = null;
		SPWorkflowCollection itemWorkflows = site.WorkflowManager.GetItemWorkflows(item);
		int num = 0;
		while (itemWorkflows != null && num < ((SPBaseCollection)itemWorkflows).Count)
		{
			SPWorkflow val = itemWorkflows[num];
			if (val.ParentAssociation.BaseId == WorkflowTemplateBaseID && (val.InternalState & 2) == 2)
			{
				result = val;
				break;
			}
			num++;
		}
		return result;
	}

	private static SPWorkflow GetLastCompletedTranslationWorkflow(SPSite site, SPListItem item)
	{
		SPWorkflow result = null;
		DateTime dateTime = DateTime.MinValue;
		SPWorkflowCollection itemWorkflows = site.WorkflowManager.GetItemWorkflows(item);
		int num = 0;
		while (itemWorkflows != null && num < ((SPBaseCollection)itemWorkflows).Count)
		{
			SPWorkflow val = itemWorkflows[num];
			if (val.ParentAssociation.BaseId == WorkflowTemplateBaseID && val.IsCompleted && val.Modified > dateTime)
			{
				dateTime = val.Modified;
				result = val;
			}
			num++;
		}
		return result;
	}

	private static void UpdateItemsForBaseDoc(string strBaseDocOld, string strBaseDocNew, SPWeb web, SPList list, SPFolder folder)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		string strServerRelativeUrlOfWeb = web.ServerRelativeUrl;
		if (strServerRelativeUrlOfWeb != "/")
		{
			strServerRelativeUrlOfWeb += "/";
		}
		SPQuery val = new SPQuery();
		val.Query = "<Where><Eq><FieldRef Name='TranslationBaseDocument' /><Value Type='Text'>" + strBaseDocOld + "</Value></Eq></Where>";
		val.Folder = folder;
		val.ViewAttributes = "ModerationType='Moderator'";
		val.ViewFields = ContentIterator.ItemCoreViewFields;
		val.ViewFieldsOnly = true;
		val.RowLimit = 200u;
		ContentIterator ci = new ContentIterator();
		BatchXmlWriter bxw = new BatchXmlWriter();
		try
		{
			bxw.StartBatch();
			ci.ProcessListItems(list, val, delegate(SPListItemCollection items)
			{
				ci.ProcessItems(items, delegate(SPListItem item)
				{
					bxw.StartMethod("Update");
					bxw.SetList(list.ID);
					bxw.SetVar("Cmd", "Save");
					bxw.SetVar("ID", ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
					bxw.SetVar("owsfileref", strServerRelativeUrlOfWeb + item.Url);
					bxw.SetVar("urn:schemas-microsoft-com:office:office#TranslationBaseDocument", strBaseDocNew);
					bxw.EndMethod();
				}, delegate(SPListItem item, Exception e)
				{
					ULS.SendTraceTag(930444654u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Multilang: item update failed for {0} with Exception {1}: {2}", item.Url, e.Message, e.StackTrace);
					return false;
				});
			}, (SPListItemCollection items, Exception e) => false);
			bxw.EndBatch();
			list.ParentWeb.ProcessBatchData(bxw.ToString());
		}
		finally
		{
			if (bxw != null)
			{
				((IDisposable)bxw).Dispose();
			}
		}
	}

	internal static string FixUrl(SPWeb web, string url)
	{
		SPResourcePath path = SPResourcePath.FromLegacyUrl(url);
		return FixPath(web, path).DecodedUrl;
	}

	internal static SPResourcePath FixPath(SPWeb web, SPResourcePath path)
	{
		if (web.ServerRelativeUrl == "/")
		{
			return path;
		}
		string text = web.ServerRelativeUrl.TrimStart('/');
		if (path.DecodedUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase) && path.DecodedUrl.Length > text.Length)
		{
			return SPResourcePath.FromDecodedUrl(path.DecodedUrl.Substring(text.Length + 1));
		}
		return path;
	}
}
