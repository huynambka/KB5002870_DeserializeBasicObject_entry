using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public abstract class AEntityMetric : IEntityMetric
{
	[DataMember]
	private readonly string _name;

	public abstract string Type { get; }

	public string Name => _name;

	protected AEntityMetric(string name)
	{
		_name = name;
	}

	public abstract object GetValueAndReset();
}
