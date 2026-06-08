using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("60E256A4-9E6A-40C7-A771-6645BE96E38B")]
public sealed class ProactiveCachingInheritedBinding : ProactiveCachingObjectNotificationBinding
{
	public ProactiveCachingInheritedBinding CopyTo(ProactiveCachingInheritedBinding obj)
	{
		return (ProactiveCachingInheritedBinding)CopyTo((ProactiveCachingObjectNotificationBinding)obj);
	}

	public override Binding Clone()
	{
		return CopyTo(new ProactiveCachingInheritedBinding());
	}
}
