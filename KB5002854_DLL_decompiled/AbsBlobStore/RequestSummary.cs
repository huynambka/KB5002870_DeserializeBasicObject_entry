namespace AbsBlobStore;

public class RequestSummary
{
	public enum StatusEnum
	{
		Nil,
		HaveFailures
	}

	public StatusEnum Status;
}
