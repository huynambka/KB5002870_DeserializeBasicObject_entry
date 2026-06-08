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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022CB RID: 8907
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TaskListFieldIterator : DividingListFieldIterator
	{
		// Token: 0x17006801 RID: 26625
		// (get) Token: 0x06015DAB RID: 89515 RVA: 0x0085FC8C File Offset: 0x0085DE8C
		protected bool IsDefaultTaskFieldOrdering
		{
			get
			{
				List<string> defaultFieldOrder = this.DefaultFieldOrder;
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

		// Token: 0x17006802 RID: 26626
		// (get) Token: 0x06015DAC RID: 89516 RVA: 0x0085FCF0 File Offset: 0x0085DEF0
		private List<string> FieldOrderFromDisk
		{
			get
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\Features\\ctypes\\", 15);
				string text = Path.Combine(versionedGenericSetupPath, "ctypeswss.xml");
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(text))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
				string text2 = string.Format(CultureInfo.InvariantCulture, "/sp:Elements/sp:ContentType[@ID = '{0}']", new object[] { SPBuiltInContentTypeId.Task.ToString() });
				XmlElement xmlElement = xmlDocument.SelectSingleNode(text2, xmlNamespaceManager) as XmlElement;
				if (xmlElement != null)
				{
					XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("FieldRef");
					List<string> list = new List<string>();
					list.Insert(0, "ContentType");
					foreach (object obj in elementsByTagName)
					{
						XmlElement xmlElement2 = (XmlElement)obj;
						list.Add(xmlElement2.GetAttribute("Name"));
					}
					return list;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17006803 RID: 26627
		// (get) Token: 0x06015DAD RID: 89517 RVA: 0x0085FE38 File Offset: 0x0085E038
		private List<string> DefaultFieldOrder
		{
			get
			{
				if (HttpRuntime.Cache != null)
				{
					List<string> list = HttpRuntime.Cache.Get("DefaultTaskFieldOrder") as List<string>;
					if (list == null)
					{
						list = this.FieldOrderFromDisk;
						HttpRuntime.Cache.Insert("DefaultTaskFieldOrder", list);
					}
					return list;
				}
				return this.FieldOrderFromDisk;
			}
		}

		// Token: 0x06015DAE RID: 89518 RVA: 0x0085FE84 File Offset: 0x0085E084
		public TaskListFieldIterator()
		{
			this._showRelatedItems = SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "ShowRelatedItems", "1", StringComparison.OrdinalIgnoreCase);
			base.ShowExpanded = SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "Expanded", "1", StringComparison.OrdinalIgnoreCase);
			if (!this.IsDefaultTaskFieldOrdering)
			{
				base.ShowExpanded = true;
				this._allTop = true;
			}
		}

		// Token: 0x17006804 RID: 26628
		// (get) Token: 0x06015DAF RID: 89519 RVA: 0x0085FEEF File Offset: 0x0085E0EF
		protected override string DefaultTemplateName
		{
			get
			{
				return "TaskListFieldIterator";
			}
		}

		// Token: 0x06015DB0 RID: 89520 RVA: 0x0085FEF8 File Offset: 0x0085E0F8
		private bool ShowFoundField(SPField field)
		{
			if (field.InternalName == "Body")
			{
				return field.FieldRenderingControl.ItemFieldValue != field.DefaultValueTyped;
			}
			if (field.InternalName == "RelatedItems")
			{
				return this._showRelatedItems || field.FieldRenderingControl.ItemFieldValue != field.DefaultValueTyped;
			}
			return !(field.InternalName == "PercentComplete") || base.ControlMode != SPControlMode.New;
		}

		// Token: 0x06015DB1 RID: 89521 RVA: 0x0085FF84 File Offset: 0x0085E184
		protected override bool IsTopField(SPField field)
		{
			if (field.Required || this._allTop)
			{
				return true;
			}
			string text = ";#" + base.TopFields + ";#";
			string text2 = ";#" + field.InternalName + ";#";
			if (text.IndexOf(text2) != -1)
			{
				return this.ShowFoundField(field);
			}
			text2 = ";#" + field.Title + ";#";
			return text.IndexOf(text2) != -1 && this.ShowFoundField(field);
		}

		// Token: 0x0400E0AD RID: 57517
		private bool _allTop;

		// Token: 0x0400E0AE RID: 57518
		private bool _showRelatedItems;
	}
}
