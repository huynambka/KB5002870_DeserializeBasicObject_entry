using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SpellCheckerDialog : UnsecuredLayoutsPageBase
{
	protected HtmlSelect languageList;

	protected HtmlSelect languageListSpellerNotAvailable;

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		LanguageIdServices languageIdServices = new LanguageIdServices();
		ICollection<int> installedSpellers = languageIdServices.GetInstalledSpellers();
		IEnumerator<int> enumerator = installedSpellers.GetEnumerator();
		List<ListItem> list = new List<ListItem>();
		while (enumerator.MoveNext())
		{
			int current = enumerator.Current;
			string text = Resources.GetString("Language" + current.ToString(NumberFormatInfo.InvariantInfo));
			list.Add(new ListItem(text, current.ToString(NumberFormatInfo.InvariantInfo)));
		}
		list.Sort((ListItem li1, ListItem li2) => string.Compare(li1.Text, li2.Text, StringComparison.CurrentCulture));
		foreach (ListItem item in list)
		{
			languageList.Items.Add(item);
			languageListSpellerNotAvailable.Items.Add(item);
		}
	}
}
