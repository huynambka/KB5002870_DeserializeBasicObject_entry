using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

internal class OrderbyStateUnit : StateUnit
{
	private string tableQualiferField;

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
				ULS.SendTraceTag(2623246u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderByStateUnit::TableQualifier - value '{0}' is invalid. Throwing.", (value != null) ? value : "NULL");
				throw CreateException();
			}
			tableQualiferField = value;
		}
	}

	public bool IsAscending
	{
		get
		{
			if (!bool.TryParse(Value, out var result))
			{
				SQLParserCodeBugException.Assert(b: false);
			}
			return result;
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
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(373377u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderbyStateUnit::Key - value='{0}' is invalid.", (value != null) ? value : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisOrderbyError"));
			}
			string[] array = value.Split(' ');
			if (array.Length > 2)
			{
				ULS.SendTraceTag(373378u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderbyStateUnit::Key - value='{0}' is invalid.", (value != null) ? value : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisOrderbyError"));
			}
			if (array.Length == 2)
			{
				base.Key = array[0];
				if (string.Equals(array[1], "asc", StringComparison.OrdinalIgnoreCase))
				{
					Value = "True";
				}
				else
				{
					if (!string.Equals(array[1], "desc", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(373379u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderbyStateUnit::Key - value='{0}' is invalid.", (value != null) ? value : "NULL");
						throw CreateException(CMISResourcesHelper.GetResourceString("CmisOrderbyError"));
					}
					Value = "False";
				}
			}
			array = Key.Split('.');
			if (array.Length > 2)
			{
				ULS.SendTraceTag(2623247u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "OrderByStateUnit::Key - Key '(0}' is invalid - it has more than 2 '.' separated parts. Throwing.", (Key != null) ? Key : "NULL");
				throw CreateException();
			}
			if (array.Length == 2)
			{
				TableQualifier = array[0];
				base.Key = array[1];
			}
		}
	}

	public OrderbyStateUnit(ClauseBase parent)
		: base(parent)
	{
		base.source = StateSource.ClauseOrderBy;
		logicWithNext = StateUnitLogic.And;
		Value = "True";
	}
}
