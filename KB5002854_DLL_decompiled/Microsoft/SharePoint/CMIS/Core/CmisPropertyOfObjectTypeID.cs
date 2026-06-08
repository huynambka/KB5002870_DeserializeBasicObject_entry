using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfObjectTypeID : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.objectTypeId.ToString();

	public override string DisplayName => enumPropertiesDocument.objectTypeId.ToString();

	public override string QueryName => enumPropertiesDocument.objectTypeId.ToString();

	public CmisPropertyOfObjectTypeID(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfObjectTypeID(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!isCreatingObject)
		{
			ULS.SendTraceTag(373773u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfObjectTypeId::Update() - cannot update. Throwing.");
			throw new InvalidArgumentException(QueryName, (string)null);
		}
		if (GetValue() == null || GetValue().Length != 1)
		{
			ULS.SendTraceTag(373774u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfObjectTypeId::Update() - value is invalid. Value='{0}'. ValueLength='{1}'. Throwing.", (GetValue() != null) ? "NOT NULL" : "NULL", (GetValue() != null) ? GetValue().Length.ToString(CultureInfo.InvariantCulture) : "NULL");
			throw new InvalidArgumentException(QueryName, (string)null);
		}
		InnerLogicErrorException.Assert(base.TargetListItem != null);
		string text = GetValue()[0].ToString();
		if (string.Equals(text, "cmis:document", StringComparison.OrdinalIgnoreCase))
		{
			text = CoreServiceHelper.GetSPDocumentContentTypeId(base.TargetListItem.ParentList);
		}
		else if (string.Equals(text, "cmis:folder", StringComparison.OrdinalIgnoreCase))
		{
			text = CoreServiceHelper.GetSPFolderContentTypeId(base.TargetListItem.ParentList);
		}
		((SPItem)base.TargetListItem)["ContentTypeId"] = text;
	}

	public override object[] GetValue()
	{
		object[] value = base.GetValue();
		if (value != null)
		{
			return value;
		}
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			if (base.TargetListItemVersion == null)
			{
				InnerLogicErrorException.Assert(false);
			}
			val = base.TargetListItemVersion.ListItem;
		}
		return new object[1] { CoreServiceHelper.WrapContentTypeIdIntoCmisId(val.ParentList, ((SPItem)val)["ContentTypeId"].ToString(), null) };
	}
}
