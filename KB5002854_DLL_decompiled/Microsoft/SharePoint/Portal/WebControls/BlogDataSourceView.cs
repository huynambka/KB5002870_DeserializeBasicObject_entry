using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BlogDataSourceView : SPDataSourceView
{
	private IDataSource m_Owner;

	private BlogView m_OwnerControl;

	private bool m_IsPublic;

	public BlogDataSourceView(IDataSource owner, BlogView ownerControl, bool isPublic)
		: base(owner, string.Empty)
	{
		m_Owner = owner;
		m_OwnerControl = ownerControl;
		m_IsPublic = isPublic;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		Guid guid = Guid.Empty;
		IOrderedDictionary values = ((SPDataSourceView)this).SelectParameters.GetValues(HttpContext.Current, (Control)m_Owner);
		foreach (DictionaryEntry item in values)
		{
			string text = ((string)item.Key).ToUpperInvariant();
			if (text == "SITEID")
			{
				guid = new Guid((string)item.Value);
			}
		}
		SPList val = null;
		IEnumerable enumerable = null;
		SPSite val2 = new SPSite(guid);
		try
		{
			string text2 = ((StringDictionary)(object)val2.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"];
			if (string.IsNullOrEmpty(text2))
			{
				return new SPDataSourceViewResultItem[0];
			}
			new Guid(text2);
			val = BlogViewUtility.GetList(m_OwnerControl.BlogWeb, (SPListTemplateType)301);
			string query = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			uint num = 0u;
			string[] fieldList = null;
			SortedList<string, object> sortedList = new SortedList<string, object>();
			((SPDataSourceView)this).GetQueryAndFieldStringFromSelectCommand(ref query, ref text3, ref text4, ref text5, ref fieldList, ref num, sortedList, arguments);
			SPQuery val3 = new SPQuery();
			val3.Query = query;
			val3.ViewAttributes = "ModerationType=\"HideUnapproved\"";
			val3.DatesInUtc = true;
			if (!string.IsNullOrEmpty(text3))
			{
				val3.ViewFields = text3;
			}
			if ((int)((SPDataSourceView)this).Scope != 0)
			{
				val3.ViewAttributes = "Scope=" + ((object)((SPDataSourceView)this).Scope).ToString();
			}
			if (!string.IsNullOrEmpty(text3))
			{
				val3.ViewFields = text3;
			}
			if (num != 0)
			{
				val3.RowLimit = num;
			}
			SPListItemCollection items = val.GetItems(val3);
			if (((SPBaseCollection)items).Count == 0 && m_IsPublic)
			{
				((WebPart)(object)m_OwnerControl).Hidden = true;
			}
			return ConvertToIEnumerableWrappers(items, arguments.StartRowIndex, arguments.MaximumRows, fieldList);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private IEnumerable ConvertToIEnumerableWrappers(SPListItemCollection items, int firstRow, int rowCount, string[] fieldList)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		int count = ((SPBaseCollection)items).Count;
		if (firstRow < 0)
		{
			firstRow = 0;
		}
		if (rowCount <= 0)
		{
			rowCount = count;
		}
		checked
		{
			int num = firstRow + rowCount - 1;
			if (num >= count)
			{
				num = count - 1;
				rowCount = num - firstRow + 1;
			}
			SPDataSourceViewResultItem[] array = (SPDataSourceViewResultItem[])(object)new SPDataSourceViewResultItem[rowCount];
			int num2 = 0;
			for (int i = firstRow; i <= num; i++)
			{
				array[num2++] = new SPDataSourceViewResultItem((SPDataSourceView)(object)this, (object)items[i], fieldList, ((SPDataSourceView)this).UseInternalName, ((SPDataSourceView)this).IncludeHidden);
			}
			return array;
		}
	}
}
