using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfParentId : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesFolder.parentId.ToString();

	public override string DisplayName => enumPropertiesFolder.parentId.ToString();

	public override string QueryName => enumPropertiesFolder.parentId.ToString();

	public CmisPropertyOfParentId(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfParentId(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373777u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfParentId::Update() - canot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		string[] array = new string[1];
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		if (val.Folder == null)
		{
			return new string[1] { "" };
		}
		string text = null;
		SPFolder parentFolder = val.Folder.ParentFolder;
		text = ((!CoreServiceHelper.IsRootFolder(parentFolder)) ? ((SPItem)parentFolder.Item).ID.ToString(CultureInfo.CurrentCulture) : "-1");
		return new string[1] { text };
	}
}
