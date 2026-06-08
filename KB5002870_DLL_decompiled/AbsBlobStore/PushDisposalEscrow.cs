namespace AbsBlobStore;

public sealed class PushDisposalEscrow : ThreadLocalStack<PushDisposalEscrow>
{
	public DisposalEscrow Escrow;

	public static DisposalEscrow Current
	{
		get
		{
			PushDisposalEscrow pushDisposalEscrow = (PushDisposalEscrow)ThreadLocalStack<PushDisposalEscrow>.CurrentInstance;
			if (pushDisposalEscrow == null)
			{
				Log.WriteTag(9193481u, Log.Tag.Memory, Log.Level.Info, "Abs: No disposal escrow found on the thread local stack.");
				return null;
			}
			return pushDisposalEscrow.Escrow;
		}
	}

	public PushDisposalEscrow(DisposalEscrow escrow)
	{
		Escrow = escrow;
	}
}
