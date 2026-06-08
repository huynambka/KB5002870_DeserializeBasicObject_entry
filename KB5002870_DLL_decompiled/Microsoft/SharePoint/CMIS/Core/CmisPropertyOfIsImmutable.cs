using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfIsImmutable : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.isImmutable.ToString();

	public override string DisplayName => enumPropertiesDocument.isImmutable.ToString();

	public override string QueryName => enumPropertiesDocument.isImmutable.ToString();

	public CmisPropertyOfIsImmutable(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfIsImmutable(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373781u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfIsImmutable::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		return new object[1] { false };
	}
}
