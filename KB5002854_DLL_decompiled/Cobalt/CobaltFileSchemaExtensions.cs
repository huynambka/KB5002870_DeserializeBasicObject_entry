namespace Cobalt;

public static class CobaltFileSchemaExtensions
{
	public static bool IsSameAs(this CobaltFilePartition.Schema self, CobaltFilePartition.Schema other)
	{
		if (self == other)
		{
			return true;
		}
		if (self.IsFileBlob())
		{
			return other.IsFileBlob();
		}
		return false;
	}

	public static bool IsFileBlob(this CobaltFilePartition.Schema self)
	{
		if (self != CobaltFilePartition.Schema.StreamBlob)
		{
			return self == CobaltFilePartition.Schema.StreamBlobVirtual;
		}
		return true;
	}
}
