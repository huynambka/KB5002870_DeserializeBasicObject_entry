using System;
using System.Reflection;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class FilterAspxPage : LayoutsPageBase
{
	private SPList m_list;

	private SPView m_view;

	private bool m_bProcessQString;

	protected override bool AllowAnonymousAccess => true;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		try
		{
			Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "ListId").Value;
			Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "ViewId").Value;
			m_list = contextWeb.Lists.GetList(value, true);
			m_view = m_list.Views[value2];
			string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "OverrideScope");
			m_bProcessQString = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ProcessQStringToCAML"));
			SPList.PresetContext(((Control)(object)this).Context, m_list, m_view, value3, m_bProcessQString);
		}
		catch
		{
		}
	}

	protected void GetDistinctValues()
	{
		if (m_list != null)
		{
			((Page)this).Response.Write(m_list.GetDistinctValues(m_bProcessQString, m_view, SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FieldInternalName")));
		}
		((Page)this).Response.AddHeader("Cache-Control", "no-cache");
	}

	protected void RenderCustomFilterScript()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		try
		{
			Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "ListId").Value;
			SPList list = contextWeb.Lists.GetList(value, true);
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FieldInternalName"));
			string text = fieldByInternalName.GetCustomProperty("FilterAssemblyStrongName") as string;
			string text2 = fieldByInternalName.GetCustomProperty("FilterClassName") as string;
			string text3 = "FilteringJavascript";
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				Assembly assembly = Assembly.Load(text);
				Type type = assembly.GetType(text2);
				object[] parameters = new object[0];
				MethodInfo method = type.GetMethod(text3);
				object obj = method.Invoke(null, parameters);
				((Page)this).Response.Write((string)obj);
			}
		}
		catch
		{
		}
	}
}
