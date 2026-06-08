using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LikesField : SPFieldNumber, IDisposable
{
	private BaseFieldControl m_FieldControl;

	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (m_FieldControl == null)
			{
				m_FieldControl = (BaseFieldControl)new NumberField();
			}
			return m_FieldControl;
		}
	}

	public LikesField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public LikesField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (m_FieldControl != null)
		{
			((Control)(object)m_FieldControl).Dispose();
			m_FieldControl = null;
		}
	}
}
