using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class IdeasListWrapper : IIdeasListWrapper, IDisposable
{
	private IPlatformContext _context;

	private SPSite _sharePointSite;

	private SPWeb _sharePointWeb;

	private SPList _sharePointList;

	private Dictionary<string, string> _xmlMappings;

	private SPListItem _sharePointListItem;

	private SPField _projectUidField;

	private Guid _projectUid = Guid.Empty;

	private SPField _projectPublishJobIdField;

	private Guid _projectPublishJobId = Guid.Empty;

	private SPField _projectStatusField;

	private string _projectStatus;

	public Guid WebId { get; private set; }

	public Guid ListId { get; private set; }

	public int ItemId { get; private set; }

	protected SPWeb SharePointWeb
	{
		get
		{
			//IL_006d: Expected O, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			if (_sharePointWeb == null)
			{
				try
				{
					Guid siteId = _context.Site.ID;
					Guid webId = WebId;
					SPSite site = null;
					SPWeb web = null;
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						site = new SPSite(siteId);
						web = site.OpenWeb(webId);
					});
					_sharePointSite = site;
					_sharePointWeb = web;
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					_context.Error.SendEventWithExceptionTag(83104u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityImpersonationFailed, ULSTraceLevel.Medium, $"Failed to impersonate the user: siteId = {_context.Site.ID}", ex2);
					_sharePointWeb = _context.Site.AllWebs[WebId];
				}
				if (_sharePointWeb == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Could not open the SPWeb with ID {0}", new object[1] { WebId }));
				}
			}
			return _sharePointWeb;
		}
	}

	protected SPList SharePointList
	{
		get
		{
			if (_sharePointList == null)
			{
				_sharePointList = SharePointWeb.Lists[ListId];
				if (_sharePointList == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Could not open the SPList with ID {0}", new object[1] { ListId }));
				}
			}
			return _sharePointList;
		}
	}

	public Dictionary<string, string> XmlMappings
	{
		get
		{
			if (_xmlMappings == null)
			{
				_xmlMappings = new Dictionary<string, string>();
				if (!SharePointList.RootFolder.Properties.ContainsKey("ProjectFieldMappings"))
				{
					return _xmlMappings;
				}
				try
				{
					string s = (string)SharePointList.RootFolder.Properties["ProjectFieldMappings"];
					using XmlReader reader = XmlReader.Create(new StringReader(s));
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(reader);
					XmlNode firstChild = xmlDocument.FirstChild;
					if (firstChild.HasChildNodes)
					{
						for (int i = 0; i < firstChild.ChildNodes.Count; i++)
						{
							_xmlMappings.Add(firstChild.ChildNodes[i].Attributes[1].InnerText, firstChild.ChildNodes[i].Attributes[0].InnerText);
						}
					}
				}
				catch (XmlException ex)
				{
					_context.Error.SendEventWithExceptionTag(129229u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityIdeaListInvalidXmlMappings, ULSTraceLevel.Medium, $"Invalid xml mappings for listId = {SharePointList.ID}", ex);
				}
			}
			return _xmlMappings;
		}
	}

	protected SPListItem SharePointListItem
	{
		get
		{
			if (_sharePointListItem == null)
			{
				_sharePointListItem = SharePointList.GetItemByIdAllFields(ItemId);
				if (_sharePointListItem == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Could not open the SPListItem with ID {0}", new object[1] { ItemId }));
				}
			}
			return _sharePointListItem;
		}
	}

	protected SPField ProjectUidField
	{
		get
		{
			if (_projectUidField == null)
			{
				_projectUidField = GetSPField("MSPWAPROJUID", (SPFieldType)14, visible: false, readOnly: false);
			}
			return _projectUidField;
		}
	}

	public Guid ProjectUid
	{
		get
		{
			if (_projectUid == Guid.Empty)
			{
				Guid id = ProjectUidField.Id;
				string text = SharePointListItem[id] as string;
				if (!string.IsNullOrEmpty(text))
				{
					_projectUid = new Guid(text);
				}
			}
			return _projectUid;
		}
		set
		{
			Guid id = ProjectUidField.Id;
			SharePointListItem[id] = value;
			bool allowUnsafeUpdates = SharePointWeb.AllowUnsafeUpdates;
			SharePointWeb.AllowUnsafeUpdates = true;
			((SPItem)SharePointListItem).Update();
			SharePointWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			_projectUid = value;
		}
	}

	protected SPField ProjectPublishJobIdField
	{
		get
		{
			if (_projectPublishJobIdField == null)
			{
				_projectPublishJobIdField = GetSPField("MSPWAPROJPUBJOBID", (SPFieldType)14, visible: false, readOnly: false);
			}
			return _projectPublishJobIdField;
		}
	}

	public Guid ProjectPublishJobId
	{
		get
		{
			if (_projectPublishJobId == Guid.Empty)
			{
				Guid id = ProjectPublishJobIdField.Id;
				string text = SharePointListItem[id] as string;
				if (!string.IsNullOrEmpty(text))
				{
					_projectPublishJobId = new Guid(text);
				}
			}
			return _projectPublishJobId;
		}
		set
		{
			Guid id = ProjectPublishJobIdField.Id;
			SharePointListItem[id] = value;
			bool allowUnsafeUpdates = SharePointWeb.AllowUnsafeUpdates;
			SharePointWeb.AllowUnsafeUpdates = true;
			((SPItem)SharePointListItem).Update();
			SharePointWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			_projectPublishJobId = value;
		}
	}

	protected SPField ProjectStatusField
	{
		get
		{
			if (_projectStatusField == null)
			{
				_projectStatusField = GetSPField(PSResourceManager.PSI.GetString("WORKFLOW_IDEA_LIST_STATUS_COLUMN", _context.LanguageCulture), (SPFieldType)2, visible: true, readOnly: true);
			}
			return _projectStatusField;
		}
	}

	public string ProjectStatus
	{
		get
		{
			if (_projectStatus == null)
			{
				Guid id = ProjectStatusField.Id;
				_projectStatus = SharePointListItem[id] as string;
			}
			return _projectStatus;
		}
		set
		{
			Guid id = ProjectStatusField.Id;
			SharePointListItem[id] = value;
			bool allowUnsafeUpdates = SharePointWeb.AllowUnsafeUpdates;
			SharePointWeb.AllowUnsafeUpdates = true;
			((SPItem)SharePointListItem).Update();
			SharePointWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			_projectStatus = value;
		}
	}

	public object this[string fieldName] => ((SPItem)SharePointListItem)[fieldName];

	public object this[Guid fieldId] => SharePointListItem[fieldId];

	internal IdeasListWrapper(IPlatformContext context, Guid webId, Guid listId, int itemId)
	{
		_context = context;
		WebId = webId;
		ListId = listId;
		ItemId = itemId;
	}

	private SPField GetSPField(string name, SPFieldType type, bool visible, bool readOnly)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCollection fields = SharePointList.Fields;
		SPField val = ((IEnumerable)fields).OfType<SPField>().FirstOrDefault((SPField fld) => fld.Hidden == !visible && fld.Type == type && fld.Title == name);
		if (val == null)
		{
			_context.Error.SendTraceTag(83105u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPField \"{0}\" not found. Creating it.", new object[1] { name }));
			bool allowUnsafeUpdates = SharePointWeb.AllowUnsafeUpdates;
			SharePointWeb.AllowUnsafeUpdates = true;
			string text = fields.Add(name, type, false);
			val = fields.GetFieldByInternalName(text);
			val.ReadOnlyField = readOnly;
			val.Update();
			((SPItem)SharePointListItem).Update();
			if (visible)
			{
				SPView defaultView = SharePointList.DefaultView;
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				viewFields.Add(val);
				defaultView.Update();
			}
			else
			{
				val.Hidden = true;
				val.Update();
			}
			SharePointWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			_sharePointListItem = null;
		}
		return val;
	}

	public SPFieldType GetSPType(string fieldName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return ((SPItem)SharePointListItem).Fields.GetField(fieldName).Type;
	}

	public void Dispose()
	{
		if (_sharePointWeb != null)
		{
			_sharePointWeb.Dispose();
		}
		if (_sharePointSite != null)
		{
			_sharePointSite.Dispose();
		}
	}
}
