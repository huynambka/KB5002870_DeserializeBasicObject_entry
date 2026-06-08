using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.ProjectServer;

public abstract class CostRateCollection : PJClientCallable, IEnumerable<CostRate>, IEnumerable
{
	internal const string UrlSegment = "CostRates";

	private Dictionary<DateTime, LinkedListNode<CostRate>> _linkedListNodeByDate;

	private LinkedList<CostRate> _linkedRates;

	private Lazy<Uri> _urlPath;

	internal CostRateTable Table { get; private set; }

	internal Uri UrlPath => _urlPath.Value;

	internal DateTime GetEffectiveEndDate(CostRate costRate)
	{
		if (!_linkedListNodeByDate.TryGetValue(costRate.EffectiveStarting, out var value))
		{
			PJClientCallableException ex = new PJClientCallableException(PSErrorID.GeneralUnhandledException, string.Format(CultureInfo.InvariantCulture, "Could not find cost rate with EffectiveStarting date {0} in the cost rate collection.", new object[1] { costRate.EffectiveStarting }));
			ULS.SendExceptionTag(21008652u, ULSCat.msoulscat_PS_ProjectResource, ex);
			throw ex;
		}
		if (value.Next == null)
		{
			return ValidationConst.MaxProjectDate;
		}
		return value.Next.Value.EffectiveStarting;
	}

	internal CostRateCollection(IEnumerable<ICostRateData> costRateData, CostRateTable table)
	{
		Table = table;
		_linkedListNodeByDate = new Dictionary<DateTime, LinkedListNode<CostRate>>();
		_linkedRates = new LinkedList<CostRate>();
		if (costRateData != null)
		{
			foreach (ICostRateData item in costRateData.OrderBy((ICostRateData rate) => rate.EffectiveDate))
			{
				LinkedListNode<CostRate> value = _linkedRates.AddLast(MakeCostRate(item));
				_linkedListNodeByDate[item.EffectiveDate] = value;
			}
		}
		if (_linkedRates.Count == 0)
		{
			CostRate costRate = MakeDefaultCostRate();
			LinkedListNode<CostRate> value2 = _linkedRates.AddFirst(costRate);
			_linkedListNodeByDate[costRate.EffectiveStarting] = value2;
		}
		_urlPath = new Lazy<Uri>(() => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Table.UrlPath, "CostRates" }), UriKind.Relative));
	}

	internal abstract CostRate MakeCostRate(ICostRateData data);

	internal abstract CostRate MakeCostRate(CostRateCreationInformation rateInfo);

	protected abstract CostRate MakeDefaultCostRate();

	internal void RESTfulUpdate()
	{
		Table.RESTfulUpdate();
	}

	internal CostRate GetByDate(DateTime date)
	{
		if (_linkedListNodeByDate.TryGetValue(date, out var value))
		{
			return value.Value;
		}
		return null;
	}

	public CostRate Add(CostRateCreationInformation parameters)
	{
		if (parameters.EffectiveDate == default(DateTime) || parameters.EffectiveDate == ValidationConst.MinProjectDate)
		{
			PJClientCallableException ex = new PJClientCallableException(PSErrorID.GeneralInvalidOperation, string.Format(CultureInfo.InvariantCulture, "{0} is an invalid value for EffectiveDate when adding a cost rate.", new object[1] { parameters.EffectiveDate }));
			ULS.SendExceptionTag(21008653u, ULSCat.msoulscat_PS_ProjectResource, ex, "Client attempting to create a cost rate entry with EffectiveDate = {0}", parameters.EffectiveDate);
			throw ex;
		}
		CostRate costRate = MakeCostRate(parameters);
		LinkedListNode<CostRate> linkedListNode = _linkedRates.First;
		while (linkedListNode != null && linkedListNode.Value.EffectiveStarting > costRate.EffectiveStarting)
		{
			linkedListNode = linkedListNode.Next;
		}
		LinkedListNode<CostRate> value = ((linkedListNode != null) ? _linkedRates.AddAfter(linkedListNode, costRate) : _linkedRates.AddFirst(costRate));
		_linkedListNodeByDate[costRate.EffectiveStarting] = value;
		return costRate;
	}

	public bool Remove(CostRate costRate)
	{
		if (!_linkedRates.Remove(costRate))
		{
			return false;
		}
		_linkedListNodeByDate.Remove(costRate.EffectiveStarting);
		costRate.CostRateData.Delete();
		return true;
	}

	public IEnumerator<CostRate> GetEnumerator()
	{
		return _linkedRates.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
