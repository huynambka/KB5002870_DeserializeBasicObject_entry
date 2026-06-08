using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfAllowedChildObjectTypeIds : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesFolder.allowedChildObjectTypeIds.ToString();

	public override string DisplayName => enumPropertiesFolder.allowedChildObjectTypeIds.ToString();

	public override string QueryName => enumPropertiesFolder.allowedChildObjectTypeIds.ToString();

	public CmisPropertyOfAllowedChildObjectTypeIds(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfAllowedChildObjectTypeIds(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373776u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfAllowedChildObjectTypeIds::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		string[] array = null;
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		if (val.Folder == null)
		{
			return new string[1] { "" };
		}
		List<string> list = new List<string>();
		foreach (SPContentType item in val.Folder.ContentTypeOrder)
		{
			list.Add(CoreServiceHelper.WrapContentTypeIdIntoCmisId(val.ParentList, item));
		}
		list.Add(CoreServiceHelper.WrapContentTypeIdIntoCmisId(val.ParentList, CoreServiceHelper.GetSPFolderContentType(val.ParentList), isFolder: true));
		return list.ToArray();
	}
}
