using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfContentStreamId : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.contentStreamId.ToString();

	public override string DisplayName => enumPropertiesDocument.contentStreamId.ToString();

	public override string QueryName => enumPropertiesDocument.contentStreamId.ToString();

	public CmisPropertyOfContentStreamId(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfContentStreamId(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373789u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfContentStreamId::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		return new string[1] { "" };
	}
}
