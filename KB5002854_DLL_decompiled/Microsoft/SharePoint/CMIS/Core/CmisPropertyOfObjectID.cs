using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfObjectID : CmisPropertyOfBase
{
	public override string LocalName => enumPropertiesDocument.objectId.ToString();

	public override string DisplayName => enumPropertiesDocument.objectId.ToString();

	public override string QueryName => enumPropertiesDocument.objectId.ToString();

	public CmisPropertyOfObjectID(SPListItem item)
		: base(item)
	{
	}

	public CmisPropertyOfObjectID(SPListItemVersion item)
		: base(item)
	{
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373775u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOfObjectID::UPdate() - canot update. Throwing.");
		throw new InvalidArgumentException(QueryName, (string)null);
	}

	public override object[] GetValue()
	{
		string[] result = null;
		if (base.TargetListItemVersion != null)
		{
			result = ((base.TargetListItemVersion.ListItem.File == null) ? new string[1] { ((SPItem)base.TargetListItemVersion.ListItem).ID.ToString(CultureInfo.CurrentCulture) } : new string[1] { ((SPItem)base.TargetListItemVersion.ListItem).ID.ToString(CultureInfo.CurrentCulture) + '-' + base.TargetListItemVersion.VersionId.ToString(CultureInfo.CurrentCulture) });
		}
		else
		{
			InnerLogicErrorException.Assert(base.TargetListItem != null);
			if (base.TargetListItem.File != null)
			{
				result = new string[1] { ((SPItem)base.TargetListItem).ID.ToString(CultureInfo.CurrentCulture) + '-' + base.TargetListItem.Versions[0].VersionId.ToString(CultureInfo.CurrentCulture) };
			}
			else if (base.TargetListItem.Folder != null)
			{
				result = new string[1] { ((SPItem)base.TargetListItem).ID.ToString(CultureInfo.CurrentCulture) };
			}
			else
			{
				InnerLogicErrorException.Assert(false);
			}
		}
		return result;
	}
}
