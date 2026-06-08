using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EmailDetailsPage : LayoutsPageBase
{
	protected SPListItem m_Item;

	protected SPList m_List;

	protected InputFormSection SenderSection;

	protected Label senderValue;

	protected InputFormSection FromSection;

	protected Label fromValue;

	protected InputFormSection ToSection;

	protected Label toValue;

	protected InputFormSection CcSection;

	protected Label ccValue;

	protected InputFormSection SubjectSection;

	protected Label subjectValue;

	private void SetLabels(InputFormSection section, Label valueLabel, Guid fid)
	{
		try
		{
			SPField val = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields[fid];
			section.Title = SPHttpUtility.HtmlEncode(val.Title);
			object obj = m_Item[fid];
			if (obj != null)
			{
				valueLabel.Text = val.GetFieldValueAsHtml(obj);
			}
		}
		catch (ArgumentException)
		{
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(args);
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "List");
		if (!guid.HasValue)
		{
			throw new SPException(SPResource.GetString("ListGone", new object[0]));
		}
		m_List = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid.Value];
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "Item");
		if (!num.HasValue)
		{
			throw new SPException(SPResource.GetString("ItemGone", new object[0]));
		}
		m_Item = m_List.GetItemById(num.Value);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_Item;
		SetLabels(SenderSection, senderValue, SPBuiltInFieldId.EmailSender);
		SetLabels(FromSection, fromValue, SPBuiltInFieldId.EmailFrom);
		SetLabels(ToSection, toValue, SPBuiltInFieldId.EmailTo);
		SetLabels(CcSection, ccValue, SPBuiltInFieldId.EmailCc);
		SetLabels(SubjectSection, subjectValue, SPBuiltInFieldId.EmailSubject);
	}
}
