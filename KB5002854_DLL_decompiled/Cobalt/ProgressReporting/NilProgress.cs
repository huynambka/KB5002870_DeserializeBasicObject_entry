using System.Collections.Generic;
using System.Linq;

namespace Cobalt.ProgressReporting;

public class NilProgress : Progress
{
	public override ProgressState State => ProgressState.Started;

	public override string Name => string.Empty;

	public override string DescriptiveProgress { get; set; }

	public override IWorkValue WorkDone { get; set; }

	public override Progress Parent => null;

	public override IEnumerable<Progress> Children => Enumerable.Empty<Progress>();

	public override int CountOfChildren => 0;

	internal NilProgress()
	{
	}

	public override void SetName(string name)
	{
	}

	public override void AddWorkDone(IWorkValue work)
	{
	}

	public override void Done()
	{
	}

	public override Progress CreateChildProgress(IWorkValue childWork, string childName = null)
	{
		return new NilProgress();
	}
}
