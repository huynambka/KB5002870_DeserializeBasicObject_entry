using System;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtListColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	private string viewname;

	private string query;

	private string whereclause;

	private string orderbyclause;

	internal string ViewName => viewname;

	internal string WhereClause => whereclause;

	internal string OrderByClause => orderbyclause;

	internal SmtListColumnDefinitionCollection(SPList list, string viewName)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		viewname = list.DefaultView.Title;
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val = item;
			if (val.Title.Equals(viewName))
			{
				viewname = viewName;
				break;
			}
		}
		object[] data = new object[2] { viewname, list.Title };
		ULS.SendTraceTag(876114742u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtListColumnDefinition.ctor: Using View '{0}' for List '{1}'", data);
		Initialize(list);
	}

	private void Initialize(SPList list)
	{
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Invalid comparison between Unknown and I4
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		string text = "<myquery>";
		string text2 = "</myquery>";
		query = list.Views[ViewName].Query;
		if (string.IsNullOrEmpty(query))
		{
			string formattedString = Resources.GetFormattedString("SmtViewDoesNotExist", ViewName);
			ULS.SendTraceTag(876114743u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, formattedString);
		}
		if (!string.IsNullOrEmpty(query))
		{
			whereclause = string.Empty;
			orderbyclause = string.Empty;
			string text3 = query;
			try
			{
				text3 = "<?xml version='1.0' encoding='utf-8'?>" + text + query + text2;
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(text3);
			}
			catch (XmlException ex)
			{
				object[] data = new object[1] { ex.Message };
				ULS.SendTraceTag(896218934u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtListColumnDefinitionCollection.Initialize - attempting recovery from xml parse error: '{0}'", data);
				throw;
			}
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text3));
			try
			{
				xmlTextReader.Normalization = true;
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				while (xmlTextReader.Read() && !xmlTextReader.EOF)
				{
					switch (xmlTextReader.NodeType)
					{
					case XmlNodeType.Element:
						if (xmlTextReader.LocalName.Equals("Where"))
						{
							whereclause = xmlTextReader.ReadInnerXml();
							if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName.Equals("OrderBy"))
							{
								orderbyclause = xmlTextReader.ReadInnerXml();
							}
						}
						else if (xmlTextReader.LocalName.Equals("OrderBy"))
						{
							orderbyclause = xmlTextReader.ReadInnerXml();
							if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName.Equals("Where"))
							{
								whereclause = xmlTextReader.ReadInnerXml();
							}
						}
						break;
					}
				}
			}
			catch (XmlException ex2)
			{
				object[] data2 = new object[1] { ex2.Message };
				ULS.SendTraceTag(896218935u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtListColumnDefinitionCollection.Initialize - could not recover from xml parse error: '{0}'", data2);
				throw;
			}
			finally
			{
				xmlTextReader.Close();
			}
		}
		else
		{
			query = string.Empty;
		}
		AddColumnsToDefaultView(list);
		int num = checked(base.MandatoryColumnCount - 1);
		bool flag = false;
		if ((int)list.BaseType == 1)
		{
			string key = Resources.GetString("SmtOLContainerTypeName");
			base.InternalNames.Add(key, "TypeImage");
			base.FldTypes.Add(key, (SPFieldType)2);
			base.Filterable.Add(key, value: true);
			base.Sortable.Add(key, value: true);
			flag = true;
			num = checked(num + 1);
		}
		SPViewFieldCollection viewFields = list.Views[viewname].ViewFields;
		foreach (string item in (SPBaseCollection)viewFields)
		{
			SPField val = null;
			try
			{
				val = list.Fields.GetField(item);
			}
			catch (ArgumentException)
			{
			}
			if (val != null && (!val.Title.Equals("Status") || !list.Title.Equals("Long Running Operation Status")) && val != null && !string.IsNullOrEmpty(val.Title) && (!flag || !item.Equals("DocIcon", StringComparison.Ordinal)) && !base.InternalNames.ContainsKey(val.Title))
			{
				num = checked(num + 1);
				if (string.IsNullOrEmpty(base.MenuColumn) && val.Title.ToUpperInvariant().Contains(Resources.GetString("SmtDisplayNameTitle")))
				{
					base.MenuColumn = val.Title;
					base.MenuColumnNumber = num;
				}
				if (string.IsNullOrEmpty(base.MenuColumn) && val.Title.ToUpperInvariant().Contains(Resources.GetString("SmtDisplayNameName")))
				{
					base.MenuColumn = val.Title;
					base.MenuColumnNumber = num;
				}
				if (string.IsNullOrEmpty(base.MenuColumn) && val.Title.ToUpperInvariant().Contains(Resources.GetString("SmtDisplayUrlName")))
				{
					base.MenuColumn = val.Title;
					base.MenuColumnNumber = num;
				}
				base.InternalNames.Add(val.Title, item);
				base.Filterable.Add(val.Title, val.Filterable);
				base.Sortable.Add(val.Title, val.Sortable);
				if ((int)val.Type == 0 && val.FieldValueType == typeof(DateTime))
				{
					val.Type = (SPFieldType)4;
				}
				base.FldTypes.Add(val.Title, val.Type);
			}
		}
	}

	private static void AddColumnsToDefaultView(SPList list)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		if (!list.Title.Equals("Long Running Operation Status") || ((SPBaseCollection)list.DefaultView.ViewFields).Count > 5 || !((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			return;
		}
		string[] array = new string[10] { "Type Of Job", "Title", "ID", "Time Started", "User Name", "Status", "Status Description", "Sucesses Encountered", "Errors Encountered", "Time Last Updated" };
		try
		{
			SPView defaultView = list.DefaultView;
			defaultView.ViewFields.DeleteAll();
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				foreach (SPField item in (SPBaseCollection)list.Fields)
				{
					SPField val = item;
					if (val.Title.Equals(array[i]))
					{
						defaultView.ViewFields.Add(val);
					}
				}
			}
			list.ParentWeb.AllowUnsafeUpdates = true;
			defaultView.Update();
		}
		finally
		{
			list.ParentWeb.AllowUnsafeUpdates = false;
		}
	}
}
