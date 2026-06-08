namespace AbsBlobStore;

public class AbsContainerPoolPair
{
	public AbsContainerPool PrimaryPool { get; private set; }

	public AbsContainerPool DRPool { get; private set; }

	public AbsContainerPoolPair(AbsContainerPool primaryPool, AbsContainerPool drPool)
	{
		PrimaryPool = primaryPool;
		DRPool = drPool;
	}
}
