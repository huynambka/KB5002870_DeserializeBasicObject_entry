using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class IndexComponent : Component, IIndexComponent, ISearchComponent
{
	public static uint NoOrdinal = uint.MaxValue;

	internal override string AdminAgentName => "IndexController";

	public uint IndexPartitionOrdinal => Convert.ToUInt32(base.Properties["IndexPartitionOrdinal"]);

	public string RootDirectory
	{
		get
		{
			return base.Properties["RootDirectory"];
		}
		set
		{
			base.Properties["RootDirectory"] = value;
		}
	}

	public IndexComponent()
	{
		base.Properties.Add("RootDirectory", "");
	}

	public IndexComponent(string serverName, uint ordinal)
		: base(serverName)
	{
		base.Properties.Add("IndexPartitionOrdinal", ordinal.ToString());
		base.Properties.Add("RootDirectory", "");
	}

	public IndexComponent(Guid serverId, uint ordinal)
		: base(serverId)
	{
		base.Properties.Add("IndexPartitionOrdinal", ordinal.ToString());
		base.Properties.Add("RootDirectory", "");
	}

	public IndexComponent(Guid serverId)
		: base(serverId)
	{
		base.Properties.Add("IndexPartitionOrdinal", NoOrdinal.ToString());
		base.Properties.Add("RootDirectory", "");
	}

	internal override bool EqualsDeployment(Component other)
	{
		if (base.EqualsDeployment(other) && IndexPartitionOrdinal == ((IndexComponent)other).IndexPartitionOrdinal)
		{
			return RootDirectory == ((IndexComponent)other).RootDirectory;
		}
		return false;
	}
}
