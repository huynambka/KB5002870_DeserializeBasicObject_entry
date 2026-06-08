using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaskListFieldIterator : DividingListFieldIterator
{
	private bool _allTop;

	private bool _showRelatedItems;

	protected bool IsDefaultTaskFieldOrdering
	{
		get
		{
			List<string> defaultFieldOrder = DefaultFieldOrder;
			Hashtable internalNameDict = base.ItemContext.ContentType.Fields.InternalNameDict;
			for (int i = 0; i < defaultFieldOrder.Count; i++)
			{
				if (internalNameDict.Contains(defaultFieldOrder[i]) && (int)internalNameDict[defaultFieldOrder[i]] != i)
				{
					return false;
				}
			}
			return true;
		}
	}

	private List<string> FieldOrderFromDisk
	{
		get
		{
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\Features\\ctypes\\", 15);
			string url = Path.Combine(versionedGenericSetupPath, "ctypeswss.xml");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(url))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
			string xpath = string.Format(CultureInfo.InvariantCulture, "/sp:Elements/sp:ContentType[@ID = '{0}']", new object[1] { SPBuiltInContentTypeId.Task.ToString() });
			if (xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager) is XmlElement xmlElement)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("FieldRef");
				List<string> list = new List<string>();
				list.Insert(0, "ContentType");
				{
					foreach (XmlElement item in elementsByTagName)
					{
						list.Add(item.GetAttribute("Name"));
					}
					return list;
				}
			}
			throw new InvalidOperationException();
		}
	}

	private List<string> DefaultFieldOrder
	{
		get
		{
			if (HttpRuntime.Cache != null)
			{
				List<string> list = HttpRuntime.Cache.Get("DefaultTaskFieldOrder") as List<string>;
				if (list == null)
				{
					list = FieldOrderFromDisk;
					HttpRuntime.Cache.Insert("DefaultTaskFieldOrder", list);
				}
				return list;
			}
			return FieldOrderFromDisk;
		}
	}

	protected override string DefaultTemplateName => "TaskListFieldIterator";

	public TaskListFieldIterator()
	{
		_showRelatedItems = SPRequestParameterUtility.QueryStringEquals(Context.Request, "ShowRelatedItems", "1", StringComparison.OrdinalIgnoreCase);
		base.ShowExpanded = SPRequestParameterUtility.QueryStringEquals(Context.Request, "Expanded", "1", StringComparison.OrdinalIgnoreCase);
		if (!IsDefaultTaskFieldOrdering)
		{
			base.ShowExpanded = true;
			_allTop = true;
		}
	}

	private bool ShowFoundField(SPField field)
	{
		if (field.InternalName == "Body")
		{
			return field.FieldRenderingControl.ItemFieldValue != field.DefaultValueTyped;
		}
		if (field.InternalName == "RelatedItems")
		{
			if (!_showRelatedItems)
			{
				return field.FieldRenderingControl.ItemFieldValue != field.DefaultValueTyped;
			}
			return true;
		}
		if (field.InternalName == "PercentComplete")
		{
			return base.ControlMode != SPControlMode.New;
		}
		return true;
	}

	protected override bool IsTopField(SPField field)
	{
		if (field.Required || _allTop)
		{
			return true;
		}
		string text = ";#" + base.TopFields + ";#";
		string value = ";#" + field.InternalName + ";#";
		if (text.IndexOf(value) != -1)
		{
			return ShowFoundField(field);
		}
		value = ";#" + field.Title + ";#";
		if (text.IndexOf(value) != -1)
		{
			return ShowFoundField(field);
		}
		return false;
	}
}
