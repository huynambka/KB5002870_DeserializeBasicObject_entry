using System;
using System.Text;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

internal class IndexCell : IIndexCell
{
	private Lazy<LogContext> log;

	private int state;

	public string Name { get; private set; }

	public string NodeName { get; private set; }

	public string IndexSystemName { get; private set; }

	public IIndexFragment Fragment { get; set; }

	public bool IsAvailable => Thread.VolatileRead(ref state) == 2;

	public bool IsDeactivated => Thread.VolatileRead(ref state) == 0;

	public int Index { get; set; }

	public IndexCell(string name, string nodeName, string indexSystemName)
	{
		IndexCell indexCell = this;
		Name = name;
		NodeName = nodeName;
		IndexSystemName = indexSystemName;
		Func<LogContext> valueFactory = () => LoggingUtils.GetLogger(indexCell.GetType(), indexSystemName, (string)null);
		log = new Lazy<LogContext>(valueFactory);
	}

	public void UpdateStateFrom(IIndexCell other)
	{
		if (!(other is IndexCell indexCell))
		{
			throw new ArgumentException("Can only update state from another IndexCell.");
		}
		state = indexCell.state;
	}

	public override string ToString()
	{
		return "[" + Name + ", node: " + NodeName + "]";
	}

	public void Activate()
	{
		Thread.VolatileWrite(ref state, 2);
	}

	public void Deactivate()
	{
		Thread.VolatileWrite(ref state, 0);
	}

	internal void CellUnavailableString(StringBuilder sb)
	{
		bool isAvailable = IsAvailable;
		sb.Append("[Cell ");
		sb.Append(Name);
		sb.Append(" on node ");
		sb.Append(NodeName);
		sb.Append(": ");
		if (!isAvailable)
		{
			sb.Append("Cell status is set to 'not available' (cell out of sync or seeding)");
		}
		else
		{
			sb.Append("Internal inconsistency: cell status is set to 'available'");
		}
		sb.Append("]");
	}
}
