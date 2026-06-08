using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

internal class SelectStateUnit : StateUnit
{
	private string tableQualiferField;

	private string ali;

	public string TableQualifier
	{
		get
		{
			return tableQualiferField;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(373319u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectStateUnit::TableQualifier - value '{0}' is invalid. Throwing.", (value != null) ? value : "NULL");
				throw CreateException();
			}
			tableQualiferField = value;
		}
	}

	public override string Key
	{
		get
		{
			return base.Key;
		}
		set
		{
			base.Key = value;
			if (Key.Contains(' '))
			{
				ULS.SendTraceTag(373320u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectStateUnit::Key - Key value '{0}' contains space. Throwing.", (Key != null) ? Key : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisSelectUnitShouldNotContainSpaceChar"));
			}
			string[] array = Key.Split('.');
			if (array.Length > 2)
			{
				ULS.SendTraceTag(373321u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectStateUnit::Key - Key '(0}' is invalid - it has more than 2 '.' separated parts. Throwing.", (Key != null) ? Key : "NULL");
				throw CreateException();
			}
			if (array.Length == 2)
			{
				TableQualifier = array[0];
				base.Key = array[1];
			}
		}
	}

	public string Alias
	{
		get
		{
			if (ali != null)
			{
				return ali;
			}
			return Key;
		}
	}

	public SelectStateUnit(ClauseBase parent)
		: base(parent)
	{
		base.source = StateSource.ClauseSelect;
		logicWithNext = StateUnitLogic.And;
		Value = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.ToString());
		stringBuilder.AppendLine("Alias: " + Alias);
		return stringBuilder.ToString();
	}
}
