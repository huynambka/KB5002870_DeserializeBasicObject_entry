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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class HierarchyResultControl : PickerResultControlBase
{
	private const string ResultTableId = "resultTable";

	private SPProviderInitialData m_PickerInitialData;

	public SPProviderInitialData PickerInitialData
	{
		get
		{
			return m_PickerInitialData;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_PickerInitialData = value;
			if (base.PickerDialog != null)
			{
				base.PickerDialog.ResultTypeIsJson = m_PickerInitialData.ResultTypeIsJson;
				base.PickerDialog.DetailedViewEnabled = m_PickerInitialData.DetailedViewEnabled;
				base.PickerDialog.HierarchyDisplayEnabled = m_PickerInitialData.HierarchialDisplayEnabled;
			}
		}
	}

	internal string GetJSONPickerInitialData()
	{
		if (PickerInitialData == null)
		{
			return string.Empty;
		}
		return SerializeObjectToJson(PickerInitialData, typeof(SPProviderInitialData));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderControl(HtmlTextWriter writer)
	{
		CreateTable().RenderControl(writer);
	}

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
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__SELECTION__HELPER__", "\r\n                function " + SPHttpUtility.EcmaScriptStringLiteralEncode(base.PickerDialog.GetSelectedClientSideFunctionName) + "()\r\n                {\r\n                    var selKeys=new Array(selected.length);\r\n                    for(i=0;i<selected.length;i++)\r\n                    {\r\n                        var uniquekey=selected[i].getAttribute('key').toString();\r\n                        selKeys[i]=uniquekey;\r\n                    }\r\n                    return selKeys;\r\n                }\r\n");
		return table;
	}

	public override string GenerateResults()
	{
		if (base.PickerDialog.ClaimsResults == null)
		{
			return string.Empty;
		}
		return SerializeObjectToJson(base.PickerDialog.ClaimsResults, typeof(SPProviderHierarchyTree[]));
	}

	internal static SPProviderHierarchyTree[] PopulateTreeWithName(SPProviderHierarchyTree[] tree)
	{
		if (tree != null)
		{
			SPProviderHierarchyTree[] array = new SPProviderHierarchyTree[tree.Length];
			for (int i = 0; i < tree.Length; i++)
			{
				array[i] = PopulateTreeWithName(tree[i]);
			}
			tree = array;
		}
		return tree;
	}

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
				SPProviderHierarchyNode sPProviderHierarchyNode = (SPProviderHierarchyNode)queue.Dequeue();
				sPProviderHierarchyNode.ProviderName = providerName;
				SPProviderHierarchyNode[] children2 = sPProviderHierarchyNode.Children;
				for (int j = 0; j < children2.Length; j++)
				{
					queue.Enqueue(children2[j]);
				}
			}
		}
		return tree;
	}

	internal static string SerializeObjectToJson(object objLookupData, Type type)
	{
		string result = string.Empty;
		if (objLookupData != null)
		{
			char[] array = new char[1];
			char[] trimChars = array;
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type);
			using MemoryStream memoryStream = new MemoryStream(10000);
			try
			{
				XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream);
				dataContractJsonSerializer.WriteObject(memoryStream, objLookupData);
				xmlDictionaryWriter.Flush();
				result = Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(trimChars);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963864888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error Serializing to Json object {0}", ex);
			}
		}
		else
		{
			ULS.SendTraceTag(963864889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "InitialHierarchy is null ");
		}
		return result;
	}
}
