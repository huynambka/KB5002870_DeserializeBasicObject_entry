using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfContentStreamMimeType : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.contentStreamMimeType.ToString();

	public override string DisplayName => enumPropertiesDocument.contentStreamMimeType.ToString();

	public override string QueryName => enumPropertiesDocument.contentStreamMimeType.ToString();

	public CmisPropertyOfContentStreamMimeType(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfContentStreamMimeType(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373790u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfContentStreamMimeType::Update() - cannot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		object[] array = null;
		SPListItem val = base.TargetListItem;
		if (val == null)
		{
			val = base.TargetListItemVersion.ListItem;
		}
		if (val.File == null)
		{
			return new string[1] { "" };
		}
		string mimeTypeFromExtension = CoreServiceHelper.GetMimeTypeFromExtension(val.Name);
		return new string[1] { mimeTypeFromExtension };
	}
}
