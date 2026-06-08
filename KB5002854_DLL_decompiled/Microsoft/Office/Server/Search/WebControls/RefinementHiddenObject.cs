using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RefinementHiddenObject
{
	private const string IDPrefix = "REFINEHDC";

	private StringCollection _RefinementColumns;

	private Dictionary<string, StringCollection> _ColumnValues;

	private Page _ThisPage;

	internal bool HasManyResults
	{
		get
		{
			if (_RefinementColumns == null || _RefinementColumns.Count <= 0)
			{
				return false;
			}
			if (_ColumnValues == null || _ColumnValues.Count <= 0)
			{
				return false;
			}
			StringEnumerator enumerator = _RefinementColumns.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					StringCollection stringCollection = _ColumnValues[current];
					if (stringCollection != null && stringCollection.Count > 1)
					{
						return true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			return false;
		}
	}

	public StringCollection Columns
	{
		get
		{
			if (_RefinementColumns == null)
			{
				_RefinementColumns = new StringCollection();
			}
			return _RefinementColumns;
		}
	}

	public Dictionary<string, StringCollection> ColumnValues
	{
		get
		{
			if (_ColumnValues == null)
			{
				_ColumnValues = new Dictionary<string, StringCollection>();
			}
			return _ColumnValues;
		}
	}

	public static RefinementHiddenObject GetObject(Control cControl, QueryId qryId)
	{
		string key = "REFINEHDC" + (int)qryId;
		RefinementHiddenObject refinementHiddenObject = (RefinementHiddenObject)HttpContext.Current.Items[key];
		if (refinementHiddenObject == null)
		{
			refinementHiddenObject = new RefinementHiddenObject(cControl, qryId);
			if (refinementHiddenObject == null)
			{
				throw new Exception("Could not create RefinementHiddenObject");
			}
			HttpContext.Current.Items.Add(key, refinementHiddenObject);
		}
		return refinementHiddenObject;
	}

	private RefinementHiddenObject(Control cContorl, QueryId qryId)
	{
		_ThisPage = cContorl.Page;
	}
}
