using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfPath : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesFolder.path.ToString();

	public override string DisplayName => enumPropertiesFolder.path.ToString();

	public override string QueryName => enumPropertiesFolder.path.ToString();

	public CmisPropertyOfPath(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfPath(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373780u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfPath::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		string text = ((SPItem)val)["ServerUrl"].ToString();
		string parentWebUrl = val.ParentList.ParentWebUrl;
		int num = text.IndexOf(parentWebUrl, StringComparison.OrdinalIgnoreCase);
		checked
		{
			string text2 = text.Substring(num + parentWebUrl.Length);
			int num2 = text2.IndexOf(val.ParentList.RootFolder.Name, StringComparison.OrdinalIgnoreCase);
			text2 = text2.Substring(num2 + val.ParentList.RootFolder.Name.Length);
			return new object[1] { text2 };
		}
	}
}
