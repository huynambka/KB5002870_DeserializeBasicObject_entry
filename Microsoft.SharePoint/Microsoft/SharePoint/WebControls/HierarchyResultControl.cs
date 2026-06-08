using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F8B RID: 3979
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class HierarchyResultControl : PickerResultControlBase
	{
		// Token: 0x17003182 RID: 12674
		// (get) Token: 0x0600A237 RID: 41527 RVA: 0x0041A5DB File Offset: 0x004187DB
		// (set) Token: 0x0600A238 RID: 41528 RVA: 0x0041A5E4 File Offset: 0x004187E4
		public SPProviderInitialData PickerInitialData
		{
			get
			{
				return this.m_PickerInitialData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_PickerInitialData = value;
				if (base.PickerDialog != null)
				{
					base.PickerDialog.ResultTypeIsJson = this.m_PickerInitialData.ResultTypeIsJson;
					base.PickerDialog.DetailedViewEnabled = this.m_PickerInitialData.DetailedViewEnabled;
					base.PickerDialog.HierarchyDisplayEnabled = this.m_PickerInitialData.HierarchialDisplayEnabled;
				}
			}
		}

		// Token: 0x0600A239 RID: 41529 RVA: 0x0041A650 File Offset: 0x00418850
		internal string GetJSONPickerInitialData()
		{
			if (this.PickerInitialData == null)
			{
				return string.Empty;
			}
			return HierarchyResultControl.SerializeObjectToJson(this.PickerInitialData, typeof(SPProviderInitialData));
		}

		// Token: 0x0600A23A RID: 41530 RVA: 0x0041A675 File Offset: 0x00418875
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderControl(HtmlTextWriter writer)
		{
			this.CreateTable().RenderControl(writer);
		}

		// Token: 0x0600A23B RID: 41531 RVA: 0x0041A684 File Offset: 0x00418884
		private Table CreateTable()
		{
			Table table = new Table();
			table.Width = Unit.Percentage(100.0);
			table.ID = "resultTable";
			table.CssClass = "ms-pickerresulttable";
			table.CellSpacing = 0;
			table.CellPadding = 0;
			table.BackColor = Color.White;
			table.Attributes.Add("hideFocus", "true");
			table.Attributes.Add("onkeydown", "return window.tableKeyDown(this, " + SPHttpUtility.EcmaScriptStringLiteralEncode(base.PickerDialog.MultiSelect.ToString().ToLower(CultureInfo.InvariantCulture)) + ", event);");
			table.Attributes.Add("EditorControlClientId", base.PickerDialog.EditorControl.ClientID);
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "__SELECTION__HELPER__", "\r\n                function " + SPHttpUtility.EcmaScriptStringLiteralEncode(base.PickerDialog.GetSelectedClientSideFunctionName) + "()\r\n                {\r\n                    var selKeys=new Array(selected.length);\r\n                    for(i=0;i<selected.length;i++)\r\n                    {\r\n                        var uniquekey=selected[i].getAttribute('key').toString();\r\n                        selKeys[i]=uniquekey;\r\n                    }\r\n                    return selKeys;\r\n                }\r\n");
			return table;
		}

		// Token: 0x0600A23C RID: 41532 RVA: 0x0041A786 File Offset: 0x00418986
		public override string GenerateResults()
		{
			if (base.PickerDialog.ClaimsResults == null)
			{
				return string.Empty;
			}
			return HierarchyResultControl.SerializeObjectToJson(base.PickerDialog.ClaimsResults, typeof(SPProviderHierarchyTree[]));
		}

		// Token: 0x0600A23D RID: 41533 RVA: 0x0041A7B8 File Offset: 0x004189B8
		internal static SPProviderHierarchyTree[] PopulateTreeWithName(SPProviderHierarchyTree[] tree)
		{
			if (tree != null)
			{
				SPProviderHierarchyTree[] array = new SPProviderHierarchyTree[tree.Length];
				for (int i = 0; i < tree.Length; i++)
				{
					array[i] = HierarchyResultControl.PopulateTreeWithName(tree[i]);
				}
				tree = array;
			}
			return tree;
		}

		// Token: 0x0600A23E RID: 41534 RVA: 0x0041A7F0 File Offset: 0x004189F0
		internal static SPProviderHierarchyTree PopulateTreeWithName(SPProviderHierarchyTree tree)
		{
			string providerName = tree.ProviderName;
			SPProviderHierarchyNode[] children = tree.Children;
			for (int i = 0; i < children.Length; i++)
			{
				Queue queue = new Queue();
				queue.Enqueue(children[i]);
				while (queue.Count > 0)
				{
					SPProviderHierarchyNode spproviderHierarchyNode = (SPProviderHierarchyNode)queue.Dequeue();
					spproviderHierarchyNode.ProviderName = providerName;
					SPProviderHierarchyNode[] children2 = spproviderHierarchyNode.Children;
					for (int j = 0; j < children2.Length; j++)
					{
						queue.Enqueue(children2[j]);
					}
				}
			}
			return tree;
		}

		// Token: 0x0600A23F RID: 41535 RVA: 0x0041A870 File Offset: 0x00418A70
		internal static string SerializeObjectToJson(object objLookupData, Type type)
		{
			string text = string.Empty;
			if (objLookupData != null)
			{
				char[] array = new char[1];
				char[] array2 = array;
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type);
				using (MemoryStream memoryStream = new MemoryStream(10000))
				{
					try
					{
						XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream);
						dataContractJsonSerializer.WriteObject(memoryStream, objLookupData);
						xmlDictionaryWriter.Flush();
						text = Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(array2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(963864888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error Serializing to Json object {0}", new object[] { ex });
					}
					return text;
				}
			}
			ULS.SendTraceTag(963864889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "InitialHierarchy is null ");
			return text;
		}

		// Token: 0x04005D36 RID: 23862
		private const string ResultTableId = "resultTable";

		// Token: 0x04005D37 RID: 23863
		private SPProviderInitialData m_PickerInitialData;
	}
}
