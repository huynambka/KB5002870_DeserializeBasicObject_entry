using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.ProjectServer;

public abstract class CostRateTable : PJClientCallable
{
	private Lazy<Uri> _urlPath;

	private Lazy<CostRateCollection> _rateCollection;

	internal CostRateTableCollection TableCollection { get; private set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(TableCollection.ParentObject.ObjectId, (int)Name);

	public CostRateTableName Name { get; private set; }

	public CostRateCollection CostRates => _rateCollection.Value;

	internal CostRateTable(CostRateTableName name, IEnumerable<ICostRateData> costRateData, CostRateTableCollection tableCollection)
	{
		CostRateTable costRateTable = this;
		TableCollection = tableCollection;
		Name = name;
		Func<CostRateCollection> valueFactory = () => costRateTable.MakeCostRateCollection(costRateData, costRateTable);
		_rateCollection = new Lazy<CostRateCollection>(valueFactory);
		_urlPath = new Lazy<Uri>(() => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { TableCollection.UrlPath, Name }), UriKind.Relative));
	}

	protected abstract CostRateCollection MakeCostRateCollection(IEnumerable<ICostRateData> costRateData, CostRateTable parentTable);

	internal void RESTfulUpdate()
	{
		TableCollection.RESTfulUpdate();
	}
}
