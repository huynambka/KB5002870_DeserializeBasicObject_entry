using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(BaseValue))]
public class BatchDataChange : BaseChange
{
	[DataMember]
	public ICollection<uint> pids { get; internal set; }

	[DataMember]
	public ICollection<BaseValue> dataValues { get; internal set; }

	public BatchDataChange()
	{
		pids = new List<uint>();
		dataValues = new List<BaseValue>();
	}

	public BatchDataChange(uint pid, BaseValue baseValue)
	{
		pids = new List<uint> { pid };
		dataValues = new List<BaseValue> { baseValue };
	}

	public BatchDataChange(IEnumerable<uint> pids, IEnumerable<BaseValue> baseValues)
	{
		this.pids = new List<uint>(pids);
		dataValues = new List<BaseValue>(baseValues);
	}
}
