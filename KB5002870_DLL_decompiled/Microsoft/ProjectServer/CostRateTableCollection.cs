using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.ProjectServer;

public abstract class CostRateTableCollection : PJClientCallable, IEnumerable<CostRateTable>, IEnumerable
{
	internal const string UrlSegment = "CostRateTables";

	private SortedDictionary<int, CostRateTable> _rateTables;

	private Lazy<Uri> _urlPath;

	internal Uri UrlPath => _urlPath.Value;

	internal IClientCallable ParentObject { get; private set; }

	internal CostRateTableCollection(IEnumerable<ICostRateData> costRateData, IClientCallable parent)
	{
		ParentObject = parent;
		if (costRateData != null)
		{
			_rateTables = new SortedDictionary<int, CostRateTable>((from data in costRateData
				group data by data.TableIdx).ToDictionary((IGrouping<int, ICostRateData> grp) => grp.Key, (IGrouping<int, ICostRateData> grp) => MakeCostRateTable((CostRateTableName)grp.Key, grp, this)));
		}
		else
		{
			_rateTables = new SortedDictionary<int, CostRateTable>();
		}
		_urlPath = new Lazy<Uri>(() => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { ParentObject.UrlPath, "CostRateTables" }), UriKind.Relative));
		foreach (int value2 in Enum.GetValues(typeof(CostRateTableName)))
		{
			if (!_rateTables.ContainsKey(value2))
			{
				CostRateTable value = MakeCostRateTable((CostRateTableName)value2, null, this);
				_rateTables[value2] = value;
			}
		}
	}

	internal CostRateTable GetById(string name)
	{
		CostRateTable result = null;
		if (Enum.TryParse<CostRateTableName>(name, out var result2))
		{
			result = GetByName(result2);
		}
		return result;
	}

	internal CostRateTable GetByName(CostRateTableName name)
	{
		if (_rateTables.TryGetValue((int)name, out var value))
		{
			return value;
		}
		ULS.SendTraceTag(21008651u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Unexpected, "Rate table {0} was expected to exist, but was not found.", name);
		throw new PJClientCallableException(PSErrorID.GeneralUnhandledException);
	}

	public IEnumerator<CostRateTable> GetEnumerator()
	{
		return _rateTables.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected abstract CostRateTable MakeCostRateTable(CostRateTableName name, IEnumerable<ICostRateData> costRateData, CostRateTableCollection parentCollection);

	internal abstract void RESTfulUpdate();
}
