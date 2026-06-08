namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class PartnerMethodSynchronousDelegateUserOperation : SynchronousDelegateUserOperation
{
	internal override OperationBehaviorAttribute OperationBehavior => Operation.EmptyOperationOutOfBandBehavior;

	internal PartnerMethodSynchronousDelegateUserOperation(SynchronousDelegateHandler handler)
		: base(handler, Operation.EmptyOperationOutOfBandBehavior)
	{
	}
}
