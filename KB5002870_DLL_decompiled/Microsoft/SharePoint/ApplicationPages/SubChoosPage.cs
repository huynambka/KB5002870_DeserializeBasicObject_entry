using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SubChoosPage : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			string text = ((StringDictionary)(object)contextWeb.Properties)["AlternativeAlertDirectoryPageURL"];
			if (text != null && text != string.Empty)
			{
				SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
			}
		}
	}

	protected IEnumerator GetListEnumerator()
	{
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected I4, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Invalid comparison between Unknown and I4
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		arrayList.Add((object)(SPBaseType)1);
		arrayList.Add((object)(SPListTemplateType)(-1));
		arrayList.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)1));
		arrayList.Add(arrayList2);
		ArrayList arrayList3 = new ArrayList();
		arrayList.Add((object)(SPBaseType)1);
		arrayList.Add((object)(SPListTemplateType)109);
		arrayList.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)1) + "&ListTemplate=" + Convert.ToInt32((object)(SPListTemplateType)109));
		arrayList.Add(arrayList3);
		ArrayList arrayList4 = new ArrayList();
		arrayList.Add((object)(SPBaseType)0);
		arrayList.Add((object)(SPListTemplateType)(-1));
		arrayList.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)0));
		arrayList.Add(arrayList4);
		ArrayList arrayList5 = new ArrayList();
		arrayList.Add((object)(SPBaseType)5);
		arrayList.Add((object)(SPListTemplateType)(-1));
		arrayList.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)5));
		arrayList.Add(arrayList5);
		ArrayList arrayList6 = new ArrayList();
		arrayList.Add((object)(SPBaseType)3);
		arrayList.Add((object)(SPListTemplateType)(-1));
		arrayList.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)3));
		arrayList.Add(arrayList6);
		ArrayList arrayList7 = new ArrayList();
		arrayList.Add((object)(SPBaseType)4);
		arrayList.Add((object)(SPListTemplateType)(-1));
		arrayList.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)4));
		arrayList.Add(arrayList7);
		new ArrayList();
		new ArrayList();
		IEnumerator enumerator = arrayList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_ = (SPBaseType)enumerator.Current;
			enumerator.MoveNext();
			_ = (SPListTemplateType)enumerator.Current;
			enumerator.MoveNext();
			_ = (string)enumerator.Current;
			enumerator.MoveNext();
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPListCollection listsOfType = contextWeb.GetListsOfType((SPBaseType)(-1));
		int count = ((SPBaseCollection)listsOfType).Count;
		for (int i = 0; i < count; i++)
		{
			if (listsOfType[i].ReadSecurity == 2)
			{
				continue;
			}
			SPBaseType baseType = listsOfType[i].BaseType;
			SPListTemplateType baseTemplate = listsOfType[i].BaseTemplate;
			SPBaseType val = baseType;
			switch ((int)val)
			{
			case 0:
				arrayList4.Add(i);
				break;
			case 1:
				if ((int)baseTemplate == 109)
				{
					arrayList3.Add(i);
				}
				else
				{
					arrayList2.Add(i);
				}
				break;
			case 3:
				arrayList6.Add(i);
				break;
			case 4:
				arrayList7.Add(i);
				break;
			case 5:
				arrayList5.Add(i);
				break;
			}
		}
		return enumerator;
	}
}
