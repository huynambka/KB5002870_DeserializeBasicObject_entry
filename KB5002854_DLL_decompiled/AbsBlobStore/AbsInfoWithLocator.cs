namespace AbsBlobStore;

public class AbsInfoWithLocator
{
	internal AbsInfo AbsInfo { get; private set; }

	public byte[] AbsInfoBytes => AbsInfo.SerializeToBytes();

	public string AbsLocatorId { get; internal set; }

	public AbsInfoWithLocator(byte[] absInfoBytes, string absLocatorId)
		: this(AbsInfo.Deserialize(absInfoBytes), absLocatorId)
	{
	}

	internal AbsInfoWithLocator(AbsInfo absInfo, string absLocatorId)
	{
		AbsInfo = absInfo;
		AbsLocatorId = absLocatorId;
	}
}
